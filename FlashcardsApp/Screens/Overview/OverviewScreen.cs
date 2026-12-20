using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Màn Tổng quan, trải hết cửa sổ. Từ trên xuống là tên người dùng và chuỗi ngày học, khung chính có các nút luyện tập
// cạnh ba ô hoạt động (ActivityCard), dải DeckStrip cho thấy cả bộ từ, rồi hàng dưới: thẻ từ lớn và bảng xếp hạng,
// cửa sổ rộng thì thêm khung bài học (lessonPanel), rộng nữa thì thêm lịch ngày học (calendarPanel).
// Xem docs/04-gui.md mục 1. File này điền số, chuyển màn; vị trí các khung tính ở OverviewScreen.Layout.cs.
//
// Màn này đã gọi sẵn hàm của các lớp ...Store. Hàm nào chưa viết thì trả về 0 hoặc danh sách rỗng,
// nên chỗ đó hiện số 0 hoặc để trống. Viết xong hàm trong Data/ là màn này tự có số, không cần sửa file này.
public partial class OverviewScreen : UserControl
{
    // Bài đang học dở đầu tiên; 0 là chưa có, bấm ô Học tiếp thì sang màn Khóa học
    private int nextLessonFolderId;
    private bool hasCards;
    private List<Flashcard> mistakes = [];
    private static readonly HashSet<int> dismissedBanners = new();

    public OverviewScreen()
    {
        InitializeComponent();
        feedPanel.Resize += (_, _) => ArrangeFeed();
        DpiChangedAfterParent += (_, _) => ArrangeFeed();
    }

    // MainWindow tạo màn mới mỗi lần bấm menu, nên mỗi lần mở màn này là đọc lại số
    private void OverviewScreen_Load(object? sender, EventArgs e)
    {
        // Trong Designer không có dữ liệu, giữ nguyên số mẫu để xem giao diện
        if (DesignMode) return;

        ShowUser();
        ShowBanner();
        try
        {
            ShowNumbers();
            ShowStreak();
            ShowSeason();
            ShowChallenge();
            ShowCourse();
            ShowRush();
            ShowRank();
            ShowCalendar();
        }
        catch (Exception ex) when (ex is SqlException or IOException or InvalidDataException or UnauthorizedAccessException or JsonException)
        {
            MessageBox.Show(this, "Không đọc được dữ liệu. Hãy tắt app, mở lại rồi thử lần nữa.\n\n" + ex.Message,
                "Tổng quan", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        ArrangeFeed();
    }

    private void ShowBanner()
    {
        OverviewBannerView? view = null;
        try
        {
            var banner = BannerStore.GetPublished();
            if (banner is null || dismissedBanners.Contains(banner.Id)) return;

            view = new OverviewBannerView();
            view.SetContent(banner);
            view.Dismissed += (_, _) =>
            {
                dismissedBanners.Add(banner.Id);
                view.Hide();
                bannerView = null;
                ArrangeFeed();
            };
            view.ActionClicked += (_, _) => OpenBannerDestination(banner.Destination);
            feedPanel.Controls.Add(view);
            bannerView = view;
        }
        catch (Exception ex) when (ex is SqlException or InvalidDataException)
        {
            view?.Dispose();
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private void OpenBannerDestination(BannerDestination destination)
    {
        switch (destination)
        {
            case BannerDestination.Study:
                OpenScreen(new StudyScreen());
                break;
            case BannerDestination.Courses:
                OpenScreen(new CourseScreen());
                break;
            case BannerDestination.Challenge:
                OpenScreen(new ChallengeScreen());
                break;
        }
    }

    private void ShowUser()
    {
        var user = Session.CurrentUser;
        avatarBox.Text = user?.Username ?? "";
        usernameLabel.Text = user?.Username ?? "";

        // Điểm trình độ là phần tùy chọn (#46): chưa có điểm thì ẩn
        var rating = user?.Rating ?? 0;
        ratingLabel.Visible = rating > 0;
        ratingLabel.Text = rating.ToString();
    }

    // Thẻ từ lớn, chữ trên nút học, dải cả bộ từ và ô Sổ lỗi
    private void ShowNumbers()
    {
        var cards = FlashcardStore.GetAll();
        var learnedCount = cards.Count(card => card.IsLearned);
        var newCount = cards.Count(card => card.LastRating == 0);

        deckStrip.LearnedCount = learnedCount;
        deckStrip.NewCount = newCount;
        deckStrip.ReviewCount = cards.Count - learnedCount - newCount;

        ShowMistakes();

        hasCards = cards.Count > 0;
        if (!hasCards)
        {
            wordCard.ShowMessage("Thẻ trống", "Thêm từ đầu tiên, nó sẽ hiện ở đây.");
            remainingLabel.Text = "Bạn chưa có từ nào";
            studyNowButton.Text = "Thêm từ";
            return;
        }

        wordCard.ShowCard(PickWordForCard(cards));
        var notLearnedCount = cards.Count - learnedCount;
        remainingLabel.Text = notLearnedCount > 0 ? $"{notLearnedCount} từ chưa thuộc" : $"Đã nhớ cả {cards.Count} từ";
        studyNowButton.Text = notLearnedCount > 0 ? "Học ngay" : "Ôn lại";
    }

    // Chọn từ in trên thẻ lớn. cards luôn có ít nhất một từ.
    // Ưu tiên từ chưa học để không trùng với ô Sổ lỗi, rồi tới từ chưa thuộc, thuộc hết thì lấy trong cả bộ.
    // Lấy theo ngày nên mỗi ngày một từ, mở lại app trong ngày thì vẫn là từ đó.
    private static Flashcard PickWordForCard(List<Flashcard> cards)
    {
        var candidates = cards.Where(card => card.LastRating == 0).ToList();
        if (candidates.Count == 0) candidates = cards.Where(card => !card.IsLearned).ToList();
        if (candidates.Count == 0) candidates = cards;

        return candidates[DateTime.Today.DayOfYear % candidates.Count];
    }

    // Từ sai nhiều nhất in trên thẻ giấy của ô Sổ lỗi
    private void ShowMistakes()
    {
        mistakes = StudyStore.GetMistakes();
        if (mistakes.Count == 0)
        {
            mistakeCard.PictureText = "0 từ";
            mistakeCard.PictureNote = "";
            mistakeCard.Detail = "Sổ đang trống";
            mistakeCard.ButtonText = "Mở sổ lỗi";
            return;
        }

        mistakeCard.PictureText = mistakes[0].Word;
        mistakeCard.PictureNote = mistakes[0].Meaning;
        mistakeCard.Detail = $"{mistakes.Count} từ trong sổ";
        mistakeCard.ButtonText = "Luyện lại";
    }

    // Ngọn lửa và số ngày học liên tiếp, chưa có thì là 0; rê chuột vào thì thấy chuỗi dài nhất
    private void ShowStreak()
    {
        var streak = ActivityStore.GetStreak();
        streakLabel.Text = $"{streak} ngày";
        streakLabel.IconColor = streak > 0 ? StudyTheme.Gold : StudyTheme.Muted;
        toolTip.SetToolTip(streakLabel, $"Chuỗi dài nhất của bạn: {ActivityStore.GetBestStreak()} ngày");
    }

    // Dòng thư mục theo mùa chỉ hiện khi đang trong mùa
    private void ShowSeason()
    {
        var seasons = FolderStore.GetSeasonal();
        hasSeason = seasons.Count > 0;
        rowsPanel.Visible = hasSeason;
        if (!hasSeason) return;

        // TODO (#43): ghi thêm ngày kết thúc (EndDate) và số từ vào seasonRow.Detail, seasonRow.Value
        seasonRow.Text = seasons[0].Name;
    }

    // Thử thách hôm nay: chưa làm thì mời làm, làm rồi thì ghi điểm và thời gian
    private void ShowChallenge()
    {
        var result = ChallengeStore.GetMyResult(DateTime.Today);
        if (result != null)
        {
            challengeCard.PictureText = $"{result.Score}/{result.Total}";
            challengeCard.Answers = ChallengeStore.GetAnswers(DateTime.Today).Select(answer => answer.Correct).ToArray();
            challengeCard.Detail = $"Xong trong {ChallengeStore.FormatTime(result.Seconds)}";
            challengeCard.ButtonText = "Xem kết quả";
            return;
        }

        var cardCount = ChallengeStore.GetTodayCards().Count;
        challengeCard.PictureText = $"{cardCount} từ";
        challengeCard.Answers = new bool?[cardCount];
        challengeCard.Detail = cardCount > 0 ? "Bạn chưa làm" : "Hôm nay chưa có";
        challengeCard.ButtonText = "Làm thử thách";
        challengeCard.Enabled = cardCount > 0;
    }

    // Bài đang mở mà chưa xong, tìm từ khóa đầu tiên
    private void ShowCourse()
    {
        lessonTitleLabel.Text = "Khóa học";
        foreach (var course in CourseStore.GetAll())
        {
            var lessons = CourseStore.GetLessons(course.Id);
            var lesson = lessons.FirstOrDefault(item => item.IsUnlocked && !item.IsDone);
            // Học xong hết thì khung bài học vẫn hiện khóa đầu tiên
            if (lessonRows.Count == 0 || lesson != null) ShowLessons(course, lessons);
            if (lesson == null) continue;

            nextLessonFolderId = lesson.FolderId;
            // Tên bài trong dữ liệu mẫu đã có sẵn số bài ("Bài 2 · At work"), không ghi số thêm lần nữa
            courseCard.Text = lesson.Name.StartsWith("Bài ")
                ? lesson.Name.Replace(" · ", ": ")
                : $"Bài {lesson.Order}: {lesson.Name}";
            courseCard.Detail = course.Title;
            courseCard.PictureText = $"{lesson.LearnedCount}/{lesson.WordCount}";
            courseCard.Progress = lesson.WordCount > 0 ? lesson.LearnedCount / (float)lesson.WordCount : 0;
            courseCard.ButtonText = lesson.LearnedCount > 0 ? "Học tiếp" : "Bắt đầu";
            return;
        }

        nextLessonFolderId = 0;
        courseCard.Text = "Khóa học";
        courseCard.Detail = "Không có bài đang học";
        courseCard.PictureText = "";
        courseCard.ButtonText = "Xem khóa học";
    }

    // Các bài của khóa đang học, bấm vào bài nào thì học bài đó; bài còn khóa thì mờ đi
    private void ShowLessons(Course course, List<Lesson> lessons)
    {
        ClearRows(lessonRows);
        lessonTitleLabel.Text = course.Title;
        foreach (var lesson in lessons)
        {
            var row = AddRow(lessonPanel, lessonRows);
            row.Number = lesson.Order.ToString();
            row.Text = lesson.Name.StartsWith("Bài ") && lesson.Name.Contains(" · ") ? lesson.Name[(lesson.Name.IndexOf(" · ") + 3)..] : lesson.Name;
            row.Value = $"{lesson.LearnedCount}/{lesson.WordCount}";
            row.Enabled = lesson.IsUnlocked;
            if (!lesson.IsUnlocked) row.ForeColor = StudyTheme.Muted;
            row.Click += (_, _) => OpenScreen(new StudyScreen(lesson.FolderId));
        }
        lessonEmptyLabel.Visible = lessons.Count == 0;
        lessonEmptyLabel.Text = "Khóa này chưa có bài.";
    }

    // Kỷ lục hiện ở mép phải nút Đua từ
    private void ShowRush()
    {
        var best = RushStore.GetBest();
        rushButton.Badge = best > 0 ? best.ToString() : "";
    }

    // Những người đứng đầu thử thách hôm nay; khung cao bao nhiêu thì hiện bấy nhiêu dòng
    private void ShowRank()
    {
        var ranking = ChallengeStore.GetRanking(DateTime.Today);
        ClearRows(rankRows);
        foreach (var item in ranking.Take(10))
        {
            var row = AddRow(rankPanel, rankRows);
            row.Number = item.Rank.ToString();
            row.Text = item.IsMe ? item.Username + " (bạn)" : item.Username;
            row.Value = $"{item.Score} điểm";
            row.Click += rankRow_Click;
        }
        rankEmptyLabel.Visible = ranking.Count == 0;
    }

    private void ShowCalendar()
    {
        studyCalendar.StudyDays = ProfileStore.GetStudyDays();
        calendarCountLabel.Text = $"Dài nhất {ActivityStore.GetBestStreak()} ngày";
    }

    private static HomeRow AddRow(Control panel, List<HomeRow> rows)
    {
        var row = new HomeRow { Name = $"{panel.Name}Row{rows.Count + 1}", Font = StudyTheme.CreateFont(10.5F, FontStyle.Bold), DividerVisible = false };
        rows.Add(row);
        panel.Controls.Add(row);
        return row;
    }

    private static void ClearRows(List<HomeRow> rows)
    {
        foreach (var row in rows) row.Dispose();
        rows.Clear();
    }

    // ===== Bấm vào đâu thì sang màn đó =====

    private void OpenScreen(UserControl screen)
    {
        (FindForm() as MainWindow)?.ShowScreen(screen);
    }

    // Chưa có từ nào thì nút này ghi "Thêm từ" và mở màn Thư mục
    private void studyNowButton_Click(object? sender, EventArgs e)
    {
        OpenScreen(hasCards ? new StudyScreen() : new FolderScreen());
    }

    private void seasonRow_Click(object? sender, EventArgs e)
    {
        OpenScreen(new CourseScreen());
    }

    private void challengeCard_Click(object? sender, EventArgs e)
    {
        OpenScreen(new ChallengeScreen());
    }

    private void deckStrip_Click(object? sender, EventArgs e)
    {
        OpenScreen(new FolderScreen());
    }

    private void courseCard_Click(object? sender, EventArgs e)
    {
        if (nextLessonFolderId == 0)
        {
            OpenScreen(new CourseScreen());
            return;
        }

        OpenScreen(new StudyScreen(nextLessonFolderId));
    }

    private void coursesButton_Click(object? sender, EventArgs e)
    {
        OpenScreen(new CourseScreen());
    }

    private void rushButton_Click(object? sender, EventArgs e)
    {
        OpenScreen(new RushScreen());
    }

    private void typeButton_Click(object? sender, EventArgs e)
    {
        OpenScreen(new TypeAnswerScreen());
    }

    private void matchButton_Click(object? sender, EventArgs e)
    {
        OpenScreen(new MatchScreen());
    }

    private void addWordButton_Click(object? sender, EventArgs e)
    {
        OpenScreen(new FolderScreen());
    }

    private void profile_Click(object? sender, EventArgs e)
    {
        OpenScreen(new ProfileScreen());
    }

    private void mistakeCard_Click(object? sender, EventArgs e)
    {
        if (mistakes.Count == 0)
        {
            OpenScreen(new MistakeScreen());
            return;
        }

        var practice = new TypeAnswerScreen();
        practice.Start(mistakes);
        OpenScreen(practice);
    }

    private void leaderboardButton_Click(object? sender, EventArgs e)
    {
        OpenScreen(new LeaderboardScreen());
    }

    private void rankRow_Click(object? sender, EventArgs e)
    {
        var leaderboard = new LeaderboardScreen();
        OpenScreen(leaderboard);
        leaderboard.ShowTab(LeaderboardScreen.TodayTab);
    }
}
