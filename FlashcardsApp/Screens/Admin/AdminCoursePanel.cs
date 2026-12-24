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
                    Dock = DockStyle.Top,
                    Height = ScaleSize(54),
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
                var upButton = new Button { Text = "↑", Dock = DockStyle.Fill, Enabled = i > 0 };
                var downButton = new Button { Text = "↓", Dock = DockStyle.Fill, Enabled = i < lessons.Count - 1 };
                var removeButton = new Button { Text = "Gỡ", Dock = DockStyle.Fill };
                upButton.AccessibleName = $"Đưa {lesson.Name} lên";
                downButton.AccessibleName = $"Đưa {lesson.Name} xuống";
                removeButton.AccessibleName = $"Gỡ {lesson.Name} khỏi khóa";
                upButton.Click += (_, _) => ChangeLessons(() => CourseStore.MoveLesson(lesson.FolderId, -1), "Đã đưa bài lên.");
                downButton.Click += (_, _) => ChangeLessons(() => CourseStore.MoveLesson(lesson.FolderId, 1), "Đã đưa bài xuống.");
                removeButton.Click += (_, _) => ChangeLessons(() => CourseStore.RemoveLesson(lesson.FolderId), "Đã gỡ bài khỏi khóa. Thư mục vẫn được giữ.");
                row.Controls.Add(label, 0, 0);
                row.Controls.Add(upButton, 1, 0);
                row.Controls.Add(downButton, 2, 0);
                row.Controls.Add(removeButton, 3, 0);
                lessonPanel.Controls.Add(row);
                row.BringToFront();
            }

            folderComboBox.DataSource = folders;
            folderComboBox.Enabled = folders.Count > 0;
            folderComboBox.SelectedIndex = -1;
            folderStatusLabel.Text = folders.Count == 0
                ? "Tạo thư mục trong Thư mục của tôi để thêm bài."
                : "Chọn thư mục trong danh sách để thêm bài.";
        }
        finally
        {
            lessonPanel.ResumeLayout();
        }
    }

    private void AddLessonMessage(string message)
    {
        lessonPanel.Controls.Add(new Label
        {
            Text = message,
            ForeColor = StudyTheme.Muted,
            Dock = DockStyle.Top,
            Height = ScaleSize(30),
            TextAlign = ContentAlignment.MiddleLeft
        });
    }

    private int ScaleSize(int size) => (int)Math.Round(StudyTheme.Scale(this, size));

    private void ChangeLessons(Action change, string feedback)
    {
        Run(() =>
        {
            change();
            ShowLessons(SelectedCourse);
            folderStatusLabel.Text = feedback;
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
        {
            if (folder.StartDate.HasValue && MessageBox.Show(this,
                $"Thêm “{folder.Name}” vào khóa sẽ bỏ lịch theo mùa của thư mục. Bạn muốn tiếp tục?",
                "Thêm bài học", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            ChangeLessons(() => CourseStore.AddLesson(course.Id, folder.Id), $"Đã thêm “{folder.Name}” vào khóa.");
        }
    }

    private string? PromptCourseTitle(string caption, string initialTitle = "")
    {
        using var dialog = new Form
        {
            Text = caption,
            AutoScaleMode = AutoScaleMode.None,
            ClientSize = new Size(ScaleSize(384), ScaleSize(134)),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MinimizeBox = false,
            MaximizeBox = false,
            ShowInTaskbar = false,
            Font = Font
        };
        var label = new Label { Text = "Tên khóa học", AutoSize = true, Location = new Point(ScaleSize(16), ScaleSize(14)) };
        var titleBox = new TextBox
        {
            Text = initialTitle,
            MaxLength = 100,
            Location = new Point(ScaleSize(16), ScaleSize(38)),
            Width = ScaleSize(352),
            AccessibleName = "Tên khóa học"
        };
        var saveButton = new Button
        {
            Text = "Lưu",
            Location = new Point(ScaleSize(208), ScaleSize(82)),
            Size = new Size(ScaleSize(76), ScaleSize(34))
        };
        var cancelButton = new Button
        {
            Text = "Hủy",
            DialogResult = DialogResult.Cancel,
            Location = new Point(ScaleSize(292), ScaleSize(82)),
            Size = new Size(ScaleSize(76), ScaleSize(34))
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

    private void lessonPanel_Paint(object sender, PaintEventArgs e)
    {

    }
}
