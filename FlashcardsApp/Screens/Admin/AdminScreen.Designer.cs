namespace FlashcardsApp;

partial class AdminScreen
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
        screenLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        titleLabel = new Label();
        tabsLayout = new FlowLayoutPanel();
        courseButton = new StudyButton();
        seasonButton = new StudyButton();
        challengeButton = new StudyButton();
        usersButton = new StudyButton();
        tabContentPanel = new Panel();
        screenLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        tabsLayout.SuspendLayout();
        SuspendLayout();

        screenLayout.Name = "screenLayout";
        screenLayout.ColumnCount = 1;
        screenLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        screenLayout.RowCount = 2;
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        screenLayout.Dock = DockStyle.Fill;
        screenLayout.Padding = new Padding(24, 16, 24, 24);
        screenLayout.Controls.Add(headerLayout, 0, 0);
        screenLayout.Controls.Add(tabContentPanel, 0, 1);

        headerLayout.Name = "headerLayout";
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = new Padding(0, 0, 0, 12);
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(tabsLayout, 1, 0);

        titleLabel.Name = "titleLabel";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        titleLabel.ForeColor = StudyTheme.Ink;
        titleLabel.Text = "Quản trị";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;

        tabsLayout.Name = "tabsLayout";
        tabsLayout.Anchor = AnchorStyles.Right;
        tabsLayout.AutoSize = true;
        tabsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tabsLayout.Margin = new Padding(0);
        tabsLayout.WrapContents = false;
        tabsLayout.Controls.AddRange(new Control[] { courseButton, seasonButton, challengeButton, usersButton });

        courseButton.Name = "courseButton";
        courseButton.Text = "Khóa học";
        courseButton.Font = new Font("Segoe UI", 9F);
        courseButton.Size = new Size(112, 36);
        courseButton.Margin = new Padding(4, 0, 0, 0);
        courseButton.Click += courseButton_Click;

        seasonButton.Name = "seasonButton";
        seasonButton.Text = "Theo mùa";
        seasonButton.Font = new Font("Segoe UI", 9F);
        seasonButton.Size = new Size(112, 36);
        seasonButton.Margin = new Padding(4, 0, 0, 0);
        seasonButton.Click += seasonButton_Click;

        challengeButton.Name = "challengeButton";
        challengeButton.Text = "Thử thách";
        challengeButton.Font = new Font("Segoe UI", 9F);
        challengeButton.Size = new Size(112, 36);
        challengeButton.Margin = new Padding(4, 0, 0, 0);
        challengeButton.Click += challengeButton_Click;

        usersButton.Name = "usersButton";
        usersButton.Text = "Người dùng";
        usersButton.Font = new Font("Segoe UI", 9F);
        usersButton.Size = new Size(112, 36);
        usersButton.Margin = new Padding(4, 0, 0, 0);
        usersButton.Click += usersButton_Click;

        tabContentPanel.Dock = DockStyle.Fill;
        tabContentPanel.Margin = new Padding(0);
        tabContentPanel.Name = "tabContentPanel";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudyTheme.Canvas;
        Controls.Add(screenLayout);
        Name = "AdminScreen";
        Size = new Size(1040, 800);
        tabsLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        screenLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel screenLayout;
    private TableLayoutPanel headerLayout;
    private Label titleLabel;
    private FlowLayoutPanel tabsLayout;
    private StudyButton courseButton;
    private StudyButton seasonButton;
    private StudyButton challengeButton;
    private StudyButton usersButton;
    private Panel tabContentPanel;
}
