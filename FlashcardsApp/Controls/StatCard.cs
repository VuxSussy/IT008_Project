using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FlashcardsApp;

// Ô số liệu ở màn Hồ sơ: biểu tượng, tên (Text), con số lớn (Value), bên dưới là đường biểu diễn các lần gần đây
// hoặc thanh tiến độ.
public class StatCard : Control
{
    private string value = "";
    private IReadOnlyList<int> points = [];
    private float progress = -1;

    [DefaultValue("")]
    public string IconName { get; set; } = "";

    [DefaultValue("")]
    public string Value
    {
        get => value;
        set { this.value = value; Invalidate(); }
    }

    // Các kết quả từ cũ đến mới. Dưới 2 kết quả thì chỉ có đường nền.
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<int> Points
    {
        get => points;
        set { points = value; Invalidate(); }
    }

    // Phần đã xong từ 0 đến 1, vẽ thành thanh ngang thay cho đường biểu diễn. Số âm là không dùng.
    [DefaultValue(-1F)]
    public float Progress
    {
        get => progress;
        set { progress = value; Invalidate(); }
    }

    public StatCard()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = StudyTheme.Surface;
        ForeColor = StudyTheme.Ink;
        Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        Size = new Size(168, 136);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        Invalidate();
        base.OnTextChanged(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? StudyTheme.Canvas);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var path = StudyTheme.RoundedRectangle(new RectangleF(.5f, .5f, Width - 1, Height - 1), Px(12)))
        using (var brush = new SolidBrush(BackColor))
        using (var border = new Pen(StudyTheme.Line))
        {
            g.FillPath(brush, path);
            g.DrawPath(border, path);
        }

        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
            | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
        Icons.Draw(g, IconName, new Rectangle(Px(16), Px(22), Px(28), Px(28)), StudyTheme.AccentText);
        var left = Px(56);
        using (var captionFont = StudyTheme.CreateFont(9.5F))
            TextRenderer.DrawText(g, Text, captionFont, new Rectangle(left, Px(14), Width - left - Px(10), Px(18)), StudyTheme.Slate, flags);
        TextRenderer.DrawText(g, Value, Font, new Rectangle(left, Px(31), Width - left - Px(10), Px(32)), ForeColor, flags);

        var chart = new Rectangle(Px(16), Px(78), Width - Px(32), Height - Px(78 + 16));
        if (Progress >= 0) DrawProgress(g, chart);
        else DrawPoints(g, chart);
    }

    private void DrawProgress(Graphics g, Rectangle area)
    {
        var bar = new Rectangle(area.X, area.Bottom - Px(10), area.Width, Px(8));
        using (var path = StudyTheme.RoundedRectangle(bar, Px(4)))
        using (var brush = new SolidBrush(StudyTheme.Divider))
            g.FillPath(brush, path);

        bar.Width = (int)(bar.Width * Math.Min(Progress, 1));
        if (bar.Width < bar.Height) return;
        using var donePath = StudyTheme.RoundedRectangle(bar, Px(4));
        using var doneBrush = new SolidBrush(StudyTheme.Teal);
        g.FillPath(doneBrush, donePath);
    }

    private void DrawPoints(Graphics g, Rectangle area)
    {
        using var basePen = new Pen(StudyTheme.Line, Px(1));
        g.DrawLine(basePen, area.Left, area.Bottom, area.Right, area.Bottom);
        if (Points.Count < 2) return;

        var highest = Math.Max(1, Points.Max());
        var line = Points.Select((point, index) => new PointF(
            area.Left + index * area.Width / (float)(Points.Count - 1),
            area.Bottom - point * area.Height / (float)highest)).ToArray();

        using (var fill = new SolidBrush(Color.FromArgb(28, StudyTheme.AccentText)))
            g.FillPolygon(fill, [new PointF(area.Left, area.Bottom), .. line, new PointF(area.Right, area.Bottom)]);
        using var pen = new Pen(StudyTheme.AccentText, Px(2)) { LineJoin = LineJoin.Round };
        g.DrawLines(pen, line);
    }

    private int Px(float value)
    {
        return (int)Math.Round(StudyTheme.Scale(this, value));
    }
}
