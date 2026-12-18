using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace FlashcardsApp;

// Lớp phủ kín cửa sổ chính khi mở Cài đặt hoặc hộp thoại: phần app bên dưới nhòe và tối đi.
// Panel có màu trong suốt không thấy được các control nằm dưới nó, nên lớp này chụp lại chúng rồi tự vẽ.
public class DimPanel : Panel
{
    private Bitmap? backdrop;

    public DimPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    // Chụp phần app đang hiện trên màn hình, trước khi lớp phủ hiện ra. Nhanh hơn TakePicture nhiều.
    public void TakeScreenshot()
    {
        if (Parent == null || Width <= 0 || Height <= 0) return;

        var picture = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
        using (var g = Graphics.FromImage(picture))
            g.CopyFromScreen(Parent.PointToScreen(Location), Point.Empty, Size);

        ShowPicture(picture);
    }

    // Lớp phủ đang che thì không chụp màn hình được, phải bảo từng control vẽ lại vào ảnh.
    // Chúng phải đang hiện (Visible) thì mới vẽ được.
    public void TakePicture(params Control[] controls)
    {
        if (Width <= 0 || Height <= 0) return; // cửa sổ đang thu nhỏ

        var picture = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
        using (var g = Graphics.FromImage(picture))
            g.Clear(StudyTheme.Canvas);

        foreach (var control in controls)
        {
            if (control.Width > 0 && control.Height > 0) control.DrawToBitmap(picture, control.Bounds);
        }

        ShowPicture(picture);
    }

    private void ShowPicture(Bitmap picture)
    {
        BlurAndShade(picture);
        backdrop?.Dispose();
        backdrop = picture;
        Invalidate();
    }

    // Thu nhỏ rồi phóng to lại thì ảnh nhòe đi, sau đó phủ một lớp đen trong suốt
    private void BlurAndShade(Bitmap picture)
    {
        var ratio = StudyTheme.Scale(this, 3);
        using var small = new Bitmap(Math.Max(1, (int)(picture.Width / ratio)), Math.Max(1, (int)(picture.Height / ratio)), PixelFormat.Format32bppPArgb);
        using (var g = Graphics.FromImage(small))
        {
            DrawStretched(g, picture, small.Size);
            using var shade = new SolidBrush(StudyTheme.Shade);
            g.FillRectangle(shade, 0, 0, small.Width, small.Height); // tô trên ảnh nhỏ cho nhanh
        }

        using var target = Graphics.FromImage(picture);
        target.CompositingMode = CompositingMode.SourceCopy;
        DrawStretched(target, small, picture.Size);
    }

    private static void DrawStretched(Graphics g, Bitmap image, Size size)
    {
        using var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY); // không có dòng này thì mép ảnh bị viền tối
        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.DrawImage(image, new Rectangle(Point.Empty, size), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (backdrop == null)
            e.Graphics.Clear(StudyTheme.Canvas);
        else if (backdrop.Size == ClientSize)
            e.Graphics.DrawImageUnscaled(backdrop, 0, 0);
        else
            e.Graphics.DrawImage(backdrop, ClientRectangle); // đang kéo cửa sổ: tạm kéo giãn ảnh cũ

        // Viền mịn quanh khung nổi. Khung tự cắt góc bằng Region nên mép góc của nó bị răng cưa.
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(StudyTheme.Line);
        foreach (Control child in Controls)
        {
            var bounds = RectangleF.Inflate(child.Bounds, 1, 1);
            using var path = StudyTheme.RoundedRectangle(bounds, StudyTheme.Scale(this, 12) + 1);
            e.Graphics.FillPath(brush, path);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) backdrop?.Dispose();
        base.Dispose(disposing);
    }
}
