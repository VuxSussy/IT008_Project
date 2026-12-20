using System.ComponentModel;

namespace FlashcardsApp;

// Cả bộ từ nhìn từ cạnh bên, mỗi vạch là một từ: xanh là đã nhớ, cam là cần ôn, xám là chưa học.
// Nhiều từ quá thì các vạch dính lại thành ba đoạn dài theo tỉ lệ. Text là chữ ở góc phải bên dưới.
public class DeckStrip : ClickableControl
{
    private int learnedCount;
    private int reviewCount;
    private int newCount;

    [DefaultValue(0)]
    public int LearnedCount
    {
        get => learnedCount;
        set { learnedCount = value; Invalidate(); }
    }

    // Số từ lần gần nhất chọn Quên, Khó hoặc gõ sai
    [DefaultValue(0)]
    public int ReviewCount
    {
        get => reviewCount;
        set { reviewCount = value; Invalidate(); }
    }

    [DefaultValue(0)]
    public int NewCount
    {
        get => newCount;
        set { newCount = value; Invalidate(); }
    }

    public DeckStrip()
    {
        Font = new Font("Segoe UI", 10F);
        Size = new Size(790, 46);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? StudyTheme.Canvas);

        DrawCards(g);
        DrawLegend(g);
        DrawFocus(g, ClientRectangle);
    }

    private void DrawCards(Graphics g)
    {
        var total = LearnedCount + ReviewCount + NewCount;
        var height = Height - Px(32); // dòng chú thích bên dưới cao 24, cách 8
        using var newBrush = new SolidBrush(StudyTheme.Line);
        if (total == 0)
        {
            g.FillRectangle(newBrush, 0, 0, Width, height);
            return;
        }

        using var learnedBrush = new SolidBrush(StudyTheme.Teal);
        using var reviewBrush = new SolidBrush(StudyTheme.Warning);
        var gap = Px(3);
        var step = (Width + gap) / (float)total;
        if (step < gap * 2)
        {
            // Vạch mỏng hơn khe hở thì bỏ khe, vẽ liền ba đoạn
            gap = 0;
            step = Width / (float)total;
        }

        for (var i = 0; i < total; i++)
        {
            var brush = i < LearnedCount ? learnedBrush : i < LearnedCount + ReviewCount ? reviewBrush : newBrush;
            var left = (int)Math.Round(i * step);
            var right = (int)Math.Round((i + 1) * step) - gap;
            g.FillRectangle(brush, left, 0, right - left, height);
        }
    }

    private void DrawLegend(Graphics g)
    {
        const TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter;
        var top = Height - Px(24);
        var height = Px(22);
        var left = 0;

        foreach (var (count, name, color) in new[]
        {
            (LearnedCount, "đã nhớ", StudyTheme.Teal),
            (ReviewCount, "cần ôn", StudyTheme.Warning),
            (NewCount, "chưa học", StudyTheme.Line),
        })
        {
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, left, top + (height - Px(10)) / 2, Px(10), Px(10));
            left += Px(17);

            var text = $"{count} {name}";
            var width = TextRenderer.MeasureText(g, text, Font, Size.Empty, flags).Width;
            TextRenderer.DrawText(g, text, Font, new Rectangle(left, top, width, height), StudyTheme.Slate, flags);
            left += width + Px(22);
        }

        using var linkFont = new Font(Font, Hovered ? FontStyle.Underline : FontStyle.Regular);
        TextRenderer.DrawText(g, Text, linkFont, new Rectangle(left, top, Width - left - Px(1), height), StudyTheme.AccentText,
            flags | TextFormatFlags.Right);
    }
}
