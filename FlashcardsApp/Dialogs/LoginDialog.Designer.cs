namespace FlashcardsApp;

partial class LoginDialog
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

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        formLayout = new TableLayoutPanel();
        brandPanel = new Panel();
        loginButton = new StudyButton();
        usernameTextBox = new TextBox();
        usernamePanel = new InputPanel();
        confirmPasswordLabel = new Label();
        passwordLabel = new Label();
        usernameLabel = new Label();
        exitButton = new Button();
        modeLinkLabel = new LinkLabel();
        errorLabel = new Label();
        confirmPasswordTextBox = new TextBox();
        confirmPasswordPanel = new InputPanel();
        passwordTextBox = new TextBox();
        passwordPanel = new InputPanel();
        titleLabel = new Label();
        logoPanel = new LogoBox();
        brandLabel = new SpacedLabel();
        taglineLabel = new Label();
        formLayout.SuspendLayout();
        brandPanel.SuspendLayout();
        SuspendLayout();
        //
        // formLayout
        //
        formLayout.AutoSize = true;
        formLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        formLayout.ColumnCount = 1;
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
        formLayout.Controls.Add(brandPanel, 0, 0);
        formLayout.Controls.Add(titleLabel, 0, 1);
        formLayout.Controls.Add(usernameLabel, 0, 2);
        formLayout.Controls.Add(usernamePanel, 0, 3);
        formLayout.Controls.Add(passwordLabel, 0, 4);
        formLayout.Controls.Add(passwordPanel, 0, 5);
        formLayout.Controls.Add(confirmPasswordLabel, 0, 6);
        formLayout.Controls.Add(confirmPasswordPanel, 0, 7);
        formLayout.Controls.Add(errorLabel, 0, 8);
        formLayout.Controls.Add(loginButton, 0, 9);
        formLayout.Controls.Add(modeLinkLabel, 0, 10);
        formLayout.Controls.Add(exitButton, 0, 11);
        formLayout.Dock = DockStyle.Fill;
        formLayout.Name = "formLayout";
        formLayout.Padding = new Padding(32, 24, 32, 16);
        formLayout.RowCount = 12;
        //
        // brandPanel
        //
        brandPanel.Controls.Add(logoPanel);
        brandPanel.Controls.Add(brandLabel);
        brandPanel.Controls.Add(taglineLabel);
        brandPanel.Dock = DockStyle.Fill;
        brandPanel.Margin = new Padding(0, 0, 0, 12);
        brandPanel.Name = "brandPanel";
        brandPanel.MinimumSize = new Size(0, 48);
        brandPanel.Size = new Size(320, 48);
        brandPanel.TabIndex = 0;
        // 
        // loginButton
        // 
        loginButton.BackColor = Color.FromArgb(15, 118, 110);
        loginButton.BorderVisible = false;
        loginButton.CornerRadius = 14;
        loginButton.FlatStyle = FlatStyle.Flat;
        loginButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        loginButton.ForeColor = Color.White;
        loginButton.Margin = new Padding(0, 4, 0, 0);
        loginButton.Dock = DockStyle.Fill;
        loginButton.Name = "loginButton";
        loginButton.Size = new Size(318, 38);
        loginButton.TabIndex = 3;
        loginButton.Text = "Đăng nhập";
        loginButton.UseVisualStyleBackColor = false;
        loginButton.Click += loginButton_Click;
        // 
        // usernamePanel
        //
        usernamePanel.BackColor = Color.White;
        usernamePanel.Controls.Add(usernameTextBox);
        usernamePanel.Dock = DockStyle.Fill;
        usernamePanel.Margin = new Padding(0, 0, 0, 12);
        usernamePanel.Name = "usernamePanel";
        usernamePanel.Size = new Size(320, 38);
        usernamePanel.TabIndex = 0;
        //
        // usernameTextBox
        // 
        usernameTextBox.Cursor = Cursors.IBeam;
        usernameTextBox.ForeColor = SystemColors.WindowText;
        usernameTextBox.BackColor = Color.White;
        usernameTextBox.BorderStyle = BorderStyle.None;
        usernameTextBox.MaxLength = 20;
        usernameTextBox.Name = "usernameTextBox";
        usernameTextBox.Size = new Size(318, 25);
        usernameTextBox.TabIndex = 0;
        // 
        // confirmPasswordLabel
        // 
        confirmPasswordLabel.AutoSize = true;
        confirmPasswordLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        confirmPasswordLabel.Margin = new Padding(0, 0, 0, 4);
        confirmPasswordLabel.Name = "confirmPasswordLabel";
        confirmPasswordLabel.Size = new Size(131, 19);
        confirmPasswordLabel.TabIndex = 13;
        confirmPasswordLabel.Text = "Nhập lại mật khẩu";
        // 
        // passwordLabel
        // 
        passwordLabel.AutoSize = true;
        passwordLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        passwordLabel.Margin = new Padding(0, 0, 0, 4);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(71, 19);
        passwordLabel.TabIndex = 12;
        passwordLabel.Text = "Mật khẩu";
        // 
        // usernameLabel
        // 
        usernameLabel.AutoSize = true;
        usernameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        usernameLabel.Margin = new Padding(0, 0, 0, 4);
        usernameLabel.Name = "usernameLabel";
        usernameLabel.Size = new Size(107, 19);
        usernameLabel.TabIndex = 11;
        usernameLabel.Text = "Tên đăng nhập";
        // 
        // exitButton
        // 
        exitButton.FlatAppearance.BorderSize = 0;
        exitButton.FlatStyle = FlatStyle.Flat;
        exitButton.Font = new Font("Segoe UI", 10F, FontStyle.Underline);
        exitButton.Margin = new Padding(0, 6, 0, 0);
        exitButton.Anchor = AnchorStyles.None;
        exitButton.Name = "exitButton";
        exitButton.Size = new Size(64, 28);
        exitButton.TabIndex = 5;
        exitButton.Text = "Thoát";
        exitButton.UseVisualStyleBackColor = true;
        exitButton.Click += exitButton_Click;
        // 
        // modeLinkLabel
        // 
        modeLinkLabel.ActiveLinkColor = StudyTheme.DarkTeal;
        modeLinkLabel.AutoSize = true;
        modeLinkLabel.LinkColor = StudyTheme.Teal;
        modeLinkLabel.Margin = new Padding(0, 12, 0, 0);
        modeLinkLabel.Anchor = AnchorStyles.None;
        modeLinkLabel.Name = "modeLinkLabel";
        modeLinkLabel.Size = new Size(101, 19);
        modeLinkLabel.TabIndex = 4;
        modeLinkLabel.TabStop = true;
        modeLinkLabel.Text = "modeLinkLabel";
        modeLinkLabel.LinkClicked += modeLinkLabel_LinkClicked;
        // 
        // errorLabel
        // 
        errorLabel.AutoSize = true;
        errorLabel.BackColor = StudyTheme.SoftWarning;
        errorLabel.FlatStyle = FlatStyle.Flat;
        errorLabel.Font = new Font("Segoe UI", 10F);
        errorLabel.ForeColor = StudyTheme.DarkWarning;
        errorLabel.Margin = new Padding(0, 0, 0, 8);
        errorLabel.Dock = DockStyle.Fill;
        errorLabel.Name = "errorLabel";
        errorLabel.Padding = new Padding(8, 4, 8, 4);
        errorLabel.Size = new Size(73, 21);
        errorLabel.TabIndex = 8;
        errorLabel.Text = "errorLabel";
        // 
        // confirmPasswordPanel
        //
        confirmPasswordPanel.BackColor = Color.White;
        confirmPasswordPanel.Controls.Add(confirmPasswordTextBox);
        confirmPasswordPanel.Dock = DockStyle.Fill;
        confirmPasswordPanel.Margin = new Padding(0, 0, 0, 12);
        confirmPasswordPanel.Name = "confirmPasswordPanel";
        confirmPasswordPanel.Size = new Size(320, 38);
        confirmPasswordPanel.TabIndex = 2;
        //
        // confirmPasswordTextBox
        // 
        confirmPasswordTextBox.Cursor = Cursors.IBeam;
        confirmPasswordTextBox.BackColor = Color.White;
        confirmPasswordTextBox.BorderStyle = BorderStyle.None;
        confirmPasswordTextBox.MaxLength = 50;
        confirmPasswordTextBox.Name = "confirmPasswordTextBox";
        confirmPasswordTextBox.PasswordChar = '•';
        confirmPasswordTextBox.Size = new Size(318, 25);
        confirmPasswordTextBox.TabIndex = 2;
        // 
        // passwordPanel
        //
        passwordPanel.BackColor = Color.White;
        passwordPanel.Controls.Add(passwordTextBox);
        passwordPanel.Dock = DockStyle.Fill;
        passwordPanel.Margin = new Padding(0, 0, 0, 12);
        passwordPanel.Name = "passwordPanel";
        passwordPanel.Size = new Size(320, 38);
        passwordPanel.TabIndex = 1;
        //
        // passwordTextBox
        // 
        passwordTextBox.Cursor = Cursors.IBeam;
        passwordTextBox.BackColor = Color.White;
        passwordTextBox.BorderStyle = BorderStyle.None;
        passwordTextBox.MaxLength = 50;
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.PasswordChar = '•';
        passwordTextBox.Size = new Size(318, 25);
        passwordTextBox.TabIndex = 1;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        titleLabel.Margin = new Padding(0, 0, 0, 16);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(153, 30);
        titleLabel.TabIndex = 3;
        titleLabel.Text = "Tạo tài khoản";
        // 
        // logoPanel
        // 
        logoPanel.Location = new Point(0, 0);
        logoPanel.Name = "logoPanel";
        logoPanel.Size = new Size(34, 34);
        logoPanel.TabIndex = 0;
        // 
        // brandLabel
        // 
        brandLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        brandLabel.ForeColor = Color.FromArgb(15, 23, 42);
        brandLabel.Location = new Point(44, 0);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(276, 23);
        brandLabel.TabIndex = 1;
        brandLabel.Text = "FLASHCARDS";
        brandLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // taglineLabel
        // 
        taglineLabel.Font = new Font("Segoe UI", 8.5F);
        taglineLabel.ForeColor = Color.FromArgb(51, 65, 85);
        taglineLabel.Location = new Point(44, 23);
        taglineLabel.Name = "taglineLabel";
        taglineLabel.Size = new Size(276, 25);
        taglineLabel.TabIndex = 2;
        taglineLabel.Text = "Học từng chút, nhớ thật lâu.";
        // 
        // LoginDialog
        // 
        AcceptButton = loginButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BackColor = Color.White;
        ClientSize = new Size(384, 455);
        Controls.Add(formLayout);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginDialog";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Flashcards · Đăng nhập";
        brandPanel.ResumeLayout(false);
        formLayout.ResumeLayout(false);
        formLayout.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel formLayout;
    private Panel brandPanel;
    private LogoBox logoPanel;
    private SpacedLabel brandLabel;
    private Label taglineLabel;
    private Label titleLabel;
    private TextBox passwordTextBox;
    private InputPanel passwordPanel;
    private Label errorLabel;
    private TextBox confirmPasswordTextBox;
    private InputPanel confirmPasswordPanel;
    private Label confirmPasswordLabel;
    private Label passwordLabel;
    private Label usernameLabel;
    private Button exitButton;
    private LinkLabel modeLinkLabel;
    private TextBox usernameTextBox;
    private InputPanel usernamePanel;
    private StudyButton loginButton;
}
