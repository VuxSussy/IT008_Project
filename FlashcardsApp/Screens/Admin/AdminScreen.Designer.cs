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
        usersButton = new StudyButton();
        titleLabel = new Label();
        courseButton = new StudyButton();
        challengeButton = new StudyButton();
        seasonButton = new StudyButton();
        tabHelpLabel = new Label();
        tabContentPanel = new Panel();
        screenLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        SuspendLayout();
        // 
        // screenLayout
        // 
        screenLayout.ColumnCount = 1;
        screenLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        screenLayout.Controls.Add(headerLayout, 0, 0);
        screenLayout.Controls.Add(tabHelpLabel, 0, 1);
        screenLayout.Controls.Add(tabContentPanel, 0, 2);
        screenLayout.Dock = DockStyle.Fill;
        screenLayout.Location = new Point(0, 0);
        screenLayout.Name = "screenLayout";
        screenLayout.Padding = new Padding(24, 16, 24, 24);
        screenLayout.RowCount = 3;
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        screenLayout.Size = new Size(1040, 800);
        screenLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.ColumnCount = 5;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
        headerLayout.Controls.Add(usersButton, 4, 0);
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(courseButton, 1, 0);
        headerLayout.Controls.Add(challengeButton, 3, 0);
        headerLayout.Controls.Add(seasonButton, 2, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Location = new Point(24, 16);
        headerLayout.Margin = new Padding(0, 0, 0, 12);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Size = new Size(992, 48);
        headerLayout.TabIndex = 0;
        // 
        // usersButton
        // 
        usersButton.BackColor = Color.White;
        usersButton.CornerRadius = 15;
        usersButton.Dock = DockStyle.Fill;
        usersButton.FlatAppearance.BorderSize = 0;
        usersButton.FlatStyle = FlatStyle.Flat;
        usersButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        usersButton.ForeColor = Color.FromArgb(15, 23, 42);
        usersButton.Location = new Point(865, 3);
        usersButton.Name = "usersButton";
        usersButton.Size = new Size(124, 42);
        usersButton.TabIndex = 3;
        usersButton.Text = "Người dùng";
        usersButton.UseVisualStyleBackColor = false;
        usersButton.Click += usersButton_Click;
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
        titleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        titleLabel.Location = new Point(3, 0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(466, 48);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Quản trị";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // courseButton
        // 
        courseButton.BackColor = Color.White;
        courseButton.CornerRadius = 15;
        courseButton.Dock = DockStyle.Fill;
        courseButton.FlatAppearance.BorderSize = 0;
        courseButton.FlatStyle = FlatStyle.Flat;
        courseButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        courseButton.ForeColor = Color.FromArgb(15, 23, 42);
        courseButton.Location = new Point(475, 3);
        courseButton.Name = "courseButton";
        courseButton.Size = new Size(124, 42);
        courseButton.TabIndex = 0;
        courseButton.Text = "Khóa học";
        courseButton.UseVisualStyleBackColor = false;
        courseButton.Click += courseButton_Click;
        // 
        // challengeButton
        // 
        challengeButton.BackColor = Color.White;
        challengeButton.CornerRadius = 15;
        challengeButton.Dock = DockStyle.Fill;
        challengeButton.FlatAppearance.BorderSize = 0;
        challengeButton.FlatStyle = FlatStyle.Flat;
        challengeButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        challengeButton.ForeColor = Color.FromArgb(15, 23, 42);
        challengeButton.Location = new Point(735, 3);
        challengeButton.Name = "challengeButton";
        challengeButton.Size = new Size(124, 42);
        challengeButton.TabIndex = 2;
        challengeButton.Text = "Lịch thử thách";
        challengeButton.UseVisualStyleBackColor = false;
        challengeButton.Click += challengeButton_Click;
        // 
        // seasonButton
        // 
        seasonButton.BackColor = Color.White;
        seasonButton.CornerRadius = 15;
        seasonButton.Dock = DockStyle.Fill;
        seasonButton.FlatAppearance.BorderSize = 0;
        seasonButton.FlatStyle = FlatStyle.Flat;
        seasonButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        seasonButton.ForeColor = Color.FromArgb(15, 23, 42);
        seasonButton.Location = new Point(605, 3);
        seasonButton.Name = "seasonButton";
        seasonButton.Size = new Size(124, 42);
        seasonButton.TabIndex = 1;
        seasonButton.Text = "Theo mùa";
        seasonButton.UseVisualStyleBackColor = false;
        seasonButton.Click += seasonButton_Click;
        // 
        // tabHelpLabel
        //
        tabHelpLabel.Dock = DockStyle.Fill;
        tabHelpLabel.ForeColor = Color.FromArgb(93, 105, 125);
        tabHelpLabel.Margin = new Padding(3, 0, 3, 6);
        tabHelpLabel.Name = "tabHelpLabel";
        tabHelpLabel.TextAlign = ContentAlignment.MiddleLeft;
        tabHelpLabel.UseMnemonic = false;
        //
        // tabContentPanel
        // 
        tabContentPanel.Dock = DockStyle.Fill;
        tabContentPanel.Location = new Point(24, 76);
        tabContentPanel.Margin = new Padding(0);
        tabContentPanel.Name = "tabContentPanel";
        tabContentPanel.Size = new Size(992, 700);
        tabContentPanel.TabIndex = 1;
        // 
        // AdminScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(screenLayout);
        Name = "AdminScreen";
        Size = new Size(1040, 800);
        screenLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel screenLayout;
    private TableLayoutPanel headerLayout;
    private Label titleLabel;
    private Label tabHelpLabel;
    private Panel tabContentPanel;
    private StudyButton courseButton;
    private StudyButton usersButton;
    private StudyButton challengeButton;
    private StudyButton seasonButton;
}
