namespace FlashcardsApp;

partial class ProfileScreen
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
        feedPanel = new FlowLayoutPanel();
        headerPanel = new CardPanel();
        avatarBox = new AvatarBox();
        usernameLabel = new Label();
        roleLabel = new Label();
        factsLabel = new Label();
        settingsButton = new StudyButton();
        tabsPanel = new Panel();
        overviewTabButton = new StudyButton();
        historyTabButton = new StudyButton();
        overviewPanel = new Panel();
        learnedCard = new StatCard();
        challengeCard = new StatCard();
        rushCard = new StatCard();
        calendarPanel = new CardPanel();
        calendarTitleLabel = new Label();
        calendarCountLabel = new Label();
        studyCalendar = new StudyCalendar();
        summaryPanel = new CardPanel();
        streakLabel = new ChipLabel();
        bestStreakLabel = new Label();
        streakDivider = new Panel();
        rankLabel = new ChipLabel();
        rankDetailLabel = new Label();
        rankDivider = new Panel();
        courseLabel = new ChipLabel();
        courseDetailLabel = new Label();
        historyPanel = new CardPanel();
        historyGrid = new DataGridView();
        dateColumn = new DataGridViewTextBoxColumn();
        scoreColumn = new DataGridViewTextBoxColumn();
        timeColumn = new DataGridViewTextBoxColumn();
        emptyLabel = new Label();
        feedPanel.SuspendLayout();
        headerPanel.SuspendLayout();
        tabsPanel.SuspendLayout();
        overviewPanel.SuspendLayout();
        calendarPanel.SuspendLayout();
        summaryPanel.SuspendLayout();
        historyPanel.SuspendLayout();
        SuspendLayout();
        // 
        // feedPanel
        // 
        feedPanel.AutoScroll = true;
        feedPanel.FlowDirection = FlowDirection.TopDown;
        feedPanel.Location = new Point(115, 28);
        feedPanel.Size = new Size(810, 748);
        feedPanel.Margin = new Padding(0);
        feedPanel.WrapContents = false;
        feedPanel.Controls.Add(headerPanel);
        feedPanel.Controls.Add(tabsPanel);
        feedPanel.Controls.Add(overviewPanel);
        feedPanel.Controls.Add(historyPanel);
        feedPanel.Name = "feedPanel";
        feedPanel.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.White;
        headerPanel.Margin = new Padding(0, 0, 0, 16);
        headerPanel.Size = new Size(790, 160);
        headerPanel.Controls.Add(avatarBox);
        headerPanel.Controls.Add(usernameLabel);
        headerPanel.Controls.Add(roleLabel);
        headerPanel.Controls.Add(factsLabel);
        headerPanel.Controls.Add(settingsButton);
        headerPanel.Name = "headerPanel";
        headerPanel.TabIndex = 0;
        // 
        // avatarBox
        // 
        avatarBox.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
        avatarBox.Location = new Point(24, 24);
        avatarBox.Size = new Size(112, 112);
        avatarBox.Text = "lan";
        avatarBox.Name = "avatarBox";
        avatarBox.TabIndex = 0;
        // 
        // usernameLabel
        // 
        usernameLabel.AutoEllipsis = true;
        usernameLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        usernameLabel.ForeColor = Color.FromArgb(15, 23, 42);
        usernameLabel.Location = new Point(156, 26);
        usernameLabel.Size = new Size(430, 38);
        usernameLabel.Text = "lan";
        usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
        usernameLabel.Name = "usernameLabel";
        usernameLabel.TabIndex = 1;
        // 
        // roleLabel
        // 
        roleLabel.AutoEllipsis = true;
        roleLabel.Font = new Font("Segoe UI", 10.5F);
        roleLabel.ForeColor = Color.FromArgb(51, 65, 85);
        roleLabel.Location = new Point(160, 64);
        roleLabel.Size = new Size(420, 24);
        roleLabel.Text = "User";
        roleLabel.TextAlign = ContentAlignment.MiddleLeft;
        roleLabel.Name = "roleLabel";
        roleLabel.TabIndex = 2;
        // 
        // factsLabel
        // 
        factsLabel.AutoEllipsis = true;
        factsLabel.Font = new Font("Segoe UI", 10.5F);
        factsLabel.ForeColor = Color.FromArgb(51, 65, 85);
        factsLabel.Location = new Point(160, 108);
        factsLabel.Size = new Size(600, 24);
        factsLabel.Text = "Tham gia 22/12/2026     26 từ đã nhớ";
        factsLabel.TextAlign = ContentAlignment.MiddleLeft;
        factsLabel.Name = "factsLabel";
        factsLabel.TabIndex = 3;
        // 
        // settingsButton
        // 
        settingsButton.BackColor = Color.White;
        settingsButton.Font = new Font("Segoe UI", 10F);
        settingsButton.ForeColor = Color.FromArgb(15, 23, 42);
        settingsButton.Location = new Point(610, 26);
        settingsButton.Size = new Size(156, 40);
        settingsButton.Text = "Cài đặt tài khoản";
        settingsButton.Click += settingsButton_Click;
        settingsButton.Name = "settingsButton";
        settingsButton.TabIndex = 4;
        // 
        // tabsPanel
        // 
        tabsPanel.Margin = new Padding(0, 0, 0, 16);
        tabsPanel.Size = new Size(790, 40);
        tabsPanel.Controls.Add(overviewTabButton);
        tabsPanel.Controls.Add(historyTabButton);
        tabsPanel.Name = "tabsPanel";
        tabsPanel.TabIndex = 1;
        // 
        // overviewTabButton
        // 
        overviewTabButton.BackColor = Color.White;
        overviewTabButton.Font = new Font("Segoe UI", 10F);
        overviewTabButton.ForeColor = Color.FromArgb(15, 23, 42);
        overviewTabButton.Location = new Point(0, 0);
        overviewTabButton.Size = new Size(120, 40);
        overviewTabButton.Text = "Tổng quan";
        overviewTabButton.Selected = true;
        overviewTabButton.Click += overviewTabButton_Click;
        overviewTabButton.Name = "overviewTabButton";
        overviewTabButton.TabIndex = 0;
        // 
        // historyTabButton
        // 
        historyTabButton.BackColor = Color.White;
        historyTabButton.Font = new Font("Segoe UI", 10F);
        historyTabButton.ForeColor = Color.FromArgb(15, 23, 42);
        historyTabButton.Location = new Point(130, 0);
        historyTabButton.Size = new Size(170, 40);
        historyTabButton.Text = "Lịch sử thử thách";
        historyTabButton.Click += historyTabButton_Click;
        historyTabButton.Name = "historyTabButton";
        historyTabButton.TabIndex = 1;
        // 
        // overviewPanel
        // 
        overviewPanel.Margin = new Padding(0);
        overviewPanel.Size = new Size(790, 384);
        overviewPanel.Controls.Add(learnedCard);
        overviewPanel.Controls.Add(challengeCard);
        overviewPanel.Controls.Add(rushCard);
        overviewPanel.Controls.Add(calendarPanel);
        overviewPanel.Controls.Add(summaryPanel);
        overviewPanel.Name = "overviewPanel";
        overviewPanel.TabIndex = 2;
        // 
        // learnedCard
        // 
        learnedCard.BackColor = Color.White;
        learnedCard.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        learnedCard.IconName = "cards";
        learnedCard.Progress = 0.8F;
        learnedCard.Location = new Point(0, 0);
        learnedCard.Size = new Size(168, 136);
        learnedCard.Text = "Từ đã nhớ";
        learnedCard.Value = "0";
        learnedCard.Name = "learnedCard";
        learnedCard.TabIndex = 0;
        // 
        // challengeCard
        // 
        challengeCard.BackColor = Color.White;
        challengeCard.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        challengeCard.IconName = "challenge";
        challengeCard.Location = new Point(185, 0);
        challengeCard.Size = new Size(168, 136);
        challengeCard.Text = "Thử thách";
        challengeCard.Value = "0";
        challengeCard.Name = "challengeCard";
        challengeCard.TabIndex = 1;
        // 
        // rushCard
        // 
        rushCard.BackColor = Color.White;
        rushCard.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        rushCard.IconName = "rush";
        rushCard.Location = new Point(370, 0);
        rushCard.Size = new Size(168, 136);
        rushCard.Text = "Đua từ";
        rushCard.Value = "0";
        rushCard.Name = "rushCard";
        rushCard.TabIndex = 2;
        // 
        // calendarPanel
        // 
        calendarPanel.BackColor = Color.White;
        calendarPanel.Location = new Point(0, 152);
        calendarPanel.Size = new Size(538, 232);
        calendarPanel.Controls.Add(calendarTitleLabel);
        calendarPanel.Controls.Add(calendarCountLabel);
        calendarPanel.Controls.Add(studyCalendar);
        calendarPanel.Name = "calendarPanel";
        calendarPanel.TabIndex = 3;
        // 
        // calendarTitleLabel
        // 
        calendarTitleLabel.AutoEllipsis = true;
        calendarTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        calendarTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        calendarTitleLabel.Location = new Point(13, 16);
        calendarTitleLabel.Size = new Size(200, 28);
        calendarTitleLabel.Text = "Ngày học";
        calendarTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        calendarTitleLabel.Name = "calendarTitleLabel";
        calendarTitleLabel.TabIndex = 0;
        // 
        // calendarCountLabel
        // 
        calendarCountLabel.AutoEllipsis = true;
        calendarCountLabel.Font = new Font("Segoe UI", 10F);
        calendarCountLabel.ForeColor = Color.FromArgb(51, 65, 85);
        calendarCountLabel.Location = new Point(300, 16);
        calendarCountLabel.Size = new Size(222, 28);
        calendarCountLabel.Text = "12 ngày";
        calendarCountLabel.TextAlign = ContentAlignment.MiddleRight;
        calendarCountLabel.Name = "calendarCountLabel";
        calendarCountLabel.TabIndex = 1;
        // 
        // studyCalendar
        // 
        studyCalendar.BackColor = Color.White;
        studyCalendar.Font = new Font("Segoe UI", 8.5F);
        studyCalendar.Location = new Point(16, 62);
        studyCalendar.Size = new Size(506, 152);
        studyCalendar.Name = "studyCalendar";
        studyCalendar.TabIndex = 2;
        // 
        // summaryPanel
        // 
        summaryPanel.BackColor = Color.White;
        summaryPanel.Location = new Point(554, 0);
        summaryPanel.Size = new Size(236, 384);
        summaryPanel.Controls.Add(streakLabel);
        summaryPanel.Controls.Add(bestStreakLabel);
        summaryPanel.Controls.Add(streakDivider);
        summaryPanel.Controls.Add(rankLabel);
        summaryPanel.Controls.Add(rankDetailLabel);
        summaryPanel.Controls.Add(rankDivider);
        summaryPanel.Controls.Add(courseLabel);
        summaryPanel.Controls.Add(courseDetailLabel);
        summaryPanel.Name = "summaryPanel";
        summaryPanel.TabIndex = 4;
        // 
        // streakLabel
        // 
        streakLabel.BackColor = Color.White;
        streakLabel.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        streakLabel.ForeColor = Color.FromArgb(15, 23, 42);
        streakLabel.IconColor = Color.FromArgb(183, 121, 31);
        streakLabel.IconName = "flame";
        streakLabel.IconSize = 24;
        streakLabel.Location = new Point(18, 26);
        streakLabel.Size = new Size(206, 34);
        streakLabel.Text = "7 ngày liên tiếp";
        streakLabel.TextAlign = ContentAlignment.MiddleLeft;
        streakLabel.Name = "streakLabel";
        streakLabel.TabIndex = 0;
        // 
        // bestStreakLabel
        // 
        bestStreakLabel.AutoEllipsis = true;
        bestStreakLabel.Font = new Font("Segoe UI", 10F);
        bestStreakLabel.ForeColor = Color.FromArgb(51, 65, 85);
        bestStreakLabel.Location = new Point(45, 62);
        bestStreakLabel.Size = new Size(180, 24);
        bestStreakLabel.Text = "Dài nhất 7 ngày";
        bestStreakLabel.TextAlign = ContentAlignment.MiddleLeft;
        bestStreakLabel.Name = "bestStreakLabel";
        bestStreakLabel.TabIndex = 1;
        // 
        // streakDivider
        // 
        streakDivider.BackColor = Color.FromArgb(224, 229, 235);
        streakDivider.Location = new Point(18, 120);
        streakDivider.Size = new Size(200, 1);
        streakDivider.Name = "streakDivider";
        streakDivider.TabIndex = 2;
        // 
        // rankLabel
        // 
        rankLabel.BackColor = Color.White;
        rankLabel.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        rankLabel.ForeColor = Color.FromArgb(15, 23, 42);
        rankLabel.IconColor = Color.FromArgb(183, 121, 31);
        rankLabel.IconName = "trophy";
        rankLabel.IconSize = 24;
        rankLabel.Location = new Point(18, 152);
        rankLabel.Size = new Size(206, 34);
        rankLabel.Text = "Hạng 1";
        rankLabel.TextAlign = ContentAlignment.MiddleLeft;
        rankLabel.Name = "rankLabel";
        rankLabel.TabIndex = 3;
        // 
        // rankDetailLabel
        // 
        rankDetailLabel.AutoEllipsis = true;
        rankDetailLabel.Font = new Font("Segoe UI", 10F);
        rankDetailLabel.ForeColor = Color.FromArgb(51, 65, 85);
        rankDetailLabel.Location = new Point(45, 188);
        rankDetailLabel.Size = new Size(180, 24);
        rankDetailLabel.Text = "Thử thách hôm nay";
        rankDetailLabel.TextAlign = ContentAlignment.MiddleLeft;
        rankDetailLabel.Name = "rankDetailLabel";
        rankDetailLabel.TabIndex = 4;
        // 
        // rankDivider
        // 
        rankDivider.BackColor = Color.FromArgb(224, 229, 235);
        rankDivider.Location = new Point(18, 246);
        rankDivider.Size = new Size(200, 1);
        rankDivider.Name = "rankDivider";
        rankDivider.TabIndex = 5;
        // 
        // courseLabel
        // 
        courseLabel.BackColor = Color.White;
        courseLabel.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        courseLabel.ForeColor = Color.FromArgb(15, 23, 42);
        courseLabel.IconColor = Color.FromArgb(15, 118, 110);
        courseLabel.IconName = "course";
        courseLabel.IconSize = 24;
        courseLabel.Location = new Point(18, 278);
        courseLabel.Size = new Size(206, 34);
        courseLabel.Text = "3 bài đã xong";
        courseLabel.TextAlign = ContentAlignment.MiddleLeft;
        courseLabel.Name = "courseLabel";
        courseLabel.TabIndex = 6;
        // 
        // courseDetailLabel
        // 
        courseDetailLabel.AutoEllipsis = true;
        courseDetailLabel.Font = new Font("Segoe UI", 10F);
        courseDetailLabel.ForeColor = Color.FromArgb(51, 65, 85);
        courseDetailLabel.Location = new Point(45, 314);
        courseDetailLabel.Size = new Size(180, 24);
        courseDetailLabel.Text = "Trong tổng số 4 bài";
        courseDetailLabel.TextAlign = ContentAlignment.MiddleLeft;
        courseDetailLabel.Name = "courseDetailLabel";
        courseDetailLabel.TabIndex = 7;
        // 
        // historyPanel
        // 
        historyPanel.BackColor = Color.White;
        historyPanel.Margin = new Padding(0);
        historyPanel.Padding = new Padding(10, 8, 10, 10);
        historyPanel.Size = new Size(790, 420);
        historyPanel.Visible = false;
        historyPanel.Controls.Add(historyGrid);
        historyPanel.Controls.Add(emptyLabel);
        historyPanel.Name = "historyPanel";
        historyPanel.TabIndex = 3;
        // 
        // historyGrid
        // 
        historyGrid.AllowUserToAddRows = false;
        historyGrid.AllowUserToDeleteRows = false;
        historyGrid.AllowUserToResizeColumns = false;
        historyGrid.AllowUserToResizeRows = false;
        historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        historyGrid.BackgroundColor = Color.White;
        historyGrid.BorderStyle = BorderStyle.None;
        historyGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        historyGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        historyGrid.ColumnHeadersHeight = 42;
        historyGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        historyGrid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.White, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(51, 65, 85), Padding = new Padding(10, 0, 0, 0), SelectionBackColor = Color.White, SelectionForeColor = Color.FromArgb(51, 65, 85) };
        historyGrid.DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.White, Font = new Font("Segoe UI", 10.5F), ForeColor = Color.FromArgb(15, 23, 42), Padding = new Padding(10, 0, 0, 0), SelectionBackColor = Color.White, SelectionForeColor = Color.FromArgb(15, 23, 42) };
        historyGrid.Dock = DockStyle.Fill;
        historyGrid.EnableHeadersVisualStyles = false;
        historyGrid.GridColor = Color.FromArgb(238, 242, 243);
        historyGrid.MultiSelect = false;
        historyGrid.ReadOnly = true;
        historyGrid.RowHeadersVisible = false;
        historyGrid.RowTemplate.Height = 42;
        historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        historyGrid.Columns.AddRange(dateColumn, scoreColumn, timeColumn);
        historyGrid.Name = "historyGrid";
        historyGrid.TabIndex = 0;
        // 
        // dateColumn
        // 
        dateColumn.HeaderText = "NGÀY";
        dateColumn.ReadOnly = true;
        dateColumn.Name = "dateColumn";
        // 
        // scoreColumn
        // 
        scoreColumn.HeaderText = "ĐIỂM";
        scoreColumn.ReadOnly = true;
        scoreColumn.Name = "scoreColumn";
        // 
        // timeColumn
        // 
        timeColumn.HeaderText = "THỜI GIAN";
        timeColumn.ReadOnly = true;
        timeColumn.Name = "timeColumn";
        // 
        // emptyLabel
        // 
        emptyLabel.Dock = DockStyle.Fill;
        emptyLabel.Font = new Font("Segoe UI", 10.5F);
        emptyLabel.ForeColor = Color.FromArgb(51, 65, 85);
        emptyLabel.Text = "Bạn chưa làm thử thách nào.";
        emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
        emptyLabel.Visible = false;
        emptyLabel.Name = "emptyLabel";
        emptyLabel.TabIndex = 1;
        // 
        // ProfileScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(feedPanel);
        Font = new Font("Segoe UI", 9F);
        Name = "ProfileScreen";
        Size = new Size(1040, 800);
        Load += ProfileScreen_Load;
        feedPanel.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        tabsPanel.ResumeLayout(false);
        overviewPanel.ResumeLayout(false);
        calendarPanel.ResumeLayout(false);
        summaryPanel.ResumeLayout(false);
        historyPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private FlowLayoutPanel feedPanel;
    private CardPanel headerPanel;
    private AvatarBox avatarBox;
    private Label usernameLabel;
    private Label roleLabel;
    private Label factsLabel;
    private StudyButton settingsButton;
    private Panel tabsPanel;
    private StudyButton overviewTabButton;
    private StudyButton historyTabButton;
    private Panel overviewPanel;
    private StatCard learnedCard;
    private StatCard challengeCard;
    private StatCard rushCard;
    private CardPanel calendarPanel;
    private Label calendarTitleLabel;
    private Label calendarCountLabel;
    private StudyCalendar studyCalendar;
    private CardPanel summaryPanel;
    private ChipLabel streakLabel;
    private Label bestStreakLabel;
    private Panel streakDivider;
    private ChipLabel rankLabel;
    private Label rankDetailLabel;
    private Panel rankDivider;
    private ChipLabel courseLabel;
    private Label courseDetailLabel;
    private CardPanel historyPanel;
    private DataGridView historyGrid;
    private DataGridViewTextBoxColumn dateColumn;
    private DataGridViewTextBoxColumn scoreColumn;
    private DataGridViewTextBoxColumn timeColumn;
    private Label emptyLabel;
}
