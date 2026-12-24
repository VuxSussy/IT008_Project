namespace FlashcardsApp;

partial class AdminCoursePanel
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
        courseLayout = new TableLayoutPanel();
        cardPanel3 = new CardPanel();
        descriptionTextBox = new TextBox();
        coursesTitleLabel = new Label();
        courseActions = new TableLayoutPanel();
        addCourseButton = new StudyButton();
        renameCourseButton = new StudyButton();
        deleteCourseButton = new StudyButton();
        courseListBox = new ListBox();
        descriptionLabel = new Label();
        saveDescriptionButton = new StudyButton();
        descriptionStatusLabel = new Label();
        contentLayout = new TableLayoutPanel();
        cardPanel1 = new CardPanel();
        cardPanel2 = new CardPanel();
        lessonsLayout = new TableLayoutPanel();
        lessonPanel = new CardPanel();
        lessonsTitleLabel = new Label();
        addLessonLayout = new TableLayoutPanel();
        folderComboBox = new ComboBox();
        addLessonButton = new StudyButton();
        folderStatusLabel = new Label();
        noteLabel = new Label();
        courseLayout.SuspendLayout();
        cardPanel3.SuspendLayout();
        courseActions.SuspendLayout();
        contentLayout.SuspendLayout();
        cardPanel1.SuspendLayout();
        cardPanel2.SuspendLayout();
        lessonsLayout.SuspendLayout();
        addLessonLayout.SuspendLayout();
        SuspendLayout();
        // 
        // courseLayout
        // 
        courseLayout.BackColor = Color.White;
        courseLayout.ColumnCount = 1;
        courseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        courseLayout.Controls.Add(cardPanel3, 0, 4);
        courseLayout.Controls.Add(coursesTitleLabel, 0, 0);
        courseLayout.Controls.Add(courseActions, 0, 1);
        courseLayout.Controls.Add(courseListBox, 0, 2);
        courseLayout.Controls.Add(descriptionLabel, 0, 3);
        courseLayout.Controls.Add(saveDescriptionButton, 0, 5);
        courseLayout.Controls.Add(descriptionStatusLabel, 0, 6);
        descriptionStatusLabel.AutoSize = true;
        descriptionStatusLabel.ForeColor = Color.FromArgb(51, 65, 85);
        descriptionStatusLabel.Margin = new Padding(3, 6, 3, 0);
        courseLayout.Dock = DockStyle.Fill;
        courseLayout.Location = new Point(5, 5);
        courseLayout.Margin = new Padding(0, 0, 8, 0);
        courseLayout.Name = "courseLayout";
        courseLayout.Padding = new Padding(14);
        courseLayout.RowCount = 7;
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        courseLayout.Size = new Size(349, 684);
        courseLayout.TabIndex = 0;
        // 
        // cardPanel3
        // 
        cardPanel3.Controls.Add(descriptionTextBox);
        cardPanel3.Dock = DockStyle.Fill;
        cardPanel3.Location = new Point(17, 509);
        cardPanel3.Name = "cardPanel3";
        cardPanel3.Padding = new Padding(5);
        cardPanel3.Size = new Size(315, 98);
        cardPanel3.TabIndex = 2;
        // 
        // descriptionTextBox
        // 
        descriptionTextBox.AccessibleName = "Mô tả khóa học";
        descriptionTextBox.BorderStyle = BorderStyle.None;
        descriptionTextBox.Dock = DockStyle.Fill;
        descriptionTextBox.Enabled = false;
        descriptionTextBox.Location = new Point(5, 5);
        descriptionTextBox.MaxLength = 500;
        descriptionTextBox.Multiline = true;
        descriptionTextBox.Name = "descriptionTextBox";
        descriptionTextBox.Size = new Size(305, 88);
        descriptionTextBox.TabIndex = 4;
        // 
        // coursesTitleLabel
        // 
        coursesTitleLabel.Dock = DockStyle.Fill;
        coursesTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        coursesTitleLabel.Location = new Point(17, 14);
        coursesTitleLabel.Name = "coursesTitleLabel";
        coursesTitleLabel.Size = new Size(315, 32);
        coursesTitleLabel.TabIndex = 0;
        coursesTitleLabel.Text = "Khóa học";
        coursesTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // courseActions
        // 
        courseActions.ColumnCount = 3;
        courseActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        courseActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        courseActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        courseActions.Controls.Add(addCourseButton, 0, 0);
        courseActions.Controls.Add(renameCourseButton, 1, 0);
        courseActions.Controls.Add(deleteCourseButton, 2, 0);
        courseActions.RowCount = 1;
        courseActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        courseActions.Dock = DockStyle.Fill;
        courseActions.Location = new Point(14, 46);
        courseActions.Margin = new Padding(0);
        courseActions.Name = "courseActions";
        courseActions.Size = new Size(321, 42);
        courseActions.TabIndex = 0;
        // 
        // addCourseButton
        // 
        addCourseButton.BackColor = Color.FromArgb(15, 118, 110);
        addCourseButton.BorderVisible = false;
        addCourseButton.FlatAppearance.BorderSize = 0;
        addCourseButton.FlatStyle = FlatStyle.Flat;
        addCourseButton.Dock = DockStyle.Fill;
        addCourseButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        addCourseButton.ForeColor = Color.White;
        addCourseButton.Location = new Point(3, 3);
        addCourseButton.Name = "addCourseButton";
        addCourseButton.Size = new Size(108, 36);
        addCourseButton.TabIndex = 0;
        addCourseButton.Text = "Tạo khóa";
        addCourseButton.UseVisualStyleBackColor = false;
        addCourseButton.Click += addCourseButton_Click;
        // 
        // renameCourseButton
        // 
        renameCourseButton.BackColor = Color.White;
        renameCourseButton.FlatAppearance.BorderSize = 0;
        renameCourseButton.FlatStyle = FlatStyle.Flat;
        renameCourseButton.Dock = DockStyle.Fill;
        renameCourseButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        renameCourseButton.ForeColor = Color.FromArgb(15, 23, 42);
        renameCourseButton.Location = new Point(150, 3);
        renameCourseButton.Name = "renameCourseButton";
        renameCourseButton.Size = new Size(90, 36);
        renameCourseButton.TabIndex = 1;
        renameCourseButton.Text = "Đổi tên";
        renameCourseButton.UseVisualStyleBackColor = false;
        renameCourseButton.Click += renameCourseButton_Click;
        // 
        // deleteCourseButton
        // 
        deleteCourseButton.BackColor = Color.White;
        deleteCourseButton.FlatAppearance.BorderSize = 0;
        deleteCourseButton.FlatStyle = FlatStyle.Flat;
        deleteCourseButton.Dock = DockStyle.Fill;
        deleteCourseButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        deleteCourseButton.ForeColor = Color.FromArgb(15, 23, 42);
        deleteCourseButton.Location = new Point(254, 3);
        deleteCourseButton.Name = "deleteCourseButton";
        deleteCourseButton.Size = new Size(62, 36);
        deleteCourseButton.TabIndex = 2;
        deleteCourseButton.Text = "Xóa";
        deleteCourseButton.UseVisualStyleBackColor = false;
        deleteCourseButton.Click += deleteCourseButton_Click;
        // 
        // courseListBox
        // 
        courseListBox.AccessibleName = "Danh sách khóa học";
        courseListBox.BackColor = Color.White;
        courseListBox.BorderStyle = BorderStyle.FixedSingle;
        courseListBox.DisplayMember = "Title";
        courseListBox.Dock = DockStyle.Fill;
        courseListBox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        courseListBox.HorizontalScrollbar = true;
        courseListBox.IntegralHeight = false;
        courseListBox.Location = new Point(17, 91);
        courseListBox.Name = "courseListBox";
        courseListBox.Size = new Size(315, 124);
        courseListBox.TabIndex = 1;
        courseListBox.SelectedIndexChanged += courseListBox_SelectedIndexChanged;
        // 
        // descriptionLabel
        // 
        descriptionLabel.Dock = DockStyle.Fill;
        descriptionLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        descriptionLabel.Location = new Point(17, 480);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Size = new Size(315, 26);
        descriptionLabel.TabIndex = 3;
        descriptionLabel.Text = "Mô tả";
        descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // saveDescriptionButton
        // 
        saveDescriptionButton.BackColor = Color.White;
        saveDescriptionButton.FlatAppearance.BorderSize = 0;
        saveDescriptionButton.FlatStyle = FlatStyle.Flat;
        saveDescriptionButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        saveDescriptionButton.ForeColor = Color.FromArgb(15, 23, 42);
        saveDescriptionButton.Location = new Point(17, 613);
        saveDescriptionButton.Name = "saveDescriptionButton";
        saveDescriptionButton.Size = new Size(114, 34);
        saveDescriptionButton.TabIndex = 3;
        saveDescriptionButton.Text = "Lưu mô tả";
        saveDescriptionButton.UseVisualStyleBackColor = false;
        saveDescriptionButton.Click += saveDescriptionButton_Click;
        // 
        // contentLayout
        // 
        contentLayout.ColumnCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36.7943535F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63.2056465F));
        contentLayout.Controls.Add(cardPanel1, 0, 0);
        contentLayout.Controls.Add(cardPanel2, 1, 0);
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Location = new Point(0, 0);
        contentLayout.Name = "contentLayout";
        contentLayout.RowCount = 1;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Size = new Size(992, 700);
        contentLayout.TabIndex = 0;
        // 
        // cardPanel1
        // 
        cardPanel1.BackColor = Color.White;
        cardPanel1.Controls.Add(courseLayout);
        cardPanel1.Dock = DockStyle.Fill;
        cardPanel1.Location = new Point(3, 3);
        cardPanel1.Name = "cardPanel1";
        cardPanel1.Padding = new Padding(5);
        cardPanel1.Size = new Size(359, 694);
        cardPanel1.TabIndex = 0;
        // 
        // cardPanel2
        // 
        cardPanel2.BackColor = Color.White;
        cardPanel2.Controls.Add(lessonsLayout);
        cardPanel2.Dock = DockStyle.Fill;
        cardPanel2.Location = new Point(368, 3);
        cardPanel2.Name = "cardPanel2";
        cardPanel2.Padding = new Padding(5);
        cardPanel2.Size = new Size(621, 694);
        cardPanel2.TabIndex = 1;
        // 
        // lessonsLayout
        // 
        lessonsLayout.BackColor = Color.White;
        lessonsLayout.ColumnCount = 1;
        lessonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        lessonsLayout.Controls.Add(lessonPanel, 0, 4);
        lessonsLayout.Controls.Add(lessonsTitleLabel, 0, 0);
        lessonsLayout.Controls.Add(addLessonLayout, 0, 1);
        lessonsLayout.Controls.Add(folderStatusLabel, 0, 2);
        lessonsLayout.Controls.Add(noteLabel, 0, 3);
        lessonsLayout.Dock = DockStyle.Fill;
        lessonsLayout.Location = new Point(5, 5);
        lessonsLayout.Margin = new Padding(8, 0, 0, 0);
        lessonsLayout.Name = "lessonsLayout";
        lessonsLayout.Padding = new Padding(14);
        lessonsLayout.RowCount = 5;
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        lessonsLayout.Size = new Size(611, 684);
        lessonsLayout.TabIndex = 2;
        // 
        // lessonPanel
        // 
        lessonPanel.AutoScroll = true;
        lessonPanel.BackColor = Color.White;
        lessonPanel.BorderVisible = false;
        lessonPanel.Dock = DockStyle.Fill;
        lessonPanel.Location = new Point(17, 49);
        lessonPanel.Name = "lessonPanel";
        lessonPanel.Padding = new Padding(5);
        lessonPanel.Size = new Size(577, 525);
        lessonPanel.TabIndex = 5;
        // 
        // lessonsTitleLabel
        // 
        lessonsTitleLabel.AutoEllipsis = true;
        lessonsTitleLabel.Dock = DockStyle.Fill;
        lessonsTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lessonsTitleLabel.Location = new Point(17, 14);
        lessonsTitleLabel.Name = "lessonsTitleLabel";
        lessonsTitleLabel.Size = new Size(577, 32);
        lessonsTitleLabel.TabIndex = 0;
        lessonsTitleLabel.Text = "Bài học";
        lessonsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // addLessonLayout
        // 
        addLessonLayout.ColumnCount = 2;
        addLessonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        addLessonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        addLessonLayout.Controls.Add(folderComboBox, 0, 0);
        addLessonLayout.Controls.Add(addLessonButton, 1, 0);
        addLessonLayout.Dock = DockStyle.Fill;
        addLessonLayout.Location = new Point(14, 577);
        addLessonLayout.Margin = new Padding(0);
        addLessonLayout.Name = "addLessonLayout";
        addLessonLayout.RowCount = 1;
        addLessonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        addLessonLayout.Size = new Size(583, 42);
        addLessonLayout.TabIndex = 2;
        // 
        // folderComboBox
        // 
        folderComboBox.AccessibleName = "Thư mục để thêm vào khóa";
        folderComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        folderComboBox.DisplayMember = "Name";
        folderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        folderComboBox.Enabled = false;
        folderComboBox.Location = new Point(3, 9);
        folderComboBox.Name = "folderComboBox";
        folderComboBox.Size = new Size(467, 23);
        folderComboBox.TabIndex = 0;
        folderComboBox.SelectedIndexChanged += folderComboBox_SelectedIndexChanged;
        // 
        // addLessonButton
        // 
        addLessonButton.BackColor = Color.FromArgb(15, 118, 110);
        addLessonButton.BorderVisible = false;
        addLessonButton.Dock = DockStyle.Fill;
        addLessonButton.ForeColor = Color.White;
        addLessonButton.Enabled = false;
        addLessonButton.Location = new Point(476, 3);
        addLessonButton.Name = "addLessonButton";
        addLessonButton.Size = new Size(104, 36);
        addLessonButton.TabIndex = 1;
        addLessonButton.Text = "Thêm bài";
        addLessonButton.Click += addLessonButton_Click;
        // 
        // folderStatusLabel
        // 
        folderStatusLabel.AutoSize = true;
        folderStatusLabel.Dock = DockStyle.Fill;
        folderStatusLabel.Margin = new Padding(3, 3, 3, 8);
        folderStatusLabel.UseMnemonic = false;
        folderStatusLabel.ForeColor = Color.FromArgb(93, 105, 125);
        folderStatusLabel.Location = new Point(17, 619);
        folderStatusLabel.Name = "folderStatusLabel";
        folderStatusLabel.Size = new Size(0, 15);
        folderStatusLabel.TabIndex = 3;
        // 
        // noteLabel
        // 
        noteLabel.Dock = DockStyle.Fill;
        noteLabel.ForeColor = Color.FromArgb(51, 65, 85);
        noteLabel.Location = new Point(17, 634);
        noteLabel.Name = "noteLabel";
        noteLabel.Padding = new Padding(8, 0, 0, 0);
        noteLabel.Size = new Size(577, 36);
        noteLabel.TabIndex = 4;
        noteLabel.Text = "Dùng ↑ và ↓ để đổi thứ tự bài.";
        noteLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // AdminCoursePanel
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(contentLayout);
        ForeColor = Color.FromArgb(15, 23, 42);
        Name = "AdminCoursePanel";
        Size = new Size(992, 700);
        courseLayout.ResumeLayout(false);
        cardPanel3.ResumeLayout(false);
        cardPanel3.PerformLayout();
        courseActions.ResumeLayout(false);
        contentLayout.ResumeLayout(false);
        cardPanel1.ResumeLayout(false);
        cardPanel2.ResumeLayout(false);
        lessonsLayout.ResumeLayout(false);
        lessonsLayout.PerformLayout();
        addLessonLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel courseLayout;
    private Label coursesTitleLabel;
    private ListBox courseListBox;
    private TableLayoutPanel courseActions;
    private Label descriptionLabel;
    private TextBox descriptionTextBox;
    private TableLayoutPanel contentLayout;
    private CardPanel cardPanel1;
    private CardPanel cardPanel2;
    private TableLayoutPanel lessonsLayout;
    private Label lessonsTitleLabel;
    private TableLayoutPanel addLessonLayout;
    private ComboBox folderComboBox;
    private StudyButton addLessonButton;
    private Label folderStatusLabel;
    private Label noteLabel;
    private CardPanel cardPanel3;
    private StudyButton addCourseButton;
    private StudyButton deleteCourseButton;
    private StudyButton renameCourseButton;
    private StudyButton saveDescriptionButton;
    private Label descriptionStatusLabel;
    private CardPanel lessonPanel;
}
