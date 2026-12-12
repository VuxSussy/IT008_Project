namespace FlashcardsApp;

partial class CourseScreen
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
        panel1 = new Panel();
        lessonPanel = new FlowLayoutPanel();
        headerPanel = new Panel();
        courseInfoLabel = new Label();
        courseTitleLabel = new Label();
        eventPanel = new Panel();
        panel2 = new Panel();
        courseListBox = new ListBox();
        noteLabel = new Label();
        labelFolder = new Label();
        panel1.SuspendLayout();
        headerPanel.SuspendLayout();
        panel2.SuspendLayout();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(247, 249, 250);
        panel1.Controls.Add(lessonPanel);
        panel1.Controls.Add(headerPanel);
        panel1.Controls.Add(eventPanel);
        panel1.Dock = DockStyle.Fill;
        panel1.Location = new Point(260, 0);
        panel1.Name = "panel1";
        panel1.Padding = new Padding(32, 22, 24, 16);
        panel1.Size = new Size(780, 800);
        panel1.TabIndex = 0;
        // 
        // lessonPanel
        // 
        lessonPanel.AutoScroll = true;
        lessonPanel.Dock = DockStyle.Fill;
        lessonPanel.FlowDirection = FlowDirection.TopDown;
        lessonPanel.Location = new Point(28, 92);
        lessonPanel.Name = "lessonPanel";
        lessonPanel.Padding = new Padding(0, 8, 0, 8);
        lessonPanel.Size = new Size(724, 688);
        lessonPanel.TabIndex = 2;
        lessonPanel.WrapContents = false;
        // 
        // headerPanel
        // 
        headerPanel.Controls.Add(courseInfoLabel);
        headerPanel.Controls.Add(courseTitleLabel);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(28, 20);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(724, 68);
        headerPanel.TabIndex = 1;
        // 
        // courseInfoLabel
        // 
        courseInfoLabel.AutoSize = true;
        courseInfoLabel.Font = new Font("Segoe UI", 9.5F);
        courseInfoLabel.ForeColor = Color.FromArgb(93, 105, 125);
        courseInfoLabel.Location = new Point(-2, 38);
        courseInfoLabel.Name = "courseInfoLabel";
        courseInfoLabel.Size = new Size(0, 17);
        courseInfoLabel.TabIndex = 1;
        // 
        // courseTitleLabel
        // 
        courseTitleLabel.AutoSize = true;
        courseTitleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        courseTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        courseTitleLabel.Location = new Point(-5, 0);
        courseTitleLabel.Name = "courseTitleLabel";
        courseTitleLabel.Size = new Size(0, 32);
        courseTitleLabel.TabIndex = 0;
        // 
        // eventPanel
        // 
        eventPanel.Dock = DockStyle.Top;
        eventPanel.Location = new Point(28, 20);
        eventPanel.Name = "eventPanel";
        eventPanel.Size = new Size(724, 96);
        eventPanel.TabIndex = 0;
        eventPanel.Visible = false;
        // 
        // panel2
        // 
        panel2.BackColor = Color.FromArgb(247, 249, 250);
        panel2.Controls.Add(courseListBox);
        panel2.Controls.Add(noteLabel);
        panel2.Controls.Add(labelFolder);
        panel2.Dock = DockStyle.Left;
        panel2.Location = new Point(0, 0);
        panel2.Name = "panel2";
        panel2.Padding = new Padding(16, 32, 16, 16);
        panel2.Size = new Size(260, 800);
        panel2.TabIndex = 4;
        // 
        // courseListBox
        // 
        courseListBox.Dock = DockStyle.Fill;
        courseListBox.BackColor = Color.FromArgb(247, 249, 250);
        courseListBox.BorderStyle = BorderStyle.None;
        courseListBox.DrawMode = DrawMode.OwnerDrawFixed;
        courseListBox.Font = new Font("Segoe UI", 10F);
        courseListBox.FormattingEnabled = true;
        courseListBox.IntegralHeight = false;
        courseListBox.ItemHeight = 68;
        courseListBox.Location = new Point(16, 46);
        courseListBox.Name = "courseListBox";
        courseListBox.Size = new Size(228, 682);
        courseListBox.TabIndex = 3;
        // 
        // noteLabel
        // 
        noteLabel.Dock = DockStyle.Bottom;
        noteLabel.Font = new Font("Segoe UI", 8.5F);
        noteLabel.ForeColor = Color.FromArgb(93, 105, 125);
        noteLabel.Location = new Point(16, 728);
        noteLabel.Name = "noteLabel";
        noteLabel.Size = new Size(228, 56);
        noteLabel.TabIndex = 4;
        noteLabel.Text = "Khóa học do Admin soạn. Muốn tự thêm từ thì vào Thư mục của tôi.";
        // 
        // labelFolder
        // 
        labelFolder.AutoSize = true;
        labelFolder.Dock = DockStyle.Top;
        labelFolder.Padding = new Padding(0, 2, 0, 9);
        labelFolder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        labelFolder.ForeColor = Color.FromArgb(100, 116, 139);
        labelFolder.Location = new Point(16, 18);
        labelFolder.Name = "labelFolder";
        labelFolder.Size = new Size(69, 15);
        labelFolder.TabIndex = 2;
        labelFolder.Text = "KHÓA HỌC";
        // 
        // CourseScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(panel1);
        Controls.Add(panel2);
        Name = "CourseScreen";
        Size = new Size(1040, 800);
        panel1.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel panel1;
    private FlowLayoutPanel lessonPanel;
    private Panel headerPanel;
    private Label courseInfoLabel;
    private Label courseTitleLabel;
    private Panel eventPanel;
    private Label labelFolder;
    private ListBox courseListBox;
    private Label noteLabel;
    private Panel panel2;
}
