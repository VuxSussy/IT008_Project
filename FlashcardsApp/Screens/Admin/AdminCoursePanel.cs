using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public partial class AdminCoursePanel : UserControl
{
    public AdminCoursePanel()
    {
        InitializeComponent();
    }

    private Course? SelectedCourse => courseListBox.SelectedItem as Course;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;

        Run(() => LoadCourses());
    }

    private void LoadCourses(int? selectedId = null)
    {
        var courses = CourseStore.GetAll();
        courseListBox.SelectedIndexChanged -= courseListBox_SelectedIndexChanged;
        try
        {
            courseListBox.DataSource = courses;
            courseListBox.SelectedIndex = selectedId is int id
                ? courses.FindIndex(course => course.Id == id)
                : courses.Count > 0 ? 0 : -1;
        }
        finally
        {
            courseListBox.SelectedIndexChanged += courseListBox_SelectedIndexChanged;
        }

        ShowSelectedCourse();
    }

    private void ShowSelectedCourse()
    {
        var course = SelectedCourse;
        descriptionTextBox.Text = course?.Description ?? "";
        descriptionTextBox.Enabled = course != null;
        saveDescriptionButton.Enabled = course != null;
        renameCourseButton.Enabled = course != null;
        deleteCourseButton.Enabled = course != null;
        lessonsTitleLabel.Text = course == null ? "Bài học" : $"Bài trong khóa “{course.Title}”";
        ShowLessons(course);
    }

    private void ShowLessons(Course? course)
    {
        lessonPanel.SuspendLayout();
        try
        {
            while (lessonPanel.Controls.Count > 0)
                lessonPanel.Controls[0].Dispose();

            folderStatusLabel.Text = "";
            folderComboBox.DataSource = null;
            folderComboBox.Enabled = false;
            addLessonButton.Enabled = false;

            if (course == null)
            {
                AddLessonMessage("Chọn hoặc tạo khóa học để thêm bài.");
                return;
            }

            var lessons = CourseStore.GetLessons(course.Id);
            var folders = FolderStore.GetMine().Where(folder => folder.CourseId == null).ToList();

            if (lessons.Count == 0)
                AddLessonMessage("Khóa học chưa có bài.");

            for (int i = 0; i < lessons.Count; i++)
            {
                var lesson = lessons[i];
                var row = new TableLayoutPanel
                {
                    BackColor = StudyTheme.Canvas,
                    ColumnCount = 4,
                    Height = ScaleSize(52),
                    Margin = new Padding(0, 0, 0, ScaleSize(6)),
                    Padding = new Padding(ScaleSize(8), 0, ScaleSize(4), 0),
                    RowCount = 1
                };
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ScaleSize(44)));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ScaleSize(44)));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ScaleSize(52)));
                row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                var label = new Label
                {
                    Text = $"Bài {i + 1} · {lesson.Name}\n{lesson.WordCount} từ",
                    AutoEllipsis = true,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                var upButton = new StudyButton { Text = "↑", Dock = DockStyle.Fill, Enabled = i > 0 };
                var downButton = new StudyButton { Text = "↓", Dock = DockStyle.Fill, Enabled = i < lessons.Count - 1 };
                var removeButton = new StudyButton { Text = "Gỡ", Dock = DockStyle.Fill };
                upButton.AccessibleName = $"Đưa {lesson.Name} lên";
                downButton.AccessibleName = $"Đưa {lesson.Name} xuống";
                removeButton.AccessibleName = $"Gỡ {lesson.Name} khỏi khóa";
                upButton.Click += (_, _) => ChangeLessons(() => CourseStore.MoveLesson(lesson.FolderId, -1));
                downButton.Click += (_, _) => ChangeLessons(() => CourseStore.MoveLesson(lesson.FolderId, 1));
                removeButton.Click += (_, _) => ChangeLessons(() => CourseStore.RemoveLesson(lesson.FolderId));
                row.Controls.Add(label, 0, 0);
                row.Controls.Add(upButton, 1, 0);
                row.Controls.Add(downButton, 2, 0);
                row.Controls.Add(removeButton, 3, 0);
                lessonPanel.Controls.Add(row);
            }

            folderComboBox.DataSource = folders;
            folderComboBox.Enabled = folders.Count > 0;
            folderStatusLabel.Text = folders.Count == 0 ? "Không còn thư mục để thêm." : "";
        }
        finally
        {
            ResizeLessonRows();
            lessonPanel.ResumeLayout();
        }
    }

    private void AddLessonMessage(string message)
    {
        lessonPanel.Controls.Add(new Label
        {
            Text = message,
            ForeColor = StudyTheme.Muted,
            Height = ScaleSize(30),
            TextAlign = ContentAlignment.MiddleLeft
        });
    }

    private int ScaleSize(int size) => (int)Math.Round(StudyTheme.Scale(this, size));

    private void ResizeLessonRows()
    {
        int width = Math.Max(0, lessonPanel.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
        foreach (Control row in lessonPanel.Controls)
            row.Width = width;
    }

    private void ChangeLessons(Action change)
    {
        Run(() =>
        {
            change();
            ShowLessons(SelectedCourse);
        });
    }

    private void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            string message = ex is SqlException { Number: 50001 or 50002 or 50003 } ? ex.Message
                : "Không thể cập nhật tab Khóa học. Vui lòng thử lại.";
            MessageBox.Show(this, message, "Khóa học", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void courseListBox_SelectedIndexChanged(object? sender, EventArgs e) => Run(ShowSelectedCourse);

    private void lessonPanel_ClientSizeChanged(object? sender, EventArgs e) => ResizeLessonRows();

    private void folderComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        => addLessonButton.Enabled = SelectedCourse != null && folderComboBox.SelectedItem is Folder;

    private void addCourseButton_Click(object? sender, EventArgs e)
    {
        string? title = PromptCourseTitle("Khóa học mới");
        if (title != null)
            Run(() => LoadCourses(CourseStore.Add(title, "")));
    }

    private void renameCourseButton_Click(object? sender, EventArgs e)
    {
        if (SelectedCourse is not Course course) return;

        string? title = PromptCourseTitle("Đổi tên khóa học", course.Title);
        if (title != null)
            SaveCourse(course, title);
    }

    private void saveDescriptionButton_Click(object? sender, EventArgs e)
    {
        if (SelectedCourse is Course course)
            SaveCourse(course, course.Title);
    }

    private void SaveCourse(Course course, string title)
    {
        Run(() =>
        {
            CourseStore.Update(course.Id, title, descriptionTextBox.Text.Trim());
            LoadCourses(course.Id);
        });
    }

    private void deleteCourseButton_Click(object? sender, EventArgs e)
    {
        if (SelectedCourse is not Course course) return;

        var answer = MessageBox.Show(this,
            $"Xóa khóa “{course.Title}”? Các thư mục và từ trong bài vẫn được giữ lại.",
            "Xóa khóa học", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        Run(() =>
        {
            CourseStore.Delete(course.Id);
            LoadCourses();
        });
    }

    private void addLessonButton_Click(object? sender, EventArgs e)
    {
        if (SelectedCourse is Course course && folderComboBox.SelectedItem is Folder folder)
            ChangeLessons(() => CourseStore.AddLesson(course.Id, folder.Id));
    }

    private string? PromptCourseTitle(string caption, string initialTitle = "")
    {
        using var dialog = new Form
        {
            Text = caption,
            AutoScaleMode = AutoScaleMode.Dpi,
            ClientSize = new Size(384, 134),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MinimizeBox = false,
            MaximizeBox = false,
            ShowInTaskbar = false,
            Font = Font
        };
        var label = new Label { Text = "Tên khóa học", AutoSize = true, Location = new Point(16, 14) };
        var titleBox = new TextBox
        {
            Text = initialTitle,
            MaxLength = 100,
            Location = new Point(16, 38),
            Width = 352,
            AccessibleName = "Tên khóa học"
        };
        var saveButton = new StudyButton { Text = "Lưu", Location = new Point(208, 82), Size = new Size(76, 34) };
        var cancelButton = new StudyButton
        {
            Text = "Hủy", DialogResult = DialogResult.Cancel, Location = new Point(292, 82), Size = new Size(76, 34)
        };
        saveButton.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(titleBox.Text))
            {
                MessageBox.Show(dialog, "Bạn chưa nhập tên khóa học.", caption,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                titleBox.Focus();
                return;
            }

            dialog.DialogResult = DialogResult.OK;
        };
        dialog.Controls.AddRange([label, titleBox, saveButton, cancelButton]);
        dialog.AcceptButton = saveButton;
        dialog.CancelButton = cancelButton;
        dialog.ActiveControl = titleBox;
        titleBox.SelectAll();
        return dialog.ShowDialog(this) == DialogResult.OK ? titleBox.Text.Trim() : null;
    }
}
