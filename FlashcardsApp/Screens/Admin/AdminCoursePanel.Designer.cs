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
        contentLayout = new TableLayoutPanel();
        courseLayout = new TableLayoutPanel();
        coursesTitleLabel = new Label();
        courseListBox = new ListBox();
        courseActions = new FlowLayoutPanel();
        addCourseButton = new StudyButton();
        renameCourseButton = new StudyButton();
        deleteCourseButton = new StudyButton();
        descriptionLabel = new Label();
        descriptionTextBox = new TextBox();
        saveDescriptionButton = new StudyButton();
        lessonsLayout = new TableLayoutPanel();
        lessonsTitleLabel = new Label();
        lessonPanel = new FlowLayoutPanel();
        addLessonLayout = new TableLayoutPanel();
        folderComboBox = new ComboBox();
        addLessonButton = new StudyButton();
        folderStatusLabel = new Label();
        noteLabel = new Label();
        contentLayout.SuspendLayout();
        courseLayout.SuspendLayout();
        courseActions.SuspendLayout();
        lessonsLayout.SuspendLayout();
        addLessonLayout.SuspendLayout();
        SuspendLayout();

        contentLayout.Name = "contentLayout";
        contentLayout.ColumnCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        contentLayout.RowCount = 1;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Controls.Add(courseLayout, 0, 0);
        contentLayout.Controls.Add(lessonsLayout, 1, 0);

        courseLayout.Name = "courseLayout";
        courseLayout.ColumnCount = 1;
        courseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        courseLayout.RowCount = 6;
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        courseLayout.BackColor = Color.White;
        courseLayout.Dock = DockStyle.Fill;
        courseLayout.Margin = new Padding(0, 0, 8, 0);
        courseLayout.Padding = new Padding(14);
        courseLayout.Controls.Add(coursesTitleLabel, 0, 0);
        courseLayout.Controls.Add(courseListBox, 0, 1);
        courseLayout.Controls.Add(courseActions, 0, 2);
        courseLayout.Controls.Add(descriptionLabel, 0, 3);
        courseLayout.Controls.Add(descriptionTextBox, 0, 4);
        courseLayout.Controls.Add(saveDescriptionButton, 0, 5);

        coursesTitleLabel.Name = "coursesTitleLabel";
        coursesTitleLabel.Dock = DockStyle.Fill;
        coursesTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        coursesTitleLabel.Text = "Khóa học";
        coursesTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

        courseListBox.AccessibleName = "Danh sách khóa học";
        courseListBox.DisplayMember = "Title";
        courseListBox.Dock = DockStyle.Fill;
        courseListBox.HorizontalScrollbar = true;
        courseListBox.IntegralHeight = false;
        courseListBox.Name = "courseListBox";
        courseListBox.SelectedIndexChanged += courseListBox_SelectedIndexChanged;

        courseActions.Name = "courseActions";
        courseActions.Dock = DockStyle.Fill;
        courseActions.Margin = new Padding(0);
        courseActions.WrapContents = false;
        courseActions.Controls.AddRange(new Control[] { addCourseButton, renameCourseButton, deleteCourseButton });

        addCourseButton.Size = new Size(84, 34);
        renameCourseButton.Size = new Size(72, 34);
        deleteCourseButton.Size = new Size(52, 34);

        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Dock = DockStyle.Fill;
        descriptionLabel.Text = "Mô tả";
        descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;

        descriptionTextBox.AccessibleName = "Mô tả khóa học";
        descriptionTextBox.Dock = DockStyle.Fill;
        descriptionTextBox.Enabled = false;
        descriptionTextBox.MaxLength = 500;
        descriptionTextBox.Multiline = true;
        descriptionTextBox.Name = "descriptionTextBox";
        descriptionTextBox.ScrollBars = ScrollBars.Vertical;

        saveDescriptionButton.Size = new Size(104, 34);

        lessonsLayout.Name = "lessonsLayout";
        lessonsLayout.ColumnCount = 1;
        lessonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        lessonsLayout.RowCount = 5;
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        lessonsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        lessonsLayout.BackColor = Color.White;
        lessonsLayout.Dock = DockStyle.Fill;
        lessonsLayout.Margin = new Padding(8, 0, 0, 0);
        lessonsLayout.Padding = new Padding(14);
        lessonsLayout.Controls.Add(lessonsTitleLabel, 0, 0);
        lessonsLayout.Controls.Add(lessonPanel, 0, 1);
        lessonsLayout.Controls.Add(addLessonLayout, 0, 2);
        lessonsLayout.Controls.Add(folderStatusLabel, 0, 3);
        lessonsLayout.Controls.Add(noteLabel, 0, 4);

        lessonsTitleLabel.Name = "lessonsTitleLabel";
        lessonsTitleLabel.AutoEllipsis = true;
        lessonsTitleLabel.Dock = DockStyle.Fill;
        lessonsTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lessonsTitleLabel.Text = "Bài học";
        lessonsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

        lessonPanel.AutoScroll = true;
        lessonPanel.Dock = DockStyle.Fill;
        lessonPanel.FlowDirection = FlowDirection.TopDown;
        lessonPanel.Name = "lessonPanel";
        lessonPanel.WrapContents = false;
        lessonPanel.ClientSizeChanged += lessonPanel_ClientSizeChanged;

        addLessonLayout.Name = "addLessonLayout";
        addLessonLayout.ColumnCount = 2;
        addLessonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        addLessonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        addLessonLayout.RowCount = 1;
        addLessonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        addLessonLayout.Dock = DockStyle.Fill;
        addLessonLayout.Margin = new Padding(0);
        addLessonLayout.Controls.Add(folderComboBox, 0, 0);
        addLessonLayout.Controls.Add(addLessonButton, 1, 0);

        folderComboBox.AccessibleName = "Thư mục để thêm vào khóa";
        folderComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        folderComboBox.DisplayMember = "Name";
        folderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        folderComboBox.Enabled = false;
        folderComboBox.Name = "folderComboBox";
        folderComboBox.SelectedIndexChanged += folderComboBox_SelectedIndexChanged;

        addLessonButton.Dock = DockStyle.Fill;

        folderStatusLabel.Name = "folderStatusLabel";
        folderStatusLabel.AutoSize = true;
        folderStatusLabel.ForeColor = StudyTheme.Muted;

        noteLabel.BackColor = StudyTheme.Canvas;
        noteLabel.Dock = DockStyle.Fill;
        noteLabel.ForeColor = StudyTheme.Slate;
        noteLabel.Name = "noteLabel";
        noteLabel.Padding = new Padding(8, 0, 0, 0);
        noteLabel.Text = "Sửa từ trong bài: vào Thư mục của tôi";
        noteLabel.TextAlign = ContentAlignment.MiddleLeft;

        addCourseButton.Name = "addCourseButton";
        addCourseButton.Text = "Khóa mới";
        addCourseButton.Click += addCourseButton_Click;

        renameCourseButton.Name = "renameCourseButton";
        renameCourseButton.Text = "Đổi tên";
        renameCourseButton.Click += renameCourseButton_Click;
        renameCourseButton.Enabled = false;

        deleteCourseButton.Name = "deleteCourseButton";
        deleteCourseButton.Text = "Xóa";
        deleteCourseButton.Click += deleteCourseButton_Click;
        deleteCourseButton.Enabled = false;

        saveDescriptionButton.Name = "saveDescriptionButton";
        saveDescriptionButton.Text = "Lưu mô tả";
        saveDescriptionButton.Click += saveDescriptionButton_Click;
        saveDescriptionButton.Enabled = false;

        addLessonButton.Name = "addLessonButton";
        addLessonButton.Text = "Thêm bài";
        addLessonButton.Click += addLessonButton_Click;
        addLessonButton.Enabled = false;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudyTheme.Canvas;
        Controls.Add(contentLayout);
        ForeColor = StudyTheme.Ink;
        Name = "AdminCoursePanel";
        Size = new Size(992, 700);
        addLessonLayout.ResumeLayout(false);
        courseActions.ResumeLayout(false);
        courseLayout.ResumeLayout(false);
        courseLayout.PerformLayout();
        lessonsLayout.ResumeLayout(false);
        lessonsLayout.PerformLayout();
        contentLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel contentLayout;
    private TableLayoutPanel courseLayout;
    private Label coursesTitleLabel;
    private ListBox courseListBox;
    private FlowLayoutPanel courseActions;
    private StudyButton addCourseButton;
    private StudyButton renameCourseButton;
    private StudyButton deleteCourseButton;
    private Label descriptionLabel;
    private TextBox descriptionTextBox;
    private StudyButton saveDescriptionButton;
    private TableLayoutPanel lessonsLayout;
    private Label lessonsTitleLabel;
    private FlowLayoutPanel lessonPanel;
    private TableLayoutPanel addLessonLayout;
    private ComboBox folderComboBox;
    private StudyButton addLessonButton;
    private Label folderStatusLabel;
    private Label noteLabel;
}
