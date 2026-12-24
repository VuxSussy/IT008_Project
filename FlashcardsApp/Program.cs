using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Chỗ app bắt đầu chạy
internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Bật cài đặt chung của WinForms: chữ nét trên màn độ phân giải cao, font mặc định
        ApplicationConfiguration.Initialize();
        StudyTheme.LoadAppearance();

        // Lần đầu mở app: tạo cơ sở dữ liệu Flashcards trên SQL Server Express, 3 tài khoản và dữ liệu mẫu (#4)
        try
        {
            Database.EnsureCreated();
        }
        catch (SqlException)
        {
            MessageBox.Show("Chưa kết nối được SQL Server. Xem docs/01, mục Cài SQL Server.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        while (true)
        {
            Session.CurrentUser = null;
            using var login = new LoginDialog();
            if (login.ShowDialog() != DialogResult.OK || Session.CurrentUser is not { } user) return;
            if (!user.MustChangePassword) break;

            using var change = new ChangePasswordDialog(user);
            if (change.ShowDialog() == DialogResult.OK && !user.MustChangePassword) break;
        }

        // Mở cửa sổ chính. App chạy tới khi cửa sổ này đóng.
        Application.Run(new MainWindow());
    }
}
