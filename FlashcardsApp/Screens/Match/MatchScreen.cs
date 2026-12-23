using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Màn Ghép cặp (tùy chọn). Xem docs/04-gui.md.
public partial class MatchScreen : UserControl
{
    private readonly Random random = new();
    private List<Flashcard> cards = new();
    private Flashcard? selectedCard;
    private Button? selectedButton;
    private int matchedCount;
    private int wrongCount;
    private int elapsedSeconds;
    private bool gameFinished;

    public MatchScreen()
    {
        InitializeComponent();
        Load += (_, _) => NewGame();
    }

    // Lấy ngẫu nhiên 6 từ, xáo cột nghĩa, đặt lại giờ và số lần nhầm. Gọi khi mở màn và nút Chơi lại.
    private void NewGame()
    {
        try
        {
            var allCards = FlashcardStore.GetAll();
            if (allCards.Count < 6)
            {
                instructionLabel.Text = "Cần ít nhất 6 từ để chơi ghép cặp.";
                wordTable.Controls.Clear();
                meaningTable.Controls.Clear();
                matchedLabel.Text = "Đã ghép 0/6";
                wrongCountLabel.Text = "Ghép nhầm 0";
                timeLabel.Text = "Thời gian 00:00";
                matchTimer.Stop();
                return;
            }

            cards = allCards.OrderBy(_ => random.Next()).Take(6).ToList();
            selectedCard = null;
            selectedButton = null;
            matchedCount = 0;
            wrongCount = 0;
            elapsedSeconds = 0;
            gameFinished = false;
            matchedLabel.Text = "Đã ghép 0/6";
            wrongCountLabel.Text = "Ghép nhầm 0";
            timeLabel.Text = "Thời gian 00:00";
            instructionLabel.Text = "Bấm một từ tiếng Anh, rồi bấm nghĩa đúng của nó. Ghép hết 6 cặp để xem thời gian.";

            wordTable.Controls.Clear();
            meaningTable.Controls.Clear();
            foreach (var card in cards)
                wordTable.Controls.Add(CreateMatchButton(card, true));
            foreach (var card in cards.OrderBy(_ => random.Next()))
                meaningTable.Controls.Add(CreateMatchButton(card, false));

            matchTimer.Start();
        }
        catch (Exception ex) when (ex is SqlException or IOException or InvalidDataException or UnauthorizedAccessException or JsonException)
        {
            MessageBox.Show(this, "Không đọc được dữ liệu. Hãy tắt app, mở lại rồi thử lần nữa.\n\n" + ex.Message,
                "Ghép cặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Button CreateMatchButton(Flashcard card, bool isWord)
    {
        var button = new Button
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 10),
            FlatStyle = FlatStyle.Flat,
            BackColor = StudyTheme.Canvas,
            ForeColor = StudyTheme.Ink,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Text = isWord ? card.Word : card.Meaning,
            Tag = card,
            UseMnemonic = false,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = StudyTheme.Line;
        button.FlatAppearance.BorderSize = 1;
        button.Click += (_, _) => SelectMatch(button, card);
        return button;
    }

    private void SelectMatch(Button button, Flashcard card)
    {
        if (gameFinished || !button.Enabled) return;

        if (selectedCard is null)
        {
            selectedCard = card;
            selectedButton = button;
            SetSelectedButton(button, true);
            return;
        }

        if (button.Parent == selectedButton?.Parent)
        {
            SetSelectedButton(selectedButton, false);
            selectedCard = card;
            selectedButton = button;
            SetSelectedButton(button, true);
            return;
        }

        var firstButton = selectedButton;
        var prior = selectedCard;
        selectedCard = null;
        selectedButton = null;
        if (prior.Id == card.Id)
        {
            MarkMatched(firstButton, button);
            matchedCount++;
            matchedLabel.Text = $"Đã ghép {matchedCount}/6";
            if (matchedCount == 6) FinishGame();
        }
        else
        {
            wrongCount++;
            wrongCountLabel.Text = $"Ghép nhầm {wrongCount}";
            SetSelectedButton(firstButton, false);
            SetSelectedButton(button, false);
        }
    }

    private static void SetSelectedButton(Button? button, bool selected)
    {
        if (button is null) return;
        button.BackColor = selected ? StudyTheme.SoftTeal : StudyTheme.Canvas;
        button.FlatAppearance.BorderColor = selected ? StudyTheme.DarkTeal : StudyTheme.Line;
        button.FlatAppearance.BorderSize = selected ? 2 : 1;
    }

    private static void MarkMatched(Button? first, Button? second)
    {
        foreach (var button in new[] { first, second })
        {
            if (button is null) continue;
            button.Text = "✓ " + button.Text;
            button.BackColor = StudyTheme.SoftTeal;
            button.ForeColor = StudyTheme.DarkTeal;
            button.FlatAppearance.BorderColor = StudyTheme.SoftTeal;
            button.Enabled = false;
        }
    }

    private void MatchTimer_Tick(object? sender, EventArgs e)
    {
        elapsedSeconds++;
        timeLabel.Text = $"Thời gian {TimeSpan.FromSeconds(elapsedSeconds):mm\\:ss}";
    }

    private void FinishGame()
    {
        gameFinished = true;
        matchTimer.Stop();
        instructionLabel.Text = $"Hoàn thành trong {TimeSpan.FromSeconds(elapsedSeconds):mm\\:ss} · Ghép nhầm {wrongCount} lần.";
    }

    private void restartButton_Click(object? sender, EventArgs e) => NewGame();
}
