using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public partial class ChallengeScreen : UserControl
{
    private readonly Stopwatch elapsed = new();
    private List<Flashcard> cards = [];
    private readonly List<bool> outcomes = [];
    private DateTime attemptDay;
    private int score;

    public ChallengeScreen()
    {
        InitializeComponent();
        layout.Resize += (_, _) => PageLayout.CenterVertically(layout, 22, (int)layout.RowStyles[0].Height);
    }

    private void ChallengeScreen_Load(object? sender, EventArgs e)
    {
        // ListView không cho đặt chiều cao dòng, chỉ cao theo ảnh. Dùng ảnh rỗng sao cho 10 từ vừa khít danh sách.
        rowHeightImages.ImageSize = new Size(1, Math.Clamp(answerList.Height / 10 - 1, 16, 256));
        if (!DesignMode) LoadToday();
    }

    private void LoadToday()
    {
        try
        {
            attemptDay = DateTime.Today;
            var result = ChallengeStore.GetMyResult(attemptDay);
            if (result != null)
            {
                ShowDone(result);
                return;
            }

            cards = ChallengeStore.GetCards(attemptDay);
            dateLabel.Text = attemptDay.ToString("dd/MM/yyyy");
            rulesLabel.Text = cards.Count >= 5
                ? $"{cards.Count} từ chung cho cả lớp. Mỗi người chỉ có một lượt. Bằng điểm thì người nhanh hơn xếp trên."
                : "Hôm nay chưa có thử thách. Bộ từ cần có ít nhất 5 từ.";
            startButton.Enabled = cards.Count >= 5;
        }
        catch (SqlException)
        {
            startButton.Enabled = false;
            rulesLabel.Text = "Chưa tải được thử thách. Hãy mở lại màn hình để thử lại.";
        }
    }

    private void StartChallenge(object? sender, EventArgs e)
    {
        try
        {
            // Đọc lại để không bắt đầu bằng bộ từ cũ khi lịch vừa đổi hoặc đã qua ngày.
            attemptDay = DateTime.Today;
            cards = ChallengeStore.GetCards(attemptDay);
            if (cards.Count < 5 || !ChallengeStore.Begin(attemptDay, cards))
            {
                LoadToday();
                return;
            }
            progressBar.Maximum = cards.Count;
            elapsed.Restart();
            ShowPanel(playPanel);
            ShowCard();
            challengeTimer.Start();
        }
        catch (SqlException)
        {
            rulesLabel.Text = "Chưa bắt đầu được thử thách. Hãy thử lại.";
        }
    }

    private void ShowCard()
    {
        int index = outcomes.Count;
        var card = cards[index];
        progressBar.Value = index;
        progressLabel.Text = $"Từ {index + 1}/{cards.Count} · Đúng {score} · Sai {index - score}";
        markersLabel.Text = string.Join("   ", Enumerable.Range(0, cards.Count)
            .Select(i => i < index ? (outcomes[i] ? "✓" : "✗") : i == index ? "●" : "○"));
        meaningLabel.Text = card.Meaning;
        exampleLabel.Text = card.ExampleTranslation;
        feedbackLabel.Text = "";
        answerTextBox.Clear();
        answerTextBox.Focus();
    }

    private void CheckCurrent(object? sender, EventArgs e)
    {
        int index = outcomes.Count;
        if (!elapsed.IsRunning || index >= cards.Count) return;
        string typed = answerTextBox.Text.Trim();
        if (typed.Length == 0)
        {
            feedbackLabel.Text = "Hãy nhập đáp án trước khi kiểm tra.";
            answerTextBox.Focus();
            return;
        }

        bool correct = TypeAnswerScreen.CheckAnswer(typed, cards[index].Word);
        int nextScore = score + (correct ? 1 : 0);
        int seconds = (int)elapsed.Elapsed.TotalSeconds;
        try
        {
            if (!ChallengeStore.RecordAnswer(attemptDay, index, nextScore, seconds, correct, typed))
            {
                challengeTimer.Stop();
                elapsed.Stop();
                if (ChallengeStore.GetMyResult(attemptDay) is { } existing) ShowDone(existing);
                return;
            }
        }
        catch (SqlException)
        {
            feedbackLabel.Text = "Chưa lưu được đáp án. Hãy thử lại.";
            return;
        }

        outcomes.Add(correct);
        score = nextScore;
        if (outcomes.Count == cards.Count)
        {
            challengeTimer.Stop();
            elapsed.Stop();
            ShowDone(new ChallengeResult { Date = attemptDay, Score = score, Total = cards.Count, Seconds = seconds });
        }
        else
        {
            ShowCard();
        }
    }

    private void ShowDone(ChallengeResult result)
    {
        ShowPanel(donePanel);
        resultLabel.Text = $"{result.Score}/{result.Total}";
        summaryLabel.Text = $"Thời gian {ChallengeStore.FormatTime(result.Seconds)}";
        try
        {
            var me = ChallengeStore.GetRanking(result.Date).FirstOrDefault(row => row.IsMe);
            if (me != null) summaryLabel.Text += $" · Hạng {me.Rank}";
            else if (Session.CurrentUser?.IsAdmin == true) summaryLabel.Text += " · Admin không xếp hạng";

            answerList.Items.Clear();
            var answers = ChallengeStore.GetAnswers(result.Date);
            foreach (var (word, correct) in answers)
            {
                var item = new ListViewItem([word, correct switch
                {
                    true => "✓ Đúng", false => "✗ Sai", null => "Chưa trả lời"
                }]) { UseItemStyleForSubItems = false };
                item.SubItems[1].ForeColor = correct switch
                {
                    true => StudyTheme.AccentText, false => StudyTheme.Warning, null => StudyTheme.Muted
                };
                answerList.Items.Add(item);
            }

            resultDetailLabel.Text = answers.Count == 0
                ? "Lượt cũ không có chi tiết từng từ."
                : answers.Any(answer => answer.Correct == false)
                    ? "Từ sai đã vào Sổ lỗi. Mỗi ngày chỉ có một lượt."
                    : "Mỗi ngày chỉ có một lượt.";
        }
        catch (SqlException)
        {
            resultDetailLabel.Text = "Điểm đã lưu. Chưa tải được hạng hoặc chi tiết; hãy mở lại để thử.";
        }
    }

    private void ShowPanel(Panel panel)
    {
        startPanel.Visible = panel == startPanel;
        playPanel.Visible = panel == playPanel;
        donePanel.Visible = panel == donePanel;
    }

    private void AnswerTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        CheckCurrent(sender, e);
    }

    private void ChallengeTimer_Tick(object? sender, EventArgs e)
    {
        timeLabel.Text = ChallengeStore.FormatTime((int)elapsed.Elapsed.TotalSeconds);
    }

    private void OpenLeaderboard(object? sender, EventArgs e)
    {
        (FindForm() as MainWindow)?.ShowScreen(new LeaderboardScreen());
    }
}
