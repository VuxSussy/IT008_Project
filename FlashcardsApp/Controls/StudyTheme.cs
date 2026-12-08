using System.Drawing.Drawing2D;

namespace FlashcardsApp;

// Màu dùng chung cho cả app. Màn nào cần màu thì lấy ở đây, không tự gõ mã màu,
// để các màn trông giống nhau (docs/02-quy-uoc-code.md, quy tắc 8).
internal static partial class StudyTheme
{
    private static readonly ThemeColor ink = new(Color.FromArgb(15, 23, 42), Color.FromArgb(236, 234, 228));
    private static readonly ThemeColor slate = new(Color.FromArgb(51, 65, 85), Color.FromArgb(190, 187, 179));
    private static readonly ThemeColor muted = new(Color.FromArgb(93, 105, 125), Color.FromArgb(149, 146, 138));
    private static readonly ThemeColor teal = new(Color.FromArgb(15, 118, 110), Color.FromArgb(47, 111, 102));
    private static readonly ThemeColor darkTeal = new(Color.FromArgb(17, 78, 74), Color.FromArgb(226, 232, 226));
    private static readonly ThemeColor softTeal = new(Color.FromArgb(227, 245, 241), Color.FromArgb(50, 53, 50));
    private static readonly ThemeColor line = new(Color.FromArgb(224, 229, 235), Color.FromArgb(58, 57, 54));
    private static readonly ThemeColor canvas = new(Color.FromArgb(247, 249, 250), Color.FromArgb(27, 27, 25));
    private static readonly ThemeColor surface = new(Color.White, Color.FromArgb(36, 36, 34));
    private static readonly ThemeColor warning = new(Color.FromArgb(194, 65, 12), Color.FromArgb(211, 146, 88));
    private static readonly ThemeColor error = new(Color.Firebrick, Color.FromArgb(226, 124, 116));
    private static readonly ThemeColor darkWarning = new(Color.FromArgb(154, 52, 18), Color.FromArgb(232, 190, 160));
    private static readonly ThemeColor softWarning = new(Color.FromArgb(255, 237, 222), Color.FromArgb(62, 48, 40));
    private static readonly ThemeColor deepTeal = new(Color.FromArgb(19, 84, 78), Color.FromArgb(58, 84, 78));
    private static readonly ThemeColor gold = new(Color.FromArgb(183, 121, 31), Color.FromArgb(214, 178, 104));
    private static readonly ThemeColor darkGold = new(Color.FromArgb(113, 66, 15), Color.FromArgb(232, 208, 158));
    private static readonly ThemeColor softGold = new(Color.FromArgb(255, 247, 224), Color.FromArgb(58, 51, 37));
    private static readonly ThemeColor blue = new(Color.FromArgb(30, 58, 138), Color.FromArgb(168, 182, 214));
    private static readonly ThemeColor softBlue = new(Color.FromArgb(227, 233, 251), Color.FromArgb(52, 56, 66));
    private static readonly ThemeColor divider = new(Color.FromArgb(238, 242, 243), Color.FromArgb(45, 45, 42));

    public static Color Ink => ink.Current;
    public static Color Slate => slate.Current;
    public static Color Muted => muted.Current;
    public static Color Teal => teal.Current;
    public static Color DarkTeal => darkTeal.Current;
    public static Color SoftTeal => softTeal.Current;
    public static Color Line => line.Current;
    public static Color Canvas => canvas.Current;
    public static Color Surface => surface.Current;
    public static Color Warning => warning.Current;
    public static Color Error => error.Current;
    public static Color DarkWarning => darkWarning.Current;
    public static Color SoftWarning => softWarning.Current;
    public static Color DeepTeal => deepTeal.Current;
    public static Color Gold => gold.Current;
    public static Color DarkGold => darkGold.Current;
    public static Color SoftGold => softGold.Current;
    public static Color Blue => blue.Current;
    public static Color SoftBlue => softBlue.Current;
    public static Color Divider => divider.Current;

    // Lớp đen trong suốt phủ lên phần app nằm dưới Cài đặt hoặc hộp thoại
    public static Color Shade => Color.FromArgb(IsDark ? 150 : 120, Color.Black);

    // Thẻ giấy ở màn Tổng quan: chế độ tối vẫn là giấy, chỉ dịu bớt, nên chữ và dòng kẻ có màu riêng
    public static Color Paper => IsDark ? Color.FromArgb(214, 209, 197) : surface.Light;
    public static Color PaperBack => IsDark ? Color.FromArgb(171, 166, 154) : divider.Light;
    public static Color PaperEdge => IsDark ? Color.FromArgb(150, 145, 133) : line.Light;
    public static Color PaperInk => IsDark ? Color.FromArgb(33, 32, 29) : ink.Light;
    public static Color PaperNote => IsDark ? Color.FromArgb(82, 78, 70) : slate.Light;
    public static Color PaperRedRule => IsDark ? Color.FromArgb(178, 78, 48) : warning.Light;
    public static Color PaperBlueRule => IsDark ? Color.FromArgb(178, 184, 192) : softBlue.Light;

    private static readonly ThemeColor[] colors =
    [
        ink, slate, muted, teal, darkTeal,
        softTeal, line, canvas, surface, warning,
        error, darkWarning, softWarning, deepTeal, gold,
        darkGold, softGold, blue, softBlue, divider,
        new(Color.FromArgb(226, 232, 240), Color.FromArgb(62, 61, 58)),
        new(Color.FromArgb(203, 213, 225), Color.FromArgb(82, 80, 76)),
        new(Color.FromArgb(241, 245, 249), Color.FromArgb(42, 42, 39)),
        new(Color.FromArgb(248, 250, 252), Color.FromArgb(39, 39, 37)),
        new(Color.FromArgb(100, 116, 139), Color.FromArgb(158, 155, 147)),
        new(Color.FromArgb(71, 85, 105), Color.FromArgb(172, 169, 161)),
        new(Color.FromArgb(55, 73, 92), Color.FromArgb(180, 177, 169)),
        new(Color.FromArgb(30, 41, 59), Color.FromArgb(228, 226, 219)),
        new(Color.FromArgb(220, 38, 38), Color.FromArgb(229, 128, 120)),
        new(Color.FromArgb(55, 48, 163), Color.FromArgb(178, 172, 212)),
        new(Color.PeachPuff, Color.FromArgb(70, 52, 42)),
    ];

    // Đổi số đo trên màn 100% sang màn đang dùng. Ví dụ màn 150% thì Scale(this, 10) = 15.
    // Mọi số đo khi tự vẽ đều đi qua hàm này, để app không bị nhỏ xíu trên laptop màn nét.
    public static float Scale(Control control, float value)
    {
        return value * control.DeviceDpi / 96f;
    }

    // Màu của một chế độ cho trước, dùng khi vẽ hình xem trước ở màn Cài đặt
    internal static (Color Canvas, Color Surface, Color Line, Color Ink, Color Warning) GetPalette(bool dark)
    {
        return dark
            ? (canvas.Dark, surface.Dark, line.Dark, ink.Dark, warning.Dark)
            : (canvas.Light, surface.Light, line.Light, ink.Light, warning.Light);
    }

    // Viền bo góc cho control đang được chọn bằng phím Tab
    public static void DrawFocusRing(Graphics g, Control control, Rectangle bounds, float radius, Color color)
    {
        using var path = RoundedRectangle(bounds, Scale(control, radius));
        using var pen = new Pen(color, Scale(control, 1.5f));
        g.DrawPath(pen, path);
    }

    // Màu nền khi rê chuột: pha thêm một ít màu chữ, nên nền sáng thì tối đi, nền tối thì sáng lên.
    // ControlPaint.Dark không dùng được ở đây vì nó biến nền trắng thành xám đậm.
    public static Color Hover(Color color, float amount = .05f)
    {
        int Mix(int from, int to) => (int)Math.Round(from + (to - from) * amount);
        return Color.FromArgb(color.A, Mix(color.R, Ink.R), Mix(color.G, Ink.G), Mix(color.B, Ink.B));
    }

    // Hình chữ nhật bo 4 góc, dùng để vẽ nền nút, khung, nhãn.
    // Nhớ viết "using var path = ..." để hình được giải phóng sau khi vẽ.
    public static GraphicsPath RoundedRectangle(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        var diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (diameter <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        // Vẽ 4 cung tròn ở 4 góc theo chiều kim đồng hồ, bắt đầu từ góc trên bên trái
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
