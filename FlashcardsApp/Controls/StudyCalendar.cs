using System.ComponentModel;
using System.Globalization;

namespace FlashcardsApp;

// Lịch các ngày có học ở màn Hồ sơ: mỗi cột là một tuần, mỗi ô là một ngày, ngày có học thì tô xanh.
// Cột cuối là tuần này. Khung càng cao thì ô càng to, càng rộng thì hiện càng nhiều tuần.
public class StudyCalendar : Control
{
    private const int LabelWidth = 30;
    private const int LabelHeight = 22;

    private HashSet<DateTime> studyDays = [];

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public HashSet<DateTime> StudyDays
    {
        get => studyDays;
        set { studyDays = value; Invalidate(); }
    }

    public StudyCalendar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = StudyTheme.Surface;
        Font = new Font("Segoe UI", 8.5F);
        Size = new Size(506, 148);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var step = (Height - Px(LabelHeight)) / 7;
        var gap = step * 2 / 9;
        var cellSize = step - gap;
        var weekCount = (Width - Px(LabelWidth) + gap) / Math.Max(1, step);
        if (weekCount <= 0) return;

        var today = DateTime.Today;
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7)); // thứ Hai của tuần này
        var firstMonday = monday.AddDays(-7 * (weekCount - 1));

        const TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter;
        foreach (var (row, name) in new[] { (0, "T2"), (2, "T4"), (4, "T6") })
            TextRenderer.DrawText(g, name, Font, new Rectangle(0, Px(LabelHeight) + row * step, Px(LabelWidth), cellSize), StudyTheme.Muted, flags);

        using var studied = new SolidBrush(StudyTheme.Teal);
        using var missed = new SolidBrush(StudyTheme.Divider);
        for (var week = 0; week < weekCount; week++)
        {
            var left = Px(LabelWidth) + week * step;
            for (var row = 0; row < 7; row++)
            {
                var day = firstMonday.AddDays(week * 7 + row);
                if (day > today) break;

                if (day.Day == 1 && week < weekCount - 1)
                    TextRenderer.DrawText(g, "Thg " + day.Month.ToString(CultureInfo.InvariantCulture), Font,
                        new Rectangle(left, 0, step * 3, Px(16)), StudyTheme.Muted, flags);

                var cell = new Rectangle(left, Px(LabelHeight) + row * step, cellSize, cellSize);
                using var path = StudyTheme.RoundedRectangle(cell, Px(3));
                g.FillPath(studyDays.Contains(day) ? studied : missed, path);
            }
        }
    }

    private int Px(float value)
    {
        return (int)Math.Round(StudyTheme.Scale(this, value));
    }
}
