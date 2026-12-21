namespace FlashcardsApp;

partial class MatchScreen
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
        topPanel = new TableLayoutPanel();
        titleLabel = new Label();
        folderLabel = new Label();
        statsLayout = new FlowLayoutPanel();
        timeLabel = new Label();
        matchedLabel = new Label();
        wrongCountLabel = new Label();
        restartButton = new Button();
        instructionLabel = new Label();
        columnsLayout = new TableLayoutPanel();
        wordSection = new TableLayoutPanel();
        meaningSection = new TableLayoutPanel();
        wordTitleLabel = new Label();
        meaningTitleLabel = new Label();
        wordTable = new TableLayoutPanel();
        meaningTable = new TableLayoutPanel();
        matchTimer = new System.Windows.Forms.Timer(components);
        topPanel.SuspendLayout();
        statsLayout.SuspendLayout();
        columnsLayout.SuspendLayout();
        wordSection.SuspendLayout();
        meaningSection.SuspendLayout();
        SuspendLayout();

        topPanel.BackColor = Color.White;
        topPanel.ColumnCount = 2;
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 460F));
        topPanel.Controls.Add(titleLabel, 0, 0);
        topPanel.Controls.Add(folderLabel, 0, 1);
        topPanel.Controls.Add(statsLayout, 1, 0);
        topPanel.SetRowSpan(statsLayout, 2);
        topPanel.Dock = DockStyle.Top;
        topPanel.Height = 76;
        topPanel.Padding = new Padding(28, 10, 24, 10);
        topPanel.RowCount = 2;
        topPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        topPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 10F);
        titleLabel.ForeColor = StudyTheme.Slate;
        titleLabel.Text = "Ghép cặp · 6 từ ngẫu nhiên";
        titleLabel.TextAlign = ContentAlignment.BottomLeft;
        folderLabel.Dock = DockStyle.Fill;
        folderLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        folderLabel.ForeColor = StudyTheme.Ink;
        folderLabel.Text = "Từ trong bộ thẻ của bạn";
        folderLabel.TextAlign = ContentAlignment.TopLeft;

        statsLayout.Controls.Add(timeLabel);
        statsLayout.Controls.Add(matchedLabel);
        statsLayout.Controls.Add(wrongCountLabel);
        statsLayout.Controls.Add(restartButton);
        statsLayout.Dock = DockStyle.Fill;
        statsLayout.FlowDirection = FlowDirection.LeftToRight;
        statsLayout.WrapContents = false;
        statsLayout.Margin = new Padding(0);
        statsLayout.Padding = new Padding(0, 5, 0, 0);

        ConfigureStat(timeLabel, "Thời gian 00:00", 132);
        ConfigureStat(matchedLabel, "Đã ghép 0/6", 94);
        ConfigureStat(wrongCountLabel, "Ghép nhầm 0", 94);
        wrongCountLabel.ForeColor = StudyTheme.Warning;
        restartButton.Anchor = AnchorStyles.Right;
        restartButton.BackColor = Color.White;
        restartButton.FlatStyle = FlatStyle.Flat;
        restartButton.FlatAppearance.BorderColor = StudyTheme.Line;
        restartButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        restartButton.Name = "restartButton";
        restartButton.Size = new Size(104, 42);
        restartButton.Text = "Chơi lại";
        restartButton.Click += restartButton_Click;

        instructionLabel.Dock = DockStyle.Top;
        instructionLabel.Font = new Font("Segoe UI", 11F);
        instructionLabel.ForeColor = StudyTheme.Slate;
        instructionLabel.Height = 70;
        instructionLabel.Name = "instructionLabel";
        instructionLabel.Text = "Bấm một từ tiếng Anh, rồi bấm nghĩa đúng của nó. Ghép hết 6 cặp để xem thời gian.";
        instructionLabel.TextAlign = ContentAlignment.MiddleCenter;

        columnsLayout.ColumnCount = 2;
        columnsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        columnsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        columnsLayout.Controls.Add(wordSection, 0, 0);
        columnsLayout.Controls.Add(meaningSection, 1, 0);
        columnsLayout.Dock = DockStyle.Fill;
        columnsLayout.Padding = new Padding(48, 0, 48, 24);
        columnsLayout.RowCount = 1;
        columnsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        ConfigureSection(wordSection, wordTitleLabel, wordTable, "TỪ TIẾNG ANH");
        ConfigureSection(meaningSection, meaningTitleLabel, meaningTable, "NGHĨA");
        wordSection.Margin = new Padding(0, 0, 20, 0);
        meaningSection.Margin = new Padding(20, 0, 0, 0);
        matchTimer.Interval = 1000;
        matchTimer.Tick += MatchTimer_Tick;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudyTheme.Canvas;
        Controls.Add(columnsLayout);
        Controls.Add(instructionLabel);
        Controls.Add(topPanel);
        Name = "MatchScreen";
        Size = new Size(1040, 800);
        topPanel.ResumeLayout(false);
        statsLayout.ResumeLayout(false);
        columnsLayout.ResumeLayout(false);
        wordSection.ResumeLayout(false);
        meaningSection.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void ConfigureStat(Label label, string text, int width)
    {
        label.AutoSize = false;
        label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        label.ForeColor = StudyTheme.Ink;
        label.Margin = new Padding(0, 0, 10, 0);
        label.Name = text.StartsWith("Thời gian") ? "timeLabel" : text.StartsWith("Đã ghép") ? "matchedLabel" : "wrongCountLabel";
        label.Size = new Size(width, 40);
        label.Text = text;
        label.TextAlign = ContentAlignment.MiddleCenter;
    }

    private static void ConfigureSection(TableLayoutPanel section, Label title, TableLayoutPanel table, string heading)
    {
        section.ColumnCount = 1;
        section.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        section.Controls.Add(title, 0, 0);
        section.Controls.Add(table, 0, 1);
        section.Dock = DockStyle.Fill;
        section.RowCount = 2;
        section.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        section.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        title.Dock = DockStyle.Fill;
        title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        title.ForeColor = StudyTheme.Slate;
        title.Text = heading;
        title.TextAlign = ContentAlignment.MiddleLeft;
        table.ColumnCount = 1;
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        table.Dock = DockStyle.Fill;
        table.Margin = new Padding(0);
        table.RowCount = 6;
        for (var i = 0; i < 6; i++) table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 6F));
    }

    #endregion

    private TableLayoutPanel topPanel;
    private Label titleLabel;
    private Label folderLabel;
    private FlowLayoutPanel statsLayout;
    private Label timeLabel;
    private Label matchedLabel;
    private Label wrongCountLabel;
    private Button restartButton;
    private Label instructionLabel;
    private TableLayoutPanel columnsLayout;
    private TableLayoutPanel wordSection;
    private TableLayoutPanel meaningSection;
    private Label wordTitleLabel;
    private Label meaningTitleLabel;
    private TableLayoutPanel wordTable;
    private TableLayoutPanel meaningTable;
    private System.Windows.Forms.Timer matchTimer;
}
