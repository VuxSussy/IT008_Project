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
        courseButton = new Button();
        seasonButton = new Button();
        challengeButton = new Button();
        usersButton = new Button();
        tabContentPanel = new Panel();
        screenLayout.SuspendLayout();
        headerLayout.SuspendLayout();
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
        headerLayout.ColumnCount = 5;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));

        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = new Padding(0, 0, 0, 12);
        headerLayout.Controls.Add(titleLabel, 0, 0);

        titleLabel.Name = "titleLabel";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        titleLabel.ForeColor = StudyTheme.Ink;
        titleLabel.Text = "Quản trị";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;


        courseButton.Name = "courseButton";
        courseButton.Text = "Khóa học";
        courseButton.Font = new Font("Segoe UI", 9F);
        courseButton.BackColor = Color.White;
        courseButton.FlatStyle = FlatStyle.Flat;
        courseButton.FlatAppearance.BorderColor = StudyTheme.Line;
        courseButton.ForeColor = StudyTheme.Ink;
        courseButton.UseVisualStyleBackColor = false;
        courseButton.Dock = DockStyle.Fill;
        courseButton.Margin = new Padding(4, 6, 0, 6);
        headerLayout.Controls.Add(courseButton, 1, 0);
        courseButton.Click += courseButton_Click;

        seasonButton.Name = "seasonButton";
        seasonButton.Text = "Theo mùa";
        seasonButton.Font = new Font("Segoe UI", 9F);
        seasonButton.BackColor = Color.White;
        seasonButton.FlatStyle = FlatStyle.Flat;
        seasonButton.FlatAppearance.BorderColor = StudyTheme.Line;
        seasonButton.ForeColor = StudyTheme.Ink;
        seasonButton.UseVisualStyleBackColor = false;
        seasonButton.Dock = DockStyle.Fill;
        seasonButton.Margin = new Padding(4, 6, 0, 6);
        headerLayout.Controls.Add(seasonButton, 2, 0);
        seasonButton.Click += seasonButton_Click;

        challengeButton.Name = "challengeButton";
        challengeButton.Text = "Thử thách";
        challengeButton.Font = new Font("Segoe UI", 9F);
        challengeButton.BackColor = Color.White;
        challengeButton.FlatStyle = FlatStyle.Flat;
        challengeButton.FlatAppearance.BorderColor = StudyTheme.Line;
        challengeButton.ForeColor = StudyTheme.Ink;
        challengeButton.UseVisualStyleBackColor = false;
        challengeButton.Dock = DockStyle.Fill;
        challengeButton.Margin = new Padding(4, 6, 0, 6);
        headerLayout.Controls.Add(challengeButton, 3, 0);
        challengeButton.Click += challengeButton_Click;

        usersButton.Name = "usersButton";
        usersButton.Text = "Người dùng";
        usersButton.Font = new Font("Segoe UI", 9F);
        usersButton.BackColor = Color.White;
        usersButton.FlatStyle = FlatStyle.Flat;
        usersButton.FlatAppearance.BorderColor = StudyTheme.Line;
        usersButton.ForeColor = StudyTheme.Ink;
        usersButton.UseVisualStyleBackColor = false;
        usersButton.Dock = DockStyle.Fill;
        usersButton.Margin = new Padding(4, 6, 0, 6);
        headerLayout.Controls.Add(usersButton, 4, 0);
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
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        screenLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel screenLayout;
    private TableLayoutPanel headerLayout;
    private Label titleLabel;
    private Button courseButton;
    private Button seasonButton;
    private Button challengeButton;
    private Button usersButton;
    private Panel tabContentPanel;
}
