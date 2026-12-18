namespace FlashcardsApp;

// Khung Cài đặt nổi trên cửa sổ chính: cột trái có tên người dùng và các tab, bên phải là nội dung tab đang chọn.
// MainWindow.OpenSettings mở; nút X, phím Esc hoặc bấm ra ngoài khung thì đóng. Xem docs/04-gui.md mục 13.
// Thêm tab mới: kéo thêm một nút vào sidePanel và một Panel vào bodyPanel, rồi cho nút gọi ShowTab.
public partial class SettingsScreen : UserControl
{
    public SettingsScreen()
    {
        InitializeComponent();
    }

    // Cắt bốn góc cho tròn. Viền mịn quanh khung do DimPanel vẽ.
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (Width <= 0 || Height <= 0) return;

        using var path = StudyTheme.RoundedRectangle(new RectangleF(0, 0, Width, Height), StudyTheme.Scale(this, 12));
        var oldRegion = Region;
        Region = new Region(path);
        oldRegion?.Dispose();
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
        using var pause = new PaintPause(this);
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
        (FindForm() as MainWindow)?.CloseSettings();
    }

    private void profileLinkLabel_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (FindForm() is not MainWindow window) return;

        window.CloseSettings();
        window.ShowScreen(new ProfileScreen());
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
        if (FindForm() is not MainWindow window) return;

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
        Application.Restart();
    }
}
