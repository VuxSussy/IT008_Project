using System.Runtime.CompilerServices;

namespace FlashcardsApp;

// Windows chỉ tự phóng vị trí và kích thước của control. Số đo bên trong bảng (chiều cao dòng, lề ô, độ rộng cột)
// vẫn giữ như màn 100%, nên trên màn nét các dòng bị lùn và dính vào nhau. Phần này phóng nốt những số đo đó.
internal static partial class StudyTheme
{
    // Mỗi bảng đang được đo theo tỉ lệ màn nào, để không phóng hai lần
    private static readonly ConditionalWeakTable<Control, StrongBox<int>> scaledDpi = new();

    private static void DpiChanged(object? sender, EventArgs e)
    {
        if (sender is Control control) ScaleContents(control);
    }

    private static void ScaleContents(Control control)
    {
        if (control is not (DataGridView or ListView)) return;

        var current = scaledDpi.GetValue(control, _ => new StrongBox<int>(96));
        if (current.Value == control.DeviceDpi) return;

        var ratio = control.DeviceDpi / (float)current.Value;
        current.Value = control.DeviceDpi;

        if (control is DataGridView grid) ScaleGrid(grid, ratio);
        if (control is ListView list)
            foreach (ColumnHeader column in list.Columns)
                column.Width = Round(column.Width * ratio);
    }

    private static void ScaleGrid(DataGridView grid, float ratio)
    {
        grid.DefaultCellStyle = ScalePadding(grid.DefaultCellStyle, ratio);
        grid.ColumnHeadersDefaultCellStyle = ScalePadding(grid.ColumnHeadersDefaultCellStyle, ratio);

        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (column.HasDefaultCellStyle) ScalePadding(column.DefaultCellStyle, ratio);
            if (column.InheritedAutoSizeMode != DataGridViewAutoSizeColumnMode.None) continue;

            var width = Round(column.Width * ratio);
            column.MinimumWidth = Round(column.MinimumWidth * ratio);
            column.Width = width;
        }

        if (grid.ColumnHeadersHeightSizeMode != DataGridViewColumnHeadersHeightSizeMode.AutoSize)
            grid.ColumnHeadersHeight = Round(grid.ColumnHeadersHeight * ratio);

        grid.RowTemplate.Height = Round(grid.RowTemplate.Height * ratio);
        if (grid.AutoSizeRowsMode != DataGridViewAutoSizeRowsMode.None) return;

        // Các dòng đã có trước khi bảng hiện lên
        foreach (DataGridViewRow row in grid.Rows)
            row.Height = Round(row.Height * ratio);
    }

    private static DataGridViewCellStyle ScalePadding(DataGridViewCellStyle style, float ratio)
    {
        var padding = style.Padding;
        style.Padding = new Padding(Round(padding.Left * ratio), Round(padding.Top * ratio),
            Round(padding.Right * ratio), Round(padding.Bottom * ratio));
        return style;
    }

    private static int Round(float value) => (int)Math.Round(value);
}
