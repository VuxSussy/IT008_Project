namespace FlashcardsApp;

internal static partial class StudyTheme
{
    private static readonly string preferencePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FlashcardsApp", "appearance.txt");

    // Mode là lựa chọn của người dùng, IsDark là màu app đang hiện
    public static ThemeMode Mode { get; private set; } = ThemeMode.Light;
    public static bool IsDark { get; private set; }

    public static void LoadAppearance()
    {
        try
        {
            Mode = File.ReadAllText(preferencePath).Trim() switch
            {
                "dark" => ThemeMode.Dark,
                "system" => ThemeMode.System,
                _ => ThemeMode.Light
            };
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }

        IsDark = ShouldBeDark();
    }

    // Đổi chế độ màu cho mọi control trong root rồi lưu lại. Trả về false nếu không lưu được.
    public static bool SetMode(ThemeMode mode, Control root)
    {
        Mode = mode;
        Refresh(root);

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(preferencePath)!);
            File.WriteAllText(preferencePath, mode.ToString().ToLowerInvariant());
            return true;
        }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }

    // Tính lại màu, dùng khi đổi chế độ hoặc khi Windows vừa đổi sáng, tối
    public static void Refresh(Control root)
    {
        var dark = ShouldBeDark();
        if (dark == IsDark) return;

        IsDark = dark;
        Apply(root);
        if (root is Form form) RefreshOwnedForms(form);
    }

    private static void RefreshOwnedForms(Form form)
    {
        foreach (var owned in form.OwnedForms)
        {
            Apply(owned);
            RefreshOwnedForms(owned);
        }
    }

    private static bool ShouldBeDark()
    {
        return Mode == ThemeMode.Dark || (Mode == ThemeMode.System && Application.SystemColorMode == SystemColorMode.Dark);
    }

    // Theo dõi các control được tạo khi đổi màn, đổi tab hoặc dựng dữ liệu.
    public static void Observe(Control root)
    {
        root.ControlAdded -= ChildAdded;
        root.ControlAdded += ChildAdded;
        root.HandleCreated -= HandleCreated;
        root.HandleCreated += HandleCreated;
        if (root is DataGridView or ListView)
        {
            root.DpiChangedAfterParent -= HandleCreated;
            root.DpiChangedAfterParent += HandleCreated;
        }
        ApplyControl(root);
        if (root.IsHandleCreated) HandleCreated(root, EventArgs.Empty); // control đã hiện trước khi được theo dõi
        foreach (Control child in root.Controls)
            Observe(child);
    }

    private static void ChildAdded(object? sender, ControlEventArgs e)
    {
        if (e.Control is { } child) Observe(child);
    }

    private static void Apply(Control root)
    {
        ApplyControl(root);
        foreach (Control child in root.Controls)
            Apply(child);
    }

    private static void ApplyControl(Control control)
    {
        if (control is not PictureBox)
        {
            var background = Background(control.BackColor);
            var foreground = Foreground(control.ForeColor);
            if (background != control.BackColor) control.BackColor = background;
            if (foreground != control.ForeColor) control.ForeColor = foreground;
        }

        if (control is Button button)
        {
            button.FlatAppearance.BorderColor = Background(button.FlatAppearance.BorderColor);
            button.FlatAppearance.MouseDownBackColor = Background(button.FlatAppearance.MouseDownBackColor);
            button.FlatAppearance.MouseOverBackColor = Background(button.FlatAppearance.MouseOverBackColor);
        }

        if (control is LinkLabel link)
        {
            link.LinkColor = Foreground(link.LinkColor);
            link.ActiveLinkColor = Foreground(link.ActiveLinkColor);
        }

        if (control is DataGridView grid)
            ApplyGrid(grid);

        ApplyNativeTheme(control);
        control.Invalidate();
    }

    private static void ApplyGrid(DataGridView grid)
    {
        grid.BackgroundColor = Background(grid.BackgroundColor);
        grid.GridColor = Background(grid.GridColor);
        if (IsDark && grid.EnableHeadersVisualStyles)
        {
            grid.EnableHeadersVisualStyles = false;
            themedHeaders.GetOrCreateValue(grid).WasEnabled = true;
        }
        else if (!IsDark && themedHeaders.TryGetValue(grid, out var state) && state.WasEnabled)
        {
            grid.EnableHeadersVisualStyles = true;
            themedHeaders.Remove(grid);
        }

        // Ba kiểu gán lại bên dưới: khi còn thuộc tính chưa đặt, bảng chỉ đưa ra bản sao, sửa bản sao thì bảng không đổi
        ApplyCellStyle(grid.RowsDefaultCellStyle);
        ApplyCellStyle(grid.AlternatingRowsDefaultCellStyle);
        grid.DefaultCellStyle = ApplyCellStyle(grid.DefaultCellStyle);
        grid.ColumnHeadersDefaultCellStyle = ApplyCellStyle(grid.ColumnHeadersDefaultCellStyle);
        grid.RowHeadersDefaultCellStyle = ApplyCellStyle(grid.RowHeadersDefaultCellStyle);
        foreach (DataGridViewColumn column in grid.Columns)
            if (column.HasDefaultCellStyle) ApplyCellStyle(column.DefaultCellStyle);
        foreach (DataGridViewRow row in grid.Rows)
            if (row.HasDefaultCellStyle) ApplyCellStyle(row.DefaultCellStyle);
    }

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<DataGridView, GridHeaderState> themedHeaders = new();

    private sealed class GridHeaderState
    {
        public bool WasEnabled { get; set; }
    }

    private static DataGridViewCellStyle ApplyCellStyle(DataGridViewCellStyle style)
    {
        style.BackColor = Background(style.BackColor);
        style.ForeColor = Foreground(style.ForeColor);
        style.SelectionBackColor = Background(style.SelectionBackColor);
        style.SelectionForeColor = Foreground(style.SelectionForeColor);
        return style;
    }

    private static readonly ThemeColor[] systemBackgrounds =
    [
        new(SystemColors.Control, Color.FromArgb(40, 40, 37)),
        new(SystemColors.Window, Color.FromArgb(31, 31, 29)),
        new(SystemColors.Highlight, Color.FromArgb(64, 70, 66)),
        new(SystemColors.ControlDark, Color.FromArgb(74, 72, 68)),
        new(SystemColors.AppWorkspace, Color.FromArgb(29, 29, 27))
    ];

    private static readonly ThemeColor[] systemForegrounds =
    [
        new(SystemColors.ControlText, Color.FromArgb(235, 233, 227)),
        new(SystemColors.WindowText, Color.FromArgb(238, 236, 230)),
        new(SystemColors.HighlightText, Color.FromArgb(240, 240, 234)),
        new(SystemColors.GrayText, Color.FromArgb(152, 149, 141))
    ];

    private static readonly ThemeColor accentText = new(Color.FromArgb(15, 118, 110), Color.FromArgb(143, 187, 174));
    public static Color AccentText => accentText.Current;

    internal static Color Background(Color color)
    {
        if (TryTranslateSystem(color, systemBackgrounds, out var translated)) return translated;

        // Màu lớp phủ chỉ khác nền chính ở độ trong suốt.
        if (color.A is > 0 and < 255)
            return Color.FromArgb(color.A, Translate(Color.FromArgb(color.R, color.G, color.B)));

        return Translate(color);
    }

    internal static Color Foreground(Color color)
    {
        if (color.ToArgb() == Color.White.ToArgb() && !color.IsSystemColor) return color;
        if (TryTranslateSystem(color, systemForegrounds, out var translated)) return translated;
        if (color.ToArgb() == (IsDark ? accentText.Light : accentText.Dark).ToArgb()) return AccentText;
        if (IsDark && color.ToArgb() == teal.Dark.ToArgb()) return AccentText; // xanh của nền nút, làm màu chữ thì chìm quá
        return Translate(color);
    }

    private static bool TryTranslateSystem(Color color, ThemeColor[] pairs, out Color translated)
    {
        foreach (var pair in pairs)
        {
            if (IsDark ? color == pair.Light : !color.IsSystemColor && color.ToArgb() == pair.Dark.ToArgb())
            {
                translated = pair.Current;
                return true;
            }
        }

        translated = color;
        return color.IsSystemColor;
    }

    private static Color Translate(Color color)
    {
        if (color.IsEmpty || color.A != 255) return color;
        foreach (var pair in colors)
        {
            if (color.ToArgb() == (IsDark ? pair.Light : pair.Dark).ToArgb())
                return pair.Current;
        }
        return color;
    }

    private readonly record struct ThemeColor(Color Light, Color Dark)
    {
        public Color Current => IsDark ? Dark : Light;
    }
}
