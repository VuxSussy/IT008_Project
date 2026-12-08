using System.Runtime.InteropServices;

namespace FlashcardsApp;

// Những phần Windows tự vẽ (thanh tiêu đề, thanh cuộn, viền ô nhập) không theo BackColor,
// nên phải báo riêng cho Windows biết app đang tối hay sáng.
internal static partial class StudyTheme
{
    private const int UseImmersiveDarkMode = 20;

    private static void HandleCreated(object? sender, EventArgs e)
    {
        if (sender is not Control control) return;

        if (control is Label label and not LinkLabel) FixWordWrap(label);
        ScaleContents(control);
        ApplyNativeTheme(control);
    }

    // Windows hay ngắt dòng giữa một chữ có dấu ("xế" rồi "p"). Cách vẽ cũ này ngắt đúng ở dấu cách.
    private static void FixWordWrap(Label label)
    {
        if (label.Font.Bold) return; // cách vẽ cũ không dùng được file chữ đậm của Inter

        // Chỉ đụng tới nhãn có thể xuống dòng: tự giãn nhưng bị giới hạn bề rộng, hoặc cao từ hai dòng trở lên
        var canWrap = label.AutoSize
            ? label.Dock != DockStyle.None || label.MaximumSize.Width > 0
            : label.Height >= label.Font.Height * 2;
        if (canWrap) label.UseCompatibleTextRendering = true;
    }

    private static void ApplyNativeTheme(Control control)
    {
        if (!control.IsHandleCreated) return;

        if (control is Form)
        {
            var dark = IsDark ? 1 : 0;
            _ = DwmSetWindowAttribute(control.Handle, UseImmersiveDarkMode, ref dark, sizeof(int));
        }
        else if (control is ProgressBar)
        {
            // Bỏ kiểu của Windows thì thanh tiến độ mới nhận màu của app
            _ = SetWindowTheme(control.Handle, "", "");
            RemoveStaticEdge(control.Handle);
            control.ForeColor = Teal;
            control.BackColor = Divider;
        }
        else if (control is ComboBox or TextBox { Multiline: false })
        {
            _ = SetWindowTheme(control.Handle, IsDark ? "DarkMode_CFD" : null, null);
        }
        else if (control is ScrollableControl or ScrollBar or ListControl or ListView or TextBoxBase)
        {
            _ = SetWindowTheme(control.Handle, IsDark ? "DarkMode_Explorer" : null, null);
        }
    }

    // Thanh tiến độ kiểu cũ có viền lõm, ở chế độ tối viền này trắng lóa
    private static void RemoveStaticEdge(IntPtr window)
    {
        var style = GetWindowLong(window, ExtendedStyle);
        if ((style & StaticEdge) == 0) return;

        _ = SetWindowLong(window, ExtendedStyle, style & ~StaticEdge);
        _ = SetWindowPos(window, IntPtr.Zero, 0, 0, 0, 0, KeepPlaceAndRedrawFrame);
    }

    private const int ExtendedStyle = -20;
    private const int StaticEdge = 0x20000;
    private const uint KeepPlaceAndRedrawFrame = 0x37; // giữ vị trí, cỡ, thứ tự; chỉ vẽ lại viền

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
    private static extern int SetWindowLong(IntPtr window, int index, int value);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr window, string? appName, string? idList);
}
