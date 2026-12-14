namespace FlashcardsApp;

partial class TypeAnswerScreen
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        topPanel = new TableLayoutPanel();
        folderComboBox = new ComboBox();
        progressLayout = new TableLayoutPanel();
        finishButton = new StudyButton();
        answerPanel = new InputPanel();
        sourceLabel = new Label();
        progressLabel = new Label();
        scoreLabel = new Label();
        progressBar = new ProgressBar();
        contentLayout = new TableLayoutPanel();
        practicePanel = new CardPanel();
        promptLabel = new Label();
        meaningLabel = new Label();
        translationLabel = new Label();
        answerTextBox = new TextBox();
        checkButton = new StudyButton();
        hintButton = new StudyButton();
        hintLabel = new Label();
        resultPanel = new CardPanel();
        resultTitleLabel = new Label();
        resultDetailLabel = new Label();
        nextButton = new StudyButton();
        topPanel.SuspendLayout();
        contentLayout.SuspendLayout();
        practicePanel.SuspendLayout();
        resultPanel.SuspendLayout();
        SuspendLayout();
        //
        // topPanel
        //
        topPanel.BackColor = Color.White;
        topPanel.ColumnCount = 3;
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 194F));
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
        topPanel.Controls.Add(sourceLabel, 0, 0);
        topPanel.Controls.Add(folderComboBox, 0, 1);
        topPanel.Controls.Add(progressLayout, 1, 0);
        topPanel.Controls.Add(finishButton, 2, 0);
        topPanel.SetRowSpan(progressLayout, 2);
        topPanel.SetRowSpan(finishButton, 2);
        topPanel.Dock = DockStyle.Top;
        topPanel.Location = new Point(0, 0);
        topPanel.Name = "topPanel";
        topPanel.Padding = new Padding(24, 9, 24, 9);
        topPanel.RowCount = 2;
        topPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        topPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        topPanel.Size = new Size(1040, 74);
        topPanel.TabIndex = 1;
        //
        // sourceLabel
        //
        sourceLabel.Dock = DockStyle.Fill;
        sourceLabel.ForeColor = StudyTheme.Muted;
        sourceLabel.Margin = new Padding(0);
        sourceLabel.Name = "sourceLabel";
        sourceLabel.TabIndex = 0;
        sourceLabel.Text = "Đang luyện";
        sourceLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // folderComboBox
        //
        folderComboBox.AccessibleName = "Thư mục để luyện";
        folderComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        folderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        folderComboBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        folderComboBox.Margin = new Padding(0, 0, 16, 0);
        folderComboBox.Name = "folderComboBox";
        folderComboBox.TabIndex = 1;
        folderComboBox.SelectionChangeCommitted += folderComboBox_SelectionChangeCommitted;
        //
        // progressLayout
        //
        progressLayout.ColumnCount = 2;
        progressLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        progressLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        progressLayout.Controls.Add(progressLabel, 0, 0);
        progressLayout.Controls.Add(scoreLabel, 1, 0);
        progressLayout.Controls.Add(progressBar, 0, 1);
        progressLayout.SetColumnSpan(progressBar, 2);
        progressLayout.Dock = DockStyle.Fill;
        progressLayout.Margin = new Padding(0, 0, 4, 0);
        progressLayout.Name = "progressLayout";
        progressLayout.Padding = new Padding(0, 4, 0, 0);
        progressLayout.RowCount = 2;
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        progressLayout.TabIndex = 2;
        //
        // progressLabel
        //
        progressLabel.Dock = DockStyle.Fill;
        progressLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        progressLabel.ForeColor = StudyTheme.Ink;
        progressLabel.Margin = new Padding(0);
        progressLabel.Name = "progressLabel";
        progressLabel.TabIndex = 0;
        progressLabel.Text = "Từ 1/5";
        progressLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // scoreLabel
        //
        scoreLabel.Dock = DockStyle.Fill;
        scoreLabel.ForeColor = StudyTheme.Slate;
        scoreLabel.Margin = new Padding(0);
        scoreLabel.Name = "scoreLabel";
        scoreLabel.TabIndex = 1;
        scoreLabel.Text = "Đúng 0 · Sai 0";
        scoreLabel.TextAlign = ContentAlignment.MiddleRight;
        //
        // progressBar
        //
        progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        progressBar.Height = 8;
        progressBar.Margin = new Padding(0, 4, 0, 0);
        progressBar.Name = "progressBar";
        progressBar.Style = ProgressBarStyle.Continuous;
        progressBar.TabIndex = 2;
        progressBar.Value = 1;
        //
        // finishButton
        //
        finishButton.Anchor = AnchorStyles.Right;
        finishButton.Font = new Font("Segoe UI", 10F);
        finishButton.Margin = new Padding(12, 0, 0, 0);
        finishButton.Name = "finishButton";
        finishButton.Size = new Size(116, 42);
        finishButton.TabIndex = 3;
        finishButton.Text = "Kết thúc";
        finishButton.Click += finishButton_Click;
        //
        // contentLayout
        //
        contentLayout.BackColor = StudyTheme.Canvas;
        contentLayout.ColumnCount = 3;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 790F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        contentLayout.Controls.Add(practicePanel, 1, 0);
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Location = new Point(0, 74);
        contentLayout.Name = "contentLayout";
        contentLayout.Padding = new Padding(24, 22, 24, 20);
        contentLayout.RowCount = 2;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 422F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Size = new Size(1040, 646);
        contentLayout.TabIndex = 0;
        //
        // practicePanel
        //
        practicePanel.AutoScroll = true;
        practicePanel.BackColor = Color.White;
        practicePanel.Controls.Add(promptLabel);
        practicePanel.Controls.Add(meaningLabel);
        practicePanel.Controls.Add(translationLabel);
        practicePanel.Controls.Add(answerPanel);
        practicePanel.Controls.Add(checkButton);
        practicePanel.Controls.Add(hintButton);
        practicePanel.Controls.Add(hintLabel);
        practicePanel.Controls.Add(resultPanel);
        practicePanel.Controls.Add(nextButton);
        practicePanel.Dock = DockStyle.Fill;
        practicePanel.Location = new Point(125, 22);
        practicePanel.Margin = new Padding(0);
        practicePanel.Name = "practicePanel";
        practicePanel.Padding = new Padding(42, 30, 42, 28);
        practicePanel.Size = new Size(790, 422);
        practicePanel.TabIndex = 0;
        //
        // promptLabel
        //
        promptLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        promptLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        promptLabel.ForeColor = StudyTheme.Teal;
        promptLabel.Location = new Point(42, 34);
        promptLabel.Name = "promptLabel";
        promptLabel.Size = new Size(706, 22);
        promptLabel.TabIndex = 0;
        promptLabel.Text = "GÕ TỪ TIẾNG ANH CÓ NGHĨA LÀ";
        promptLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // meaningLabel
        //
        meaningLabel.UseMnemonic = false;
        meaningLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        meaningLabel.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
        meaningLabel.ForeColor = StudyTheme.Ink;
        meaningLabel.Location = new Point(42, 66);
        meaningLabel.Name = "meaningLabel";
        meaningLabel.Size = new Size(706, 66);
        meaningLabel.TabIndex = 1;
        meaningLabel.Text = "tò mò, ham tìm hiểu";
        meaningLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // translationLabel
        //
        translationLabel.UseMnemonic = false;
        translationLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        translationLabel.AutoEllipsis = true;
        translationLabel.Font = new Font("Segoe UI", 10.5F);
        translationLabel.ForeColor = StudyTheme.Slate;
        translationLabel.Location = new Point(62, 132);
        translationLabel.Name = "translationLabel";
        translationLabel.Size = new Size(666, 28);
        translationLabel.TabIndex = 2;
        translationLabel.Text = "Cô ấy tò mò về thế giới.";
        translationLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // answerPanel
        //
        answerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        answerPanel.BackColor = Color.White;
        answerPanel.Controls.Add(answerTextBox);
        answerPanel.Location = new Point(42, 184);
        answerPanel.Name = "answerPanel";
        answerPanel.Size = new Size(706, 52);
        answerPanel.TabIndex = 4;
        //
        // answerTextBox
        //
        answerTextBox.AccessibleName = "Đáp án của bạn";
        answerTextBox.BackColor = Color.White;
        answerTextBox.BorderStyle = BorderStyle.None;
        answerTextBox.Font = new Font("Segoe UI", 15F);
        answerTextBox.MaxLength = 100;
        answerTextBox.Name = "answerTextBox";
        answerTextBox.PlaceholderText = "Gõ từ tiếng Anh";
        answerTextBox.TabIndex = 0;
        answerTextBox.KeyDown += answerTextBox_KeyDown;
        //
        // checkButton
        //
        checkButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        checkButton.BackColor = StudyTheme.Teal;
        checkButton.BorderVisible = false;
        checkButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        checkButton.ForeColor = Color.White;
        checkButton.KeyBadge = "Enter";
        checkButton.Location = new Point(558, 250);
        checkButton.Name = "checkButton";
        checkButton.Size = new Size(190, 46);
        checkButton.TabIndex = 5;
        checkButton.Text = "Kiểm tra";
        checkButton.Click += checkButton_Click;
        //
        // hintButton
        //
        hintButton.BackColor = Color.White;
        hintButton.Font = new Font("Segoe UI", 10F);
        hintButton.ForeColor = StudyTheme.Slate;
        hintButton.Location = new Point(42, 250);
        hintButton.Name = "hintButton";
        hintButton.Size = new Size(170, 46);
        hintButton.TabIndex = 7;
        hintButton.Text = "Gợi ý chữ cái đầu";
        hintButton.Click += hintButton_Click;
        //
        // hintLabel
        //
        hintLabel.Font = new Font("Consolas", 12F, FontStyle.Bold);
        hintLabel.ForeColor = StudyTheme.Teal;
        hintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        hintLabel.AutoEllipsis = true;
        hintLabel.Location = new Point(224, 250);
        hintLabel.Name = "hintLabel";
        hintLabel.Size = new Size(322, 46);
        hintLabel.TabIndex = 7;
        hintLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // resultPanel
        //
        resultPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        resultPanel.BackColor = StudyTheme.SoftTeal;
        resultPanel.BorderVisible = false;
        resultPanel.Controls.Add(resultTitleLabel);
        resultPanel.Controls.Add(resultDetailLabel);
        resultPanel.Location = new Point(42, 314);
        resultPanel.Name = "resultPanel";
        resultPanel.Size = new Size(706, 78);
        resultPanel.TabIndex = 8;
        resultPanel.Visible = false;
        //
        // resultTitleLabel
        //
        resultTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        resultTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        resultTitleLabel.ForeColor = StudyTheme.Teal;
        resultTitleLabel.Location = new Point(18, 10);
        resultTitleLabel.Name = "resultTitleLabel";
        resultTitleLabel.Size = new Size(670, 28);
        resultTitleLabel.TabIndex = 0;
        resultTitleLabel.Text = "✓ Đúng";
        //
        // resultDetailLabel
        //
        resultDetailLabel.UseMnemonic = false;
        resultDetailLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        resultDetailLabel.AutoEllipsis = true;
        resultDetailLabel.Font = new Font("Segoe UI", 10F);
        resultDetailLabel.ForeColor = StudyTheme.DarkTeal;
        resultDetailLabel.Location = new Point(18, 37);
        resultDetailLabel.Name = "resultDetailLabel";
        resultDetailLabel.Size = new Size(670, 33);
        resultDetailLabel.TabIndex = 1;
        resultDetailLabel.Text = "curious · từ này đã được ghi nhận là Nhớ.";
        //
        // nextButton
        //
        nextButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        nextButton.BackColor = StudyTheme.Teal;
        nextButton.BorderVisible = false;
        nextButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        nextButton.ForeColor = Color.White;
        nextButton.KeyBadge = "Enter";
        nextButton.Location = new Point(558, 250);
        nextButton.Name = "nextButton";
        nextButton.Size = new Size(190, 46);
        nextButton.TabIndex = 6;
        nextButton.Text = "Từ tiếp theo";
        nextButton.Visible = false;
        nextButton.Click += nextButton_Click;
        //
        // TypeAnswerScreen
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudyTheme.Canvas;
        Controls.Add(contentLayout);
        Controls.Add(topPanel);
        Name = "TypeAnswerScreen";
        Size = new Size(1040, 720);
        topPanel.ResumeLayout(false);
        contentLayout.ResumeLayout(false);
        practicePanel.ResumeLayout(false);
        practicePanel.PerformLayout();
        resultPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel topPanel;
    private ComboBox folderComboBox;
    private TableLayoutPanel progressLayout;
    private StudyButton finishButton;
    private InputPanel answerPanel;
    private Label sourceLabel;
    private Label progressLabel;
    private Label scoreLabel;
    private ProgressBar progressBar;
    private TableLayoutPanel contentLayout;
    private CardPanel practicePanel;
    private Label promptLabel;
    private Label meaningLabel;
    private Label translationLabel;
    private TextBox answerTextBox;
    private StudyButton checkButton;
    private StudyButton hintButton;
    private Label hintLabel;
    private CardPanel resultPanel;
    private Label resultTitleLabel;
    private Label resultDetailLabel;
    private StudyButton nextButton;
}
