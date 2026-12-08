namespace FlashcardsApp;

// Xếp trang cho các màn có một cột ở giữa (TableLayoutPanel 3 cột, nội dung ở cột 1).
public static class PageLayout
{
    // Cửa sổ cao hơn nội dung thì hạ nội dung xuống gần giữa, thay vì để trống cả nửa dưới.
    // topPadding là lề trên lúc cửa sổ vừa khít, tính theo màn 100%.
    public static void CenterVertically(TableLayoutPanel page, float topPadding, int contentHeight)
    {
        var minTop = (int)StudyTheme.Scale(page, topPadding);
        var free = page.ClientSize.Height - minTop - page.Padding.Bottom - contentHeight;
        var top = minTop + Math.Max(0, free * 2 / 5);
        if (page.Padding.Top != top)
            page.Padding = new Padding(page.Padding.Left, top, page.Padding.Right, page.Padding.Bottom);
    }

    // Màn bảng và số liệu: cột giữa rộng theo cửa sổ, từ 790 tới 1100
    public static int ColumnWidth(Control page)
    {
        return Math.Clamp(page.ClientSize.Width * 60 / 100, (int)StudyTheme.Scale(page, 790), (int)StudyTheme.Scale(page, 1100));
    }
}
