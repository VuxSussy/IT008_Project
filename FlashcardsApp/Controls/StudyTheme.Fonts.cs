using System.Drawing.Text;

namespace FlashcardsApp;

// Font chữ của app: Inter trong thư mục Fonts, đi kèm app nên máy nào cũng hiện giống nhau.
// Font này có đủ dấu tiếng Việt và ký hiệu phiên âm. Trong Designer vẫn để Segoe UI, lúc chạy Observe đổi sang Inter.
internal static partial class StudyTheme
{
    private static readonly PrivateFontCollection fontFiles = new();
    private static readonly FontFamily fontFamily = LoadFontFamily();

    // Dùng khi tự vẽ chữ hoặc đổi font lúc app đang chạy. Nhớ viết "using var font = ..." nếu chỉ vẽ một lần.
    public static Font CreateFont(float size, FontStyle style = FontStyle.Regular)
    {
        return new Font(fontFamily, size, style);
    }

    private static FontFamily LoadFontFamily()
    {
        try
        {
            foreach (var name in new[] { "Inter-Regular.ttf", "Inter-Bold.ttf" })
                fontFiles.AddFontFile(Path.Combine(AppContext.BaseDirectory, "Fonts", name));
            return fontFiles.Families[0];
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or IndexOutOfRangeException)
        {
            // Thiếu file font (ví dụ khi mở trong Designer) thì dùng font có sẵn của Windows
            return new FontFamily("Segoe UI");
        }
    }

    // Khung chứa giữ nguyên font, vì màn hình tính tỉ lệ phóng to theo font của chính nó
    private static void ApplyFont(Control control)
    {
        if (control is ContainerControl or Panel or GroupBox) return;
        if (IsDesignerFont(control.Font)) control.Font = ToAppFont(control.Font);
    }

    private static void ApplyFont(DataGridViewCellStyle style)
    {
        if (style.Font is { } font && IsDesignerFont(font)) style.Font = ToAppFont(font);
    }

    private static bool IsDesignerFont(Font font)
    {
        return font.Name is "Segoe UI" or "Segoe UI Semibold" && fontFamily.Name != "Segoe UI";
    }

    private static Font ToAppFont(Font font)
    {
        var style = font.Name == "Segoe UI Semibold" ? font.Style | FontStyle.Bold : font.Style;
        return new Font(fontFamily, font.Size, style, font.Unit);
    }
}
