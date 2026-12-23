using System.ComponentModel;

namespace FlashcardsApp;

// Khung bo góc bọc một TextBox: viền chuyển xanh khi đang gõ, có thể thêm biểu tượng bên trái.
// Cách dùng: đặt TextBox (BorderStyle = None) vào trong, khung tự canh vị trí và độ rộng.
// Muốn có chữ nhỏ ở mép phải (như "2 / 24 từ") thì thêm một Label với Dock = Right.
public class InputPanel : CardPanel
{
    [DefaultValue("")]
    public string IconName { get; set; } = "";

    public InputPanel()
    {
        Cursor = Cursors.IBeam;
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (e.Control is not TextBox box) return;

        box.GotFocus += (_, _) => Invalidate();
        box.LostFocus += (_, _) => Invalidate();
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Controls.OfType<TextBox>().FirstOrDefault()?.Focus();
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);

        var left = (int)StudyTheme.Scale(this, IconName.Length > 0 ? 42 : 14);
        var right = Width - (int)StudyTheme.Scale(this, 14);
        foreach (var label in Controls.OfType<Label>())
            if (label.Visible) right = Math.Min(right, label.Left);

        foreach (var box in Controls.OfType<TextBox>())
            box.SetBounds(left, (Height - box.Height) / 2, Math.Max(0, right - left), box.Height);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        if (IconName.Length > 0)
        {
            var size = (int)StudyTheme.Scale(this, 17);
            var bounds = new Rectangle((int)StudyTheme.Scale(this, 14), (Height - size) / 2, size, size);
            Icons.Draw(e.Graphics, IconName, bounds, StudyTheme.Muted);
        }

        if (!ContainsFocus) return;

        using var pen = new Pen(StudyTheme.AccentText, StudyTheme.Scale(this, 1.5f));
        using var path = StudyTheme.RoundedRectangle(new RectangleF(1, 1, Width - 2, Height - 2), StudyTheme.Scale(this, 12));
        e.Graphics.DrawPath(pen, path);
    }
}
