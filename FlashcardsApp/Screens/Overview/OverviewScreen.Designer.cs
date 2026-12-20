namespace FlashcardsApp;

partial class OverviewScreen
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
        components = new System.ComponentModel.Container();
        feedPanel = new Panel();
        headerPanel = new Panel();
        avatarBox = new AvatarBox();
        usernameLabel = new Label();
        ratingLabel = new ChipLabel();
        streakLabel = new ChipLabel();
        homePanel = new CardPanel();
        remainingLabel = new Label();
        studyNowButton = new StudyButton();
        typeButton = new StudyButton();
        matchButton = new StudyButton();
        rushButton = new StudyButton();
        addWordButton = new StudyButton();
        challengeCard = new ActivityCard();
        courseCard = new ActivityCard();
        mistakeCard = new ActivityCard();
        deckStrip = new DeckStrip();
        wordCard = new WordCard();
        rankPanel = new CardPanel();
        rankTitleLabel = new Label();
        rankEmptyLabel = new Label();
        leaderboardButton = new StudyButton();
        lessonPanel = new CardPanel();
        lessonTitleLabel = new Label();
        lessonEmptyLabel = new Label();
        coursesButton = new StudyButton();
        calendarPanel = new CardPanel();
        calendarTitleLabel = new Label();
        calendarCountLabel = new Label();
        studyCalendar = new StudyCalendar();
        profileButton = new StudyButton();
        rowsPanel = new CardPanel();
        seasonRow = new HomeRow();
        toolTip = new ToolTip(components);
        feedPanel.SuspendLayout();
        headerPanel.SuspendLayout();
        homePanel.SuspendLayout();
        lessonPanel.SuspendLayout();
        calendarPanel.SuspendLayout();
        rankPanel.SuspendLayout();
        rowsPanel.SuspendLayout();
        SuspendLayout();
        // 
        // feedPanel
        // 
        feedPanel.AutoScroll = true;
        feedPanel.Dock = DockStyle.Fill;
        feedPanel.Size = new Size(1040, 800);
        feedPanel.Margin = new Padding(0);
        feedPanel.Controls.Add(headerPanel);
        feedPanel.Controls.Add(homePanel);
        feedPanel.Controls.Add(deckStrip);
        feedPanel.Controls.Add(wordCard);
        feedPanel.Controls.Add(rankPanel);
        feedPanel.Controls.Add(lessonPanel);
        feedPanel.Controls.Add(calendarPanel);
        feedPanel.Controls.Add(rowsPanel);
        feedPanel.Name = "feedPanel";
        feedPanel.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.Location = new Point(32, 28);
        headerPanel.Size = new Size(976, 44);
        headerPanel.Controls.Add(avatarBox);
        headerPanel.Controls.Add(usernameLabel);
        headerPanel.Controls.Add(ratingLabel);
        headerPanel.Controls.Add(streakLabel);
        headerPanel.Name = "headerPanel";
        headerPanel.TabIndex = 0;
        // 
        // avatarBox
        // 
        avatarBox.Cursor = Cursors.Hand;
        avatarBox.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        avatarBox.Location = new Point(0, 2);
        avatarBox.Size = new Size(40, 40);
        avatarBox.Text = "lan";
        avatarBox.Click += profile_Click;
        avatarBox.Name = "avatarBox";
        avatarBox.TabIndex = 0;
        // 
        // usernameLabel
        // 
        usernameLabel.AutoEllipsis = true;
        usernameLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        usernameLabel.ForeColor = Color.FromArgb(15, 23, 42);
        usernameLabel.Location = new Point(50, 2);
        usernameLabel.Size = new Size(400, 40);
        usernameLabel.Text = "lan";
        usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
        usernameLabel.Cursor = Cursors.Hand;
        usernameLabel.Click += profile_Click;
        usernameLabel.Name = "usernameLabel";
        usernameLabel.TabIndex = 1;
        // 
        // ratingLabel
        // 
        ratingLabel.BackColor = Color.FromArgb(247, 249, 250);
        ratingLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        ratingLabel.ForeColor = Color.FromArgb(30, 58, 138);
        ratingLabel.IconColor = Color.FromArgb(30, 58, 138);
        ratingLabel.IconName = "star";
        ratingLabel.IconSize = 20;
        ratingLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        ratingLabel.Location = new Point(646, 6);
        ratingLabel.Size = new Size(140, 32);
        ratingLabel.Text = "1010";
        ratingLabel.TextAlign = ContentAlignment.MiddleRight;
        ratingLabel.Name = "ratingLabel";
        ratingLabel.TabIndex = 2;
        // 
        // streakLabel
        // 
        streakLabel.BackColor = Color.FromArgb(247, 249, 250);
        streakLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        streakLabel.ForeColor = Color.FromArgb(15, 23, 42);
        streakLabel.IconColor = Color.FromArgb(183, 121, 31);
        streakLabel.IconName = "flame";
        streakLabel.IconSize = 26;
        streakLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        streakLabel.Location = new Point(796, 2);
        streakLabel.Size = new Size(180, 40);
        streakLabel.Text = "6 ngày";
        streakLabel.TextAlign = ContentAlignment.MiddleRight;
        streakLabel.Name = "streakLabel";
        streakLabel.TabIndex = 3;
        // 
        // homePanel
        // 
        homePanel.BackColor = Color.White;
        homePanel.Location = new Point(32, 86);
        homePanel.Size = new Size(976, 300);
        homePanel.Controls.Add(remainingLabel);
        homePanel.Controls.Add(studyNowButton);
        homePanel.Controls.Add(typeButton);
        homePanel.Controls.Add(matchButton);
        homePanel.Controls.Add(rushButton);
        homePanel.Controls.Add(addWordButton);
        homePanel.Controls.Add(challengeCard);
        homePanel.Controls.Add(courseCard);
        homePanel.Controls.Add(mistakeCard);
        homePanel.Name = "homePanel";
        homePanel.TabIndex = 1;
        // 
        // remainingLabel
        // 
        remainingLabel.AutoEllipsis = true;
        remainingLabel.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        remainingLabel.ForeColor = Color.FromArgb(15, 23, 42);
        remainingLabel.Location = new Point(13, 14);
        remainingLabel.Size = new Size(206, 26);
        remainingLabel.Text = "18 từ chưa thuộc";
        remainingLabel.TextAlign = ContentAlignment.MiddleLeft;
        remainingLabel.Name = "remainingLabel";
        remainingLabel.TabIndex = 0;
        // 
        // studyNowButton
        // 
        studyNowButton.BackColor = Color.FromArgb(15, 118, 110);
        studyNowButton.BorderVisible = false;
        studyNowButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        studyNowButton.ForeColor = Color.White;
        studyNowButton.Location = new Point(16, 46);
        studyNowButton.Size = new Size(200, 52);
        studyNowButton.Text = "Học ngay";
        studyNowButton.Click += studyNowButton_Click;
        studyNowButton.Name = "studyNowButton";
        studyNowButton.TabIndex = 1;
        // 
        // typeButton
        // 
        typeButton.BackColor = Color.White;
        typeButton.Font = new Font("Segoe UI", 10.5F);
        typeButton.ForeColor = Color.FromArgb(15, 23, 42);
        typeButton.Location = new Point(16, 108);
        typeButton.Size = new Size(200, 40);
        typeButton.Text = "Gõ đáp án";
        typeButton.IconName = "keyboard";
        typeButton.IconSize = 18;
        typeButton.TextAlign = ContentAlignment.MiddleLeft;
        typeButton.Click += typeButton_Click;
        typeButton.Name = "typeButton";
        typeButton.TabIndex = 2;
        // 
        // matchButton
        // 
        matchButton.BackColor = Color.White;
        matchButton.Font = new Font("Segoe UI", 10.5F);
        matchButton.ForeColor = Color.FromArgb(15, 23, 42);
        matchButton.Location = new Point(16, 152);
        matchButton.Size = new Size(200, 40);
        matchButton.Text = "Ghép cặp";
        matchButton.IconName = "match";
        matchButton.IconSize = 18;
        matchButton.TextAlign = ContentAlignment.MiddleLeft;
        matchButton.Click += matchButton_Click;
        matchButton.Name = "matchButton";
        matchButton.TabIndex = 3;
        // 
        // rushButton
        // 
        rushButton.BackColor = Color.White;
        rushButton.Font = new Font("Segoe UI", 10.5F);
        rushButton.ForeColor = Color.FromArgb(15, 23, 42);
        rushButton.Location = new Point(16, 196);
        rushButton.Size = new Size(200, 40);
        rushButton.Text = "Đua từ";
        rushButton.IconName = "rush";
        rushButton.IconSize = 18;
        rushButton.TextAlign = ContentAlignment.MiddleLeft;
        rushButton.Click += rushButton_Click;
        rushButton.Name = "rushButton";
        rushButton.TabIndex = 4;
        // 
        // addWordButton
        // 
        addWordButton.BackColor = Color.White;
        addWordButton.Font = new Font("Segoe UI", 10.5F);
        addWordButton.ForeColor = Color.FromArgb(15, 23, 42);
        addWordButton.Location = new Point(16, 240);
        addWordButton.Size = new Size(200, 40);
        addWordButton.Text = "Thêm từ";
        addWordButton.IconName = "plus";
        addWordButton.IconSize = 18;
        addWordButton.TextAlign = ContentAlignment.MiddleLeft;
        addWordButton.Click += addWordButton_Click;
        addWordButton.Name = "addWordButton";
        addWordButton.TabIndex = 5;
        // 
        // challengeCard
        // 
        challengeCard.BackColor = Color.FromArgb(247, 249, 250);
        challengeCard.ButtonText = "Làm thử thách";
        challengeCard.Detail = "10 từ";
        challengeCard.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        challengeCard.Location = new Point(232, 16);
        challengeCard.Size = new Size(232, 268);
        challengeCard.Picture = ActivityPicture.Answers;
        challengeCard.PictureText = "10 từ";
        challengeCard.Text = "Thử thách";
        challengeCard.Click += challengeCard_Click;
        challengeCard.Name = "challengeCard";
        challengeCard.TabIndex = 6;
        // 
        // courseCard
        // 
        courseCard.BackColor = Color.FromArgb(247, 249, 250);
        courseCard.ButtonText = "Học tiếp";
        courseCard.Detail = "Tiếng Anh hằng ngày";
        courseCard.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        courseCard.Location = new Point(480, 16);
        courseCard.Size = new Size(232, 268);
        courseCard.Picture = ActivityPicture.Ring;
        courseCard.PictureText = "6/10";
        courseCard.Text = "Bài 2: At work";
        courseCard.Click += courseCard_Click;
        courseCard.Name = "courseCard";
        courseCard.TabIndex = 7;
        // 
        // mistakeCard
        // 
        mistakeCard.BackColor = Color.FromArgb(247, 249, 250);
        mistakeCard.ButtonText = "Luyện lại";
        mistakeCard.Detail = "7 từ trong sổ";
        mistakeCard.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        mistakeCard.Location = new Point(728, 16);
        mistakeCard.Size = new Size(232, 268);
        mistakeCard.Picture = ActivityPicture.Paper;
        mistakeCard.PictureNote = "quyết định";
        mistakeCard.PictureText = "decide";
        mistakeCard.Text = "Sổ lỗi";
        mistakeCard.Click += mistakeCard_Click;
        mistakeCard.Name = "mistakeCard";
        mistakeCard.TabIndex = 8;
        // 
        // deckStrip
        // 
        deckStrip.Font = new Font("Segoe UI", 10F);
        deckStrip.LearnedCount = 12;
        deckStrip.NewCount = 11;
        deckStrip.ReviewCount = 7;
        deckStrip.Location = new Point(32, 400);
        deckStrip.Size = new Size(976, 46);
        deckStrip.Text = "Mở thư mục của tôi";
        deckStrip.Click += deckStrip_Click;
        deckStrip.Name = "deckStrip";
        deckStrip.TabIndex = 2;
        // 
        // wordCard
        // 
        wordCard.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
        wordCard.Location = new Point(24, 450);
        wordCard.Size = new Size(664, 294);
        wordCard.Pronunciation = "/ˈkjʊəriəs/";
        wordCard.Text = "curious";
        wordCard.Name = "wordCard";
        wordCard.TabIndex = 0;
        // 
        // rankPanel
        // 
        rankPanel.BackColor = Color.White;
        rankPanel.Location = new Point(696, 462);
        rankPanel.Size = new Size(312, 270);
        rankPanel.Controls.Add(rankTitleLabel);
        rankPanel.Controls.Add(rankEmptyLabel);
        rankPanel.Controls.Add(leaderboardButton);
        rankPanel.Name = "rankPanel";
        rankPanel.TabIndex = 1;
        // 
        // rankTitleLabel
        // 
        rankTitleLabel.AutoEllipsis = true;
        rankTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        rankTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        rankTitleLabel.Location = new Point(15, 12);
        rankTitleLabel.Size = new Size(250, 28);
        rankTitleLabel.Text = "Xếp hạng hôm nay";
        rankTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        rankTitleLabel.Name = "rankTitleLabel";
        rankTitleLabel.TabIndex = 0;
        // 
        // rankEmptyLabel
        // 
        rankEmptyLabel.AutoEllipsis = true;
        rankEmptyLabel.Font = new Font("Segoe UI", 10F);
        rankEmptyLabel.ForeColor = Color.FromArgb(51, 65, 85);
        rankEmptyLabel.Location = new Point(15, 46);
        rankEmptyLabel.Size = new Size(256, 60);
        rankEmptyLabel.Text = "Chưa ai làm thử thách hôm nay.";
        rankEmptyLabel.TextAlign = ContentAlignment.TopLeft;
        rankEmptyLabel.Name = "rankEmptyLabel";
        rankEmptyLabel.TabIndex = 4;
        // 
        // leaderboardButton
        // 
        leaderboardButton.BackColor = Color.White;
        leaderboardButton.Font = new Font("Segoe UI", 10F);
        leaderboardButton.ForeColor = Color.FromArgb(15, 23, 42);
        leaderboardButton.Location = new Point(16, 222);
        leaderboardButton.Size = new Size(280, 36);
        leaderboardButton.Text = "Bảng xếp hạng";
        leaderboardButton.Click += leaderboardButton_Click;
        leaderboardButton.Name = "leaderboardButton";
        leaderboardButton.TabIndex = 5;
        // 
        // lessonPanel
        // 
        lessonPanel.BackColor = Color.White;
        lessonPanel.Location = new Point(1024, 462);
        lessonPanel.Size = new Size(312, 270);
        lessonPanel.Visible = false;
        lessonPanel.Controls.Add(lessonTitleLabel);
        lessonPanel.Controls.Add(lessonEmptyLabel);
        lessonPanel.Controls.Add(coursesButton);
        lessonPanel.Name = "lessonPanel";
        lessonPanel.TabIndex = 5;
        // 
        // lessonTitleLabel
        // 
        lessonTitleLabel.AutoEllipsis = true;
        lessonTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lessonTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        lessonTitleLabel.Location = new Point(15, 12);
        lessonTitleLabel.Size = new Size(282, 28);
        lessonTitleLabel.Text = "Tiếng Anh hằng ngày";
        lessonTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        lessonTitleLabel.Name = "lessonTitleLabel";
        lessonTitleLabel.TabIndex = 0;
        // 
        // lessonEmptyLabel
        // 
        lessonEmptyLabel.AutoEllipsis = true;
        lessonEmptyLabel.Font = new Font("Segoe UI", 10F);
        lessonEmptyLabel.ForeColor = Color.FromArgb(51, 65, 85);
        lessonEmptyLabel.Location = new Point(15, 46);
        lessonEmptyLabel.Size = new Size(282, 60);
        lessonEmptyLabel.Text = "Chưa có khóa học nào.";
        lessonEmptyLabel.TextAlign = ContentAlignment.TopLeft;
        lessonEmptyLabel.Name = "lessonEmptyLabel";
        lessonEmptyLabel.TabIndex = 1;
        // 
        // coursesButton
        // 
        coursesButton.BackColor = Color.White;
        coursesButton.Font = new Font("Segoe UI", 10F);
        coursesButton.ForeColor = Color.FromArgb(15, 23, 42);
        coursesButton.Location = new Point(16, 222);
        coursesButton.Size = new Size(280, 36);
        coursesButton.Text = "Xem khóa học";
        coursesButton.Click += coursesButton_Click;
        coursesButton.Name = "coursesButton";
        coursesButton.TabIndex = 2;
        // 
        // calendarPanel
        // 
        calendarPanel.BackColor = Color.White;
        calendarPanel.Location = new Point(1024, 462);
        calendarPanel.Size = new Size(312, 270);
        calendarPanel.Visible = false;
        calendarPanel.Controls.Add(calendarTitleLabel);
        calendarPanel.Controls.Add(calendarCountLabel);
        calendarPanel.Controls.Add(studyCalendar);
        calendarPanel.Controls.Add(profileButton);
        calendarPanel.Name = "calendarPanel";
        calendarPanel.TabIndex = 6;
        // 
        // calendarTitleLabel
        // 
        calendarTitleLabel.AutoEllipsis = true;
        calendarTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        calendarTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        calendarTitleLabel.Location = new Point(15, 12);
        calendarTitleLabel.Size = new Size(140, 28);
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
        calendarCountLabel.Location = new Point(157, 12);
        calendarCountLabel.Size = new Size(140, 28);
        calendarCountLabel.Text = "Dài nhất 7 ngày";
        calendarCountLabel.TextAlign = ContentAlignment.MiddleRight;
        calendarCountLabel.Name = "calendarCountLabel";
        calendarCountLabel.TabIndex = 1;
        // 
        // studyCalendar
        // 
        studyCalendar.BackColor = Color.White;
        studyCalendar.Font = new Font("Segoe UI", 8.5F);
        studyCalendar.Location = new Point(16, 54);
        studyCalendar.Size = new Size(280, 148);
        studyCalendar.Name = "studyCalendar";
        studyCalendar.TabIndex = 2;
        // 
        // profileButton
        // 
        profileButton.BackColor = Color.White;
        profileButton.Font = new Font("Segoe UI", 10F);
        profileButton.ForeColor = Color.FromArgb(15, 23, 42);
        profileButton.Location = new Point(16, 222);
        profileButton.Size = new Size(280, 36);
        profileButton.Text = "Xem hồ sơ";
        profileButton.Click += profile_Click;
        profileButton.Name = "profileButton";
        profileButton.TabIndex = 3;
        // 
        // rowsPanel
        // 
        rowsPanel.BackColor = Color.White;
        rowsPanel.Padding = new Padding(6);
        rowsPanel.Location = new Point(32, 746);
        rowsPanel.Size = new Size(976, 60);
        rowsPanel.Controls.Add(seasonRow);
        rowsPanel.Name = "rowsPanel";
        rowsPanel.TabIndex = 4;
        // 
        // seasonRow
        // 
        seasonRow.BackColor = Color.White;
        seasonRow.Detail = "Thư mục theo mùa";
        seasonRow.DividerVisible = false;
        seasonRow.Dock = DockStyle.Top;
        seasonRow.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        seasonRow.ForeColor = Color.FromArgb(15, 23, 42);
        seasonRow.IconName = "gift";
        seasonRow.Size = new Size(778, 48);
        seasonRow.Text = "Giáng sinh";
        seasonRow.Click += seasonRow_Click;
        seasonRow.Name = "seasonRow";
        seasonRow.TabIndex = 0;
        // 
        // OverviewScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(feedPanel);
        Font = new Font("Segoe UI", 9F);
        Name = "OverviewScreen";
        Size = new Size(1040, 800);
        Load += OverviewScreen_Load;
        feedPanel.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        homePanel.ResumeLayout(false);
        lessonPanel.ResumeLayout(false);
        calendarPanel.ResumeLayout(false);
        rankPanel.ResumeLayout(false);
        rowsPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel feedPanel;
    private Panel headerPanel;
    private AvatarBox avatarBox;
    private Label usernameLabel;
    private ChipLabel ratingLabel;
    private ChipLabel streakLabel;
    private CardPanel homePanel;
    private Label remainingLabel;
    private StudyButton studyNowButton;
    private StudyButton typeButton;
    private StudyButton matchButton;
    private StudyButton rushButton;
    private StudyButton addWordButton;
    private ActivityCard challengeCard;
    private ActivityCard courseCard;
    private ActivityCard mistakeCard;
    private DeckStrip deckStrip;
    private WordCard wordCard;
    private CardPanel rankPanel;
    private Label rankTitleLabel;
    private Label rankEmptyLabel;
    private StudyButton leaderboardButton;
    private CardPanel lessonPanel;
    private Label lessonTitleLabel;
    private Label lessonEmptyLabel;
    private StudyButton coursesButton;
    private CardPanel calendarPanel;
    private Label calendarTitleLabel;
    private Label calendarCountLabel;
    private StudyCalendar studyCalendar;
    private StudyButton profileButton;
    private CardPanel rowsPanel;
    private HomeRow seasonRow;
    private ToolTip toolTip;
}
