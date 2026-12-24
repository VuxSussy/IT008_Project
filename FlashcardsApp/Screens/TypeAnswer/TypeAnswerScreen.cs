using System.Runtime.InteropServices;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Màn Gõ đáp án. Xem docs/04-gui.md.
public partial class TypeAnswerScreen : UserControl
{
    private readonly List<Flashcard> cards = new();
    private int currentIndex;
    private int correctCount;
    private int wrongCount;
    private bool answered;
    private bool started;
    private string practiceSource = "Tất cả";

    public TypeAnswerScreen()
    {
        InitializeComponent();
        answerTextBox.TextChanged += (_, _) =>
        {
            if (!answerWasBlank || string.IsNullOrWhiteSpace(answerTextBox.Text)) return;
            answerWasBlank = false;
            resultPanel.Hide();
        };
        Load += TypeAnswerScreen_Load;
    }

    private void TypeAnswerScreen_Load(object? sender, EventArgs e)
    {
        if (DesignMode || started) return;

        try
        {
            Start(FlashcardStore.GetAll(), "Tất cả");
        }
        catch (SqlException)
        {
            Start([]);
            progressLabel.Text = "Chưa tải được từ";
            meaningLabel.Text = "Hãy mở lại màn hình để thử lại.";
        }
    }

    // Bắt đầu luyện gõ với danh sách từ được đưa vào. Ai gọi: khi mở màn (tất cả từ), nút Luyện lại ở Sổ lỗi.
    public void Start(List<Flashcard> cardsToPractice, string source = "Sổ lỗi")
    {
        started = true;
        practiceSource = source;
        sourceLabel.Text = "Đang luyện · " + source;
        cards.Clear();
        cards.AddRange(cardsToPractice.Where(card => !string.IsNullOrWhiteSpace(card.Word)
            && !string.IsNullOrWhiteSpace(card.Meaning)));

        if (cards.Count > 1)
        {
            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(cards));
        }

        currentIndex = 0;
        correctCount = 0;
        wrongCount = 0;
        ShowCurrentCard();
    }

    // Bỏ khoảng trắng hai đầu, so không phân biệt hoa thường.
    // public static để Thử thách (#15) và Đua từ (#41) chấm giống hệt màn này.
    public static bool CheckAnswer(string typed, string answer)
    {
        return !string.IsNullOrWhiteSpace(typed)
            && string.Equals(typed.Trim(), answer.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private void ShowCurrentCard()
    {
        answered = false;
        answerWasBlank = false;
        promptLabel.Visible = cards.Count > 0;
        resultPanel.Visible = false;
        ClearDifference();
        answerTextBox.Clear();
        hintLabel.Text = "";

        if (cards.Count == 0)
        {
            progressLabel.Text = "Chưa có từ để luyện";
            scoreLabel.Text = "Đúng 0 · Sai 0";
            progressBar.Maximum = 1;
            progressBar.Value = 0;
            meaningLabel.Text = "Hãy thêm từ trước khi bắt đầu luyện.";
            translationLabel.Text = "";
            SetAnswerControls(false);
            nextButton.Enabled = false;
            return;
        }

        var card = cards[currentIndex];
        progressLabel.Text = $"Từ {currentIndex + 1}/{cards.Count}";
        scoreLabel.Text = $"Đúng {correctCount} · Sai {wrongCount}";
        progressBar.Maximum = cards.Count;
        progressBar.Value = currentIndex + 1;
        meaningLabel.Text = card.Meaning;
        translationLabel.Text = card.ExampleTranslation;
        nextButton.Text = currentIndex == cards.Count - 1 ? "Xem kết quả" : "Từ tiếp theo";
        nextButton.Enabled = false;
        SetAnswerControls(true);
        answerTextBox.Focus();
    }

    private bool answerWasBlank;

    private void CheckCurrentAnswer()
    {
        if (answered || currentIndex >= cards.Count) return;

        var typed = answerTextBox.Text.Trim();
        if (typed.Length == 0)
        {
            answerWasBlank = true;
            ShowFeedback(false, "Bạn chưa nhập đáp án", "Hãy gõ từ tiếng Anh rồi thử lại.");
            answerTextBox.Focus();
            return;
        }

        var card = cards[currentIndex];
        var isCorrect = CheckAnswer(typed, card.Word);
        try
        {
            StudyStore.SaveResult(card.Id, isCorrect ? 3 : 1, isCorrect ? null : typed);
        }
        catch (SqlException)
        {
            ShowFeedback(false, "Chưa lưu được kết quả", "Hãy thử kiểm tra đáp án lần nữa.");
            answerTextBox.Focus();
            return;
        }

        answered = true;
        if (isCorrect)
        {
            correctCount++;
            ShowFeedback(true, "✓ Đúng", $"{card.Word} · Đã lưu mức Nhớ.");
        }
        else
        {
            wrongCount++;
            ShowDifference(typed, card.Word.Trim());
            ShowFeedback(false, "✕ Sai", $"Đáp án đúng là {card.Word}. Đã ghi vào Sổ lỗi.");
        }

        (FindForm() as MainWindow)?.RefreshMistakeBadge();
        scoreLabel.Text = $"Đúng {correctCount} · Sai {wrongCount}";
        SetAnswerControls(false);
        nextButton.Enabled = true;
        nextButton.Focus();
    }

    private void ClearDifference()
    {
        diffPanel.Visible = false;
        while (diffPanel.Controls.Count > 0)
            diffPanel.Controls[0].Dispose();
        hintLabel.Visible = true;
    }

    private void ShowDifference(string typed, string answer)
    {
        // Khi gõ thừa, chèn ô riêng cho phần thừa để không tô nhầm chữ đúng.
        int left = 0;
        int right = answer.Length;
        int end = typed.Length;
        while (left < end && left < right && char.ToUpperInvariant(typed[left]) == char.ToUpperInvariant(answer[left]))
            left++;
        while (end > left && right > left && char.ToUpperInvariant(typed[end - 1]) == char.ToUpperInvariant(answer[right - 1]))
        {
            end--;
            right--;
        }

        hintLabel.Visible = false;
        diffPanel.SuspendLayout();
        for (int i = 0; i < answer.Length; i++)
        {
            if (i == left && left == right) AddLetter("−", true);
            AddLetter(answer[i].ToString(), i >= left && i < right);
        }
        if (left == answer.Length && end > left) AddLetter("−", true);
        diffPanel.ResumeLayout();
        diffPanel.Visible = true;

        void AddLetter(string text, bool wrong)
        {
            var letter = new Label
            {
                Text = text, UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleCenter, Font = hintLabel.Font,
                Size = new Size(LogicalToDeviceUnits(23), LogicalToDeviceUnits(23)),
                Margin = new Padding(1), BackColor = wrong ? StudyTheme.SoftWarning : StudyTheme.SoftTeal,
                ForeColor = wrong ? StudyTheme.DarkWarning : StudyTheme.DarkTeal
            };
            if (wrong)
                letter.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, letter.ClientRectangle, StudyTheme.Warning, ButtonBorderStyle.Solid);
            diffPanel.Controls.Add(letter);
        }
    }

    private void ShowFeedback(bool correct, string title, string detail)
    {
        resultPanel.BackColor = correct ? StudyTheme.SoftTeal : StudyTheme.SoftWarning;
        resultTitleLabel.ForeColor = correct ? StudyTheme.DarkTeal : StudyTheme.DarkWarning;
        resultTitleLabel.Text = title;
        resultDetailLabel.Text = detail;
        resultPanel.Visible = true;
    }

    private void ShowHint()
    {
        if (answered || currentIndex >= cards.Count) return;

        var answer = cards[currentIndex].Word.Trim();
        hintLabel.Text = string.Join(" ", answer.Select((letter, index) =>
            index == 0 || char.IsWhiteSpace(letter) ? letter.ToString() : "_"));
        answerTextBox.Focus();
    }

    private void ShowNextCard()
    {
        if (currentIndex == cards.Count && cards.Count > 0)
        {
            Start(cards.ToList(), practiceSource);
            return;
        }

        if (!answered) return;

        currentIndex++;
        if (currentIndex < cards.Count)
        {
            ShowCurrentCard();
            return;
        }

        promptLabel.Visible = false;
        meaningLabel.Text = "Hoàn thành lượt luyện!";
        translationLabel.Text = $"Bạn trả lời đúng {correctCount}/{cards.Count} từ và sai {wrongCount} từ.";
        progressLabel.Text = $"Đã luyện {cards.Count}/{cards.Count}";
        progressBar.Value = cards.Count;
        resultPanel.Visible = false;
        ClearDifference();
        hintLabel.Text = "";
        answerTextBox.Clear();
        SetAnswerControls(false);
        nextButton.Text = "Luyện lại";
        nextButton.Enabled = true;
        answered = false;
    }

    private void SetAnswerControls(bool enabled)
    {
        answerTextBox.Enabled = enabled;
        checkButton.Enabled = enabled;
        hintButton.Enabled = enabled;
    }

    private void checkButton_Click(object? sender, EventArgs e) => CheckCurrentAnswer();

    private void hintButton_Click(object? sender, EventArgs e) => ShowHint();

    private void nextButton_Click(object? sender, EventArgs e) => ShowNextCard();

    private void answerTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.SuppressKeyPress = true;
        CheckCurrentAnswer();
    }
}
