using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Màn Hồ sơ của người đang đăng nhập: tên, số liệu học, lịch ngày học và lịch sử thử thách.
// Mở bằng ô tài khoản ở cuối menu, hoặc bấm vào tên ở màn Tổng quan. Xem docs/04-gui.md mục 14.
public partial class ProfileScreen : UserControl
{
    private const int RecentCount = 30; // số lượt gần nhất vẽ trên đường biểu diễn

    public ProfileScreen()
    {
        InitializeComponent();
        Resize += (_, _) => ArrangePage();
    }

    private void ProfileScreen_Load(object? sender, EventArgs e)
    {
        ArrangePage();
        if (DesignMode || Session.CurrentUser is not { } user) return;

        avatarBox.Text = user.Username;
        usernameLabel.Text = user.Username;
        roleLabel.Text = user.Role;

        try
        {
            ShowLearned(user);
            ShowStudyDays();
            ShowChallenges();
            ShowRush();
            ShowCourses();
        }
        catch (SqlException ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MessageBox.Show(this, "Không đọc được hồ sơ. Hãy mở lại màn này sau.", "Hồ sơ",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Cột giữa rộng theo cửa sổ: ba ô số liệu chia đều, lịch hiện thêm tuần, khung tóm tắt giữ bề ngang
    private void ArrangePage()
    {
        int S(float value) => (int)StudyTheme.Scale(this, value);

        var width = PageLayout.ColumnWidth(this);
        var gap = S(16);
        // Thêm 20 bên phải cho thanh cuộn lúc cửa sổ thấp
        feedPanel.SetBounds((ClientSize.Width - width) / 2, S(28), width + S(20), Math.Max(0, ClientSize.Height - S(52)));
        foreach (var panel in new Control[] { headerPanel, tabsPanel, overviewPanel, historyPanel })
            panel.Width = width;
        settingsButton.Left = width - settingsButton.Width - S(24);

        summaryPanel.Left = width - summaryPanel.Width;
        calendarPanel.Width = summaryPanel.Left - gap;
        studyCalendar.Width = calendarPanel.Width - gap * 2;
        calendarCountLabel.Left = calendarPanel.Width - calendarCountLabel.Width - gap;

        var cardWidth = (calendarPanel.Width - gap * 2) / 3;
        var left = 0;
        foreach (var card in new[] { learnedCard, challengeCard, rushCard })
        {
            card.SetBounds(left, 0, cardWidth, card.Height);
            left += cardWidth + gap;
        }
    }

    private void ShowLearned(User user)
    {
        var cards = FlashcardStore.GetAll();
        var learnedCount = cards.Count(card => card.IsLearned);
        learnedCard.Value = $"{learnedCount}/{cards.Count}";
        learnedCard.Progress = cards.Count > 0 ? learnedCount / (float)cards.Count : 0;
        factsLabel.Text = $"Tham gia ngày {user.CreatedAt:dd/MM/yyyy}";
    }

    private void ShowStudyDays()
    {
        var days = ProfileStore.GetStudyDays();
        studyCalendar.StudyDays = days;
        calendarCountLabel.Text = $"Đã học {days.Count} ngày";
        streakLabel.Text = $"{ActivityStore.GetStreak()} ngày liên tiếp";
        bestStreakLabel.Text = $"Dài nhất {ActivityStore.GetBestStreak()} ngày";
    }

    // Ô Thử thách, hạng hôm nay và bảng ở tab Lịch sử
    private void ShowChallenges()
    {
        var history = ProfileStore.GetChallengeHistory();
        challengeCard.Value = history.Count > 0 ? $"{history[0].Score}/{history[0].Total}" : "0";
        challengeCard.Points = history.Take(RecentCount).Reverse().Select(result => result.Score).ToList();

        var me = ChallengeStore.GetRanking(DateTime.Today).FirstOrDefault(row => row.IsMe);
        rankLabel.Text = me != null ? $"Hạng {me.Rank}" : "Chưa có hạng";

        foreach (var result in history)
            historyGrid.Rows.Add(result.Date.ToString("dd/MM/yyyy"), $"{result.Score}/{result.Total}", ChallengeStore.FormatTime(result.Seconds));
        historyGrid.Visible = history.Count > 0;
        emptyLabel.Visible = history.Count == 0;
    }

    private void ShowRush()
    {
        var scores = ProfileStore.GetRushScores();
        rushCard.Value = scores.DefaultIfEmpty(0).Max().ToString();
        rushCard.Points = scores.TakeLast(RecentCount).ToList();
    }

    private void ShowCourses()
    {
        var lessons = CourseStore.GetAll().SelectMany(course => CourseStore.GetLessons(course.Id)).ToList();
        courseLabel.Text = $"{lessons.Count(lesson => lesson.IsDone)} bài đã xong";
        courseDetailLabel.Text = $"Trong tổng số {lessons.Count} bài";
    }

    private void ShowTab(StudyButton tabButton)
    {
        using var pause = new PaintPause(this);
        overviewTabButton.Selected = tabButton == overviewTabButton;
        historyTabButton.Selected = tabButton == historyTabButton;
        overviewPanel.Visible = tabButton == overviewTabButton;
        historyPanel.Visible = tabButton == historyTabButton;
        historyGrid.ClearSelection();
    }

    private void overviewTabButton_Click(object? sender, EventArgs e)
    {
        ShowTab(overviewTabButton);
    }

    private void historyTabButton_Click(object? sender, EventArgs e)
    {
        ShowTab(historyTabButton);
    }

    private void settingsButton_Click(object? sender, EventArgs e)
    {
        (FindForm() as MainWindow)?.OpenSettings();
    }
}
