using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public partial class AdminCoursePanel : UserControl
{
    private readonly int? initialCourseId;

    public AdminCoursePanel() : this(null) { }

    internal AdminCoursePanel(int? initialCourseId)
    {
        this.initialCourseId = initialCourseId;
        InitializeComponent();
        descriptionTextBox.TextChanged += (_, _) => descriptionStatusLabel.Text = "";
    }

    internal int? SelectedCourseId => SelectedCourse?.Id;

    private Course? SelectedCourse => courseListBox.SelectedItem as Course;
    private Folder? SelectedFolder => folderComboBox.SelectedItem is Folder { Id: > 0 } folder ? folder : null;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;

        Run(() => LoadCourses(initialCourseId));
    }

    private void LoadCourses(int? selectedId = null)
    {
        var courses = CourseStore.GetAll();
        courseListBox.SelectedIndexChanged -= courseListBox_SelectedIndexChanged;
        try
        {
            courseListBox.DataSource = courses;
            int requestedIndex = selectedId.HasValue ? courses.FindIndex(course => course.Id == selectedId) : -1;
            courseListBox.SelectedIndex = courses.Count == 0 ? -1 : Math.Max(0, requestedIndex);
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
        descriptionStatusLabel.Text = "";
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
            folderComboBox.DataSource = new[] { new Folder { Name = "Chọn khóa học trước" } };
            folderComboBox.SelectedIndex = 0;
            folderComboBox.Enabled = false;
            addLessonButton.Enabled = false;

            if (course == null)
            {
                AddLessonMessage("Chọn hoặc tạo khóa học để thêm bài.");
                return;
            }

            var lessons = CourseStore.GetLessons(course.Id);
            var myFolders = FolderStore.GetMine();
            var editableFolderIds = myFolders.Select(folder => folder.Id).ToHashSet();
            var folders = myFolders.Where(folder => folder.CourseId == null).ToList();

            if (lessons.Count == 0)
                AddLessonMessage("Khóa học chưa có bài.");

            for (int i = 0; i < lessons.Count; i++)
            {
                var lesson = lessons[i];
                // Tên thư mục mẫu có thể chứa số bài cũ. Chỉ bỏ tiền tố khi hiển thị trong khóa.
                string title = Regex.Replace(lesson.Name, @"^Bài [0-9]+ · (?=\S)", "", RegexOptions.IgnoreCase);
                var row = new TableLayoutPanel
                {
                    BackColor = StudyTheme.Canvas,
                    ColumnCount = 5,
                    TabIndex = i,
                    Dock = DockStyle.Top,
                    Height = ScaleSize(54),
                    Padding = new Padding(ScaleSize(8), 0, ScaleSize(4), 0),
                    RowCount = 1
                };
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ScaleSize(94)));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ScaleSize(44)));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ScaleSize(44)));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ScaleSize(64)));
                row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                var label = new Label
                {
                    Text = $"Bài {i + 1} · {title}\n{lesson.WordCount} từ",
                    UseMnemonic = false,
                    AutoEllipsis = true,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                var editWordsButton = new StudyButton
                {
                    Text = "Sửa từ",
                    Font = Font,
                    AccessibleName = $"Mở thư mục của bài {title}",
                    Dock = DockStyle.Fill,
                    Enabled = editableFolderIds.Contains(lesson.FolderId),
                    TabIndex = 0
                };
                var upButton = CreateMoveButton("arrow-up", i > 0, 1);
                var downButton = CreateMoveButton("arrow-down", i < lessons.Count - 1, 2);
                var removeButton = new StudyButton { Text = "Gỡ", Font = Font, Dock = DockStyle.Fill, TabIndex = 3 };
                upButton.AccessibleName = $"Đưa {title} lên";
                downButton.AccessibleName = $"Đưa {title} xuống";
                removeButton.AccessibleName = $"Gỡ {title} khỏi khóa";
                editWordsButton.Click += (_, _) => (FindForm() as MainWindow)?.OpenFolders(lesson.FolderId, course.Id);
                upButton.Click += (_, _) => ChangeLessons(() => CourseStore.MoveLesson(lesson.FolderId, -1), $"Đã đưa “{title}” lên.");
                downButton.Click += (_, _) => ChangeLessons(() => CourseStore.MoveLesson(lesson.FolderId, 1), $"Đã đưa “{title}” xuống.");
                removeButton.Click += (_, _) =>
                {
                    var answer = ConfirmationDialog.Ask(this, $"Gỡ “{title}” khỏi khóa? Thư mục và các từ bên trong vẫn được giữ.",
                        "Gỡ bài khỏi khóa");
                    if (answer)
                        ChangeLessons(() => CourseStore.RemoveLesson(lesson.FolderId), $"Đã gỡ “{title}” khỏi khóa.");
                };
                row.Controls.Add(label, 0, 0);
                row.Controls.Add(editWordsButton, 1, 0);
                row.Controls.Add(upButton, 2, 0);
                row.Controls.Add(downButton, 3, 0);
                row.Controls.Add(removeButton, 4, 0);
                lessonPanel.Controls.Add(row);
                row.BringToFront();
            }

            bool hasFolders = folders.Count > 0;
            folders.Insert(0, new Folder { Name = hasFolders ? "Chọn thư mục để thêm bài" : "Chưa có thư mục khả dụng" });
            folderComboBox.DataSource = folders;
            folderComboBox.SelectedIndex = 0;
            folderComboBox.Enabled = hasFolders;
            UpdateAddLessonButton();
            if (!hasFolders)
                folderStatusLabel.Text = "Tạo thư mục trong Thư mục của tôi để thêm bài.";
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
    {
        UpdateAddLessonButton();
        if (SelectedFolder is { } folder)
            folderStatusLabel.Text = folder.StartDate is DateTime start && folder.EndDate is DateTime end
                ? $"Thư mục có lịch theo mùa từ {start:dd/MM/yyyy} đến {end:dd/MM/yyyy}. Thêm bài sẽ gỡ lịch này."
                : "";
    }

    private static StudyButton CreateMoveButton(string icon, bool enabled, int tabIndex) => new()
    {
        IconName = icon,
        IconSize = 20,
        ForeColor = StudyTheme.DarkTeal,
        KeepDisabledBackground = true,
        Dock = DockStyle.Fill,
        Enabled = enabled,
        TabIndex = tabIndex
    };

    private void UpdateAddLessonButton()
        => addLessonButton.Enabled = folderComboBox.Enabled && SelectedCourse != null && SelectedFolder != null;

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
            descriptionStatusLabel.Text = title == course.Title ? "Đã lưu mô tả." : "Đã đổi tên khóa học.";
        });
    }

    private void deleteCourseButton_Click(object? sender, EventArgs e)
    {
        if (SelectedCourse is not Course course) return;

        var answer = ConfirmationDialog.Ask(this,
            $"Xóa khóa “{course.Title}”? Các thư mục và từ trong bài vẫn được giữ lại.",
            "Xóa khóa học");
        if (!answer) return;

        Run(() =>
        {
            CourseStore.Delete(course.Id);
            LoadCourses();
        });
    }

    private void addLessonButton_Click(object? sender, EventArgs e)
    {
        if (SelectedCourse is Course course && SelectedFolder is Folder folder)
        {
            if (folder.StartDate is DateTime start && folder.EndDate is DateTime end && !ConfirmationDialog.Ask(this,
                $"Thêm “{folder.Name}” vào khóa “{course.Title}” và gỡ lịch theo mùa từ {start:dd/MM/yyyy} đến {end:dd/MM/yyyy}?\n\nThư mục sẽ ngừng hiển thị trong mục theo mùa. Các từ vẫn nằm trong thư mục.",
                "Thêm bài học"))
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
