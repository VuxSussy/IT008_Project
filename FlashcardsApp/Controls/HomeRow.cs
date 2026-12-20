using System.ComponentModel;

namespace FlashcardsApp;

// Một dòng bấm được trong danh sách ở màn Tổng quan, đọc như một dòng mục lục:
// biểu tượng, tên màn, dòng giải thích, rồi con số và mũi tên ở mép phải.
// Kéo từ Toolbox vào, chỉnh IconName, Text, Detail, Value trong Properties; bắt sự kiện Click như nút thường.
public class HomeRow : ClickableControl
{
    // Dòng giải thích của mọi dòng bắt đầu ở cùng một chỗ để mắt đọc dọc xuống được
    private const int TitleLeft = 54;
    private const int DetailLeft = 270;

    private string iconName = "";
    private string detail = "";
    private string value = "";
    private bool dividerVisible = true;
    private string number = "";

    // Tên biểu tượng trong Icons.cs
    [DefaultValue("")]
    public string IconName
    {
        get => iconName;
        set { iconName = value; Invalidate(); }
    }

    // Số thứ tự in ở chỗ của biểu tượng, ví dụ hạng 1, 2, 3. Để trống thì vẽ biểu tượng.
    [DefaultValue("")]
    public string Number
    {
        get => number;
        set { number = value; Invalidate(); }
    }

    // Dòng giải thích màu nhạt, ví dụ "Tiếng Anh hằng ngày"
    [DefaultValue("")]
    public string Detail
    {
        get => detail;
        set { detail = value; Invalidate(); }
    }

    // Số in đậm bên phải, ví dụ "7 từ", "Hạng 2". Để trống thì chỉ có mũi tên.
    [DefaultValue("")]
    public string Value
    {
        get => value;
        set { this.value = value; Invalidate(); }
    }

    // Vạch mảnh phía trên dòng. Dòng đầu tiên trong khung thì tắt.
    [DefaultValue(true)]
    public bool DividerVisible
    {
        get => dividerVisible;
        set { dividerVisible = value; Invalidate(); }
    }

    public HomeRow()
    {
        BackColor = StudyTheme.Surface;
        ForeColor = StudyTheme.Ink;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        Size = new Size(778, 48);
    }

    // Vẽ theo thứ tự: nền → vạch trên → biểu tượng → mũi tên → số bên phải → tên màn → dòng giải thích
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Hovered ? StudyTheme.Hover(BackColor) : BackColor);

        if (DividerVisible)
        {
            using var dividerPen = new Pen(StudyTheme.Divider);
            g.DrawLine(dividerPen, Px(18), 0, Width - Px(18), 0);
        }

        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var iconSize = Px(20);
        Icons.Draw(g, IconName, new Rectangle(Px(18), (Height - iconSize) / 2, iconSize, iconSize), StudyTheme.Slate);

        var arrowSize = Px(14);
        var arrowLeft = Width - Px(18) - arrowSize;
        Icons.Draw(g, "right", new Rectangle(arrowLeft, (Height - arrowSize) / 2, arrowSize, arrowSize), StudyTheme.Muted);

        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
            | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
        if (Number.Length > 0)
            TextRenderer.DrawText(g, Number, Font, new Rectangle(Px(18), 0, iconSize, Height), StudyTheme.Muted,
                flags | TextFormatFlags.HorizontalCenter);

        var textRight = arrowLeft - Px(10);
        if (Value.Length > 0)
        {
            // Đo không kèm EndEllipsis, nếu không chữ bị cắt thành "7..."
            var valueWidth = TextRenderer.MeasureText(g, Value, Font, Size.Empty, flags & ~TextFormatFlags.EndEllipsis).Width + Px(2);
            TextRenderer.DrawText(g, Value, Font, new Rectangle(textRight - valueWidth, 0, valueWidth, Height), ForeColor, flags);
            textRight -= valueWidth + Px(16);
        }

        var titleLeft = Px(TitleLeft);
        var detailLeft = Px(DetailLeft);
        var titleRight = Detail.Length > 0 ? detailLeft - Px(12) : textRight;
        TextRenderer.DrawText(g, Text, Font, new Rectangle(titleLeft, 0, titleRight - titleLeft, Height), ForeColor, flags);

        if (Detail.Length > 0)
        {
            using var detailFont = StudyTheme.CreateFont(10F);
            TextRenderer.DrawText(g, Detail, detailFont, new Rectangle(detailLeft, 0, textRight - detailLeft, Height), StudyTheme.Slate, flags);
        }

        DrawFocus(g, Rectangle.Inflate(ClientRectangle, -Px(3), -Px(3)));
    }
}
