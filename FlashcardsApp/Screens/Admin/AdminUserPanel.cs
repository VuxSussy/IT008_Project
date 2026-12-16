using System.Diagnostics;

namespace FlashcardsApp;

// Tab Quản trị · Người dùng: xem số liệu của từng User, đặt lại mật khẩu. Màn trống từ #35, phần bên trong làm ở #44.
// Xem docs/04-gui.md.
public partial class AdminUserPanel : UserControl
{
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
        userGrid.DataSource = UserStore.GetAllUsers();
    }

    // Nút Đặt lại mật khẩu, với dòng đang chọn trong userGrid
    private async Task ResetPasswordAsync(UserSummary user)
    {
        var answer = MessageBox.Show(this, $"Đặt lại mật khẩu của {user.Username} về 123456?", "Đặt lại mật khẩu",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        button_ResetPassword.Enabled = false;
        try
        {
            bool reset = await Task.Run(() => UserStore.ResetPassword(user.UserId));
            if (IsDisposed) return;

            MessageBox.Show(this, reset ? $"Đã đặt lại mật khẩu của {user.Username} về 123456."
                : "Tài khoản này không còn trong danh sách người dùng.", "Đặt lại mật khẩu",
                MessageBoxButtons.OK, reset ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or UnauthorizedAccessException)
        {
            Debug.WriteLine(ex); // giữ chi tiết lỗi cho dev, không cho người dùng thấy

            if (!IsDisposed)
                MessageBox.Show(this, "Không thể đặt lại mật khẩu. Vui lòng thử lại sau.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) button_ResetPassword.Enabled = true;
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
    private async void button_ResetPassword_Click(object? sender, EventArgs e)
    {
        if (userGrid.CurrentRow?.DataBoundItem is UserSummary user)
        {
            await ResetPasswordAsync(user);
        }
    }

    private void AdminUserPanel_Load(object sender, EventArgs e)
    {

    }
}
