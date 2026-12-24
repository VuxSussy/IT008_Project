using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Tab Quản trị · Người dùng: xem số liệu của từng User, đặt lại mật khẩu. Màn trống từ #35, phần bên trong làm ở #44.
// Xem docs/04-gui.md.
public partial class AdminUserPanel : UserControl
{
    private List<UserSummary> users = [];

    private UserSummary? SelectedUser => userGrid.SelectedRows.Count == 0
        ? null : userGrid.SelectedRows[0].DataBoundItem as UserSummary;

    public AdminUserPanel()
    {
        InitializeComponent();

        ApplyColumnFormats();
        userGrid.AutoGenerateColumns = false;
        userGrid.MultiSelect = false;
        userGrid.SelectionChanged += (_, _) => UpdateSelection();
        planFilter.Items.AddRange(["Tất cả gói", User.FreePlan, User.ProPlan]);
        planFilter.SelectedIndex = 0;
        userSearch.TextChanged += (_, _) => ApplyFilter(SelectedUser?.UserId);
        planFilter.SelectedIndexChanged += (_, _) => ApplyFilter(SelectedUser?.UserId);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        try
        {
            LoadUsers();
        }
        catch (SqlException ex)
        {
            Debug.WriteLine(ex);
            selectionLabel.Text = "Chưa tải được tài khoản. Hãy mở lại tab Người dùng để thử lại.";
        }
    }

    private void LoadUsers(int? selectedId = null)
    {
        users = UserStore.GetAllUsers();
        ApplyFilter(selectedId);
    }

    private void ApplyFilter(int? selectedId)
    {
        string query = userSearch.Text.Trim();
        string? plan = planFilter.SelectedIndex > 0 ? planFilter.SelectedItem as string : null;
        userGrid.DataSource = users.Where(user => user.Username.Contains(query, StringComparison.OrdinalIgnoreCase)
            && (plan == null || user.Role == plan)).ToList();
        userGrid.CurrentCell = null;
        userGrid.ClearSelection();
        foreach (DataGridViewRow row in userGrid.Rows)
        {
            if (row.DataBoundItem is not UserSummary user || user.UserId != selectedId) continue;
            userGrid.CurrentCell = row.Cells[0];
            row.Selected = true;
            break;
        }
        UpdateSelection();
    }

    private void UpdateSelection()
    {
        var user = SelectedUser;
        changePlanButton.Enabled = button_ResetPassword.Enabled = user != null;
        changePlanButton.Text = user == null ? "Đổi gói tài khoản" : $"Chuyển sang {OtherPlan(user)}";
        selectionLabel.Text = user != null ? $"{user.Username} · {user.Role}"
            : userGrid.Rows.Count > 0 ? "Chọn một tài khoản để thao tác."
            : users.Count == 0 ? "Chưa có tài khoản Free Plan hoặc Pro Plan." : "Không có tài khoản khớp bộ lọc.";
    }

    private static string OtherPlan(UserSummary user) => user.Role == User.ProPlan ? User.FreePlan : User.ProPlan;

    private void ResetPassword(UserSummary user)
    {
        var answer = MessageBox.Show(this,
            $"Tạo mật khẩu tạm cho {user.Username}? Mật khẩu hiện tại sẽ hết hiệu lực ngay.",
            "Tạo mật khẩu tạm", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        try
        {
            string? password = UserStore.CreateTemporaryPassword(user.UserId);
            if (password == null)
            {
                MessageBox.Show(this, "Không thể cấp mật khẩu tạm cho tài khoản này.", "Tạo mật khẩu tạm",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new Form
            {
                Text = $"Mật khẩu tạm của {user.Username}",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MinimizeBox = false,
                MaximizeBox = false,
                AutoScaleDimensions = new SizeF(96, 96),
                AutoScaleMode = AutoScaleMode.Dpi,
                ClientSize = new Size(420, 136),
                Padding = new Padding(16)
            };
            var notice = new Label
            {
                Text = "Mật khẩu tạm có hiệu lực 30 phút. Người dùng phải đổi mật khẩu trước khi vào app.",
                Dock = DockStyle.Top, Height = 45
            };
            var passwordField = new TextBox
            {
                Text = password, ReadOnly = true, Dock = DockStyle.Top, AccessibleName = "Mật khẩu tạm"
            };
            var closeButton = new StudyButton { Text = "Đóng", Dock = DockStyle.Bottom, DialogResult = DialogResult.OK };
            dialog.Controls.Add(passwordField);
            dialog.Controls.Add(notice);
            dialog.Controls.Add(closeButton);
            dialog.AcceptButton = dialog.CancelButton = closeButton;
            dialog.Shown += (_, _) => { passwordField.Focus(); passwordField.SelectAll(); };
            StudyTheme.Observe(dialog);
            dialog.ShowDialog(this);
        }
        catch (Exception ex) when (ex is SqlException or UnauthorizedAccessException)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(this, "Không thể cấp mật khẩu tạm. Hãy thử lại.", "Tạo mật khẩu tạm",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Thêm đơn vị sau số, ví dụ SetUnitFormat(score, "từ") => 25 hiện thành "25 từ"
    private static void SetUnitFormat(DataGridViewColumn column, string unit)
    {
        column.DefaultCellStyle.Format = $"0' {unit}'";
    }
    private void ApplyColumnFormats()
    {
        createdAt.DefaultCellStyle.Format = "dd/MM/yy"; // MM là tháng, mm là phút
        SetUnitFormat(score, "từ");
        SetUnitFormat(streak, "ngày");
    }
    private void button_ResetPassword_Click(object sender, EventArgs e)
    {
        if (SelectedUser is UserSummary user)
        {
            ResetPassword(user); // user.UserId vẫn dùng được
        }
    }

    private void changePlanButton_Click(object? sender, EventArgs e)
    {
        if (SelectedUser is not UserSummary user) return;

        string nextPlan = OtherPlan(user);
        var answer = MessageBox.Show(this, $"Đổi gói của {user.Username} sang {nextPlan}?", "Đổi gói tài khoản",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        try
        {
            bool changed = UserStore.ChangePlan(user.UserId, user.Role, nextPlan);
            if (!changed)
                MessageBox.Show(this, "Gói tài khoản đã thay đổi. Hãy chọn lại tài khoản.", "Đổi gói tài khoản",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers(user.UserId);
            if (changed) selectionLabel.Text = $"Đã chuyển {user.Username} sang {nextPlan}.";
        }
        catch (Exception ex) when (ex is SqlException or UnauthorizedAccessException)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(this, "Không lưu được gói tài khoản. Hãy thử lại.", "Đổi gói tài khoản",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

}
