using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FlashcardsApp;

// Ô hoạt động ở màn Tổng quan: hình ở trên, tên và dòng giải thích ở giữa, nút ở dưới.
// Cả ô là một nút lớn, bấm chỗ nào cũng chạy sự kiện Click. Text là tên hoạt động.
public class ActivityCard : ClickableControl
{
    // Phần dưới hình trên ô cỡ gốc 170 x 268: tên, dòng giải thích và nút
    private const int TextHeight = 130;

    private string detail = "";
    private string buttonText = "";
    private string pictureText = "";
    private string pictureNote = "";
    private float progress;
    private bool?[] answers = [];

    [DefaultValue(ActivityPicture.Answers)]
    public ActivityPicture Picture { get; set; }

    [DefaultValue("")]
    public string Detail
    {
        get => detail;
        set { detail = value; Invalidate(); }
    }

    [DefaultValue("")]
    public string ButtonText
    {
        get => buttonText;
        set { buttonText = value; Invalidate(); }
    }

    // Chữ lớn trong hình, ví dụ "8/10" hoặc một từ tiếng Anh
    [DefaultValue("")]
    public string PictureText
    {
        get => pictureText;
        set { pictureText = value; Invalidate(); }
    }

    // Chữ nhỏ dưới từ trên thẻ giấy
    [DefaultValue("")]
    public string PictureNote
    {
        get => pictureNote;
        set { pictureNote = value; Invalidate(); }
    }

    // Phần đã xong của vòng tròn, từ 0 đến 1
    [DefaultValue(0F)]
    public float Progress
    {
        get => progress;
        set { progress = Math.Clamp(value, 0, 1); Invalidate(); }
    }

    // Kết quả từng câu: true là đúng, false là sai, null là chưa làm
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool?[] Answers
    {
        get => answers;
        set { answers = value; Invalidate(); }
    }

    public ActivityCard()
    {
        BackColor = StudyTheme.Canvas;
        ForeColor = StudyTheme.Ink;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        Size = new Size(170, 268);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? StudyTheme.Surface);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var path = StudyTheme.RoundedRectangle(new RectangleF(.5f, .5f, Width - 1, Height - 1), Px(10)))
        using (var brush = new SolidBrush(BackColor))
            g.FillPath(brush, path);

        // Ô to hơn cỡ gốc thì chữ to theo một nửa mức đó, phần còn lại dành cho hình
        var zoom = 1 + (Math.Clamp(Math.Min(Height / (float)Px(268), Width / (float)Px(170)), 1, 1.3f) - 1) * .5f;
        var picture = new Rectangle(Px(14), Px(14), Width - Px(28), Height - Px(14) - Px(TextHeight * zoom));
        switch (Picture)
        {
            case ActivityPicture.Answers: DrawAnswers(g, picture); break;
            case ActivityPicture.Ring: DrawRing(g, picture); break;
            case ActivityPicture.Paper: DrawPaper(g, picture); break;
        }

        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
            | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
        var left = Px(14);
        var width = Width - left * 2;
        using (var titleFont = StudyTheme.CreateFont(Font.Size * zoom, FontStyle.Bold))
            TextRenderer.DrawText(g, Text, titleFont, new Rectangle(left, picture.Bottom + Px(16 * zoom), width, Px(24 * zoom)), ForeColor, flags);
        using (var detailFont = StudyTheme.CreateFont(9.5F * zoom))
            TextRenderer.DrawText(g, Detail, detailFont, new Rectangle(left, picture.Bottom + Px(40 * zoom), width, Px(22 * zoom)), StudyTheme.Slate, flags);

        var buttonHeight = Px(40 * zoom);
        DrawButton(g, new Rectangle(left, Height - Px(14) - buttonHeight, width, buttonHeight), zoom);
    }

    // Hình được vẽ to gấp mấy lần cỡ gốc 142 x 124
    private float PictureZoom(Rectangle area)
    {
        return Math.Clamp(Math.Min(area.Height / (float)Px(124), area.Width / (float)Px(142)), 1, 1.35f);
    }

    private void DrawButton(Graphics g, Rectangle bounds, float zoom)
    {
        var background = Hovered && Enabled ? StudyTheme.Hover(StudyTheme.Surface) : StudyTheme.Surface;
        using var path = StudyTheme.RoundedRectangle(bounds, Px(8));
        using var brush = new SolidBrush(background);
        using var pen = new Pen(StudyTheme.Line);
        g.FillPath(brush, path);
        g.DrawPath(pen, path);

        using var font = StudyTheme.CreateFont(10F * zoom, FontStyle.Bold);
        TextRenderer.DrawText(g, ButtonText, font, bounds, Enabled ? StudyTheme.DarkTeal : StudyTheme.Muted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        DrawFocus(g, Rectangle.Inflate(bounds, -Px(2), -Px(2)));
    }

    // Điểm in lớn, bên dưới là hai hàng năm ô tròn
    private void DrawAnswers(Graphics g, Rectangle area)
    {
        var zoom = PictureZoom(area);
        var y = area.Y + (area.Height - Px(124 * zoom)) / 2;
        using var font = StudyTheme.CreateFont(22F * zoom, FontStyle.Bold);
        TextRenderer.DrawText(g, PictureText, font, new Rectangle(area.X, y + Px(6 * zoom), area.Width, Px(48 * zoom)), StudyTheme.Ink,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        var size = Px(15 * zoom);
        var gap = Px(8 * zoom);
        var left = area.X + (area.Width - size * 5 - gap * 4) / 2;
        var top = y + Px(66 * zoom);
        using var correct = new SolidBrush(StudyTheme.Teal);
        using var wrong = new SolidBrush(StudyTheme.Warning);
        using var emptyPen = new Pen(StudyTheme.Muted, Px(1.5f * zoom));
        for (var i = 0; i < Math.Min(Answers.Length, 10); i++)
        {
            var circle = new Rectangle(left + i % 5 * (size + gap), top + i / 5 * (size + gap), size, size);
            if (Answers[i] is { } isCorrect) g.FillEllipse(isCorrect ? correct : wrong, circle);
            else g.DrawEllipse(emptyPen, circle);
        }
    }

    private void DrawRing(Graphics g, Rectangle area)
    {
        var zoom = PictureZoom(area);
        var thickness = Px(10 * zoom);
        var size = Math.Min(Math.Min(area.Width, area.Height), Px(124 * zoom)) - thickness;
        var ring = new Rectangle(area.X + (area.Width - size) / 2, area.Y + (area.Height - size) / 2, size, size);
        using (var emptyPen = new Pen(StudyTheme.Line, thickness))
            g.DrawEllipse(emptyPen, ring);
        if (Progress > 0)
        {
            using var donePen = new Pen(StudyTheme.Teal, thickness);
            g.DrawArc(donePen, ring, -90, 360 * Progress);
        }

        using var font = StudyTheme.CreateFont(16F * zoom, FontStyle.Bold);
        TextRenderer.DrawText(g, PictureText, font, ring, StudyTheme.Ink,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }

    // Thẻ giấy kẻ dòng thu nhỏ, cùng kiểu với WordCard
    private void DrawPaper(Graphics g, Rectangle area)
    {
        var zoom = PictureZoom(area);
        // Ô rộng thì thẻ vẫn giữ dáng tấm thẻ, nằm giữa ô
        var paperHeight = Math.Min(area.Height - Px(20), Px(104 * zoom));
        var paperWidth = Math.Min(area.Width, paperHeight * 17 / 10);
        var paper = new Rectangle(area.X + (area.Width - paperWidth) / 2, area.Y + (area.Height - paperHeight) / 2, paperWidth, paperHeight);
        using (var path = StudyTheme.RoundedRectangle(paper, Px(5)))
        using (var brush = new SolidBrush(StudyTheme.Paper))
        using (var edge = new Pen(StudyTheme.PaperEdge))
        {
            g.FillPath(brush, path);
            g.DrawPath(edge, path);
        }

        var ruleTop = paper.Y + paper.Height * 58 / 100;
        using (var rule = new Pen(StudyTheme.PaperRedRule, Px(1)))
            g.DrawLine(rule, paper.X + 1, ruleTop, paper.Right - 1, ruleTop);

        const TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding
            | TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter;
        using var wordFont = StudyTheme.CreateFont(14F * zoom, FontStyle.Bold);
        using var noteFont = StudyTheme.CreateFont(9.5F * zoom);
        TextRenderer.DrawText(g, PictureText, wordFont, new Rectangle(paper.X + Px(8), paper.Y, paper.Width - Px(16), ruleTop - paper.Y - Px(4)),
            StudyTheme.PaperInk, flags | TextFormatFlags.Bottom);
        TextRenderer.DrawText(g, PictureNote, noteFont, new Rectangle(paper.X + Px(8), ruleTop, paper.Width - Px(16), paper.Bottom - ruleTop),
            StudyTheme.PaperNote, flags | TextFormatFlags.VerticalCenter);
    }
}
