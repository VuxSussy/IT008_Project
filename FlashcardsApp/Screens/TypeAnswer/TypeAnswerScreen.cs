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
    private List<Folder> folders = new();

    public TypeAnswerScreen()
    {
        InitializeComponent();
        Load += TypeAnswerScreen_Load;
        contentLayout.Resize += (_, _) => PageLayout.CenterVertically(contentLayout, 22, (int)contentLayout.RowStyles[0].Height);
    }

    private void TypeAnswerScreen_Load(object? sender, EventArgs e)
    {
        if (DesignMode) return;

        LoadFolders();
        if (started) // mở từ Sổ lỗi: đã có sẵn danh sách từ, không thuộc thư mục nào
        {
            sourceLabel.Text = "Đang luyện Sổ lỗi";
            return;
        }

        folderComboBox.SelectedIndex = 0;
        StartFolder(0);
    }

    // Ô chọn thư mục giống màn Học lật thẻ: "Tất cả" rồi tới từng thư mục
    private void LoadFolders()
    {
        try
        {
            folders = FolderStore.GetAll();
        }
        catch (SqlException)
        {
            folders = []; // vẫn còn mục "Tất cả", StartFolder sẽ báo lỗi nếu cũng không đọc được từ
        }

        folderComboBox.Items.Clear();
        folderComboBox.Items.Add("Tất cả");
        foreach (var folder in folders)
            folderComboBox.Items.Add(folder.Name);
    }

    // Luyện các từ của một thư mục, 0 là tất cả
    private void StartFolder(int folderId)
    {
        try
        {
            Start(folderId == 0 ? FlashcardStore.GetAll() : FlashcardStore.GetByFolder(folderId));
        }
        catch (SqlException)
        {
            Start([]);
            progressLabel.Text = "Chưa tải được từ";
            meaningLabel.Text = "Hãy mở lại màn hình để thử lại.";
        }
    }

    private void folderComboBox_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        int selected = folderComboBox.SelectedIndex;
        sourceLabel.Text = "Đang luyện";
        StartFolder(selected <= 0 ? 0 : folders[selected - 1].Id);
    }

    private void finishButton_Click(object? sender, EventArgs e)
    {
        (FindForm() as MainWindow)?.ShowScreen(new OverviewScreen());
    }

    // Bắt đầu luyện gõ với danh sách từ được đưa vào. Ai gọi: khi mở màn (tất cả từ), nút Luyện lại ở Sổ lỗi.
    public void Start(List<Flashcard> cardsToPractice)
    {
        started = true;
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
        promptLabel.Visible = cards.Count > 0;
        resultPanel.Visible = false;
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
            ShowControls(answering: false, next: false);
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
        answerTextBox.ReadOnly = false;
        ShowControls(answering: true, next: false);
        answerTextBox.Focus();
    }

    private void CheckCurrentAnswer()
    {
        if (answered || currentIndex >= cards.Count) return;

        var typed = answerTextBox.Text.Trim();
        if (typed.Length == 0)
        {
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
        hintLabel.Text = "";
        if (isCorrect)
        {
            correctCount++;
            ShowFeedback(true, "✓ Đúng", $"{card.Word} · Đã lưu mức Nhớ.");
        }
        else
        {
            wrongCount++;
            ShowFeedback(false, "✕ Sai", $"Đáp án đúng là {card.Word}. Đã ghi vào Sổ lỗi.");
        }

        (FindForm() as MainWindow)?.RefreshMistakeBadge();
        scoreLabel.Text = $"Đúng {correctCount} · Sai {wrongCount}";
        answerTextBox.ReadOnly = true; // vẫn thấy chữ mình vừa gõ để so với đáp án
        ShowControls(answering: true, next: true);
        nextButton.Focus();
    }

    private void ShowFeedback(bool correct, string title, string detail)
    {
        resultPanel.BackColor = correct ? StudyTheme.SoftTeal : StudyTheme.SoftWarning;
        resultTitleLabel.ForeColor = correct ? StudyTheme.DarkTeal : StudyTheme.DarkWarning;
        resultDetailLabel.ForeColor = resultTitleLabel.ForeColor;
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
            Start(cards.ToList());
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
        hintLabel.Text = "";
        answerTextBox.Clear();
        nextButton.Text = "Luyện lại";
        ShowControls(answering: false, next: true);
        nextButton.Focus();
        answered = false;
    }

    // Nút Kiểm tra và nút Từ tiếp theo nằm cùng một chỗ, mỗi lúc chỉ hiện nút bấm được
    private void ShowControls(bool answering, bool next)
    {
        answerPanel.Visible = answering;
        hintButton.Visible = answering && !next;
        nextButton.Visible = next;
        checkButton.Visible = answering && !next;
    }

    private void checkButton_Click(object? sender, EventArgs e) => CheckCurrentAnswer();

    private void hintButton_Click(object? sender, EventArgs e) => ShowHint();

    private void nextButton_Click(object? sender, EventArgs e) => ShowNextCard();

    private void answerTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.SuppressKeyPress = true;
        if (answered) ShowNextCard();
        else CheckCurrentAnswer();
    }
}
