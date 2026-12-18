using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FlashcardsApp;

// Ô tài khoản ở cuối menu: hình tròn có chữ cái đầu, tên và loại tài khoản.
// Bấm vào thì mở hồ sơ. Gán Text là tên đăng nhập, Role là "User" hoặc "Admin".
public class AccountButton : ClickableControl
{
    private string role = "";
    private bool selected;

    [DefaultValue("")]
    public string Role
    {
        get => role;
        set { role = value; Invalidate(); }
    }

    // Màn Hồ sơ đang mở
    [DefaultValue(false)]
    public bool Selected
    {
        get => selected;
        set { selected = value; Invalidate(); }
    }

    public AccountButton()
    {
        BackColor = StudyTheme.Surface;
        ForeColor = StudyTheme.Ink;
        Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        Size = new Size(163, 52);
        AccessibleName = "Hồ sơ";
    }

    // Vẽ theo thứ tự: nền → hình tròn và chữ cái đầu → tên và loại tài khoản
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var background = Selected ? StudyTheme.SoftTeal : BackColor;
        if (Hovered) background = StudyTheme.Hover(background);
        using (var path = StudyTheme.RoundedRectangle(new RectangleF(1, 1, Width - 2, Height - 2), Px(8)))
        using (var brush = new SolidBrush(background))
            g.FillPath(brush, path);

        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
            | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
        var circle = new Rectangle(Px(8), (Height - Px(32)) / 2, Px(32), Px(32));
        using (var teal = new SolidBrush(StudyTheme.Teal))
            g.FillEllipse(teal, circle);
        var letter = Text.Length > 0 ? Text[..1].ToUpper() : "";
        TextRenderer.DrawText(g, letter, Font, circle, Color.White, flags | TextFormatFlags.HorizontalCenter);

        var textLeft = circle.Right + Px(10);
        var textWidth = Width - Px(8) - textLeft;
        TextRenderer.DrawText(g, Text, Font, new Rectangle(textLeft, Px(7), textWidth, Height / 2 - Px(6)), ForeColor, flags);
        using var roleFont = StudyTheme.CreateFont(9F);
        TextRenderer.DrawText(g, Role, roleFont, new Rectangle(textLeft, Height / 2, textWidth, Height / 2 - Px(6)), StudyTheme.Muted, flags);

        DrawFocus(g, Rectangle.Inflate(ClientRectangle, -Px(2), -Px(2)));
    }
}
