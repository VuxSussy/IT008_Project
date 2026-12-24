using System.Text.RegularExpressions;

namespace FlashcardsApp;

// Hộp đăng nhập và đăng ký, mở trước MainWindow. Hộp trống từ #35, phần bên trong làm ở #36. Xem docs/04-gui.md.
// Kéo vào Designer: LogoBox, titleLabel, usernameTextBox (MaxLength 20), passwordTextBox (che chữ, MaxLength 50),
// confirmPasswordTextBox (chỉ hiện khi đăng ký), errorLabel nền cam nhạt, loginButton (AcceptButton), modeLinkLabel, exitButton.
public partial class LoginDialog : Form
{
    // true khi đang ở chế độ đăng ký; modeLinkLabel đổi qua lại
    private bool isRegisterMode = true;

    public LoginDialog()
    {
        InitializeComponent();
        usernameTextBox.TextChanged += (_, _) => errorLabel.Hide();
        passwordTextBox.TextChanged += (_, _) => errorLabel.Hide();
        confirmPasswordTextBox.TextChanged += (_, _) => errorLabel.Hide();
        Icon = StudyTheme.AppIcon;
        this.StartPosition = FormStartPosition.CenterScreen;
        ToggleMode();
        StudyTheme.Observe(this);
    }

    // Nút Đăng nhập / Đăng ký
    private void SubmitForm(string username, string password, string confirmPassword)
    {
        // TODO (#36):
        //   Đăng nhập: UserStore.Login(username, password) khác null thì DialogResult = DialogResult.OK;
        //              null thì errorLabel "Sai tên đăng nhập hoặc mật khẩu"
        //   Đăng ký: GetRegisterError(...) khác null thì hiện vào errorLabel; không thì UserStore.Register rồi Login
        //   Bọc trong try/catch, lỗi kết nối thì báo bằng câu tiếng Việt (docs/02 quy tắc 3)
        try
        {
            if (!isRegisterMode)
            {
                User? user = UserStore.Login(username, password);
                if (user != null)
                {
                    DialogResult = DialogResult.OK;

                }
                else
                {
                    errorLabel.Text = "Sai tên đăng nhập hoặc mật khẩu";
                    errorLabel.Show();
                }
            }
            else
            {
                string? error = GetRegisterError(username, password, confirmPassword);
                if (error != null)
                {
                    errorLabel.Text = error;
                    errorLabel.Show();
                }
                else
                {
                    UserStore.Register(username, password);
                    UserStore.Login(username, password);
                    DialogResult = DialogResult.OK;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể đăng ký tài khoản. Vui lòng kiểm tra SQL Server đã chạy chưa và thử lại.\n\nChi tiết: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Kiểm tra ô nhập khi đăng ký. Trả về câu báo lỗi, hoặc null nếu hợp lệ.
    private static string? GetRegisterError(string username, string password, string confirmPassword)
    {
        // TODO (#36): mỗi lỗi một câu riêng
        //   - tên dài 3 đến 20 ký tự, chỉ có chữ cái không dấu và số: Regex.IsMatch(username, "^[a-zA-Z0-9]{3,20}$")
        //   - tên chưa có ai dùng: UserStore.UsernameExists(username)
        //   - mật khẩu ít nhất 6 ký tự: "Mật khẩu cần ít nhất 6 ký tự."
        //   - hai ô mật khẩu giống nhau

        if (username.Length < 3 || username.Length > 20) { return "Tên đăng nhập phải từ 3 đến 20 ký tự!"; }
        if (!Regex.IsMatch(username, "^[a-zA-Z0-9]{3,20}$")) { return "Tên đăng nhập chỉ nhận số và chữ cái!"; }
        if (UserStore.UsernameExists(username)) { return "Tên đăng nhập đã tồn tại!"; }
        if (password.Length < 6) { return "Mật khẩu cần ít nhất 6 kí tự!"; }
        if (password != confirmPassword) { return "Mật khẩu xác nhận chưa khớp!"; }
        return null;
    }

    // modeLinkLabel: "Chưa có tài khoản? Đăng ký" ↔ "Đã có tài khoản? Đăng nhập"
    private void ToggleMode()
    {
        isRegisterMode = !isRegisterMode;

        formLayout.SuspendLayout();
        confirmPasswordLabel.Visible = isRegisterMode;
        confirmPasswordPanel.Visible = isRegisterMode;
        errorLabel.Hide();
        errorLabel.Text = string.Empty;

        titleLabel.Text = isRegisterMode ? "Tạo tài khoản" : "Đăng nhập";
        loginButton.Text = isRegisterMode ? "Đăng ký" : "Đăng nhập";

        string prompt = isRegisterMode ? "Đã có tài khoản? " : "Chưa có tài khoản? ";
        string action = isRegisterMode ? "Đăng nhập" : "Đăng ký";
        modeLinkLabel.Text = prompt + action;
        modeLinkLabel.LinkArea = new LinkArea(prompt.Length, action.Length);

        passwordTextBox.Clear();
        confirmPasswordTextBox.Clear();
        formLayout.ResumeLayout(true);
    }

    private void modeLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        ToggleMode();
    }

    private void exitButton_Click(object sender, EventArgs e)
    {
        this.DialogResult = DialogResult.Cancel;
    }

    private void loginButton_Click(object sender, EventArgs e)
    {
        SubmitForm(usernameTextBox.Text.ToString(),
                   passwordTextBox.Text.ToString(),
                   confirmPasswordTextBox.Text.ToString());
    }
}
