using System.Drawing.Drawing2D;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Màn Khóa học. Màn trống từ #35, phần bên trong làm ở #39. Xem docs/04-gui.md.
// Bên trái courseListBox (rộng 260), bên phải courseTitleLabel, courseInfoLabel, lessonPanel.
// Trên cùng để sẵn eventPanel trống cho thư mục theo mùa (#43).
public partial class CourseScreen : UserControl
{
    private List<Course> courses = new();
    private readonly Dictionary<int, List<Lesson>> lessonsByCourse = new();

    public CourseScreen()
    {
        InitializeComponent();
        courseListBox.DrawItem += courseListBox_DrawItem;
        courseListBox.SelectedIndexChanged += courseListBox_SelectedIndexChanged;
        courseListBox.Resize += (_, _) => courseListBox.Invalidate();
        lessonPanel.Resize += (_, _) => ResizeLessonCards();
        DpiChangedAfterParent += (_, _) => UpdateCourseListItemHeight();
        Load += CourseScreen_Load;
        UpdateCourseListItemHeight();
    }

    private void CourseScreen_Load(object? sender, EventArgs e)
    {
        UpdateCourseListItemHeight();
        if (DesignMode) return;

        ShowEvents();
        LoadCourses();
    }

    private void UpdateCourseListItemHeight()
    {
        using var titleFont = StudyTheme.CreateFont(10F, FontStyle.Bold);
        using var subFont = StudyTheme.CreateFont(9F);
        int titleHeight = TextRenderer.MeasureText("Ag", titleFont).Height;
        int subHeight = TextRenderer.MeasureText("Ag", subFont).Height;
        courseListBox.ItemHeight = titleHeight + subHeight + S(26);
    }

    private int S(float value) => (int)StudyTheme.Scale(this, value);

    // Đổ CourseStore.GetAll() vào courseListBox, ghi kèm "2/3 bài" (số bài đã xong / tổng). Gọi khi mở màn.
    private void LoadCourses()
    {
        // TODO (#39)
        try
        {
            courses = CourseStore.GetAll();
            lessonsByCourse.Clear();
            foreach (var course in courses)
            {
                lessonsByCourse[course.Id] = CourseStore.GetLessons(course.Id);
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không đọc được danh sách khóa học. Hãy kiểm tra SQL Server rồi thử lại.\n\n" + ex.Message,
                "Khóa học", MessageBoxButtons.OK, MessageBoxIcon.Error);
            courses = new List<Course>();
            lessonsByCourse.Clear();
        }

        courseListBox.DataSource = null;
        courseListBox.DataSource = courses;

        if (courses.Count > 0)
        {
            courseListBox.SelectedIndex = 0;
        }
        else
        {
            courseTitleLabel.Text = "Chưa có khóa học nào";
            courseInfoLabel.Text = "";
            ClearLessonPanel();
        }
    }

    // Hiện các bài của khóa đang chọn vào lessonPanel. Gọi khi chọn khóa trong courseListBox.
    private void ShowLessons(int courseId)
    {
        // TODO (#39): CourseStore.GetLessons(courseId). Mỗi bài là một CardPanel tạo bằng code:
        //   "Bài 2 · tên bài", "6/10 đã nhớ", thanh tiến độ, nút Học gọi StudyLesson(lesson.FolderId)
        //   Bài khóa: làm mờ, biểu tượng khóa, "Nhớ 8/10 từ bài 1 để mở". Bài xong: dấu ✓, nút Ôn lại
        var course = courses.FirstOrDefault(c => c.Id == courseId);
        List<Lesson> lessons;
        try
        {
            lessons = CourseStore.GetLessons(courseId);
            lessonsByCourse[courseId] = lessons;
            courseListBox.Invalidate();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không đọc được danh sách bài học. Hãy kiểm tra SQL Server rồi thử lại.\n\n" + ex.Message,
                "Khóa học", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lessons = lessonsByCourse.GetValueOrDefault(courseId) ?? new List<Lesson>();
        }

        courseTitleLabel.Text = course?.Title ?? "";
        int totalWords = lessons.Sum(l => l.WordCount);
        courseInfoLabel.Text = $"{lessons.Count} bài · {totalWords} từ";

        lessonPanel.SuspendLayout();
        ClearLessonPanel();
        for (int i = 0; i < lessons.Count; i++)
        {
            lessonPanel.Controls.Add(CreateLessonCard(lessons, i));
        }
        lessonPanel.ResumeLayout();
        ResizeLessonCards();
    }

    // Mỗi thư mục theo mùa đang diễn ra là một thẻ trong eventPanel; không có thì ẩn eventPanel.
    private void ShowEvents()
    {
        // TODO (#43): FolderStore.GetSeasonal(), mỗi thẻ ghi tên, "đến 31/12", "6/10 đã nhớ", nút Học
        try
        {
            var seasonal = FolderStore.GetSeasonal();
            eventPanel.Visible = seasonal.Count > 0;
        }
        catch (SqlException ex)
        {
            eventPanel.Visible = false;
            MessageBox.Show(this, "Không đọc được dữ liệu sự kiện theo mùa.\n\n" + ex.Message,
                "Khóa học", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Nút Học trong mỗi bài và mỗi thẻ sự kiện
    private void StudyLesson(int folderId)
    {
        (FindForm() as MainWindow)?.ShowScreen(new StudyScreen(folderId));
    }

    private void courseListBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (courseListBox.SelectedItem is Course course)
        {
            ShowLessons(course.Id);
        }
    }

    private void courseListBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= courses.Count || e.Graphics is null) return;

        var course = courses[e.Index];
        bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

        using var canvasBrush = new SolidBrush(StudyTheme.Canvas);
        e.Graphics.FillRectangle(canvasBrush, e.Bounds);

        var cardBounds = new Rectangle(e.Bounds.X + 1, e.Bounds.Y + S(4), e.Bounds.Width - 2, e.Bounds.Height - S(8));
        if (isSelected)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var softBrush = new SolidBrush(StudyTheme.SoftTeal);
            using var tealPen = new Pen(StudyTheme.Teal, StudyTheme.Scale(this, 1.2f));
            using var path = StudyTheme.RoundedRectangle(cardBounds, S(8));
            e.Graphics.FillPath(softBrush, path);
            e.Graphics.DrawPath(tealPen, path);
        }

        var lessons = lessonsByCourse.GetValueOrDefault(course.Id);
        int totalCount = lessons?.Count ?? 0;
        int doneCount = lessons?.Count(l => l.IsDone) ?? 0;

        using var titleFont = StudyTheme.CreateFont(10F, FontStyle.Bold);
        using var subFont = StudyTheme.CreateFont(9F);
        int titleHeight = TextRenderer.MeasureText(e.Graphics, "Ag", titleFont).Height;
        int subHeight = TextRenderer.MeasureText(e.Graphics, "Ag", subFont).Height;
        int padX = S(12);
        int padY = S(8);
        int gap = S(2);

        Color titleColor = isSelected ? StudyTheme.DarkTeal : StudyTheme.Ink;
        var titleRect = new Rectangle(cardBounds.Left + padX, cardBounds.Top + padY, cardBounds.Width - padX * 2, titleHeight);
        TextRenderer.DrawText(e.Graphics, course.Title, titleFont, titleRect, titleColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        Color subColor = isSelected ? StudyTheme.AccentText : StudyTheme.Muted;
        var subRect = new Rectangle(cardBounds.Left + padX, titleRect.Bottom + gap, cardBounds.Width - padX * 2, subHeight);
        TextRenderer.DrawText(e.Graphics, $"{doneCount}/{totalCount} bài", subFont, subRect, subColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private CardPanel CreateLessonCard(IReadOnlyList<Lesson> lessons, int index)
    {
        var lesson = lessons[index];
        bool isDone = lesson.IsUnlocked && lesson.IsDone;
        bool isLocked = !lesson.IsUnlocked;

        int cardWidth = GetLessonCardWidth();
        int cardHeight = isLocked ? S(106) : S(92);

        var card = new CardPanel
        {
            BackColor = isLocked ? StudyTheme.Canvas : StudyTheme.Surface,
            Margin = new Padding(0, 0, 0, S(14)),
            Size = new Size(cardWidth, cardHeight)
        };

        var badgePanel = new Panel
        {
            BackColor = Color.Transparent,
            Location = new Point(S(20), (cardHeight - S(40)) / 2),
            Size = new Size(S(40), S(40))
        };
        badgePanel.Paint += (_, e) => PaintLessonBadge(e.Graphics, badgePanel.ClientRectangle, lesson.Order, isDone, isLocked);

        int leftX = S(78);
        int rightMargin = isLocked ? S(24) : S(124);
        int contentWidth = Math.Max(S(200), cardWidth - leftX - rightMargin);

        string displayTitle = lesson.Name.StartsWith($"Bài {lesson.Order}", StringComparison.OrdinalIgnoreCase)
            ? lesson.Name
            : $"Bài {lesson.Order} · {lesson.Name}";

        var titleLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = isLocked ? StudyTheme.Muted : StudyTheme.Ink,
            Location = new Point(leftX, S(16)),
            Size = new Size(contentWidth, S(24)),
            Text = displayTitle
        };

        int progressLabelWidth = S(105);
        int barWidth = Math.Max(S(100), contentWidth - progressLabelWidth - S(12));

        var progressBarPanel = new Panel
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.Transparent,
            Location = new Point(leftX, S(53)),
            Size = new Size(barWidth, S(8))
        };
        float ratio = lesson.WordCount == 0
            ? (isDone ? 1f : 0f)
            : Math.Min(1f, (float)lesson.LearnedCount / lesson.WordCount);
        progressBarPanel.Resize += (_, _) => progressBarPanel.Invalidate();
        progressBarPanel.Paint += (_, e) => PaintProgressBar(e.Graphics, progressBarPanel.ClientRectangle, ratio, isLocked);

        var progressLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = isLocked ? StudyTheme.Muted : StudyTheme.Slate,
            Location = new Point(leftX + barWidth + S(12), S(46)),
            Size = new Size(progressLabelWidth, S(22)),
            Text = $"{lesson.LearnedCount}/{lesson.WordCount} đã nhớ"
        };

        card.Controls.Add(badgePanel);
        card.Controls.Add(titleLabel);
        card.Controls.Add(progressBarPanel);
        card.Controls.Add(progressLabel);

        if (isLocked && index > 0)
        {
            var prev = lessons[index - 1];
            int required = (prev.WordCount * 80 + 99) / 100;
            string hint = prev.WordCount > 0
                ? $"Nhớ {required}/{prev.WordCount} từ bài {prev.Order} để mở"
                : $"Hoàn thành bài {prev.Order} để mở";

            var hintLabel = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F),
                ForeColor = StudyTheme.Muted,
                Location = new Point(leftX, S(73)),
                Size = new Size(contentWidth, S(20)),
                Text = hint
            };
            card.Controls.Add(hintLabel);
        }

        if (!isLocked)
        {
            var actionButton = new StudyButton
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = isDone ? StudyTheme.Surface : StudyTheme.Teal,
                BorderVisible = isDone,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = isDone ? StudyTheme.Ink : Color.White,
                Location = new Point(cardWidth - S(108), (cardHeight - S(38)) / 2),
                Size = new Size(S(88), S(38)),
                Text = isDone ? "Ôn lại" : "Học"
            };
            actionButton.Click += (_, _) => StudyLesson(lesson.FolderId);
            card.Controls.Add(actionButton);
        }

        return card;
    }

    private void PaintLessonBadge(Graphics g, Rectangle bounds, int order, bool isDone, bool isLocked)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var circleBounds = new RectangleF(1, 1, bounds.Width - 2, bounds.Height - 2);

        Color fill = isDone ? StudyTheme.Teal : (isLocked ? StudyTheme.Divider : StudyTheme.SoftTeal);
        using (var brush = new SolidBrush(fill))
        {
            g.FillEllipse(brush, circleBounds);
        }

        if (isDone)
        {
            using var font = StudyTheme.CreateFont(13F, FontStyle.Bold);
            TextRenderer.DrawText(g, "✓", font, bounds, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        else if (isLocked)
        {
            DrawLockIcon(g, bounds, StudyTheme.Muted);
        }
        else
        {
            using var font = StudyTheme.CreateFont(11F, FontStyle.Bold);
            TextRenderer.DrawText(g, order.ToString(), font, bounds, StudyTheme.DarkTeal,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    private static void DrawLockIcon(Graphics g, Rectangle bounds, Color color)
    {
        var saved = g.Save();
        g.TranslateTransform(bounds.X + bounds.Width / 4f, bounds.Y + bounds.Height / 4f);
        g.ScaleTransform(bounds.Width / 48f, bounds.Height / 48f);

        using var pen = new Pen(color, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawArc(pen, 7, 4, 10, 10, 180, 180);
        g.DrawLine(pen, 7, 9, 7, 11);
        g.DrawLine(pen, 17, 9, 17, 11);
        g.DrawRectangle(pen, 5, 11, 14, 9);

        g.Restore(saved);
    }

    private void PaintProgressBar(Graphics g, Rectangle bounds, float ratio, bool isLocked)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        float radius = bounds.Height / 2f;

        using (var trackPath = StudyTheme.RoundedRectangle(bounds, radius))
        using (var trackBrush = new SolidBrush(StudyTheme.Divider))
        {
            g.FillPath(trackBrush, trackPath);
        }

        if (ratio > 0f && !isLocked)
        {
            float fillWidth = Math.Max(bounds.Height, bounds.Width * ratio);
            var fillRect = new RectangleF(bounds.X, bounds.Y, Math.Min(bounds.Width, fillWidth), bounds.Height);
            using var fillPath = StudyTheme.RoundedRectangle(fillRect, radius);
            using var fillBrush = new SolidBrush(StudyTheme.Teal);
            g.FillPath(fillBrush, fillPath);
        }
    }

    private int GetLessonCardWidth()
    {
        int scrollbarReserve = lessonPanel.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
        // Rộng quá thì nút Học nằm xa tên bài, khó nhìn cùng một hàng
        return Math.Clamp(lessonPanel.ClientSize.Width - scrollbarReserve - S(8), S(420), S(860));
    }

    private void ResizeLessonCards()
    {
        int cardWidth = GetLessonCardWidth();
        foreach (Control control in lessonPanel.Controls)
        {
            if (control is CardPanel card && card.Width != cardWidth)
            {
                card.Width = cardWidth;
            }
        }

        // Khung nhớ bề ngang cũ của thẻ nên vẫn hiện thanh cuộn ngang; tắt bật lại để nó tính lại
        if (lessonPanel.HorizontalScroll.Visible)
        {
            lessonPanel.AutoScroll = false;
            lessonPanel.AutoScroll = true;
        }
    }

    private void ClearLessonPanel()
    {
        while (lessonPanel.Controls.Count > 0)
        {
            var ctrl = lessonPanel.Controls[0];
            lessonPanel.Controls.RemoveAt(0);
            ctrl.Dispose();
        }
    }
}
