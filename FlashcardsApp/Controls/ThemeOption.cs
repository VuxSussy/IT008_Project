using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FlashcardsApp;

// Ô chọn chế độ màu ở màn Cài đặt: hình thu nhỏ của cửa sổ app, tên chế độ (Text) bên dưới.
// Hình luôn vẽ đúng màu của chế độ mà nó đại diện, dù app đang ở chế độ nào.
public class ThemeOption : ClickableControl
{
    private const float DesignWidth = 226; // các số đo trong DrawWindow tính theo hình rộng 226

    private bool selected;

    [DefaultValue(ThemeMode.Light)]
    public ThemeMode Mode { get; set; }

    [DefaultValue(false)]
    public bool Selected
    {
        get => selected;
        set { selected = value; Invalidate(); }
    }

    public ThemeOption()
    {
        AccessibleRole = AccessibleRole.RadioButton;
        Font = new Font("Segoe UI", 10F);
        Size = new Size(180, 146);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? StudyTheme.Canvas);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var preview = new Rectangle(Px(2), Px(2), Width - Px(4), Height - Px(36));
        using (var path = StudyTheme.RoundedRectangle(preview, Px(10)))
        {
            var saved = g.Save();
            g.SetClip(path);
            DrawWindow(g, preview, Mode == ThemeMode.Dark);
            if (Mode == ThemeMode.System)
            {
                // Nửa trái sáng, nửa phải tối
                g.IntersectClip(new Rectangle(preview.X + preview.Width / 2, preview.Y, preview.Width, preview.Height));
                DrawWindow(g, preview, true);
            }
            g.Restore(saved);

            var borderColor = Selected ? StudyTheme.AccentText : Hovered ? StudyTheme.Muted : StudyTheme.Line;
            using var border = new Pen(borderColor, Selected ? Px(2) : 1);
            g.DrawPath(border, path);
        }

        TextRenderer.DrawText(g, Text, Font, new Rectangle(0, preview.Bottom + Px(6), Width, Px(24)),
            Selected ? StudyTheme.Ink : StudyTheme.Slate,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        DrawFocus(g, ClientRectangle);
    }

    // Cột menu bên trái, một thẻ từ có vạch đỏ và nút học bên phải
    private static void DrawWindow(Graphics g, Rectangle bounds, bool dark)
    {
        var (canvas, surface, line, ink, warning) = StudyTheme.GetPalette(dark);
        using var canvasBrush = new SolidBrush(canvas);
        using var surfaceBrush = new SolidBrush(surface);
        using var lineBrush = new SolidBrush(line);
        using var inkBrush = new SolidBrush(ink);
        using var tealBrush = new SolidBrush(StudyTheme.Teal);
        using var redBrush = new SolidBrush(warning);

        var scale = bounds.Width / DesignWidth;
        void Fill(Brush brush, float x, float y, float width, float height)
        {
            g.FillRectangle(brush, bounds.X + x * scale, bounds.Y + y * scale, width * scale, height * scale);
        }

        g.FillRectangle(canvasBrush, bounds);
        Fill(surfaceBrush, 0, 0, 56, 200);
        Fill(tealBrush, 12, 14, 10, 10);
        for (var y = 36; y <= 100; y += 16)
            Fill(lineBrush, 12, y, 32, 5);

        Fill(surfaceBrush, 74, 26, 88, 62);
        Fill(inkBrush, 83, 38, 40, 8);
        Fill(redBrush, 74, 54, 88, 1.5f);
        Fill(lineBrush, 83, 64, 56, 4);
        Fill(lineBrush, 83, 75, 44, 4);
        Fill(tealBrush, 172, 26, 38, 14);
        Fill(lineBrush, 74, 104, 136, 6);
        Fill(tealBrush, 74, 104, 60, 6);
    }
}
