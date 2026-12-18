namespace FlashcardsApp;

partial class MainWindow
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
        menuPanel = new Panel();
        menuLayout = new TableLayoutPanel();
        brandPanel = new Panel();
        logoPanel = new LogoBox();
        brandLabel = new SpacedLabel();
        taglineLabel = new Label();
        overviewButton = new StudyButton();
        courseButton = new StudyButton();
        folderButton = new StudyButton();
        studyButton = new StudyButton();
        typeButton = new StudyButton();
        mistakeButton = new StudyButton();
        challengeButton = new StudyButton();
        rushButton = new StudyButton();
        leaderboardButton = new StudyButton();
        matchButton = new StudyButton();
        adminButton = new StudyButton();
        accountPanel = new Panel();
        accountButton = new AccountButton();
        settingsButton = new StudyButton();
        wordsGroupLabel = new SpacedLabel();
        competeGroupLabel = new SpacedLabel();
        practiceGroupLabel = new SpacedLabel();
        menuBorder = new Panel();
        contentPanel = new Panel();
        rootPanel = new Panel();
        rootPanel.SuspendLayout();
        menuPanel.SuspendLayout();
        menuLayout.SuspendLayout();
        brandPanel.SuspendLayout();
        SuspendLayout();
        //
        // menuPanel
        //
        menuPanel.BackColor = Color.White;
        menuPanel.Controls.Add(menuLayout);
        menuPanel.Dock = DockStyle.Left;
        menuPanel.Location = new Point(0, 0);
        menuPanel.Name = "menuPanel";
        menuPanel.Padding = new Padding(16, 20, 16, 16);
        menuPanel.Size = new Size(239, 800);
        menuPanel.TabIndex = 0;
        //
        // menuLayout
        //
        menuLayout.ColumnCount = 1;
        menuLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        menuLayout.Controls.Add(brandPanel, 0, 0);
        menuLayout.Controls.Add(overviewButton, 0, 1);
        menuLayout.Controls.Add(wordsGroupLabel, 0, 2);
        menuLayout.Controls.Add(courseButton, 0, 3);
        menuLayout.Controls.Add(folderButton, 0, 4);
        menuLayout.Controls.Add(mistakeButton, 0, 5);
        menuLayout.Controls.Add(practiceGroupLabel, 0, 6);
        menuLayout.Controls.Add(studyButton, 0, 7);
        menuLayout.Controls.Add(typeButton, 0, 8);
        menuLayout.Controls.Add(matchButton, 0, 9);
        menuLayout.Controls.Add(competeGroupLabel, 0, 10);
        menuLayout.Controls.Add(challengeButton, 0, 11);
        menuLayout.Controls.Add(rushButton, 0, 12);
        menuLayout.Controls.Add(leaderboardButton, 0, 13);
        menuLayout.Controls.Add(adminButton, 0, 15);
        menuLayout.Controls.Add(accountPanel, 0, 17);
        menuLayout.Dock = DockStyle.Fill;
        menuLayout.Location = new Point(16, 20);
        menuLayout.Margin = new Padding(0);
        menuLayout.Name = "menuLayout";
        menuLayout.RowCount = 18;
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        menuLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        menuLayout.Size = new Size(207, 764);
        menuLayout.TabIndex = 0;
        //
        // brandPanel
        //
        brandPanel.Controls.Add(logoPanel);
        brandPanel.Controls.Add(brandLabel);
        brandPanel.Controls.Add(taglineLabel);
        brandPanel.Dock = DockStyle.Fill;
        brandPanel.Margin = new Padding(0);
        brandPanel.Name = "brandPanel";
        brandPanel.Size = new Size(207, 72);
        brandPanel.TabIndex = 0;
        //
        // logoPanel
        //
        logoPanel.Location = new Point(8, 0);
        logoPanel.Name = "logoPanel";
        logoPanel.Size = new Size(34, 34);
        logoPanel.TabIndex = 0;
        //
        // brandLabel
        //
        brandLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        brandLabel.ForeColor = Color.FromArgb(15, 23, 42);
        brandLabel.Location = new Point(52, 0);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(155, 20);
        brandLabel.TabIndex = 1;
        brandLabel.Text = "FLASHCARDS";
        brandLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // taglineLabel
        //
        taglineLabel.Font = new Font("Segoe UI", 8.5F);
        taglineLabel.ForeColor = Color.FromArgb(51, 65, 85);
        taglineLabel.Location = new Point(52, 20);
        taglineLabel.Name = "taglineLabel";
        taglineLabel.Size = new Size(155, 36);
        taglineLabel.TabIndex = 2;
        taglineLabel.Text = "Học từng chút,\nnhớ thật lâu.";
        //
        // overviewButton
        //
        overviewButton.BorderVisible = false;
        overviewButton.Dock = DockStyle.Fill;
        overviewButton.Font = new Font("Segoe UI", 10.5F);
        overviewButton.ForeColor = Color.FromArgb(51, 65, 85);
        overviewButton.IconName = "home";
        overviewButton.IconSize = 16;
        overviewButton.Margin = new Padding(0, 0, 0, 4);
        overviewButton.Name = "overviewButton";
        overviewButton.Size = new Size(207, 38);
        overviewButton.TabIndex = 1;
        overviewButton.Text = "Tổng quan";
        overviewButton.TextAlign = ContentAlignment.MiddleLeft;
        overviewButton.Click += overviewButton_Click;
        //
        // wordsGroupLabel
        //
        wordsGroupLabel.Dock = DockStyle.Fill;
        wordsGroupLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        wordsGroupLabel.ForeColor = Color.FromArgb(93, 105, 125);
        wordsGroupLabel.LetterSpacing = 1.2F;
        wordsGroupLabel.Margin = new Padding(14, 8, 0, 0);
        wordsGroupLabel.Name = "wordsGroupLabel";
        wordsGroupLabel.Size = new Size(193, 20);
        wordsGroupLabel.TabIndex = 2;
        wordsGroupLabel.Text = "TỪ VỰNG";
        wordsGroupLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // courseButton
        //
        courseButton.BorderVisible = false;
        courseButton.Dock = DockStyle.Fill;
        courseButton.Font = new Font("Segoe UI", 10.5F);
        courseButton.ForeColor = Color.FromArgb(51, 65, 85);
        courseButton.IconName = "course";
        courseButton.IconSize = 16;
        courseButton.Margin = new Padding(0, 0, 0, 4);
        courseButton.Name = "courseButton";
        courseButton.Size = new Size(207, 38);
        courseButton.TabIndex = 3;
        courseButton.Text = "Khóa học";
        courseButton.TextAlign = ContentAlignment.MiddleLeft;
        courseButton.Click += courseButton_Click;
        //
        // folderButton
        //
        folderButton.BorderVisible = false;
        folderButton.Dock = DockStyle.Fill;
        folderButton.Font = new Font("Segoe UI", 10.5F);
        folderButton.ForeColor = Color.FromArgb(51, 65, 85);
        folderButton.IconName = "folder";
        folderButton.IconSize = 16;
        folderButton.Margin = new Padding(0, 0, 0, 4);
        folderButton.Name = "folderButton";
        folderButton.Size = new Size(207, 38);
        folderButton.TabIndex = 4;
        folderButton.Text = "Thư mục của tôi";
        folderButton.TextAlign = ContentAlignment.MiddleLeft;
        folderButton.Click += folderButton_Click;
        //
        // studyButton
        //
        studyButton.BorderVisible = false;
        studyButton.Dock = DockStyle.Fill;
        studyButton.Font = new Font("Segoe UI", 10.5F);
        studyButton.ForeColor = Color.FromArgb(51, 65, 85);
        studyButton.IconName = "cards";
        studyButton.IconSize = 16;
        studyButton.Margin = new Padding(0, 0, 0, 4);
        studyButton.Name = "studyButton";
        studyButton.Size = new Size(207, 38);
        studyButton.TabIndex = 7;
        studyButton.Text = "Học lật thẻ";
        studyButton.TextAlign = ContentAlignment.MiddleLeft;
        studyButton.Click += studyButton_Click;
        //
        // typeButton
        //
        typeButton.BorderVisible = false;
        typeButton.Dock = DockStyle.Fill;
        typeButton.Font = new Font("Segoe UI", 10.5F);
        typeButton.ForeColor = Color.FromArgb(51, 65, 85);
        typeButton.IconName = "keyboard";
        typeButton.IconSize = 16;
        typeButton.Margin = new Padding(0, 0, 0, 4);
        typeButton.Name = "typeButton";
        typeButton.Size = new Size(207, 38);
        typeButton.TabIndex = 8;
        typeButton.Text = "Gõ đáp án";
        typeButton.TextAlign = ContentAlignment.MiddleLeft;
        typeButton.Click += typeButton_Click;
        //
        // mistakeButton
        //
        mistakeButton.Badge = "7";
        mistakeButton.BorderVisible = false;
        mistakeButton.Dock = DockStyle.Fill;
        mistakeButton.Font = new Font("Segoe UI", 10.5F);
        mistakeButton.ForeColor = Color.FromArgb(51, 65, 85);
        mistakeButton.IconName = "book";
        mistakeButton.IconSize = 16;
        mistakeButton.Margin = new Padding(0, 0, 0, 4);
        mistakeButton.Name = "mistakeButton";
        mistakeButton.Size = new Size(207, 38);
        mistakeButton.TabIndex = 5;
        mistakeButton.Text = "Sổ lỗi";
        mistakeButton.TextAlign = ContentAlignment.MiddleLeft;
        mistakeButton.Click += mistakeButton_Click;
        //
        // competeGroupLabel
        //
        competeGroupLabel.Dock = DockStyle.Fill;
        competeGroupLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        competeGroupLabel.ForeColor = Color.FromArgb(93, 105, 125);
        competeGroupLabel.LetterSpacing = 1.2F;
        competeGroupLabel.Margin = new Padding(14, 8, 0, 0);
        competeGroupLabel.Name = "competeGroupLabel";
        competeGroupLabel.Size = new Size(193, 20);
        competeGroupLabel.TabIndex = 10;
        competeGroupLabel.Text = "THI ĐUA";
        competeGroupLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // challengeButton
        //
        challengeButton.BorderVisible = false;
        challengeButton.Dock = DockStyle.Fill;
        challengeButton.Font = new Font("Segoe UI", 10.5F);
        challengeButton.ForeColor = Color.FromArgb(51, 65, 85);
        challengeButton.IconName = "challenge";
        challengeButton.IconSize = 16;
        challengeButton.Margin = new Padding(0, 0, 0, 4);
        challengeButton.Name = "challengeButton";
        challengeButton.Size = new Size(207, 38);
        challengeButton.TabIndex = 11;
        challengeButton.Text = "Thử thách";
        challengeButton.TextAlign = ContentAlignment.MiddleLeft;
        challengeButton.Click += challengeButton_Click;
        //
        // rushButton
        //
        rushButton.BorderVisible = false;
        rushButton.Dock = DockStyle.Fill;
        rushButton.Font = new Font("Segoe UI", 10.5F);
        rushButton.ForeColor = Color.FromArgb(51, 65, 85);
        rushButton.IconName = "rush";
        rushButton.IconSize = 16;
        rushButton.Margin = new Padding(0, 0, 0, 4);
        rushButton.Name = "rushButton";
        rushButton.Size = new Size(207, 38);
        rushButton.TabIndex = 12;
        rushButton.Text = "Đua từ";
        rushButton.TextAlign = ContentAlignment.MiddleLeft;
        rushButton.Click += rushButton_Click;
        //
        // leaderboardButton
        //
        leaderboardButton.BorderVisible = false;
        leaderboardButton.Dock = DockStyle.Fill;
        leaderboardButton.Font = new Font("Segoe UI", 10.5F);
        leaderboardButton.ForeColor = Color.FromArgb(51, 65, 85);
        leaderboardButton.IconName = "trophy";
        leaderboardButton.IconSize = 16;
        leaderboardButton.Margin = new Padding(0, 0, 0, 4);
        leaderboardButton.Name = "leaderboardButton";
        leaderboardButton.Size = new Size(207, 38);
        leaderboardButton.TabIndex = 13;
        leaderboardButton.Text = "Bảng xếp hạng";
        leaderboardButton.TextAlign = ContentAlignment.MiddleLeft;
        leaderboardButton.Click += leaderboardButton_Click;
        //
        // matchButton
        //
        matchButton.BorderVisible = false;
        matchButton.Dock = DockStyle.Fill;
        matchButton.Font = new Font("Segoe UI", 10.5F);
        matchButton.ForeColor = Color.FromArgb(51, 65, 85);
        matchButton.IconName = "match";
        matchButton.IconSize = 16;
        matchButton.Margin = new Padding(0, 0, 0, 4);
        matchButton.Name = "matchButton";
        matchButton.Size = new Size(207, 38);
        matchButton.TabIndex = 9;
        matchButton.Text = "Ghép cặp";
        matchButton.TextAlign = ContentAlignment.MiddleLeft;
        matchButton.Click += matchButton_Click;
        //
        // practiceGroupLabel
        //
        practiceGroupLabel.Dock = DockStyle.Fill;
        practiceGroupLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        practiceGroupLabel.ForeColor = Color.FromArgb(93, 105, 125);
        practiceGroupLabel.LetterSpacing = 1.2F;
        practiceGroupLabel.Margin = new Padding(14, 8, 0, 0);
        practiceGroupLabel.Name = "practiceGroupLabel";
        practiceGroupLabel.Size = new Size(193, 20);
        practiceGroupLabel.TabIndex = 6;
        practiceGroupLabel.Text = "LUYỆN TẬP";
        practiceGroupLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // adminButton
        //
        adminButton.BorderVisible = false;
        adminButton.Dock = DockStyle.Fill;
        adminButton.Font = new Font("Segoe UI", 10.5F);
        adminButton.ForeColor = Color.FromArgb(51, 65, 85);
        adminButton.IconName = "admin";
        adminButton.IconSize = 16;
        adminButton.Margin = new Padding(0, 0, 0, 4);
        adminButton.Name = "adminButton";
        adminButton.Size = new Size(207, 38);
        adminButton.TabIndex = 14;
        adminButton.Text = "Quản trị";
        adminButton.TextAlign = ContentAlignment.MiddleLeft;
        adminButton.Click += adminButton_Click;
        //
        // settingsButton
        //
        settingsButton.AccessibleName = "Cài đặt";
        settingsButton.BorderVisible = false;
        settingsButton.Dock = DockStyle.Right;
        settingsButton.ForeColor = Color.FromArgb(51, 65, 85);
        settingsButton.IconName = "settings";
        settingsButton.IconSize = 18;
        settingsButton.Name = "settingsButton";
        settingsButton.Size = new Size(44, 52);
        settingsButton.TabIndex = 1;
        settingsButton.Click += settingsButton_Click;
        //
        // accountButton
        //
        accountButton.BackColor = Color.White;
        accountButton.Dock = DockStyle.Fill;
        accountButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        accountButton.Name = "accountButton";
        accountButton.Role = "User";
        accountButton.Size = new Size(163, 52);
        accountButton.TabIndex = 0;
        accountButton.Text = "lan";
        accountButton.Click += accountButton_Click;
        //
        // accountPanel
        //
        accountPanel.Controls.Add(accountButton);
        accountPanel.Controls.Add(settingsButton);
        accountPanel.Dock = DockStyle.Fill;
        accountPanel.Margin = new Padding(0);
        accountPanel.Name = "accountPanel";
        accountPanel.Size = new Size(207, 52);
        accountPanel.TabIndex = 15;
        //
        // menuBorder
        //
        menuBorder.BackColor = Color.FromArgb(226, 232, 240);
        menuBorder.Dock = DockStyle.Left;
        menuBorder.Location = new Point(239, 0);
        menuBorder.Name = "menuBorder";
        menuBorder.Size = new Size(1, 800);
        menuBorder.TabIndex = 1;
        //
        // contentPanel
        //
        contentPanel.BackColor = Color.FromArgb(247, 249, 250);
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Location = new Point(240, 0);
        contentPanel.Name = "contentPanel";
        contentPanel.Size = new Size(1040, 800);
        contentPanel.TabIndex = 2;
        //
        // rootPanel
        //
        rootPanel.BackColor = Color.FromArgb(247, 249, 250);
        rootPanel.Controls.Add(contentPanel);
        rootPanel.Controls.Add(menuBorder);
        rootPanel.Controls.Add(menuPanel);
        rootPanel.Dock = DockStyle.Fill;
        rootPanel.Location = new Point(0, 0);
        rootPanel.Name = "rootPanel";
        rootPanel.Size = new Size(1280, 800);
        rootPanel.TabIndex = 0;
        //
        // MainWindow
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(247, 249, 250);
        ClientSize = new Size(1280, 800);
        Controls.Add(rootPanel);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(15, 23, 42);
        MinimumSize = new Size(1100, 660);
        Name = "MainWindow";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Flashcards";
        Load += MainWindow_Load;
        menuPanel.ResumeLayout(false);
        menuLayout.ResumeLayout(false);
        brandPanel.ResumeLayout(false);
        rootPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel rootPanel;
    private Panel menuPanel;
    private TableLayoutPanel menuLayout;
    private Panel brandPanel;
    private LogoBox logoPanel;
    private SpacedLabel brandLabel;
    private Label taglineLabel;
    private StudyButton overviewButton;
    private StudyButton courseButton;
    private StudyButton folderButton;
    private StudyButton studyButton;
    private StudyButton typeButton;
    private StudyButton mistakeButton;
    private StudyButton challengeButton;
    private StudyButton rushButton;
    private StudyButton leaderboardButton;
    private StudyButton matchButton;
    private StudyButton adminButton;
    private Panel accountPanel;
    private AccountButton accountButton;
    private StudyButton settingsButton;
    private SpacedLabel wordsGroupLabel;
    private SpacedLabel competeGroupLabel;
    private SpacedLabel practiceGroupLabel;
    private Panel menuBorder;
    private Panel contentPanel;
}
