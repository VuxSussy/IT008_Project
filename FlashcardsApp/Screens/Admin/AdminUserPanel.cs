using System.Diagnostics;

namespace FlashcardsApp;

// Tab Quản trị · Người dùng: xem số liệu của từng User, đặt lại mật khẩu. Màn trống từ #35, phần bên trong làm ở #44.
// Xem docs/04-gui.md.
public partial class AdminUserPanel : UserControl
{
    List<UserSummary> users;
    public AdminUserPanel()
    {
        InitializeComponent();

        ApplyColumnFormats();

        userGrid.AutoGenerateColumns = false;
        LoadUsers();

    }

    // userGrid: Tên, Ngày tạo, Đã nhớ, Chuỗi ngày, Kỷ lục đua từ, Thử thách hôm nay
    private void LoadUsers()
    {
        // TODO (#44): userGrid.DataSource = UserStore.GetAllUsers();
        users = UserStore.GetAllUsers();
        userGrid.DataSource = users;
    }

    // Nút Đặt lại mật khẩu, với dòng đang chọn trong userGrid
    private void ResetPassword(UserSummary user)
    {
        var answer = MessageBox.Show(this, $"Đặt lại mật khẩu của {user.Username} về 123456?", "Đặt lại mật khẩu",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
        if (userGrid.CurrentRow?.DataBoundItem is UserSummary user)
        {
            ResetPassword(user); // user.UserId vẫn dùng được
        }
    }

    private void changePlanButton_Click(object? sender, EventArgs e)
    {
        if (userGrid.CurrentRow?.DataBoundItem is not UserSummary user) return;

        string nextPlan = user.Role == User.ProPlan ? User.FreePlan : User.ProPlan;
        var answer = MessageBox.Show(this, $"Đổi gói của {user.Username} sang {nextPlan}?", "Đổi gói tài khoản",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            if (!UserStore.ChangePlan(user.UserId, user.Role, nextPlan))
                MessageBox.Show(this, "Gói tài khoản đã thay đổi. Hãy chọn lại tài khoản.", "Đổi gói tài khoản",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
        catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or UnauthorizedAccessException)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(this, "Không lưu được gói tài khoản. Hãy thử lại.", "Đổi gói tài khoản",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AdminUserPanel_Load(object sender, EventArgs e)
    {

    }
}
