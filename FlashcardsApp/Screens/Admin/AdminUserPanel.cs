using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Tab Quản trị · Người dùng: xem số liệu của từng User, đặt lại mật khẩu. Màn trống từ #35, phần bên trong làm ở #44.
// Xem docs/04-gui.md.
public partial class AdminUserPanel : UserControl
{
    private UserSummary? SelectedUser => userGrid.SelectedRows.Count == 0
        ? null : userGrid.SelectedRows[0].DataBoundItem as UserSummary;

    public AdminUserPanel()
    {
        InitializeComponent();

        ApplyColumnFormats();
        userGrid.AutoGenerateColumns = false;
        userGrid.MultiSelect = false;
        userGrid.SelectionChanged += (_, _) => UpdateSelection();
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
        var users = UserStore.GetAllUsers();
        userGrid.DataSource = users;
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
            : userGrid.Rows.Count == 0 ? "Chưa có tài khoản Free Plan hoặc Pro Plan." : "Chưa chọn tài khoản.";
    }

    private static string OtherPlan(UserSummary user) => user.Role == User.ProPlan ? User.FreePlan : User.ProPlan;

    // Nút Đặt lại mật khẩu, với dòng đang chọn trong userGrid
    private void ResetPassword(UserSummary user)
    {
        var answer = MessageBox.Show(this, $"Đặt lại mật khẩu của {user.Username} về 123456?", "Đặt lại mật khẩu",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        // TODO (#44): gọi UserStore.ResetPassword(user.UserId) trong try/catch, lỗi thì báo bằng câu tiếng Việt (docs/02 quy tắc 3)
        try
        {
            UserStore.ResetPassword(user.UserId);

            MessageBox.Show(this, $"Đã đặt lại mật khẩu của {user.Username} về 123456.", "Đặt lại mật khẩu",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex); // giữ chi tiết lỗi cho dev, không cho người dùng thấy

            MessageBox.Show(this, "Không thể đặt lại mật khẩu. Vui lòng thử lại sau.", "Lỗi",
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
