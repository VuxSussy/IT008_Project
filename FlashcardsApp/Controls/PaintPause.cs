using System.Runtime.InteropServices;

namespace FlashcardsApp;

// Giữ nguyên hình đang hiện của một khung trong lúc thay nội dung bên trong, xong mới vẽ một lần.
// Không có lớp này thì đổi màn sẽ chớp trắng: Windows tô nền từng ô một rồi app mới vẽ nội dung.
// Chỉ dùng cho khung nằm trong cửa sổ (Panel, UserControl), không dùng cho cả Form, và không lồng hai lần trên cùng một khung.
// Cách dùng: using (new PaintPause(contentPanel)) { gỡ màn cũ, thêm màn mới }
public sealed class PaintPause : IDisposable
{
    private const int SetRedraw = 0x000B;
    private const int ExtendedStyle = -20;
    private const int Composited = 0x02000000; // vẽ mọi ô con vào bộ nhớ rồi hiện cùng lúc
    private const uint RepaintAll = 0x0001 | 0x0004 | 0x0080 | 0x0100; // cả khung và các ô con, vẽ ngay

    private readonly Control panel;
    private readonly bool isActive;

    public PaintPause(Control panel)
    {
        this.panel = panel;
        // Khung chưa hiện thì không có gì để giữ
        isActive = panel.IsHandleCreated && panel.Visible;
        if (isActive) SendMessage(panel.Handle, SetRedraw, 0, 0);
    }

    public void Dispose()
    {
        if (!isActive || panel.IsDisposed) return;

        SendMessage(panel.Handle, SetRedraw, 1, 0);

        // Chỉ bật gộp hình cho lần vẽ này. Để bật luôn thì cuộn bảng và gõ chữ bị chậm.
        var style = GetWindowLong(panel.Handle, ExtendedStyle);
        SetWindowLong(panel.Handle, ExtendedStyle, style | Composited);
        RedrawWindow(panel.Handle, 0, 0, RepaintAll);
        SetWindowLong(panel.Handle, ExtendedStyle, style);
    }

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern nint SendMessage(nint window, int message, nint wParam, nint lParam);

    [DllImport("user32.dll")]
    private static extern bool RedrawWindow(nint window, nint area, nint region, uint flags);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(nint window, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
    private static extern int SetWindowLong(nint window, int index, int value);
}
