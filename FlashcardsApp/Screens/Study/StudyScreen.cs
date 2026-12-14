using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public partial class StudyScreen : UserControl
{
    private const int RevealDurationMs = 150;
    private const uint GetClientAreaAnimation = 0x1042;
    private readonly Stopwatch revealTime = new();
    private readonly System.Windows.Forms.Timer revealTimer;
    private readonly List<Flashcard> cards = new();
    private List<Folder> folders = new();
    private Flashcard? currentCard;
    private bool answerVisible;
    private bool wordFitPending;
    private bool hasEnglishVoice;
    private object? speech;

    // Vòng học: mỗi vòng đủ các thẻ của thư mục, xáo lại khi hết vòng (#9)
    private int currentFolderId;       // 0 = tất cả
    private int index;                 // vị trí thẻ đang học trong vòng
    private int round;
    private int? lastCardId;           // thẻ vừa học, để thẻ đầu vòng mới không trùng
    private bool started;              // đã gọi StartFolder trước khi màn tải
    private bool loadingFolders;       // đang đổ ô chọn thư mục, bỏ qua SelectedIndexChanged

    // Phiên học này
    private int rememberedCount;
    private int mistakeCount;

    public StudyScreen() : this(0)
    {
    }

    public StudyScreen(int folderId)
    {
        InitializeComponent();
        currentFolderId = folderId;
        revealTimer = new System.Windows.Forms.Timer() { Interval = 15 };
        revealTimer.Tick += (_, _) => UpdateAnswerReveal();
        Load += StudyScreen_Load;
        wordLabel.SizeChanged += (_, _) => QueueWordFit();
        folderComboBox.SelectedIndexChanged += folderComboBox_SelectedIndexChanged;
    }

    private void StudyScreen_Load(object? sender, EventArgs e)
    {
        CheckEnglishVoice();
        LoadFolders();
        UpdateSession();
        if (!started)
        {
            StartFolder(currentFolderId);
        }
        QueueWordFit();
    }

    // Đổ "Tất cả" và các thư mục người đang đăng nhập được thấy vào folderComboBox
    private void LoadFolders()
    {
        try
        {
            folders = FolderStore.GetAll();
        }
        catch (SqlException ex)
        {
            folders = new List<Folder>();
            MessageBox.Show(this, "Không đọc được danh sách thư mục.\n\n" + ex.Message,
                "Học lật thẻ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        loadingFolders = true;
        folderComboBox.Items.Clear();
        folderComboBox.Items.Add("Tất cả");
        foreach (var folder in folders)
        {
            folderComboBox.Items.Add(folder.Name);
        }
        loadingFolders = false;

        SelectFolderInCombo(currentFolderId);
    }

    private void SelectFolderInCombo(int folderId)
    {
        int itemIndex = folderId == 0 ? 0 : folders.FindIndex(f => f.Id == folderId) + 1;
        if (itemIndex >= folderComboBox.Items.Count)
        {
            itemIndex = -1;
        }
        if (folderId != 0 && itemIndex == 0)
        {
            itemIndex = -1; // thư mục không có trong ô chọn (ví dụ bài còn khóa)
        }

        loadingFolders = true;
        folderComboBox.SelectedIndex = itemIndex;
        loadingFolders = false;
    }

    private void folderComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (loadingFolders || folderComboBox.SelectedIndex < 0) return;

        int folderId = folderComboBox.SelectedIndex == 0 ? 0 : folders[folderComboBox.SelectedIndex - 1].Id;
        if (folderId != currentFolderId)
        {
            StartFolder(folderId);
        }
    }

    private Flashcard? CurrentCard => currentCard;
    internal bool CanFlip => CurrentCard is not null && !answerVisible;
    internal bool FolderPickerOpen => folderComboBox.DroppedDown;

    private void ShowCard(Flashcard? card)
    {
        bool moveFocus = ratingLayout.ContainsFocus || answerPanel.ContainsFocus;
        currentCard = card;
        answerVisible = false;
        StopAnswerReveal();

        bool hasCard = card is not null;
        categoryLabel.Text = string.IsNullOrWhiteSpace(card?.Category) ? "TỪ VỰNG" : card.Category;
        categoryLabel.Visible = hasCard;
        wordLabel.Text = card?.Word ?? "Chưa có từ để học";
        pronunciationLabel.Text = card?.Pronunciation ?? "";
        pronunciationLabel.Visible = !string.IsNullOrWhiteSpace(pronunciationLabel.Text);
        pronunciationRow.Visible = hasCard;

        actionLayout.Visible = hasCard;
        if (hasCard && moveFocus)
        {
            flipButton.Focus();
        }
        answerPanel.Visible = false;
        ratingLayout.Visible = false;
        ratingPromptLabel.Text = "Hãy thêm từ vào thư mục để bắt đầu.";
        ratingPromptLabel.Visible = !hasCard;
        QueueWordFit();
    }

    // Lật thẻ đang học. MainWindow gọi hàm này khi người dùng nhấn Space.
    public void Flip()
    {
        if (CurrentCard is not Flashcard card || answerVisible) return;

        bool moveFocus = flipButton.Focused;
        answerVisible = true;
        RenderAnswer(card);
        if (SystemParametersInfo(GetClientAreaAnimation, 0, out bool animate, 0) && animate)
        {
            revealTime.Restart();
            UpdateAnswerReveal();
            revealTimer.Start();
        }
        answerPanel.Visible = true;
        ratingLayout.Visible = true;
        if (moveFocus)
        {
            againButton.Focus();
        }
        actionLayout.Visible = false;
    }

    private void RenderAnswer(Flashcard card)
    {
        using var meaningFont = StudyTheme.CreateFont(20F, FontStyle.Bold);
        using var exampleFont = StudyTheme.CreateFont(11F);
        using var detailFont = StudyTheme.CreateFont(10F);

        answerTextBox.Clear();
        AppendAnswerLine(card.Meaning, meaningFont, StudyTheme.DarkTeal);
        int exampleStart = answerTextBox.TextLength;
        AppendAnswerLine(card.Example, exampleFont, StudyTheme.Ink);
        int exampleEnd = answerTextBox.TextLength;
        AppendAnswerLine(card.ExampleTranslation, detailFont, StudyTheme.Slate);
        if (!string.IsNullOrWhiteSpace(card.MemoryNote))
        {
            AppendAnswerLine("Mẹo nhớ: " + card.MemoryNote, detailFont, StudyTheme.DarkGold);
        }

        answerTextBox.SelectAll();
        answerTextBox.SelectionAlignment = HorizontalAlignment.Center;

        if (!string.IsNullOrWhiteSpace(card.Word) && card.Word.Length <= exampleEnd - exampleStart)
        {
            int position = answerTextBox.Find(card.Word, exampleStart, exampleEnd,
                RichTextBoxFinds.WholeWord | RichTextBoxFinds.NoHighlight);
            while (position >= 0)
            {
                answerTextBox.Select(position, card.Word.Length);
                answerTextBox.SelectionBackColor = StudyTheme.SoftTeal;
                int next = position + card.Word.Length;
                position = next < exampleEnd
                    ? answerTextBox.Find(card.Word, next, exampleEnd,
                        RichTextBoxFinds.WholeWord | RichTextBoxFinds.NoHighlight)
                    : -1;
            }
        }

        answerTextBox.Select(0, 0);
        answerTextBox.ScrollToCaret();
    }

    private void AppendAnswerLine(string text, Font font, Color color)
    {
        if (string.IsNullOrWhiteSpace(text)) return;

        if (answerTextBox.TextLength > 0)
        {
            // Một dòng trống thật thấp để các dòng không dính nhau
            using var gapFont = StudyTheme.CreateFont(4F);
            answerTextBox.Select(answerTextBox.TextLength, 0);
            answerTextBox.SelectionFont = gapFont;
            answerTextBox.SelectedText = "\n";
        }

        answerTextBox.Select(answerTextBox.TextLength, 0);
        answerTextBox.SelectionBackColor = answerTextBox.BackColor;
        answerTextBox.SelectionFont = font;
        answerTextBox.SelectionColor = color;
        answerTextBox.SelectedText = text.Trim() + "\n";
    }

    private void UpdateAnswerReveal()
    {
        double progress = Math.Min(1, revealTime.Elapsed.TotalMilliseconds / RevealDurationMs);
        int offset = (int)Math.Round(StudyTheme.Scale(this, 8) * Math.Pow(1 - progress, 2));
        answerPanel.Padding = new Padding(0, offset, 0, 0);
        if (progress >= 1)
        {
            StopAnswerReveal();
        }
    }

    private void StopAnswerReveal()
    {
        revealTimer.Stop();
        revealTime.Reset();
        answerPanel.Padding = Padding.Empty;
    }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfo(uint action, uint param,
        [MarshalAs(UnmanagedType.Bool)] out bool value, uint flags);

    // Lưu đánh giá của thẻ đang học rồi sang thẻ tiếp; hết vòng thì xáo lại (#9).
    // rating: 1 Quên, 2 Khó, 3 Nhớ, 4 Dễ. Ai gọi: 4 nút đánh giá, phím 1–4 (MainWindow).
    public void Rate(int rating)
    {
        if (!answerVisible || rating is < 1 or > 4) return;
        if (CurrentCard is not Flashcard card) return;

        try
        {
            StudyStore.SaveResult(card.Id, rating, null);
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không lưu được kết quả học. Vui lòng thử lại.\n\n" + ex.Message,
                "Học lật thẻ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        card.LastRating = rating;
        if (rating >= 3) rememberedCount++;
        else mistakeCount++;
        UpdateSession();

        lastCardId = card.Id;
        index++;
        if (index >= cards.Count)
        {
            StartRound();
        }
        else
        {
            ShowCurrent();
        }

        (FindForm() as MainWindow)?.RefreshMistakeBadge();
    }

    // Lấy từ của thư mục (0 là tất cả) rồi bắt đầu vòng 1; thư mục trống thì báo.
    // Ai gọi: Load và khi đổi thư mục trong folderComboBox.
    public void StartFolder(int folderId)
    {
        started = true;
        currentFolderId = folderId;
        SelectFolderInCombo(folderId);

        List<Flashcard> loaded;
        try
        {
            loaded = folderId == 0 ? FlashcardStore.GetAll() : FlashcardStore.GetByFolder(folderId);
        }
        catch (SqlException ex)
        {
            loaded = new List<Flashcard>();
            MessageBox.Show(this, "Không đọc được từ vựng.\n\n" + ex.Message,
                "Học lật thẻ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        cards.Clear();
        cards.AddRange(loaded);
        round = 0;
        index = 0;
        lastCardId = null;

        if (cards.Count == 0)
        {
            ShowCard(null);
            UpdateProgress();
            return;
        }

        StartRound();
    }

    // Xáo danh sách, về thẻ đầu, tăng số vòng; thẻ đầu trùng thẻ vừa học thì đổi chỗ với thẻ thứ hai.
    private void StartRound()
    {
        round++;
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
        if (cards.Count > 1 && cards[0].Id == lastCardId)
        {
            (cards[0], cards[1]) = (cards[1], cards[0]);
        }

        index = 0;
        ShowCurrent();
    }

    private void ShowCurrent()
    {
        ShowCard(cards[index]);
        UpdateProgress();
    }

    // "Vòng 2 · 3/10" và thanh tiến độ
    private void UpdateProgress()
    {
        if (cards.Count == 0)
        {
            roundLabel.Text = "Chưa có thẻ";
            progressBar.Maximum = 1;
            progressBar.Value = 0;
            return;
        }

        roundLabel.Text = $"Vòng {round} · {index + 1}/{cards.Count}";
        progressBar.Maximum = cards.Count;
        progressBar.Value = index + 1;
    }

    // Kết quả từ lúc mở màn: Nhớ tốt (Nhớ/Dễ), Vào sổ lỗi (Quên/Khó)
    private void UpdateSession()
    {
        sessionLabel.Text = $"Nhớ tốt {rememberedCount} · Vào sổ lỗi {mistakeCount}";
    }

    // Màn cao thì thẻ dừng ở 640, để nút Lật thẻ không trôi xuống tận đáy
    private void contentLayout_Resize(object? sender, EventArgs e)
    {
        int available = contentLayout.ClientSize.Height - (int)StudyTheme.Scale(this, 22) - contentLayout.Padding.Bottom;
        int height = Math.Clamp(available, 0, (int)StudyTheme.Scale(this, 640));
        contentLayout.RowStyles[0].Height = height;
        PageLayout.CenterVertically(contentLayout, 22, height);
    }

    private void flipButton_Click(object? sender, EventArgs e) => Flip();

    private void ratingButton_Click(object? sender, EventArgs e)
    {
        if (sender is StudyButton button && int.TryParse(button.Tag?.ToString(), out var rating))
        {
            Rate(rating);
        }
    }

    private void finishButton_Click(object? sender, EventArgs e)
    {
        (FindForm() as MainWindow)?.ShowScreen(new OverviewScreen());
    }

    private void speakButton_Click(object? sender, EventArgs e)
    {
        if (CurrentCard is null) return;

        if (!hasEnglishVoice)
        {
            var result = MessageBox.Show(this,
                "Máy chưa có giọng đọc tiếng Anh. Mở cài đặt giọng đọc của Windows?",
                "Phát âm", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo("ms-settings:speech")
                {
                    UseShellExecute = true
                });
            }
            return;
        }

        var word = CurrentCard.Word;
        _ = Task.Run(() => Speak(word));
    }

    private void CheckEnglishVoice()
    {
        try
        {
            speech = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpVoice")
                ?? throw new InvalidOperationException());
            dynamic voice = speech ?? throw new InvalidOperationException();
            foreach (var item in voice.GetVoices())
            {
                if (((string)item.GetDescription()).Contains("English", StringComparison.OrdinalIgnoreCase))
                {
                    voice.Voice = item;
                    hasEnglishVoice = true;
                    break;
                }
            }
        }
        catch (Exception ex) when (IsSpeechError(ex))
        {
            hasEnglishVoice = false;
        }

        speakButton.ForeColor = hasEnglishVoice ? StudyTheme.AccentText : StudyTheme.Muted;
        speakToolTip.SetToolTip(speakButton, hasEnglishVoice
            ? "Phát âm từ đang học"
            : "Máy chưa có giọng đọc tiếng Anh");
    }

    private void Speak(string word)
    {
        try
        {
            dynamic voice = speech ?? throw new InvalidOperationException();
            voice.Speak(word, 3);
        }
        catch (Exception ex) when (IsSpeechError(ex))
        {
            if (!IsDisposed && IsHandleCreated)
            {
                BeginInvoke(() => MessageBox.Show(this,
                    "Không phát được âm thanh. Hãy kiểm tra giọng đọc tiếng Anh trong Windows.\n\n" + ex.Message,
                    "Phát âm", MessageBoxButtons.OK, MessageBoxIcon.Information));
            }
        }
    }

    private static bool IsSpeechError(Exception ex)
    {
        return ex is COMException or InvalidOperationException
            or System.Reflection.TargetInvocationException
            or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException;
    }

    private void QueueWordFit()
    {
        if (!IsHandleCreated || wordFitPending) return;

        // Đổi Font trong SizeChanged có thể làm WinForms bố trí lại nhãn khi bảng vẫn đang tính kích thước.
        wordFitPending = true;
        BeginInvoke(() =>
        {
            if (!IsDisposed) FitWordLabel();
            wordFitPending = false;
        });
    }

    private void FitWordLabel()
    {
        if (wordLabel.Width < 50 || wordLabel.Height < 20) return;

        var size = 36F;
        int width = wordLabel.Width - 12;
        const TextFormatFlags flags = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;
        using var graphics = wordLabel.CreateGraphics();
        Font font;
        while (true)
        {
            font = StudyTheme.CreateFont(size, FontStyle.Bold);
            var needed = TextRenderer.MeasureText(graphics, wordLabel.Text, font,
                new Size(width, int.MaxValue), flags);
            if (size <= 14 || (needed.Width <= width && needed.Height <= wordLabel.Height - 4)) break;
            font.Dispose();
            size--;
        }

        if (Math.Abs(wordLabel.Font.Size - font.Size) < .1f)
        {
            font.Dispose();
            return;
        }

        var previous = wordLabel.Font;
        wordLabel.Font = font;
        previous.Dispose();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            revealTimer?.Dispose();
            components?.Dispose();
            if (speech is not null && Marshal.IsComObject(speech))
            {
                Marshal.FinalReleaseComObject(speech);
            }
        }
        base.Dispose(disposing);
    }
}
