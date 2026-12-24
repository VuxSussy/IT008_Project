namespace FlashcardsApp;

// Hai tab của cửa sổ Cài đặt, mở từ thanh điều hướng.
public partial class SettingsScreen : UserControl
{
    public SettingsScreen()
    {
        InitializeComponent();
        pageLayout.Resize += (_, _) =>
        {
            int inset = (int)StudyTheme.Scale(this, 24);
            pageLayout.ColumnStyles[1].Width = Math.Clamp(
                pageLayout.ClientSize.Width - inset, 0, StudyTheme.Scale(this, 700));
        };
        appearancePanel.Resize += (_, _) => ArrangeThemeOptions();
    }

    private void ArrangeThemeOptions()
    {
        int gap = (int)StudyTheme.Scale(this, 16);
        int width = Math.Max(1, (appearancePanel.ClientSize.Width - 2 * gap) / 3);
        lightOption.Width = systemOption.Width = darkOption.Width = width;
        systemOption.Left = width + gap;
        darkOption.Left = 2 * (width + gap);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != Keys.Escape) return base.ProcessCmdKey(ref msg, keyData);
        FindForm()?.Close();
        return true;
    }

    private void SettingsScreen_Load(object? sender, EventArgs e)
    {
        ShowTab(accountTabButton, accountPanel);
        if (DesignMode) return;

        ShowSelectedTheme(StudyTheme.Mode);
        if (Session.CurrentUser is { } user)
        {
            avatarBox.Text = user.Username;
            usernameLabel.Text = user.Username;
            nameValueLabel.Text = user.Username;
            roleValueLabel.Text = user.Role;
            joinedValueLabel.Text = user.CreatedAt.ToString("dd/MM/yyyy");
        }
    }

    // Tab đang chọn có nền xám nhẹ, tên tab hiện lại ở thanh trên cùng
    private void ShowTab(StudyButton tabButton, Panel tabPanel)
    {
        foreach (var button in new[] { accountTabButton, appearanceTabButton })
        {
            button.BackColor = button == tabButton ? StudyTheme.Line : StudyTheme.Surface;
            button.ForeColor = button == tabButton ? StudyTheme.Ink : StudyTheme.Slate;
        }

        pageTitleLabel.Text = tabButton.Text;
        accountPanel.Visible = tabPanel == accountPanel;
        appearancePanel.Visible = tabPanel == appearancePanel;
    }

    private void accountTabButton_Click(object? sender, EventArgs e)
    {
        ShowTab(accountTabButton, accountPanel);
    }

    private void appearanceTabButton_Click(object? sender, EventArgs e)
    {
        ShowTab(appearanceTabButton, appearancePanel);
    }

    private void closeButton_Click(object? sender, EventArgs e)
    {
        FindForm()?.Close();
    }

    // ===== Giao diện =====

    private void ShowSelectedTheme(ThemeMode mode)
    {
        foreach (var option in appearancePanel.Controls.OfType<ThemeOption>())
            option.Selected = option.Mode == mode;
    }

    // Ba ô Sáng, Theo hệ thống, Tối dùng chung hàm này
    private void themeOption_Click(object? sender, EventArgs e)
    {
        if (sender is not ThemeOption option || option.Mode == StudyTheme.Mode) return;
        if (FindForm()?.Owner is not MainWindow window) return;

        // Đổi màu cả cửa sổ chính, không chỉ riêng màn này
        ShowSelectedTheme(option.Mode);
        if (!window.ChangeTheme(option.Mode))
            MessageBox.Show(this, "Đã đổi màu, nhưng không lưu được lựa chọn trên máy. Lần sau mở app sẽ về màu cũ.",
                "Cài đặt", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ===== Tài khoản =====

    private void changePasswordButton_Click(object? sender, EventArgs e)
    {
        if (Session.CurrentUser is not { } user) return;

        using var dialog = new ChangePasswordDialog(user);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            MessageBox.Show(this, "Đã đổi mật khẩu.", "Cài đặt", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Mở lại app từ đầu: Session mất, Program.cs mở lại hộp đăng nhập (#36)
    private void logoutButton_Click(object? sender, EventArgs e)
    {
        if (FindForm()?.Owner is MainWindow main && !main.ConfirmScreenLeave(this)) return;
        Application.Restart();
    }
}
