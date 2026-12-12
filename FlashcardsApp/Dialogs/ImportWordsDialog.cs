using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public partial class ImportWordsDialog : Form
{
    private readonly int folderId;
    private readonly List<PreviewLine> previewLines = new();

    public int AddedCount { get; private set; }

    public ImportWordsDialog(int folderId)
    {
        InitializeComponent();
        StudyTheme.Observe(this);
        this.folderId = folderId;

        inputTextBox.TextChanged += inputTextBox_TextChanged;
        previewListBox.DrawItem += previewListBox_DrawItem;
        previewListBox.Resize += (_, _) => previewListBox.Invalidate();
        importButton.Click += importButton_Click;
        DpiChanged += (_, _) => UpdatePreviewItemHeight();
        Load += (_, _) => UpdatePreviewItemHeight();

        UpdatePreviewItemHeight();
    }

    private int S(float value) => (int)StudyTheme.Scale(this, value);

    private void UpdatePreviewItemHeight()
    {
        previewListBox.ItemHeight = S(38);
    }

    private void inputTextBox_TextChanged(object? sender, EventArgs e)
    {
        ParseLines(inputTextBox.Text);
    }

    private void ParseLines(string text)
    {
        previewLines.Clear();
        var rawLines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        int validCount = 0;
        int errorCount = 0;

        for (int i = 0; i < rawLines.Length; i++)
        {
            string raw = rawLines[i];
            if (string.IsNullOrWhiteSpace(raw)) continue;

            int lineNumber = i + 1;
            var item = ParseSingleLine(raw, lineNumber);
            previewLines.Add(item);

            if (item.IsValid)
                validCount++;
            else
                errorCount++;
        }

        previewListBox.BeginUpdate();

        try
        {
            previewListBox.DataSource = null;
            previewListBox.Items.Clear();

            foreach (var item in previewLines)
                previewListBox.Items.Add(item);
        }
        finally
        {
            previewListBox.EndUpdate();
        }

        previewListBox.Invalidate();

        summaryLabel.Text = $"Sẽ thêm {validCount} từ · bỏ qua {errorCount} dòng lỗi";
        importButton.Text = $"Thêm {validCount} từ";
        importButton.Enabled = validCount > 0;
    }



    private static PreviewLine ParseSingleLine(string raw, int lineNumber)
    {
        string[] parts = raw.Split('=', 2, StringSplitOptions.None);

        if (parts.Length < 2)
            return PreviewLine.Error($"Dòng {lineNumber}: thiếu dấu \"=\"");

        string word = parts[0].Trim();
        string meaning = parts[1].Trim();

        if (string.IsNullOrEmpty(word))
            return PreviewLine.Error($"Dòng {lineNumber}: thiếu từ");

        if (string.IsNullOrEmpty(meaning))
            return PreviewLine.Error($"Dòng {lineNumber}: thiếu nghĩa");

        if (word.Length > 100)
            return PreviewLine.Error($"Dòng {lineNumber}: từ vượt quá 100 ký tự");

        if (meaning.Length > 255)
            return PreviewLine.Error($"Dòng {lineNumber}: nghĩa vượt quá 255 ký tự");

        return PreviewLine.Valid(word, meaning);
    }

    private void importButton_Click(object? sender, EventArgs e)
    {
        var validLines = previewLines.Where(p => p.IsValid).ToList();
        if (validLines.Count == 0) return;

        int added = 0;
        try
        {
            foreach (var item in validLines)
            {
                if (FlashcardStore.Exists(item.Word, item.Meaning))
                {
                    continue;
                }

                FlashcardStore.Add(new Flashcard
                {
                    FolderId = folderId,
                    Word = item.Word,
                    Meaning = item.Meaning
                });
                added++;
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không lưu được dữ liệu. Kiểm tra SQL Server rồi thử lại.\n\n" + ex.Message,
                "Nhập nhiều từ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        AddedCount = added;
        DialogResult = DialogResult.OK;
    }

    private void previewListBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= previewLines.Count || e.Graphics is null) return;

        var item = previewLines[e.Index];

        using var bgBrush = new SolidBrush(StudyTheme.Surface);
        e.Graphics.FillRectangle(bgBrush, e.Bounds);

        using var dividerPen = new Pen(StudyTheme.Divider);
        e.Graphics.DrawLine(dividerPen, e.Bounds.Left + S(4), e.Bounds.Bottom - 1, e.Bounds.Right - S(4), e.Bounds.Bottom - 1);

        int badgeWidth = S(44);
        int leftX = e.Bounds.Left + S(6);
        var badgeRect = new Rectangle(leftX, e.Bounds.Top, badgeWidth, e.Bounds.Height);

        if (item.IsValid)
        {
            using var badgeFont = StudyTheme.CreateFont(9F, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, "Hợp lệ", badgeFont, badgeRect, StudyTheme.AccentText,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            using var wordFont = StudyTheme.CreateFont(9.5F, FontStyle.Bold);
            using var meanFont = StudyTheme.CreateFont(9.5F);
            int maxWordWidth = Math.Max(S(60), (e.Bounds.Width - badgeWidth - S(24)) / 2);
            int measuredWordWidth = TextRenderer.MeasureText(e.Graphics, item.Word, wordFont, new Size(maxWordWidth, e.Bounds.Height), TextFormatFlags.NoPadding).Width;
            int wordWidth = Math.Min(maxWordWidth, measuredWordWidth + S(8));

            int wordX = leftX + badgeWidth + S(4);
            var wordRect = new Rectangle(wordX, e.Bounds.Top, wordWidth, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, item.Word, wordFont, wordRect, StudyTheme.Ink,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            int meanX = wordX + wordWidth + S(6);
            int meanWidth = Math.Max(S(40), e.Bounds.Right - meanX - S(6));
            var meanRect = new Rectangle(meanX, e.Bounds.Top, meanWidth, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, item.Meaning, meanFont, meanRect, StudyTheme.Slate,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        else
        {
            using var badgeFont = StudyTheme.CreateFont(9F, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, "Lỗi", badgeFont, badgeRect, StudyTheme.Error,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            using var errFont = StudyTheme.CreateFont(9.5F);
            int msgX = leftX + badgeWidth + S(4);
            int msgWidth = Math.Max(S(60), e.Bounds.Right - msgX - S(6));
            var msgRect = new Rectangle(msgX, e.Bounds.Top, msgWidth, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, item.ErrorMessage, errFont, msgRect, StudyTheme.Error,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private sealed class PreviewLine
    {
        public bool IsValid { get; }
        public string Word { get; }
        public string Meaning { get; }
        public string ErrorMessage { get; }

        private PreviewLine(bool isValid, string word, string meaning, string errorMessage)
        {
            IsValid = isValid;
            Word = word;
            Meaning = meaning;
            ErrorMessage = errorMessage;
        }

        public static PreviewLine Valid(string word, string meaning) => new(true, word, meaning, "");
        public static PreviewLine Error(string errorMessage) => new(false, "", "", errorMessage);

        public override string ToString() => IsValid ? $"Hợp lệ  {Word} — {Meaning}" : $"Lỗi  {ErrorMessage}";
    }
}
