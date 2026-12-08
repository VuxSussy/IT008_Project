namespace FlashcardsApp;

// Biểu tượng app trên thanh tiêu đề và thanh tác vụ. Hình gốc là hai file .svg trong thư mục Assets.
internal static partial class StudyTheme
{
    public static Icon AppIcon { get; } = LoadAppIcon();

    private static Icon LoadAppIcon()
    {
        using var stream = typeof(StudyTheme).Assembly.GetManifestResourceStream("app.ico")!;
        return new Icon(stream);
    }
}
