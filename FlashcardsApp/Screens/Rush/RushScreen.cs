using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public partial class RushScreen : UserControl
{
    private readonly System.Windows.Forms.Timer rushTimer;
    private readonly Stopwatch clock = new();
    private Flashcard[] cards = [];
    private int index, score, lives, best;
    private TimeSpan resumeAt;
    private static readonly TimeSpan Duration = TimeSpan.FromMinutes(3);

    public RushScreen()
    {
        InitializeComponent();
        rushTimer = new System.Windows.Forms.Timer(components!) { Interval = 100 };
        rushTimer.Tick += TickRound;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        try
        {
            bestLabel.Text = $"Kỷ lục của bạn: {RushStore.GetBest()}";
        }
        catch (SqlException)
        {
            bestLabel.Text = "Chưa đọc được kỷ lục.";
        }
    }

    private void Start_Click(object? sender, EventArgs e)
    {
        try
        {
            cards = FlashcardStore.GetAll().ToArray();
            best = RushStore.GetBest();
        }
        catch (SqlException)
        {
            MessageBox.Show("Không tải được dữ liệu. Vui lòng thử lại.");
            return;
        }
        if (cards.Length < 10)
        {
            bestLabel.Text = "Cần ít nhất 10 từ để chơi";
            startPanel.Visible = true;
            endPanel.Visible = false;
            return;
        }

        score = 0;
        lives = 3;
        index = cards.Length;
        startPanel.Visible = endPanel.Visible = false;
        playPanel.Visible = true;
        livesPanel.Invalidate();
        clock.Restart();
        NextWord();
        TickRound(this, EventArgs.Empty);
        rushTimer.Start();
    }

    private void NextWord()
    {
        if (index == cards.Length)
        {
            Random.Shared.Shuffle(cards);
            index = 0;
        }
        meaningLabel.Text = cards[index++].Meaning;
        scoreLabel.Text = $"Điểm · {score}";
        feedbackLabel.Visible = false;
        answerTextBox.Clear();
        answerTextBox.Enabled = true;
        helpLabel.Visible = true;
        answerTextBox.Focus();
    }

    private void Answer_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        if (!clock.IsRunning || !answerTextBox.Enabled) return;
        if (clock.Elapsed >= Duration)
        {
            Finish("Hết giờ");
            return;
        }

        string answer = cards[index - 1].Word;
        if (TypeAnswerScreen.CheckAnswer(answerTextBox.Text, answer))
        {
            score++;
            NextWord();
            return;
        }

        lives--;
        livesPanel.Invalidate();
        if (lives == 0)
        {
            Finish("Hết mạng");
            return;
        }
        answerTextBox.Enabled = false;
        helpLabel.Visible = false;
        feedbackLabel.Text = $"Sai · Đáp án đúng: {answer}";
        feedbackLabel.BackColor = StudyTheme.SoftWarning;
        feedbackLabel.ForeColor = StudyTheme.DarkWarning;
        feedbackLabel.Visible = true;
        resumeAt = clock.Elapsed + TimeSpan.FromSeconds(1);
    }

    // Dùng thời gian thực để không cộng thêm giây khi giao diện bận.
    private void TickRound(object? sender, EventArgs e)
    {
        var remaining = Duration - clock.Elapsed;
        if (remaining <= TimeSpan.Zero)
        {
            Finish("Hết giờ");
            return;
        }
        int seconds = (int)Math.Ceiling(remaining.TotalSeconds);
        timeLabel.Text = $"{seconds / 60}:{seconds % 60:00}";
        timeLabel.ForeColor = seconds < 10 ? StudyTheme.Warning : StudyTheme.Teal;
        if (!answerTextBox.Enabled && clock.Elapsed >= resumeAt) NextWord();
    }

    private void Finish(string reason)
    {
        if (!clock.IsRunning) return;
        rushTimer.Stop();
        clock.Stop();
        playPanel.Visible = false;
        endPanel.Visible = true;
        reasonLabel.Text = reason;
        resultLabel.Text = $"{score} điểm";
        try
        {
            RushStore.Save(score);
            recordLabel.Text = score > best ? "Kỷ lục mới!" : $"Kỷ lục của bạn: {best}";
        }
        catch (SqlException)
        {
            recordLabel.Text = "Không lưu được điểm lượt này.";
        }
    }

    private void LivesPanel_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int size = Math.Min(livesPanel.Width / 3, livesPanel.Height);
        for (int i = 0; i < 3; i++)
            Icons.Draw(e.Graphics, i < lives ? "heart" : "heart-empty",
                new Rectangle(i * size, 0, size, size), StudyTheme.Warning);
    }

    private void Ranking_Click(object? sender, EventArgs e)
    {
        if (FindForm() is not MainWindow window) return;
        var board = new LeaderboardScreen();
        window.ShowScreen(board);
        board.ShowTab(LeaderboardScreen.RushTab);
    }
}
