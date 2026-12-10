using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public partial class LoginDialog : Form
{
    private bool isRegisterMode;
    private bool submitting;

    public LoginDialog()
    {
        InitializeComponent();
        CancelButton = exitButton;
        Icon = StudyTheme.AppIcon;
        SetMode(register: false);
        StudyTheme.Observe(this);
    }

    private void SetMode(bool register)
    {
        isRegisterMode = register;
        formLayout.SuspendLayout();
        confirmPasswordLabel.Visible = register;
        confirmPasswordPanel.Visible = register;

        string action = register ? "Đăng ký" : "Đăng nhập";
        titleLabel.Text = register ? "Tạo tài khoản" : action;
        loginButton.Text = action;
        Text = $"Flashcards · {action}";
        usernameTextBox.MaxLength = register ? AccountValidation.UsernameMaxLength : 50;

        string prompt = register ? "Đã có tài khoản? " : "Chưa có tài khoản? ";
        string link = register ? "Đăng nhập" : "Đăng ký";
        modeLinkLabel.Text = prompt + link;
        modeLinkLabel.LinkArea = new LinkArea(prompt.Length, link.Length);
        modeLinkLabel.LinkColor = StudyTheme.AccentText;
        modeLinkLabel.ActiveLinkColor = StudyTheme.DarkTeal;

        passwordTextBox.Clear();
        confirmPasswordTextBox.Clear();
        errorLabel.Hide();
        formLayout.ResumeLayout(true);
        ActiveControl = usernameTextBox;
    }

    private void ShowError(string error, Control? field = null)
    {
        errorLabel.Text = error;
        errorLabel.Show();
        field?.Focus();
    }

    private bool ValidateForm(string username, string password)
    {
        if (username.Length == 0)
        {
            ShowError("Nhập tên đăng nhập.", usernameTextBox);
            return false;
        }

        if (isRegisterMode && AccountValidation.UsernameError(username) is { } usernameError)
        {
            ShowError(usernameError, usernameTextBox);
            return false;
        }

        if (password.Length == 0)
        {
            ShowError("Nhập mật khẩu.", passwordTextBox);
            return false;
        }

        if (isRegisterMode && AccountValidation.PasswordError(password) is { } passwordError)
        {
            ShowError(passwordError, passwordTextBox);
            return false;
        }

        if (isRegisterMode && password != confirmPasswordTextBox.Text)
        {
            ShowError("Mật khẩu xác nhận chưa khớp.", confirmPasswordTextBox);
            return false;
        }

        return true;
    }

    private void SetSubmitting(bool value)
    {
        submitting = value;
        UseWaitCursor = value;
        loginButton.Enabled = modeLinkLabel.Enabled = exitButton.Enabled = !value;
        usernameTextBox.ReadOnly = passwordTextBox.ReadOnly = confirmPasswordTextBox.ReadOnly = value;
    }

    private async void loginButton_Click(object? sender, EventArgs e)
    {
        if (submitting) return;
        errorLabel.Hide();
        string username = usernameTextBox.Text.Trim();
        string password = passwordTextBox.Text;
        if (!ValidateForm(username, password)) return;

        bool register = isRegisterMode;
        User? user = null;
        string? error = null;

        SetSubmitting(true);
        try
        {
            user = await Task.Run(() => register
                ? UserStore.Register(username, password)
                : UserStore.Login(username, password));
        }
        catch (SqlException ex)
        {
            Debug.WriteLine(ex);
            error = "Chưa kết nối hoặc lưu được dữ liệu. Hãy kiểm tra SQL Server rồi thử lại.";
        }
        finally
        {
            SetSubmitting(false);
        }

        if (user is not null)
        {
            Session.CurrentUser = user;
            DialogResult = DialogResult.OK;
            return;
        }

        if (error is not null)
        {
            ShowError(error);
            return;
        }

        ShowError(register ? "Tên đăng nhập này đã được dùng." : "Sai tên đăng nhập hoặc mật khẩu.",
            register ? usernameTextBox : passwordTextBox);
    }

    private void modeLinkLabel_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (!submitting) SetMode(!isRegisterMode);
    }

    private void exitButton_Click(object? sender, EventArgs e)
    {
        if (!submitting) DialogResult = DialogResult.Cancel;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (submitting && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        base.OnFormClosing(e);
    }
}
