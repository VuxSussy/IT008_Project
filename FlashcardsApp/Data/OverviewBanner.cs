namespace FlashcardsApp;

internal enum BannerDestination
{
    None,
    Study,
    Courses,
    Challenge
}

internal sealed record OverviewBanner(
    int Id, string Title, string Description, string ActionText, BannerDestination Destination,
    byte[]? Artwork, bool IsPublished);

internal sealed record BannerSummary(int Id, string Title, bool IsPublished)
{
    public override string ToString() => IsPublished ? $"{Title} (đang hiển thị)" : Title;
}
