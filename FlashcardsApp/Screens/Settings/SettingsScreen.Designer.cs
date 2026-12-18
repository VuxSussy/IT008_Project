namespace FlashcardsApp;

partial class SettingsScreen
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        sidePanel = new Panel();
        avatarBox = new AvatarBox();
        usernameLabel = new Label();
        profileLinkLabel = new LinkLabel();
        accountTabButton = new StudyButton();
        appearanceTabButton = new StudyButton();
        logoutDivider = new Panel();
        logoutButton = new StudyButton();
        sideBorder = new Panel();
        headerPanel = new Panel();
        pageTitleLabel = new Label();
        closeButton = new StudyButton();
        headerBorder = new Panel();
        pageLayout = new TableLayoutPanel();
        bodyPanel = new Panel();
        accountPanel = new Panel();
        accountTitleLabel = new Label();
        nameLabel = new Label();
        nameValueLabel = new Label();
        roleLabel = new Label();
        roleValueLabel = new Label();
        joinedLabel = new Label();
        joinedValueLabel = new Label();
        accountDivider = new Panel();
        securityTitleLabel = new Label();
        passwordLabel = new Label();
        changePasswordButton = new StudyButton();
        appearancePanel = new Panel();
        appearanceTitleLabel = new Label();
        lightOption = new ThemeOption();
        systemOption = new ThemeOption();
        darkOption = new ThemeOption();
        sidePanel.SuspendLayout();
        headerPanel.SuspendLayout();
        pageLayout.SuspendLayout();
        bodyPanel.SuspendLayout();
        accountPanel.SuspendLayout();
        appearancePanel.SuspendLayout();
        SuspendLayout();
        // 
        // sidePanel
        // 
        sidePanel.BackColor = Color.White;
        sidePanel.Dock = DockStyle.Left;
        sidePanel.Size = new Size(264, 700);
        sidePanel.Controls.Add(avatarBox);
        sidePanel.Controls.Add(usernameLabel);
        sidePanel.Controls.Add(profileLinkLabel);
        sidePanel.Controls.Add(accountTabButton);
        sidePanel.Controls.Add(appearanceTabButton);
        sidePanel.Controls.Add(logoutDivider);
        sidePanel.Controls.Add(logoutButton);
        sidePanel.Name = "sidePanel";
        sidePanel.TabIndex = 0;
        // 
        // avatarBox
        // 
        avatarBox.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        avatarBox.Location = new Point(22, 24);
        avatarBox.Size = new Size(48, 48);
        avatarBox.Text = "lan";
        avatarBox.Name = "avatarBox";
        avatarBox.TabIndex = 0;
        // 
        // usernameLabel
        // 
        usernameLabel.AutoEllipsis = true;
        usernameLabel.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        usernameLabel.ForeColor = Color.FromArgb(15, 23, 42);
        usernameLabel.Location = new Point(80, 24);
        usernameLabel.Size = new Size(170, 26);
        usernameLabel.Text = "lan";
        usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
        usernameLabel.Name = "usernameLabel";
        usernameLabel.TabIndex = 1;
        // 
        // profileLinkLabel
        // 
        profileLinkLabel.ActiveLinkColor = Color.FromArgb(15, 118, 110);
        profileLinkLabel.AutoSize = true;
        profileLinkLabel.Font = new Font("Segoe UI", 9.5F);
        profileLinkLabel.LinkBehavior = LinkBehavior.HoverUnderline;
        profileLinkLabel.LinkColor = Color.FromArgb(51, 65, 85);
        profileLinkLabel.Location = new Point(80, 49);
        profileLinkLabel.Size = new Size(170, 22);
        profileLinkLabel.TabStop = true;
        profileLinkLabel.Text = "Xem hồ sơ";
        profileLinkLabel.TextAlign = ContentAlignment.MiddleLeft;
        profileLinkLabel.LinkClicked += profileLinkLabel_LinkClicked;
        profileLinkLabel.Name = "profileLinkLabel";
        profileLinkLabel.TabIndex = 2;
        // 
        // accountTabButton
        // 
        accountTabButton.BackColor = Color.White;
        accountTabButton.Font = new Font("Segoe UI", 10.5F);
        accountTabButton.ForeColor = Color.FromArgb(15, 23, 42);
        accountTabButton.Location = new Point(12, 96);
        accountTabButton.Size = new Size(240, 40);
        accountTabButton.Text = "Tài khoản";
        accountTabButton.BorderVisible = false;
        accountTabButton.IconName = "user";
        accountTabButton.IconSize = 18;
        accountTabButton.TextAlign = ContentAlignment.MiddleLeft;
        accountTabButton.Click += accountTabButton_Click;
        accountTabButton.Name = "accountTabButton";
        accountTabButton.TabIndex = 3;
        // 
        // appearanceTabButton
        // 
        appearanceTabButton.BackColor = Color.White;
        appearanceTabButton.Font = new Font("Segoe UI", 10.5F);
        appearanceTabButton.ForeColor = Color.FromArgb(15, 23, 42);
        appearanceTabButton.Location = new Point(12, 140);
        appearanceTabButton.Size = new Size(240, 40);
        appearanceTabButton.Text = "Giao diện";
        appearanceTabButton.BorderVisible = false;
        appearanceTabButton.IconName = "sun";
        appearanceTabButton.IconSize = 18;
        appearanceTabButton.TextAlign = ContentAlignment.MiddleLeft;
        appearanceTabButton.Click += appearanceTabButton_Click;
        appearanceTabButton.Name = "appearanceTabButton";
        appearanceTabButton.TabIndex = 4;
        // 
        // logoutDivider
        // 
        logoutDivider.BackColor = Color.FromArgb(224, 229, 235);
        logoutDivider.Location = new Point(22, 196);
        logoutDivider.Size = new Size(220, 1);
        logoutDivider.Name = "logoutDivider";
        logoutDivider.TabIndex = 5;
        // 
        // logoutButton
        // 
        logoutButton.BackColor = Color.White;
        logoutButton.Font = new Font("Segoe UI", 10.5F);
        logoutButton.ForeColor = Color.FromArgb(15, 23, 42);
        logoutButton.Location = new Point(12, 212);
        logoutButton.Size = new Size(240, 40);
        logoutButton.Text = "Đăng xuất";
        logoutButton.BorderVisible = false;
        logoutButton.IconName = "logout";
        logoutButton.IconSize = 18;
        logoutButton.TextAlign = ContentAlignment.MiddleLeft;
        logoutButton.Click += logoutButton_Click;
        logoutButton.Name = "logoutButton";
        logoutButton.TabIndex = 6;
        // 
        // sideBorder
        // 
        sideBorder.BackColor = Color.FromArgb(224, 229, 235);
        sideBorder.Dock = DockStyle.Left;
        sideBorder.Size = new Size(1, 800);
        sideBorder.Name = "sideBorder";
        sideBorder.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Size = new Size(1015, 60);
        headerPanel.Controls.Add(pageTitleLabel);
        headerPanel.Controls.Add(closeButton);
        headerPanel.Controls.Add(headerBorder);
        headerPanel.Name = "headerPanel";
        headerPanel.TabIndex = 0;
        // 
        // pageTitleLabel
        // 
        pageTitleLabel.Dock = DockStyle.Fill;
        pageTitleLabel.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        pageTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        pageTitleLabel.Padding = new Padding(24, 0, 0, 0);
        pageTitleLabel.Text = "Tài khoản";
        pageTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        pageTitleLabel.Name = "pageTitleLabel";
        pageTitleLabel.TabIndex = 0;
        // 
        // closeButton
        // 
        closeButton.AccessibleName = "Đóng cài đặt";
        closeButton.BackColor = Color.FromArgb(247, 249, 250);
        closeButton.BorderVisible = false;
        closeButton.Dock = DockStyle.Right;
        closeButton.ForeColor = Color.FromArgb(51, 65, 85);
        closeButton.IconName = "close";
        closeButton.IconSize = 20;
        closeButton.Size = new Size(60, 59);
        closeButton.Click += closeButton_Click;
        closeButton.Name = "closeButton";
        closeButton.TabIndex = 1;
        // 
        // headerBorder
        // 
        headerBorder.BackColor = Color.FromArgb(224, 229, 235);
        headerBorder.Dock = DockStyle.Bottom;
        headerBorder.Size = new Size(1015, 1);
        headerBorder.Name = "headerBorder";
        headerBorder.TabIndex = 2;
        // 
        // pageLayout
        // 
        pageLayout.ColumnCount = 3;
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 700F));
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pageLayout.Dock = DockStyle.Fill;
        pageLayout.RowCount = 1;
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageLayout.Controls.Add(bodyPanel, 1, 0);
        pageLayout.Name = "pageLayout";
        pageLayout.TabIndex = 0;
        // 
        // bodyPanel
        // 
        bodyPanel.Dock = DockStyle.Fill;
        bodyPanel.Margin = new Padding(0);
        bodyPanel.Size = new Size(700, 740);
        bodyPanel.Controls.Add(accountPanel);
        bodyPanel.Controls.Add(appearancePanel);
        bodyPanel.Name = "bodyPanel";
        bodyPanel.TabIndex = 0;
        // 
        // accountPanel
        // 
        accountPanel.Dock = DockStyle.Fill;
        accountPanel.Size = new Size(700, 740);
        accountPanel.Controls.Add(accountTitleLabel);
        accountPanel.Controls.Add(nameLabel);
        accountPanel.Controls.Add(nameValueLabel);
        accountPanel.Controls.Add(roleLabel);
        accountPanel.Controls.Add(roleValueLabel);
        accountPanel.Controls.Add(joinedLabel);
        accountPanel.Controls.Add(joinedValueLabel);
        accountPanel.Controls.Add(accountDivider);
        accountPanel.Controls.Add(securityTitleLabel);
        accountPanel.Controls.Add(passwordLabel);
        accountPanel.Controls.Add(changePasswordButton);
        accountPanel.Name = "accountPanel";
        accountPanel.TabIndex = 0;
        // 
        // accountTitleLabel
        // 
        accountTitleLabel.AutoEllipsis = true;
        accountTitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        accountTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        accountTitleLabel.Location = new Point(-4, 44);
        accountTitleLabel.Size = new Size(500, 34);
        accountTitleLabel.Text = "Thông tin tài khoản";
        accountTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        accountTitleLabel.Name = "accountTitleLabel";
        accountTitleLabel.TabIndex = 0;
        // 
        // nameLabel
        // 
        nameLabel.AutoEllipsis = true;
        nameLabel.Font = new Font("Segoe UI", 10.5F);
        nameLabel.ForeColor = Color.FromArgb(15, 23, 42);
        nameLabel.Location = new Point(-3, 98);
        nameLabel.Size = new Size(300, 40);
        nameLabel.Text = "Tên đăng nhập";
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        nameLabel.Name = "nameLabel";
        nameLabel.TabIndex = 1;
        // 
        // nameValueLabel
        // 
        nameValueLabel.AutoEllipsis = true;
        nameValueLabel.Font = new Font("Segoe UI", 10.5F);
        nameValueLabel.ForeColor = Color.FromArgb(15, 23, 42);
        nameValueLabel.Location = new Point(300, 98);
        nameValueLabel.Size = new Size(403, 40);
        nameValueLabel.Text = "lan";
        nameValueLabel.TextAlign = ContentAlignment.MiddleRight;
        nameValueLabel.Name = "nameValueLabel";
        nameValueLabel.TabIndex = 2;
        // 
        // roleLabel
        // 
        roleLabel.AutoEllipsis = true;
        roleLabel.Font = new Font("Segoe UI", 10.5F);
        roleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        roleLabel.Location = new Point(-3, 150);
        roleLabel.Size = new Size(300, 40);
        roleLabel.Text = "Loại tài khoản";
        roleLabel.TextAlign = ContentAlignment.MiddleLeft;
        roleLabel.Name = "roleLabel";
        roleLabel.TabIndex = 3;
        // 
        // roleValueLabel
        // 
        roleValueLabel.AutoEllipsis = true;
        roleValueLabel.Font = new Font("Segoe UI", 10.5F);
        roleValueLabel.ForeColor = Color.FromArgb(15, 23, 42);
        roleValueLabel.Location = new Point(300, 150);
        roleValueLabel.Size = new Size(403, 40);
        roleValueLabel.Text = "User";
        roleValueLabel.TextAlign = ContentAlignment.MiddleRight;
        roleValueLabel.Name = "roleValueLabel";
        roleValueLabel.TabIndex = 4;
        // 
        // joinedLabel
        // 
        joinedLabel.AutoEllipsis = true;
        joinedLabel.Font = new Font("Segoe UI", 10.5F);
        joinedLabel.ForeColor = Color.FromArgb(15, 23, 42);
        joinedLabel.Location = new Point(-3, 202);
        joinedLabel.Size = new Size(300, 40);
        joinedLabel.Text = "Ngày tham gia";
        joinedLabel.TextAlign = ContentAlignment.MiddleLeft;
        joinedLabel.Name = "joinedLabel";
        joinedLabel.TabIndex = 5;
        // 
        // joinedValueLabel
        // 
        joinedValueLabel.AutoEllipsis = true;
        joinedValueLabel.Font = new Font("Segoe UI", 10.5F);
        joinedValueLabel.ForeColor = Color.FromArgb(15, 23, 42);
        joinedValueLabel.Location = new Point(300, 202);
        joinedValueLabel.Size = new Size(403, 40);
        joinedValueLabel.Text = "22/12/2026";
        joinedValueLabel.TextAlign = ContentAlignment.MiddleRight;
        joinedValueLabel.Name = "joinedValueLabel";
        joinedValueLabel.TabIndex = 6;
        // 
        // accountDivider
        // 
        accountDivider.BackColor = Color.FromArgb(224, 229, 235);
        accountDivider.Location = new Point(0, 274);
        accountDivider.Size = new Size(700, 1);
        accountDivider.Name = "accountDivider";
        accountDivider.TabIndex = 7;
        // 
        // securityTitleLabel
        // 
        securityTitleLabel.AutoEllipsis = true;
        securityTitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        securityTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        securityTitleLabel.Location = new Point(-4, 310);
        securityTitleLabel.Size = new Size(500, 34);
        securityTitleLabel.Text = "Bảo mật";
        securityTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        securityTitleLabel.Name = "securityTitleLabel";
        securityTitleLabel.TabIndex = 8;
        // 
        // passwordLabel
        // 
        passwordLabel.AutoEllipsis = true;
        passwordLabel.Font = new Font("Segoe UI", 10.5F);
        passwordLabel.ForeColor = Color.FromArgb(15, 23, 42);
        passwordLabel.Location = new Point(-3, 364);
        passwordLabel.Size = new Size(300, 40);
        passwordLabel.Text = "Mật khẩu";
        passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
        passwordLabel.Name = "passwordLabel";
        passwordLabel.TabIndex = 9;
        // 
        // changePasswordButton
        // 
        changePasswordButton.BackColor = Color.White;
        changePasswordButton.Font = new Font("Segoe UI", 10F);
        changePasswordButton.ForeColor = Color.FromArgb(15, 23, 42);
        changePasswordButton.Location = new Point(560, 364);
        changePasswordButton.Size = new Size(140, 40);
        changePasswordButton.Text = "Đổi mật khẩu";
        changePasswordButton.Click += changePasswordButton_Click;
        changePasswordButton.Name = "changePasswordButton";
        changePasswordButton.TabIndex = 10;
        // 
        // appearancePanel
        // 
        appearancePanel.Dock = DockStyle.Fill;
        appearancePanel.Size = new Size(700, 740);
        appearancePanel.Visible = false;
        appearancePanel.Controls.Add(appearanceTitleLabel);
        appearancePanel.Controls.Add(lightOption);
        appearancePanel.Controls.Add(systemOption);
        appearancePanel.Controls.Add(darkOption);
        appearancePanel.Name = "appearancePanel";
        appearancePanel.TabIndex = 1;
        // 
        // appearanceTitleLabel
        // 
        appearanceTitleLabel.AutoEllipsis = true;
        appearanceTitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        appearanceTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        appearanceTitleLabel.Location = new Point(-4, 44);
        appearanceTitleLabel.Size = new Size(500, 34);
        appearanceTitleLabel.Text = "Chế độ màu";
        appearanceTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        appearanceTitleLabel.Name = "appearanceTitleLabel";
        appearanceTitleLabel.TabIndex = 0;
        // 
        // lightOption
        // 
        lightOption.Font = new Font("Segoe UI", 10.5F);
        lightOption.Location = new Point(0, 102);
        lightOption.Size = new Size(222, 174);
        lightOption.Mode = ThemeMode.Light;
        lightOption.Text = "Sáng";
        lightOption.Click += themeOption_Click;
        lightOption.Name = "lightOption";
        lightOption.TabIndex = 1;
        // 
        // systemOption
        // 
        systemOption.Font = new Font("Segoe UI", 10.5F);
        systemOption.Location = new Point(239, 102);
        systemOption.Size = new Size(222, 174);
        systemOption.Mode = ThemeMode.System;
        systemOption.Text = "Theo hệ thống";
        systemOption.Click += themeOption_Click;
        systemOption.Name = "systemOption";
        systemOption.TabIndex = 2;
        // 
        // darkOption
        // 
        darkOption.Font = new Font("Segoe UI", 10.5F);
        darkOption.Location = new Point(478, 102);
        darkOption.Size = new Size(222, 174);
        darkOption.Mode = ThemeMode.Dark;
        darkOption.Text = "Tối";
        darkOption.Click += themeOption_Click;
        darkOption.Name = "darkOption";
        darkOption.TabIndex = 3;
        // 
        // SettingsScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(pageLayout);
        Controls.Add(headerPanel);
        Controls.Add(sideBorder);
        Controls.Add(sidePanel);
        Font = new Font("Segoe UI", 9F);
        Name = "SettingsScreen";
        Size = new Size(1080, 700);
        Load += SettingsScreen_Load;
        sidePanel.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        pageLayout.ResumeLayout(false);
        bodyPanel.ResumeLayout(false);
        accountPanel.ResumeLayout(false);
        appearancePanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel sidePanel;
    private AvatarBox avatarBox;
    private Label usernameLabel;
    private LinkLabel profileLinkLabel;
    private StudyButton accountTabButton;
    private StudyButton appearanceTabButton;
    private Panel logoutDivider;
    private StudyButton logoutButton;
    private Panel sideBorder;
    private Panel headerPanel;
    private Label pageTitleLabel;
    private StudyButton closeButton;
    private Panel headerBorder;
    private TableLayoutPanel pageLayout;
    private Panel bodyPanel;
    private Panel accountPanel;
    private Label accountTitleLabel;
    private Label nameLabel;
    private Label nameValueLabel;
    private Label roleLabel;
    private Label roleValueLabel;
    private Label joinedLabel;
    private Label joinedValueLabel;
    private Panel accountDivider;
    private Label securityTitleLabel;
    private Label passwordLabel;
    private StudyButton changePasswordButton;
    private Panel appearancePanel;
    private Label appearanceTitleLabel;
    private ThemeOption lightOption;
    private ThemeOption systemOption;
    private ThemeOption darkOption;
}
