using System.Drawing.Drawing2D;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Màn Khóa học. Màn trống từ #35, phần bên trong làm ở #39. Xem docs/04-gui.md.
// Bên trái courseListBox (rộng 260), bên phải courseTitleLabel, courseInfoLabel, lessonPanel.
// Trên cùng để sẵn eventPanel trống cho thư mục theo mùa (#43).
public partial class CourseScreen : UserControl
{
    private const TextFormatFlags CourseTitleFlags = TextFormatFlags.WordBreak
        | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;

    private List<Course> courses = new();
    private readonly Dictionary<int, List<Lesson>> lessonsByCourse = new();

    public CourseScreen()
    {
        InitializeComponent();
        courseListBox.DrawItem += courseListBox_DrawItem;
        courseListBox.SelectedIndexChanged += courseListBox_SelectedIndexChanged;
        courseListBox.Resize += (_, _) => courseListBox.Invalidate();
        eventPanel.Resize += (_, _) => ResizeEventCards();
        lessonPanel.Resize += (_, _) => ResizeLessonCards();
        courseListBox.HandleCreated += (_, _) => UpdateCourseListItemHeight();
        courseListBox.DpiChangedAfterParent += (_, _) => UpdateCourseListItemHeight();
        Load += CourseScreen_Load;
    }

    private void CourseScreen_Load(object? sender, EventArgs e)
    {
        if (DesignMode) return;

        ShowEvents();
        LoadCourses();
    }

    private void UpdateCourseListItemHeight()
    {
        using var graphics = courseListBox.CreateGraphics();
        using var titleFont = new Font(courseListBox.Font, FontStyle.Bold);
        using var subFont = new Font(courseListBox.Font.FontFamily, 9F);
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        int titleHeight = TextRenderer.MeasureText(graphics, "Ag", titleFont, Size.Empty, flags).Height;
        int subHeight = TextRenderer.MeasureText(graphics, "Ag", subFont, Size.Empty, flags).Height;
        courseListBox.ItemHeight = Math.Min(255, titleHeight * 2 + subHeight + S(26));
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
            ClearControls(lessonPanel);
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
        courseInfoLabel.Text = $"{lessons.Count} bài · {totalWords} từ · nhớ 80% số từ của bài trước thì mở bài sau";

        lessonPanel.SuspendLayout();
        ClearControls(lessonPanel);
        if (lessons.Count == 0)
        {
            lessonPanel.Controls.Add(new Label
            {
                AutoSize = true, Margin = new Padding(S(8)), ForeColor = StudyTheme.Slate,
                Text = "Khóa học này chưa có bài. Bạn có thể chọn một khóa khác để học."
            });
        }
        for (int i = 0; i < lessons.Count; i++)
            lessonPanel.Controls.Add(CreateLessonCard(lessons, i));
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
            eventPanel.SuspendLayout();
            ClearControls(eventPanel);

            if (seasonal.Count == 0)
            {
                eventPanel.Visible = false;
                eventPanel.ResumeLayout();
                return;
            }

            int cardHeight = S(78);
            int gap = S(10);
            for (int i = 0; i < seasonal.Count; i++)
            {
                var card = CreateEventCard(seasonal[i], i * (cardHeight + gap), cardHeight);
                eventPanel.Controls.Add(card);
            }

            eventPanel.Height = seasonal.Count * cardHeight + (seasonal.Count - 1) * gap + S(12);
            eventPanel.Visible = true;
            eventPanel.ResumeLayout();
            ResizeEventCards();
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

        var cardBounds = new Rectangle(1, e.Bounds.Y + S(4), courseListBox.ClientSize.Width - 2, e.Bounds.Height - S(8));
        if (cardBounds.Width <= S(24) || cardBounds.Height <= 0) return;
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

        using var titleFont = new Font(courseListBox.Font, FontStyle.Bold);
        using var subFont = new Font(courseListBox.Font.FontFamily, 9F);
        const TextFormatFlags lineFlags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
        int lineHeight = TextRenderer.MeasureText(e.Graphics, "Ag", titleFont, Size.Empty, lineFlags).Height;
        int subHeight = TextRenderer.MeasureText(e.Graphics, "Ag", subFont, Size.Empty, lineFlags).Height;
        int padX = S(12);
        int gap = S(2);
        int width = cardBounds.Width - padX * 2;
        int titleHeight = Math.Min(lineHeight * 2,
            TextRenderer.MeasureText(e.Graphics, course.Title, titleFont, new Size(width, int.MaxValue), CourseTitleFlags).Height);
        int top = cardBounds.Top + Math.Max(0, (cardBounds.Height - titleHeight - subHeight - gap) / 2);

        var titleRect = new Rectangle(cardBounds.Left + padX, top, width, titleHeight);
        TextRenderer.DrawText(e.Graphics, course.Title, titleFont, titleRect,
            isSelected ? StudyTheme.DarkTeal : StudyTheme.Ink, CourseTitleFlags);

        var subRect = new Rectangle(titleRect.Left, titleRect.Bottom + gap, width, subHeight);
        TextRenderer.DrawText(e.Graphics, $"{doneCount}/{totalCount} bài", subFont, subRect,
            isSelected ? StudyTheme.AccentText : StudyTheme.Muted, lineFlags);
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
            BackColor = isLocked ? StudyTheme.Canvas : Color.White,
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
            Text = lesson.WordCount == 0 ? "Chưa có từ" : $"{lesson.LearnedCount}/{lesson.WordCount} đã nhớ"
        };

        card.Controls.Add(badgePanel);
        card.Controls.Add(titleLabel);
        card.Controls.Add(progressBarPanel);
        card.Controls.Add(progressLabel);

        if (isLocked && index > 0)
        {
            var prev = lessons.Take(index).LastOrDefault(item => item.IsUnlocked && item.WordCount > 0) ?? lessons[index - 1];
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
                ForeColor = StudyTheme.Ink,
                Location = new Point(leftX, S(73)),
                Size = new Size(contentWidth, S(20)),
                Text = hint
            };
            card.Controls.Add(hintLabel);
        }

        if (!isLocked && lesson.WordCount > 0)
        {
            var actionButton = new StudyButton
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = isDone ? Color.White : StudyTheme.Teal,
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
            using var font = new Font("Segoe UI", 13F, FontStyle.Bold);
            TextRenderer.DrawText(g, "✓", font, bounds, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        else if (isLocked)
        {
            DrawLockIcon(g, bounds, StudyTheme.Muted);
        }
        else
        {
            using var font = new Font("Segoe UI", 11F, FontStyle.Bold);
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

    private CardPanel CreateEventCard(Folder season, int top, int cardHeight)
    {
        var cards = FlashcardStore.GetByFolder(season.Id);
        int totalWords = cards.Count;
        int learnedCount = cards.Count(c => c.IsLearned);

        int cardWidth = Math.Max(S(420), eventPanel.ClientSize.Width);
        var card = new CardPanel
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = StudyTheme.DeepTeal,
            BorderVisible = false,
            Location = new Point(0, top),
            Size = new Size(cardWidth, cardHeight)
        };

        var iconPanel = new Panel
        {
            BackColor = Color.Transparent,
            Location = new Point(S(18), (cardHeight - S(42)) / 2),
            Size = new Size(S(42), S(42))
        };
        iconPanel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0, 0, iconPanel.Width - 1, iconPanel.Height - 1);
            using var path = StudyTheme.RoundedRectangle(rect, S(10));
            using var bg = new SolidBrush(Color.FromArgb(38, Color.White));
            e.Graphics.FillPath(bg, path);

            int pad = S(10);
            var iconBounds = new Rectangle(pad, pad, iconPanel.Width - pad * 2, iconPanel.Height - pad * 2);
            Icons.Draw(e.Graphics, "gift", iconBounds, Color.White);
        };

        int leftX = S(76);
        int rightBlockWidth = S(320);
        int textWidth = Math.Max(S(140), cardWidth - leftX - rightBlockWidth - S(12));

        string endText = season.EndDate.HasValue ? $"ĐANG DIỄN RA · ĐẾN {season.EndDate.Value:dd/MM}" : "ĐANG DIỄN RA";
        var captionLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(leftX, S(14)),
            Size = new Size(textWidth, S(18)),
            Text = endText
        };

        var titleLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(leftX, S(34)),
            Size = new Size(textWidth, S(28)),
            Text = season.Name
        };

        var progressBarPanel = new Panel
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BackColor = Color.Transparent,
            Location = new Point(cardWidth - S(320), (cardHeight - S(7)) / 2),
            Size = new Size(S(110), S(7))
        };
        float ratio = totalWords == 0 ? 0f : Math.Min(1f, (float)learnedCount / totalWords);
        progressBarPanel.Paint += (_, e) => PaintProgressBar(e.Graphics, progressBarPanel.ClientRectangle, ratio, false, Color.FromArgb(60, Color.White), StudyTheme.SoftTeal);

        var progressLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.White,
            Location = new Point(cardWidth - S(198), (cardHeight - S(22)) / 2),
            Size = new Size(S(96), S(22)),
            Text = $"{learnedCount}/{totalWords} đã nhớ",
            TextAlign = ContentAlignment.MiddleLeft
        };

        var studyButton = new StudyButton
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BackColor = Color.White,
            BorderVisible = false,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = StudyTheme.DarkTeal,
            Location = new Point(cardWidth - S(94), (cardHeight - S(36)) / 2),
            Size = new Size(S(76), S(36)),
            Text = "Học"
        };
        studyButton.Click += (_, _) => StudyLesson(season.Id);

        card.Controls.Add(iconPanel);
        card.Controls.Add(captionLabel);
        card.Controls.Add(titleLabel);
        card.Controls.Add(progressBarPanel);
        card.Controls.Add(progressLabel);
        card.Controls.Add(studyButton);

        return card;
    }

    private void ResizeEventCards()
    {
        int cardWidth = Math.Max(S(420), eventPanel.ClientSize.Width);
        foreach (Control control in eventPanel.Controls)
        {
            if (control is CardPanel card && card.Width != cardWidth)
            {
                card.Width = cardWidth;
            }
        }
    }

    private void PaintProgressBar(Graphics g, Rectangle bounds, float ratio, bool isLocked)
    {
        PaintProgressBar(g, bounds, ratio, isLocked, StudyTheme.Divider, StudyTheme.Teal);
    }

    private void PaintProgressBar(Graphics g, Rectangle bounds, float ratio, bool isLocked, Color trackColor, Color fillColor)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        float radius = bounds.Height / 2f;

        using (var trackPath = StudyTheme.RoundedRectangle(bounds, radius))
        using (var trackBrush = new SolidBrush(trackColor))
        {
            g.FillPath(trackBrush, trackPath);
        }

        if (ratio > 0f && !isLocked)
        {
            float fillWidth = Math.Max(bounds.Height, bounds.Width * ratio);
            var fillRect = new RectangleF(bounds.X, bounds.Y, Math.Min(bounds.Width, fillWidth), bounds.Height);
            using var fillPath = StudyTheme.RoundedRectangle(fillRect, radius);
            using var fillBrush = new SolidBrush(fillColor);
            g.FillPath(fillBrush, fillPath);
        }
    }

    private int GetLessonCardWidth()
    {
        int scrollbarReserve = lessonPanel.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
        return Math.Max(S(420), lessonPanel.ClientSize.Width - scrollbarReserve - S(8));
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
    }

    private void ClearControls(Control container)
    {
        while (container.Controls.Count > 0)
        {
            var ctrl = container.Controls[0];
            container.Controls.RemoveAt(0);
            ctrl.Dispose();
        }
    }
}
