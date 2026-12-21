namespace FlashcardsApp;

partial class StudyScreen
{
    private System.ComponentModel.IContainer components = null;

    #region Component Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        topPanel = new TableLayoutPanel();
        finishButton = new StudyButton();
        remainingLabel = new Label();
        progressLayout = new TableLayoutPanel();
        progressBar = new ProgressBar();
        roundLabel = new Label();
        folderComboBox = new ComboBox();
        studyingLabel = new Label();
        contentLayout = new TableLayoutPanel();
        studyArea = new TableLayoutPanel();
        cardPanel = new CardPanel();
        cardLayout = new TableLayoutPanel();
        categoryLabel = new Label();
        pronunciationRow = new FlowLayoutPanel();
        wordLabel = new Label();
        speakButton = new StudyButton();
        pronunciationLabel = new Label();
        answerPanel = new Panel();
        answerTextBox = new RichTextBox();
        actionPanel = new Panel();
        actionLayout = new TableLayoutPanel();
        flipButton = new StudyButton();
        ratingPromptLabel = new Label();
        ratingLayout = new TableLayoutPanel();
        againButton = new StudyButton();
        hardButton = new StudyButton();
        goodButton = new StudyButton();
        easyButton = new StudyButton();
        sideLayout = new TableLayoutPanel();
        sessionPanel = new CardPanel();
        sessionLayout = new TableLayoutPanel();
        sessionTitleLabel = new Label();
        reviewedNameLabel = new Label();
        reviewedValueLabel = new Label();
        rememberedNameLabel = new Label();
        rememberedValueLabel = new Label();
        mistakeNameLabel = new Label();
        mistakeValueLabel = new Label();
        speakToolTip = new ToolTip(components);
        topPanel.SuspendLayout();
        progressLayout.SuspendLayout();
        contentLayout.SuspendLayout();
        studyArea.SuspendLayout();
        cardPanel.SuspendLayout();
        cardLayout.SuspendLayout();
        pronunciationRow.SuspendLayout();
        answerPanel.SuspendLayout();
        actionPanel.SuspendLayout();
        actionLayout.SuspendLayout();
        ratingLayout.SuspendLayout();
        sideLayout.SuspendLayout();
        sessionPanel.SuspendLayout();
        sessionLayout.SuspendLayout();
        SuspendLayout();

        topPanel.BackColor = Color.White;
        topPanel.ColumnCount = 3;
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 194F));
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
        topPanel.Controls.Add(studyingLabel, 0, 0);
        topPanel.Controls.Add(folderComboBox, 0, 1);
        topPanel.Controls.Add(progressLayout, 1, 0);
        topPanel.Controls.Add(finishButton, 2, 0);
        topPanel.SetRowSpan(progressLayout, 2);
        topPanel.SetRowSpan(finishButton, 2);
        topPanel.Dock = DockStyle.Top;
        topPanel.Height = 74;
        topPanel.Padding = new Padding(24, 9, 24, 9);
        topPanel.RowCount = 2;
        topPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        topPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        finishButton.Anchor = AnchorStyles.Right;
        finishButton.Font = new Font("Segoe UI", 10F);
        finishButton.Margin = new Padding(12, 0, 0, 0);
        finishButton.Name = "finishButton";
        finishButton.Size = new Size(116, 42);
        finishButton.Text = "Kết thúc";
        finishButton.Click += finishButton_Click;

        progressLayout.ColumnCount = 2;
        progressLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        progressLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        progressLayout.Controls.Add(roundLabel, 0, 0);
        progressLayout.Controls.Add(remainingLabel, 1, 0);
        progressLayout.Controls.Add(progressBar, 0, 1);
        progressLayout.SetColumnSpan(progressBar, 2);
        progressLayout.Dock = DockStyle.Fill;
        progressLayout.Margin = new Padding(0, 0, 4, 0);
        progressLayout.Padding = new Padding(0, 4, 0, 0);
        progressLayout.RowCount = 2;
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        remainingLabel.Dock = DockStyle.Fill;
        remainingLabel.ForeColor = StudyTheme.Slate;
        remainingLabel.Margin = new Padding(0);
        remainingLabel.Name = "remainingLabel";
        remainingLabel.TextAlign = ContentAlignment.MiddleRight;

        progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        progressBar.Height = 8;
        progressBar.Margin = new Padding(0, 4, 0, 0);
        progressBar.Name = "progressBar";
        progressBar.Style = ProgressBarStyle.Continuous;

        roundLabel.Dock = DockStyle.Fill;
        roundLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        roundLabel.ForeColor = StudyTheme.Ink;
        roundLabel.Margin = new Padding(0);
        roundLabel.Name = "roundLabel";
        roundLabel.TextAlign = ContentAlignment.MiddleLeft;

        folderComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        folderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        folderComboBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        folderComboBox.Margin = new Padding(0, 0, 16, 0);
        folderComboBox.Name = "folderComboBox";

        studyingLabel.Dock = DockStyle.Fill;
        studyingLabel.ForeColor = StudyTheme.Muted;
        studyingLabel.Margin = new Padding(0);
        studyingLabel.Name = "studyingLabel";
        studyingLabel.Text = "Đang học";
        studyingLabel.TextAlign = ContentAlignment.MiddleLeft;

        contentLayout.BackColor = StudyTheme.Canvas;
        contentLayout.ColumnCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 216F));
        contentLayout.Controls.Add(studyArea, 0, 0);
        contentLayout.Controls.Add(sideLayout, 1, 0);
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Padding = new Padding(24, 22, 24, 20);

        studyArea.ColumnCount = 1;
        studyArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        studyArea.Controls.Add(cardPanel, 0, 0);
        studyArea.Controls.Add(actionPanel, 0, 1);
        studyArea.Dock = DockStyle.Fill;
        studyArea.Margin = new Padding(0, 0, 16, 0);
        studyArea.RowCount = 2;
        studyArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        studyArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));

        cardPanel.BackColor = Color.White;
        cardPanel.Controls.Add(cardLayout);
        cardPanel.Dock = DockStyle.Fill;
        cardPanel.Margin = new Padding(0);
        cardPanel.Padding = new Padding(24, 16, 24, 18);

        cardLayout.ColumnCount = 1;
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cardLayout.Controls.Add(categoryLabel, 0, 1);
        cardLayout.Controls.Add(wordLabel, 0, 2);
        cardLayout.Controls.Add(pronunciationRow, 0, 3);
        cardLayout.Controls.Add(answerPanel, 0, 4);
        cardLayout.Dock = DockStyle.Fill;
        cardLayout.RowCount = 5;
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));

        categoryLabel.Anchor = AnchorStyles.None;
        categoryLabel.AutoSize = true;
        categoryLabel.BackColor = StudyTheme.SoftTeal;
        categoryLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        categoryLabel.ForeColor = StudyTheme.DarkTeal;
        categoryLabel.Padding = new Padding(10, 4, 10, 4);
        categoryLabel.Text = "TỪ VỰNG";

        wordLabel.Dock = DockStyle.Fill;
        wordLabel.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
        wordLabel.ForeColor = StudyTheme.Ink;
        wordLabel.Text = "make a decision";
        wordLabel.TextAlign = ContentAlignment.MiddleCenter;
        wordLabel.UseMnemonic = false;

        pronunciationRow.Anchor = AnchorStyles.None;
        pronunciationRow.AutoSize = true;
        pronunciationRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pronunciationRow.WrapContents = false;
        pronunciationRow.Controls.Add(pronunciationLabel);
        pronunciationRow.Controls.Add(speakButton);
        pronunciationRow.Margin = new Padding(0);

        pronunciationLabel.Anchor = AnchorStyles.Left;
        pronunciationLabel.AutoSize = true;
        pronunciationLabel.Font = new Font("Segoe UI", 12F);
        pronunciationLabel.ForeColor = StudyTheme.Slate;
        pronunciationLabel.Margin = new Padding(0, 0, 8, 0);
        pronunciationLabel.UseMnemonic = false;

        speakButton.AccessibleName = "Phát âm";
        speakButton.Anchor = AnchorStyles.Left;
        speakButton.BackColor = StudyTheme.SoftTeal;
        speakButton.BorderVisible = false;
        speakButton.CornerRadius = 17;
        speakButton.IconName = "sound";
        speakButton.IconSize = 19;
        speakButton.Margin = new Padding(0);
        speakButton.Name = "speakButton";
        speakButton.Size = new Size(34, 34);
        speakButton.Click += speakButton_Click;

        answerPanel.Controls.Add(answerTextBox);
        answerPanel.Dock = DockStyle.Fill;
        answerPanel.Margin = new Padding(0);
        answerPanel.Visible = false;

        answerTextBox.AccessibleName = "Đáp án";
        answerTextBox.BackColor = Color.White;
        answerTextBox.BorderStyle = BorderStyle.None;
        answerTextBox.DetectUrls = false;
        answerTextBox.Dock = DockStyle.Fill;
        answerTextBox.ReadOnly = true;
        answerTextBox.ScrollBars = RichTextBoxScrollBars.Vertical;

        actionPanel.Controls.Add(ratingPromptLabel);
        actionPanel.Controls.Add(ratingLayout);
        actionPanel.Controls.Add(actionLayout);
        actionPanel.Dock = DockStyle.Fill;
        actionPanel.Margin = new Padding(0, 10, 0, 0);

        actionLayout.ColumnCount = 1;
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        actionLayout.Controls.Add(flipButton, 0, 0);
        actionLayout.Dock = DockStyle.Fill;
        actionLayout.RowCount = 1;
        actionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        flipButton.AccessibleDescription = "Phím tắt Space";
        flipButton.Anchor = AnchorStyles.None;
        flipButton.BackColor = StudyTheme.Teal;
        flipButton.BorderVisible = false;
        flipButton.CornerRadius = 12;
        flipButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        flipButton.ForeColor = Color.White;
        flipButton.KeyBadge = "Space";
        flipButton.Name = "flipButton";
        flipButton.Size = new Size(208, 52);
        flipButton.Text = "Lật thẻ";
        flipButton.Click += flipButton_Click;

        ratingPromptLabel.Dock = DockStyle.Fill;
        ratingPromptLabel.ForeColor = StudyTheme.Slate;
        ratingPromptLabel.TextAlign = ContentAlignment.MiddleCenter;
        ratingPromptLabel.Visible = false;

        ratingLayout.ColumnCount = 4;
        ratingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        ratingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        ratingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        ratingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        ratingLayout.Controls.Add(againButton, 0, 0);
        ratingLayout.Controls.Add(hardButton, 1, 0);
        ratingLayout.Controls.Add(goodButton, 2, 0);
        ratingLayout.Controls.Add(easyButton, 3, 0);
        ratingLayout.Dock = DockStyle.Fill;
        ratingLayout.Visible = false;

        ConfigureRatingButton(againButton, "Quên", "vào sổ lỗi", StudyTheme.DarkWarning, StudyTheme.SoftWarning, 1);
        ConfigureRatingButton(hardButton, "Khó", "vào sổ lỗi", StudyTheme.DarkGold, StudyTheme.SoftGold, 2);
        ConfigureRatingButton(goodButton, "Nhớ", "bỏ khỏi sổ lỗi", StudyTheme.DarkTeal, StudyTheme.SoftTeal, 3);
        ConfigureRatingButton(easyButton, "Dễ", "bỏ khỏi sổ lỗi", StudyTheme.Blue, StudyTheme.SoftBlue, 4);

        sideLayout.ColumnCount = 1;
        sideLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sideLayout.Controls.Add(sessionPanel, 0, 0);
        sideLayout.Dock = DockStyle.Fill;
        sideLayout.Margin = new Padding(0);
        sideLayout.RowCount = 2;
        sideLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
        sideLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        sessionPanel.BackColor = Color.White;
        sessionPanel.Controls.Add(sessionLayout);
        sessionPanel.Dock = DockStyle.Fill;
        sessionPanel.Margin = new Padding(0);
        sessionPanel.Padding = new Padding(16, 14, 16, 14);

        sessionLayout.ColumnCount = 2;
        sessionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        sessionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        sessionLayout.Controls.Add(sessionTitleLabel, 0, 0);
        sessionLayout.SetColumnSpan(sessionTitleLabel, 2);
        sessionLayout.Controls.Add(reviewedNameLabel, 0, 1);
        sessionLayout.Controls.Add(reviewedValueLabel, 1, 1);
        sessionLayout.Controls.Add(rememberedNameLabel, 0, 2);
        sessionLayout.Controls.Add(rememberedValueLabel, 1, 2);
        sessionLayout.Controls.Add(mistakeNameLabel, 0, 3);
        sessionLayout.Controls.Add(mistakeValueLabel, 1, 3);
        sessionLayout.Dock = DockStyle.Fill;
        sessionLayout.RowCount = 4;
        sessionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        sessionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        sessionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        sessionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));

        sessionTitleLabel.Dock = DockStyle.Fill;
        sessionTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        sessionTitleLabel.ForeColor = StudyTheme.Ink;
        sessionTitleLabel.Text = "Phiên học này";
        reviewedNameLabel.Text = "Đã học";
        rememberedNameLabel.Text = "Nhớ tốt";
        mistakeNameLabel.Text = "Vào sổ lỗi";
        reviewedValueLabel.Text = "0";
        reviewedValueLabel.ForeColor = StudyTheme.Ink;
        rememberedValueLabel.Text = "0";
        rememberedValueLabel.ForeColor = StudyTheme.Teal;
        mistakeValueLabel.Text = "0";
        mistakeValueLabel.ForeColor = StudyTheme.Warning;

        foreach (var label in new[] { reviewedNameLabel, rememberedNameLabel, mistakeNameLabel })
        {
            label.Dock = DockStyle.Fill;
            label.ForeColor = StudyTheme.Slate;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }
        foreach (var label in new[] { reviewedValueLabel, rememberedValueLabel, mistakeValueLabel })
        {
            label.Dock = DockStyle.Fill;
            label.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label.TextAlign = ContentAlignment.MiddleRight;
        }

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudyTheme.Canvas;
        Controls.Add(contentLayout);
        Controls.Add(topPanel);
        Name = "StudyScreen";
        Size = new Size(900, 640);
        topPanel.ResumeLayout(false);
        progressLayout.ResumeLayout(false);
        contentLayout.ResumeLayout(false);
        studyArea.ResumeLayout(false);
        cardPanel.ResumeLayout(false);
        cardLayout.ResumeLayout(false);
        cardLayout.PerformLayout();
        pronunciationRow.ResumeLayout(false);
        pronunciationRow.PerformLayout();
        answerPanel.ResumeLayout(false);
        actionPanel.ResumeLayout(false);
        actionLayout.ResumeLayout(false);
        ratingLayout.ResumeLayout(false);
        sideLayout.ResumeLayout(false);
        sessionPanel.ResumeLayout(false);
        sessionLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    private void ConfigureRatingButton(StudyButton button, string text, string detail, Color color, Color background, int rating)
    {
        button.Dock = DockStyle.Fill;
        button.Margin = new Padding(5, 4, 5, 4);
        button.Text = text;
        button.Detail = detail;
        button.AccessibleDescription = $"Phím tắt {rating}, {detail}";
        button.BackColor = background;
        button.BorderVisible = false;
        button.CornerRadius = 12;
        button.KeyBadge = rating.ToString();
        button.ForeColor = color;
        button.Tag = rating;
        button.Click += ratingButton_Click;
    }

    #endregion

    private TableLayoutPanel topPanel;
    private TableLayoutPanel progressLayout;
    private StudyButton finishButton;
    private Label remainingLabel;
    private ProgressBar progressBar;
    private Label roundLabel;
    private ComboBox folderComboBox;
    private Label studyingLabel;
    private TableLayoutPanel contentLayout;
    private TableLayoutPanel studyArea;
    private CardPanel cardPanel;
    private TableLayoutPanel cardLayout;
    private Label categoryLabel;
    private FlowLayoutPanel pronunciationRow;
    private Label wordLabel;
    private StudyButton speakButton;
    private Label pronunciationLabel;
    private Panel answerPanel;
    private RichTextBox answerTextBox;
    private Panel actionPanel;
    private TableLayoutPanel actionLayout;
    private StudyButton flipButton;
    private Label ratingPromptLabel;
    private TableLayoutPanel ratingLayout;
    private StudyButton againButton;
    private StudyButton hardButton;
    private StudyButton goodButton;
    private StudyButton easyButton;
    private TableLayoutPanel sideLayout;
    private CardPanel sessionPanel;
    private TableLayoutPanel sessionLayout;
    private Label sessionTitleLabel;
    private Label reviewedNameLabel;
    private Label reviewedValueLabel;
    private Label rememberedNameLabel;
    private Label rememberedValueLabel;
    private Label mistakeNameLabel;
    private Label mistakeValueLabel;
    private ToolTip speakToolTip;
}
