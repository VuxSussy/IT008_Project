namespace FlashcardsApp;

// Phần chung của các control tự vẽ mà bấm được: HomeRow, ActivityCard, WordCard, DeckStrip, AccountButton, ThemeOption.
// Lo việc rê chuột, chọn bằng phím Tab và bấm bằng Enter hoặc Space. Lớp con chỉ còn việc vẽ.
public abstract class ClickableControl : Control
{
    protected bool Hovered { get; private set; }

    protected ClickableControl()
    {
        // Tự vẽ toàn bộ, vẽ vào bộ nhớ trước rồi mới hiện để không bị nháy
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        TabStop = true;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.PushButton;
    }

    protected override void OnTextChanged(EventArgs e)
    {
        Invalidate();
        base.OnTextChanged(e);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        Hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        Hovered = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        Invalidate();
        base.OnGotFocus(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        Invalidate();
        base.OnLostFocus(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is not (Keys.Enter or Keys.Space)) return;

        e.Handled = true;
        OnClick(EventArgs.Empty);
    }

    // Viền quanh control khi người dùng đi bằng phím Tab
    protected void DrawFocus(Graphics g, Rectangle bounds)
    {
        if (Focused && ShowFocusCues)
            StudyTheme.DrawFocusRing(g, this, Rectangle.Inflate(bounds, -1, -1), 6, StudyTheme.AccentText);
    }

    // Số đo theo màn 100%, làm tròn thành số điểm ảnh trên màn đang dùng
    protected int Px(float value)
    {
        return (int)Math.Round(StudyTheme.Scale(this, value));
    }
}
