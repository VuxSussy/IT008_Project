namespace FlashcardsApp;

// Xếp chỗ cho màn Tổng quan theo cỡ cửa sổ. ArrangeFeed chạy lại mỗi khi feedPanel đổi cỡ hoặc dữ liệu đổi.
// Mọi số ở đây là số đo trên màn 100%, qua Px mới thành điểm ảnh.
public partial class OverviewScreen
{
    private const int SideMargin = 32;
    private const int TopMargin = 28;
    private const int MaxWidth = 1840;
    private const int Gap = 14;
    private const int HomeHeight = 300;   // thấp nhất của khung chính
    private const int BottomHeight = 232; // thấp nhất của hàng dưới

    private readonly List<HomeRow> rankRows = [];
    private readonly List<HomeRow> lessonRows = [];
    private OverviewBannerView? bannerView; // null khi không có hoặc người dùng đã ẩn
    private bool hasSeason;
    private float buttonZoom = 1;

    private void ArrangeFeed()
    {
        // Màn siêu rộng thì dừng ở MaxWidth và nằm giữa, kéo rộng nữa mắt phải đi quá xa
        var width = Math.Min(feedPanel.Width - Px(SideMargin) * 2, Px(MaxWidth));
        if (width <= 0 || feedPanel.Height <= 0) return;

        var hasBanner = bannerView != null;
        var used = Px(TopMargin + 44 + Gap + HomeHeight + Gap + 46 + 8 + BottomHeight + 16);
        if (hasBanner) used += Px(204 + Gap);
        if (hasSeason) used += Px(60 + Gap);

        // Cửa sổ cao thì khung bài học và lịch xuống thành một hàng riêng
        var hasSecondRow = feedPanel.Height >= used + Px(BottomHeight);
        if (hasSecondRow) used += Px(BottomHeight);

        // Phần chiều cao còn thừa chia đều cho khung chính và các hàng dưới, mỗi khung có mức cao nhất
        var spare = Math.Max(0, feedPanel.Height - used);
        var share = spare / (hasSecondRow ? 3 : 2);
        var homeHeight = Px(HomeHeight) + Math.Min(share, Px(80));
        var bottomHeight = Px(BottomHeight) + Math.Min(share, Px(130));

        feedPanel.SuspendLayout();
        // Chỉ bật cuộn khi thiếu chỗ. Tắt trước để thanh cuộn của cỡ cửa sổ cũ không còn sót lại.
        feedPanel.AutoScroll = false;
        feedPanel.AutoScroll = used > feedPanel.Height;

        var left = (feedPanel.Width - width) / 2;
        var top = Px(TopMargin);
        if (hasBanner)
        {
            bannerView!.SetBounds(left, top, width, Px(204));
            top += Px(204 + Gap);
        }
        headerPanel.SetBounds(left, top, width, Px(44));
        top += Px(44 + Gap);
        homePanel.SetBounds(left, top, width, homeHeight);
        ArrangeHome();
        top += homeHeight + Px(Gap);
        deckStrip.SetBounds(left, top, width, Px(46));
        top += Px(46 + 8);
        ArrangeBottom(left, top, width, bottomHeight, hasSecondRow);
        top += bottomHeight * (hasSecondRow ? 2 : 1);
        if (hasSeason) rowsPanel.SetBounds(left, top + Px(Gap), width, Px(60));

        if (feedPanel.AutoScroll) feedPanel.AutoScrollMinSize = new Size(0, used);
        feedPanel.ResumeLayout(true);
    }

    // Cột nút bên trái, ba ô hoạt động chia đều phần còn lại
    private void ArrangeHome()
    {
        var pad = Px(16);
        var innerHeight = homePanel.Height - pad * 2;
        var buttonWidth = Math.Clamp(homePanel.Width * 20 / 100, Px(200), Px(300));

        // Nút cao theo khung nhưng chữ chỉ to thêm tối đa 15%
        var zoom = Math.Clamp(innerHeight / (float)Px(HomeHeight - 32), 1, 1.15f);
        SetButtonFonts(zoom);

        var gap = Px(4 * zoom);
        remainingLabel.SetBounds(pad, pad, buttonWidth, Px(26 * zoom));
        studyNowButton.SetBounds(pad, remainingLabel.Bottom + gap, buttonWidth, Px(52 * zoom));
        var buttons = new[] { typeButton, matchButton, rushButton, addWordButton };
        var top = studyNowButton.Bottom + Px(10 * zoom);
        var rowHeight = (pad + innerHeight - top - gap * (buttons.Length - 1)) / buttons.Length;
        foreach (var button in buttons)
        {
            button.SetBounds(pad, top, buttonWidth, rowHeight);
            top += rowHeight + gap;
        }

        var cards = new[] { challengeCard, courseCard, mistakeCard };
        var left = pad * 2 + buttonWidth;
        var cardWidth = (homePanel.Width - left - pad * cards.Length) / cards.Length;
        foreach (var card in cards)
        {
            card.SetBounds(left, pad, cardWidth, innerHeight);
            left += cardWidth + pad;
        }
    }

    // Hàng dưới: thẻ từ rộng nhất, mỗi khung bên phải một cột. Không đủ chỗ thì bớt lịch, rồi tới khung bài học.
    // Có hàng thứ hai thì hai khung này nằm ở đó, thẻ từ chỉ đứng cạnh bảng xếp hạng.
    private void ArrangeBottom(int left, int top, int width, int height, bool hasSecondRow)
    {
        var columns = hasSecondRow ? 1 : width >= Px(1400) ? 3 : width >= Px(1080) ? 2 : 1;
        var gap = Px(16);
        var panelWidth = Math.Clamp(width * (columns == 3 ? 19 : columns == 2 ? 27 : 36) / 100, Px(286), Px(560));
        var wordWidth = width - (panelWidth + gap) * columns;

        // Hai thẻ xoay phía sau thò ra 8 ở hai bên và 12 ở trên dưới, nên thẻ từ được nới thêm từng đó
        wordCard.SetBounds(left - Px(8), top, wordWidth + Px(16), height);

        lessonPanel.Visible = hasSecondRow || columns >= 2;
        calendarPanel.Visible = hasSecondRow || columns == 3;
        var panelTop = top + Px(12);
        var panelHeight = height - Px(24);
        var panelLeft = left + wordWidth + gap;
        foreach (var panel in new[] { rankPanel, lessonPanel, calendarPanel }.Take(columns))
        {
            panel.SetBounds(panelLeft, panelTop, panelWidth, panelHeight);
            panelLeft += panelWidth + gap;
        }

        if (hasSecondRow)
        {
            // Thẳng cột với hàng trên: lịch dưới thẻ từ, bài học dưới bảng xếp hạng
            var secondTop = panelTop + height;
            calendarPanel.SetBounds(left, secondTop, wordWidth, panelHeight);
            lessonPanel.SetBounds(rankPanel.Left, secondTop, panelWidth, panelHeight);
        }

        ArrangeRows(rankPanel, rankTitleLabel, rankEmptyLabel, rankRows, leaderboardButton);
        if (lessonPanel.Visible) ArrangeRows(lessonPanel, lessonTitleLabel, lessonEmptyLabel, lessonRows, coursesButton);
        if (calendarPanel.Visible) ArrangeCalendar();
    }

    // Tên khung ở trên, nút ở đáy, ở giữa là các dòng; dòng nào không đủ chỗ thì ẩn
    private void ArrangeRows(Control panel, Label title, Label emptyLabel, List<HomeRow> rows, StudyButton button)
    {
        var pad = Px(16);
        var buttonHeight = Px(36);
        title.SetBounds(pad - 1, Px(12), panel.Width - pad * 2, Px(28));
        button.SetBounds(pad, panel.Height - Px(10) - buttonHeight, panel.Width - pad * 2, buttonHeight);

        var top = title.Bottom + Px(2);
        var space = button.Top - Px(4) - top;
        emptyLabel.SetBounds(pad - 1, top + Px(4), panel.Width - pad * 2, Math.Min(space, Px(60)));
        if (rows.Count == 0) return;

        var visibleCount = Math.Clamp(space / Px(34), 1, rows.Count);
        var rowHeight = Math.Min(space / visibleCount, Px(46));
        for (var i = 0; i < rows.Count; i++)
        {
            rows[i].Visible = i < visibleCount;
            rows[i].SetBounds(Px(6), top + i * rowHeight, panel.Width - Px(12), rowHeight);
        }
    }

    // Ô ngày to theo khung, không quá 28 và luôn còn chỗ cho ít nhất 10 tuần
    private void ArrangeCalendar()
    {
        var pad = Px(16);
        var innerWidth = calendarPanel.Width - pad * 2;
        var titleHeight = Px(28);
        var buttonHeight = Px(36);
        calendarTitleLabel.SetBounds(pad - 1, Px(12), innerWidth / 2, titleHeight);
        calendarCountLabel.SetBounds(pad + innerWidth / 2, Px(12), innerWidth - innerWidth / 2, titleHeight);
        profileButton.SetBounds(pad, calendarPanel.Height - Px(10) - buttonHeight, innerWidth, buttonHeight);

        var top = calendarTitleLabel.Bottom + Px(10);
        var space = profileButton.Top - Px(8) - top;
        var step = Math.Min(Px(28), Math.Min((space - Px(22)) / 7, (innerWidth - Px(30)) / 10));
        var height = Px(22) + Math.Max(1, step) * 7;
        studyCalendar.SetBounds(pad, top + Math.Max(0, (space - height) / 2), innerWidth, height);
    }

    private void SetButtonFonts(float zoom)
    {
        if (Math.Abs(zoom - buttonZoom) < .05f) return;

        buttonZoom = zoom;
        remainingLabel.Font = StudyTheme.CreateFont(11.5F * zoom, FontStyle.Bold);
        studyNowButton.Font = StudyTheme.CreateFont(12F * zoom, FontStyle.Bold);
        foreach (var button in new[] { typeButton, matchButton, rushButton, addWordButton })
        {
            button.Font = StudyTheme.CreateFont(10.5F * zoom);
            button.IconSize = (int)(18 * zoom);
        }
    }

    private int Px(float value)
    {
        return (int)Math.Round(StudyTheme.Scale(this, value));
    }
}
