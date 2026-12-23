using System.Runtime.CompilerServices;

namespace FlashcardsApp;

internal static partial class StudyTheme
{
    // Các số đo bên trong bảng được khai báo ở DPI 96.
    private static readonly ConditionalWeakTable<Control, StrongBox<int>> tableDpi = new();

    private static void ScaleTable(Control table)
    {
        if (table is not (DataGridView or ListView)) return;

        var previous = tableDpi.GetValue(table, _ => new StrongBox<int>(96));
        int dpi = table.DeviceDpi;
        if (dpi == previous.Value) return;

        float ratio = dpi / (float)previous.Value;
        previous.Value = dpi;
        int ScalePixels(int value) => (int)Math.Round(value * ratio);

        if (table is ListView list)
        {
            foreach (ColumnHeader column in list.Columns)
                if (column.Width >= 0) column.Width = ScalePixels(column.Width);
            return;
        }

        var grid = (DataGridView)table;

        void ScalePadding(DataGridViewCellStyle style)
        {
            Padding padding = style.Padding;
            if (padding == Padding.Empty) return;

            style.Padding = new Padding(ScalePixels(padding.Left), ScalePixels(padding.Top),
                ScalePixels(padding.Right), ScalePixels(padding.Bottom));
        }

        ScalePadding(grid.DefaultCellStyle);
        ScalePadding(grid.RowsDefaultCellStyle);
        ScalePadding(grid.AlternatingRowsDefaultCellStyle);
        ScalePadding(grid.ColumnHeadersDefaultCellStyle);

        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (column.HasDefaultCellStyle) ScalePadding(column.DefaultCellStyle);
            int width = column.Width;
            column.MinimumWidth = Math.Clamp(ScalePixels(column.MinimumWidth), 2, 65536);
            if (column.InheritedAutoSizeMode == DataGridViewAutoSizeColumnMode.None)
                column.Width = Math.Clamp(ScalePixels(width), column.MinimumWidth, 65536);
        }

        if (grid.ColumnHeadersHeightSizeMode != DataGridViewColumnHeadersHeightSizeMode.AutoSize)
            grid.ColumnHeadersHeight = Math.Clamp(ScalePixels(grid.ColumnHeadersHeight), 4, 32768);

        if (grid.AutoSizeRowsMode != DataGridViewAutoSizeRowsMode.None) return;

        grid.RowTemplate.Height = Math.Clamp(ScalePixels(grid.RowTemplate.Height), grid.RowTemplate.MinimumHeight, 65536);
        foreach (DataGridViewRow row in grid.Rows)
            row.Height = Math.Clamp(ScalePixels(row.Height), row.MinimumHeight, 65536);
    }
}
