using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public partial class MistakeScreen : UserControl
{
    private List<Flashcard> mistakes = [];
    private List<Flashcard> visibleCards = [];

    public MistakeScreen()
    {
        InitializeComponent();
        mistakeGrid.Columns.Add("word", "Từ");
        mistakeGrid.Columns.Add("meaning", "Nghĩa");
        mistakeGrid.Columns.Add("typed", "Bạn đã gõ");
        mistakeGrid.Columns.Add("count", "Số lần sai");
        mistakeGrid.Columns.Add("reason", "Lý do");
        mistakeGrid.Columns["typed"]!.DefaultCellStyle.ForeColor = StudyTheme.Warning;
        mistakeGrid.Columns["typed"]!.DefaultCellStyle.SelectionForeColor = StudyTheme.Warning;
        mistakeGrid.DefaultCellStyle.SelectionBackColor = StudyTheme.SoftTeal;
        mistakeGrid.DefaultCellStyle.SelectionForeColor = StudyTheme.Ink;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode) LoadMistakes();
    }

    private void LoadMistakes()
    {
        try
        {
            mistakes = StudyStore.GetMistakes();
            ApplyFilter(filterAllButton);
        }
        catch (SqlException)
        {
            retryButton.Enabled = false;
            statusLabel.Text = "Chưa tải được sổ lỗi. Hãy mở lại màn hình.";
        }
    }

    private void Filter_Click(object? sender, EventArgs e) => ApplyFilter((Button)sender!);

    private void ApplyFilter(Button selected)
    {
        var typed = mistakes.Where(card => card.LastWrongAnswer.Length > 0).ToList();
        var forgot = mistakes.Where(card => card.LastWrongAnswer.Length == 0).ToList();
        filterAllButton.Text = $"Tất cả · {mistakes.Count}";
        filterTypedButton.Text = $"Gõ sai · {typed.Count}";
        filterForgotButton.Text = $"Quên / Khó · {forgot.Count}";
        foreach (var button in new[] { filterAllButton, filterTypedButton, filterForgotButton })
        {
            button.BackColor = button == selected ? StudyTheme.DarkTeal : StudyTheme.Surface;
            button.ForeColor = button == selected ? StudyTheme.Surface : StudyTheme.Slate;
        }

        visibleCards = selected == filterTypedButton ? typed : selected == filterForgotButton ? forgot : mistakes;
        mistakeGrid.Rows.Clear();
        foreach (var card in visibleCards)
        {
            string reason = card.LastWrongAnswer.Length > 0 ? "Gõ sai" : card.LastRating == 1 ? "Quên" : "Khó";
            mistakeGrid.Rows.Add(card.Word, card.Meaning, card.LastWrongAnswer, card.WrongCount, reason);
        }
        retryButton.Enabled = visibleCards.Count > 0;
        statusLabel.Text = retryButton.Enabled ? "" : "Không có từ nào cần luyện.";
    }

    private void Retry_Click(object? sender, EventArgs e)
    {
        if (FindForm() is not MainWindow window || visibleCards.Count == 0) return;
        var practice = new TypeAnswerScreen();
        practice.Start(visibleCards);
        window.ShowScreen(practice);
    }
}
