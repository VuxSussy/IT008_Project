using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace FlashcardsApp;

internal sealed class OverviewBannerView : CardPanel
{
    private static readonly Color bannerBackground = Color.FromArgb(21, 54, 63);
    private static readonly Color bannerText = Color.FromArgb(214, 235, 235);
    private static readonly Color actionBackground = Color.FromArgb(180, 235, 198);
    private static readonly Color actionText = Color.FromArgb(16, 54, 44);
    private readonly Label title = new() { AutoEllipsis = true, ForeColor = Color.White };
    private readonly Label description = new() { AutoEllipsis = true, ForeColor = bannerText };
    private readonly PictureBox artwork = new() { SizeMode = PictureBoxSizeMode.Zoom };
    private readonly StudyButton action = new() { BorderVisible = false, BackColor = actionBackground, ForeColor = actionText };
    private readonly StudyButton close = new()
    {
        BorderVisible = false, BackColor = bannerBackground, ForeColor = Color.White,
        IconName = "close", IconSize = 17, AccessibleName = "Ẩn banner"
    };

    public event EventHandler? Dismissed;
    public event EventHandler? ActionClicked;

    public OverviewBannerView(bool preview = false)
    {
        BorderVisible = false;
        BackColor = bannerBackground;
        Size = new Size(640, 204);
        Margin = new Padding(0, 0, 0, 14);
        title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        description.Font = new Font("Segoe UI", 10);
        action.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        action.TabStop = !preview;
        close.Visible = !preview;
        close.TabStop = !preview;

        Controls.AddRange([ artwork, title, description, action, close ]);
        action.Click += (_, _) => ActionClicked?.Invoke(this, EventArgs.Empty);
        close.Click += (_, _) => Dismissed?.Invoke(this, EventArgs.Empty);
    }

    public void SetContent(OverviewBanner banner, bool updateArtwork = true)
    {
        if (updateArtwork)
        {
            var image = banner.Artwork is null ? null : DecodeArtwork(banner.Artwork);
            var previousImage = artwork.Image;
            artwork.Image = image;
            previousImage?.Dispose();
        }

        title.Text = banner.Title;
        description.Text = banner.Description;
        action.Text = banner.ActionText;
        action.Visible = banner.Destination != BannerDestination.None && action.Text.Length > 0;
        PerformLayout();
    }

    internal const int MaxArtworkBytes = 5 * 1024 * 1024;

    internal static Bitmap DecodeArtwork(byte[] bytes)
    {
        if (bytes.Length is 0 or > MaxArtworkBytes)
            throw new InvalidDataException("Ảnh phải có dung lượng tối đa 5 MB.");

        using var stream = new MemoryStream(bytes, writable: false);
        try
        {
            using var image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: false);
            if (image.RawFormat.Guid != ImageFormat.Png.Guid && image.RawFormat.Guid != ImageFormat.Jpeg.Guid)
                throw new InvalidDataException("Chọn ảnh PNG hoặc JPG.");
            if (image.Width > 4096 || image.Height > 4096)
                throw new InvalidDataException("Ảnh không được vượt quá 4.096 × 4.096 pixel.");

            return new Bitmap(image);
        }
        catch (Exception ex) when (ex is ArgumentException or ExternalException)
        {
            throw new InvalidDataException("Ảnh không hợp lệ. Hãy chọn một tệp PNG hoặc JPG khác.", ex);
        }
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        int P(float value) => (int)StudyTheme.Scale(this, value);

        int inset = P(18);
        int artworkWidth = artwork.Image is null || Width < P(470) ? 0 : Math.Min(P(236), Width / 3);
        int textWidth = Math.Max(0, Width - artworkWidth - inset * 2 - P(25));
        artwork.SetBounds(Width - artworkWidth - P(30), P(13), artworkWidth, Math.Max(0, Height - P(26)));
        close.SetBounds(Width - P(37), P(6), P(30), P(30));
        title.SetBounds(inset, P(13), textWidth, P(65));
        description.SetBounds(inset + P(1), P(82), textWidth, P(58));

        int textPixels = TextRenderer.MeasureText(action.Text, action.Font).Width;
        action.SetBounds(inset + P(1), P(151), Math.Min(textWidth, Math.Max(P(108), textPixels + P(30))), P(37));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            artwork.Image?.Dispose();
            title.Font.Dispose();
            description.Font.Dispose();
            action.Font.Dispose();
        }
        base.Dispose(disposing);
    }
}
