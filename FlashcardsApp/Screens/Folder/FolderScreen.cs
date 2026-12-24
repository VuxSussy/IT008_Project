using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace FlashcardsApp;

// Màn Thư mục và từ vựng (#6). Xem docs/04-gui.md mục 2.
// Các nút thêm, sửa, xóa thư mục và từ là việc của #11 (cần các hàm của #7).
public partial class FolderScreen : UserControl
{
    private const TextFormatFlags FolderTextFlags = TextFormatFlags.SingleLine
        | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;

    private List<Folder> folders = new();
    private Dictionary<int, int> cardCounts = new();   // số từ của mỗi thư mục, theo Id thư mục
    private List<Flashcard> allCardsInFolder = new();
    private Folder? selectedFolder;
    private Dictionary<int, string> courseTitles = new();
    public event Action<bool>? OverlayRequested; // Sự kiện để làm mờ main screen

    public FolderScreen() : this(null) { }

    internal FolderScreen(int? folderId)
    {
        InitializeComponent();

        this.folderListBox.DrawItem += folderListBox_DrawItem;
        this.folderListBox.HandleCreated += (_, _) => UpdateFolderItemHeight();
        this.folderListBox.DpiChangedAfterParent += (_, _) => UpdateFolderItemHeight();
        this.folderListBox.SelectedIndexChanged += folderListBox_SelectedIndexChanged;
        this.folderListBox.MouseWheel += (_, _) => BeginInvoke(UpdateFolderActionButtons);

        this.searchTextBox.TextChanged += searchTextBox_TextChanged;
        this.wordGrid.CellContentClick += wordGrid_CellContentClick;
        this.wordGrid.CellPainting += wordGrid_CellPainting;

        this.addWordButton.Click += addWordButton_Click;
        this.newFolderButton.Click += newFolderButton_Click;
        this.renameFolderButton.Click += renameFolderButton_Click;
        this.deleteFolderButton.Click += deleteFolderButton_Click;
        this.studyFolderButton.Click += studyFolderButton_Click;
        this.importButton.Click += importButton_Click;
        this.leftPanel.Resize += (_, _) => UpdateFolderLayout();

        if (!DesignMode) LoadFolders(folderId);
    }

    internal int? SelectedFolderId => selectedFolder?.Id;

    public void LoadFolders()
    {
        LoadFolders(null);
    }

    private void LoadFolders(int? selectFolderId)
    {
        try
        {
            folders = FolderStore.GetMine();
            if (Session.CurrentUser?.IsAdmin == true)
            {
                try
                {
                    courseTitles = CourseStore.GetAll().ToDictionary(c => c.Id, c => c.Title);
                }
                catch
                {
                    courseTitles = new Dictionary<int, string>();
                }
            }
            UpdateAllFolderCardCounts();
        }
        catch (SqlException ex)
        {
            ShowLoadError(ex);
            folders = new List<Folder>();
        }

        folderListBox.DataSource = null;
        folderListBox.DataSource = folders;

        if (folders.Count > 0)
        {
            int targetIndex = selectFolderId.HasValue
                ? folders.FindIndex(f => f.Id == selectFolderId.Value)
                : 0;

            folderListBox.SelectedIndex = targetIndex >= 0 ? targetIndex : 0;
        }

        UpdateFolderLayout();
    }

    // Đổi số đo trên màn 100% sang màn đang dùng, để phần tự vẽ không bị nhỏ trên màn nét
    private int S(float value) => (int)StudyTheme.Scale(this, value);

    private void ShowLoadError(SqlException ex)
    {
        MessageBox.Show(this, "Không đọc được dữ liệu. Hãy tắt app, mở lại rồi thử lần nữa.\n\n" + ex.Message,
            "Thư mục", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void UpdateFolderItemHeight()
    {
        using var graphics = folderListBox.CreateGraphics();
        using var titleFont = new Font(folderListBox.Font, FontStyle.Bold);
        using var subtitleFont = new Font(folderListBox.Font.FontFamily, 8F);
        int titleHeight = TextRenderer.MeasureText(graphics, "Ag", titleFont, Size.Empty, FolderTextFlags).Height;
        int subtitleHeight = TextRenderer.MeasureText(graphics, "Ag", subtitleFont, Size.Empty, FolderTextFlags).Height;
        folderListBox.ItemHeight = Math.Min(255, titleHeight + subtitleHeight + S(20));
        UpdateFolderLayout();
    }

    private void UpdateFolderLayout()
    {
        int itemHeight = folderListBox.ItemHeight;
        int maxBottom = noteLabel.Top - S(16) - newFolderButton.Height - S(12);
        int availableHeight = Math.Max(itemHeight, maxBottom - folderListBox.Top);

        // Chỉ hiện các hàng trọn vẹn để dòng phụ không bị cắt ở đáy danh sách.
        int visibleRows = Math.Min(folders.Count, availableHeight / itemHeight);
        folderListBox.Height = visibleRows * itemHeight;
        newFolderButton.Top = folderListBox.Bottom + S(12);
        UpdateFolderActionButtons();
    }

    // Đếm số từ của mọi thư mục bằng một lần đọc, thay vì gọi GetByFolder cho từng thư mục
    private void UpdateAllFolderCardCounts()
    {
        cardCounts = FlashcardStore.GetAll()
            .GroupBy(c => c.FolderId)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    private void folderListBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        selectedFolder = folderListBox.SelectedItem as Folder;
        if (selectedFolder is null) return;

        folderTitleLabel.Text = selectedFolder.Name;
        UpdateFolderActionButtons();
        LoadWords(selectedFolder.Id);
    }

    private void UpdateFolderActionButtons()
    {
        if (folderListBox.SelectedIndex < 0)
        {
            renameFolderButton.Visible = false;
            deleteFolderButton.Visible = false;
            return;
        }

        var selected = folderListBox.SelectedItem as Folder;
        if (selected == null || selected.IsDefault) // Chưa phân loại không có nút sửa/xóa
        {
            renameFolderButton.Visible = false;
            deleteFolderButton.Visible = false;
            return;
        }

        var rect = folderListBox.GetItemRectangle(folderListBox.SelectedIndex);
        if (!folderListBox.ClientRectangle.Contains(rect.Location) || rect.Bottom > folderListBox.ClientSize.Height)
        {
            renameFolderButton.Visible = false;
            deleteFolderButton.Visible = false;
            return;
        }

        int btnY = folderListBox.Top + rect.Top + (rect.Height - deleteFolderButton.Height) / 2;
        int rightMargin = folderListBox.Left + folderListBox.ClientSize.Width - S(36); // Trước vị trí số lượng từ

        deleteFolderButton.Location = new Point(rightMargin - S(22), btnY);
        renameFolderButton.Location = new Point(rightMargin - S(46), btnY);

        renameFolderButton.Visible = true;
        deleteFolderButton.Visible = true;
        renameFolderButton.BringToFront();
        deleteFolderButton.BringToFront();
    }

    private void folderListBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= folders.Count || e.Graphics is null) return;

        var item = folders[e.Index];
        bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

        // Vẽ nền tổng thể của vùng item
        using var canvasBrush = new SolidBrush(StudyTheme.Canvas);
        e.Graphics.FillRectangle(canvasBrush, e.Bounds);

        var cardBounds = new Rectangle(S(2), e.Bounds.Y + S(4),
            folderListBox.ClientSize.Width - S(4), e.Bounds.Height - S(8));
        if (cardBounds.Width <= S(85) || cardBounds.Height <= 0) return;

        if (isSelected)
        {
            var oldSmoothingMode = e.Graphics.SmoothingMode;
            var oldPixelOffsetMode = e.Graphics.PixelOffsetMode;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            using var whiteBrush = new SolidBrush(StudyTheme.Surface);
            using var tealPen = new Pen(StudyTheme.Teal, S(1.5f));
            using var path = StudyTheme.RoundedRectangle(cardBounds, S(8));

            e.Graphics.FillPath(whiteBrush, path);
            e.Graphics.DrawPath(tealPen, path);

            e.Graphics.SmoothingMode = oldSmoothingMode;
            e.Graphics.PixelOffsetMode = oldPixelOffsetMode;
        }

        using var font = new Font(folderListBox.Font, isSelected ? FontStyle.Bold : FontStyle.Regular);
        Color textColor = isSelected ? StudyTheme.Ink : StudyTheme.Slate;

        string? subtitle = null;
        if (Session.CurrentUser?.IsAdmin == true)
        {
            if (item.CourseId.HasValue)
            {
                string courseTitle = courseTitles.GetValueOrDefault(item.CourseId.Value, "Du lịch");
                subtitle = $"Khóa {courseTitle} · bài {item.LessonOrder}";
            }
            else if (item.StartDate.HasValue && item.EndDate.HasValue)
            {
                subtitle = $"Theo mùa {item.StartDate.Value:dd/MM} đến {item.EndDate.Value:dd/MM}";
            }
        }

        var textRect = new Rectangle(cardBounds.Left + S(12), cardBounds.Top, cardBounds.Width - S(85), cardBounds.Height);
        if (item.IsDefault)
        {
            int iconSize = S(16);
            var iconBounds = new Rectangle(textRect.Left, cardBounds.Top + (cardBounds.Height - iconSize) / 2, iconSize, iconSize);
            Icons.Draw(e.Graphics, "lock", iconBounds, textColor);
            textRect.X += S(22);
            textRect.Width = Math.Max(0, textRect.Width - S(22));
        }

        if (string.IsNullOrEmpty(subtitle))
        {
            TextRenderer.DrawText(e.Graphics, item.Name, font, textRect, textColor,
                FolderTextFlags | TextFormatFlags.VerticalCenter);
        }
        else
        {
            using var subFont = new Font(folderListBox.Font.FontFamily, 8F);
            int titleHeight = TextRenderer.MeasureText(e.Graphics, "Ag", font, Size.Empty, FolderTextFlags).Height;
            int subtitleHeight = TextRenderer.MeasureText(e.Graphics, "Ag", subFont, Size.Empty, FolderTextFlags).Height;
            int gap = S(2);
            int top = textRect.Top + Math.Max(0, (textRect.Height - titleHeight - subtitleHeight - gap) / 2);

            var titleRect = new Rectangle(textRect.Left, top, textRect.Width, titleHeight);
            var subtitleRect = new Rectangle(textRect.Left, titleRect.Bottom + gap, textRect.Width, subtitleHeight);
            TextRenderer.DrawText(e.Graphics, item.Name, font, titleRect, textColor, FolderTextFlags);
            TextRenderer.DrawText(e.Graphics, subtitle, subFont, subtitleRect,
                isSelected ? StudyTheme.AccentText : StudyTheme.Muted, FolderTextFlags);
        }

        // Số lượng từ ở mép phải
        using var countFont = new Font("Segoe UI", 9.5F, isSelected ? FontStyle.Bold : FontStyle.Regular);
        Color countColor = isSelected ? StudyTheme.Teal : StudyTheme.Muted;
        var countRect = new Rectangle(cardBounds.Right - S(40), cardBounds.Top, S(32), cardBounds.Height);
        TextRenderer.DrawText(e.Graphics, cardCounts.GetValueOrDefault(item.Id).ToString(), countFont, countRect, countColor,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
    }

    private void LoadWords(int folderId)
    {
        try
        {
            allCardsInFolder = FlashcardStore.GetByFolder(folderId);
        }
        catch (SqlException ex)
        {
            ShowLoadError(ex);
            allCardsInFolder = new List<Flashcard>();
        }

        UpdateStatistics();
        FilterAndBindGrid();
    }

    private void FilterAndBindGrid()
    {
        var keyword = searchTextBox.Text.Trim().ToLowerInvariant();
        var filtered = allCardsInFolder.Where(c =>
            string.IsNullOrEmpty(keyword) ||
            c.Word.ToLowerInvariant().Contains(keyword) ||
            c.Meaning.ToLowerInvariant().Contains(keyword)
        ).ToList();

        wordGrid.Rows.Clear();
        foreach (var c in filtered)
        {
            string ratingText = c.LastRating switch
            {
                1 => "Quên",
                2 => "Khó",
                3 => "Nhớ",
                4 => "Dễ",
                _ => "Chưa học"
            };

            int rowIndex = wordGrid.Rows.Add(c.Word, c.Meaning, c.Pronunciation, ratingText);
            wordGrid.Rows[rowIndex].Tag = c;
        }

        countLabel.Text = $"Hiện {filtered.Count} / {allCardsInFolder.Count} từ";
    }

    private void wordGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Graphics is null) return;

        if (e.ColumnIndex == coledit.Index || e.ColumnIndex == coldelete.Index)
        {
            bool deleting = e.ColumnIndex == coldelete.Index;
            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            int iconSize = S(16);
            var iconBounds = new Rectangle(
                e.CellBounds.Left + (e.CellBounds.Width - iconSize) / 2,
                e.CellBounds.Top + (e.CellBounds.Height - iconSize) / 2, iconSize, iconSize);
            Icons.Draw(e.Graphics, deleting ? "trash" : "edit", iconBounds, deleting ? StudyTheme.Error : StudyTheme.Slate);
            e.Handled = true;
            return;
        }

        // Vẽ cột Mức nhớ dạng Pill badge bo góc
        if (e.ColumnIndex == colRating.Index && e.Value != null)
        {
            e.PaintBackground(e.ClipBounds, true);
            string text = e.Value.ToString() ?? "";

            // Màu lấy trong StudyTheme (docs/02 quy tắc 8). Quên, Khó là từ đang nằm trong sổ lỗi nên dùng màu cam, vàng
            var (bg, fg) = text switch
            {
                "Quên" => (StudyTheme.SoftWarning, StudyTheme.Warning),
                "Khó" => (StudyTheme.SoftGold, StudyTheme.Gold),
                "Nhớ" => (StudyTheme.SoftTeal, StudyTheme.DarkTeal),
                "Dễ" => (StudyTheme.Teal, Color.White),
                _ => (StudyTheme.Divider, StudyTheme.Slate)          // Chưa học
            };

            int pillWidth = S(68);
            int pillHeight = S(24);
            int pillX = e.CellBounds.X + (e.CellBounds.Width - pillWidth) / 2;
            int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2;
            var pillRect = new Rectangle(pillX, pillY, pillWidth, pillHeight);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(bg);
            using var path = StudyTheme.RoundedRectangle(pillRect, S(12));
            e.Graphics.FillPath(brush, path);

            using var font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, text, font, pillRect, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            e.Handled = true;
        }
    }

    private void searchTextBox_TextChanged(object? sender, EventArgs e)
    {
        FilterAndBindGrid();
    }

    private void UpdateStatistics()
    {
        int total = allCardsInFolder.Count;
        int learned = allCardsInFolder.Count(c => c.LastRating >= 3);
        int mistakes = allCardsInFolder.Count(c => c.LastRating is 1 or 2);

        folderInfoLabel.Text = $"{total} từ · đã nhớ {learned} · đang trong sổ lỗi {mistakes}";
    }

    private void addWordButton_Click(object? sender, EventArgs e)
    {
        // TODO (#11): mở AddCardDialog, bấm Lưu thì FlashcardStore.Add(dialog.Card) vào thư mục đang chọn,
        // rồi UpdateAllFolderCardCounts(), folderListBox.Invalidate(), LoadCardsForFolder(selectedFolder.Id) 
        if (selectedFolder is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một thư mục trước khi thêm từ vựng.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        OverlayRequested?.Invoke(true);

        try
        {
            using var dialog = new AddCardDialog(allCardsInFolder, null, selectedFolder.Id);
            dialog.StartPosition = FormStartPosition.CenterParent;
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Card != null)
            {
                dialog.Card.FolderId = dialog.Card.FolderId > 0 ? dialog.Card.FolderId : selectedFolder.Id;
                FlashcardStore.Add(dialog.Card);
                UpdateAllFolderCardCounts();
                folderListBox.Invalidate();
                LoadWords(selectedFolder.Id);
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không thêm được từ vựng. Vui lòng thử lại.\n\n" + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            OverlayRequested?.Invoke(false);
        }
    }


    private void wordGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (wordGrid.Rows[e.RowIndex].Tag is not Flashcard card) return;

        if (e.ColumnIndex == coledit.Index)
        {
            // TODO (#11): mở AddCardDialog ở chế độ Sửa với card, bấm Lưu thì FlashcardStore.Update rồi tải lại bảng
            try
            {
                using var dialog = new AddCardDialog(allCardsInFolder, card);
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Card != null)
                {
                    FlashcardStore.Update(dialog.Card);
                    if (selectedFolder != null)
                    {
                        LoadWords(selectedFolder.Id);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Không cập nhật được từ vựng. Vui lòng thử lại.\n\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else if (e.ColumnIndex == coldelete.Index)
        {
            // TODO (#11): hỏi "Bạn có chắc muốn xóa từ này?", Yes thì FlashcardStore.Delete(card.Id) rồi tải lại
            var confirm = MessageBox.Show(this,
                $"Bạn có chắc muốn xóa từ \"{card.Word}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                FlashcardStore.Delete(card.Id);
                UpdateAllFolderCardCounts();
                folderListBox.Invalidate();
                if (selectedFolder != null)
                {
                    LoadWords(selectedFolder.Id);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Không xóa được từ vựng. Vui lòng thử lại.\n\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void newFolderButton_Click(object? sender, EventArgs e)
    {
        // TODO (#11): hỏi tên, kiểm tra FolderStore.NameExists, gọi FolderStore.Add rồi LoadFolders()
        string? name = PromptFolderName("Nhập tên thư mục mới:", "Thư mục mới");
        if (name is null) return;

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show(this, "Tên thư mục không được để trống.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (FolderStore.NameExists(name))
            {
                MessageBox.Show(this, "Thư mục này đã tồn tại. Vui lòng đặt tên khác.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FolderStore.Add(name);
            LoadFolders();

            int newIndex = folders.FindIndex(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (newIndex >= 0)
            {
                folderListBox.SelectedIndex = newIndex;
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không tạo được thư mục. Vui lòng thử lại.\n\n" + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void renameFolderButton_Click(object? sender, EventArgs e)
    {
        if (selectedFolder is null || selectedFolder.IsDefault) return;
        // TODO (#11): hỏi tên mới, kiểm tra FolderStore.NameExists, gọi FolderStore.Rename rồi LoadFolders()
        string? newName = PromptFolderName("Nhập tên mới cho thư mục:", "Đổi tên thư mục", selectedFolder.Name);
        if (newName is null) return;

        if (string.IsNullOrWhiteSpace(newName))
        {
            MessageBox.Show(this, "Tên thư mục không được để trống.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.Equals(newName, selectedFolder.Name, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            if (FolderStore.NameExists(newName))
            {
                MessageBox.Show(this, "Thư mục này đã tồn tại. Vui lòng đặt tên khác.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int folderId = selectedFolder.Id;
            FolderStore.Rename(folderId, newName);
            LoadFolders(folderId);
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không đổi tên được thư mục. Vui lòng thử lại.\n\n" + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void deleteFolderButton_Click(object? sender, EventArgs e)
    {
        if (selectedFolder is null || selectedFolder.IsDefault) return;
        // TODO (#11): hỏi lại (từ trong thư mục sẽ về "Chưa phân loại"), gọi FolderStore.Delete rồi LoadFolders()
        var confirm = MessageBox.Show(this,
            $"Bạn có chắc muốn xóa thư mục \"{selectedFolder.Name}\"?\nCác từ trong thư mục này sẽ được chuyển về \"Chưa phân loại\".",
            "Xác nhận xóa thư mục",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            FolderStore.Delete(selectedFolder.Id);
            LoadFolders();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không xóa được thư mục. Vui lòng thử lại.\n\n" + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string? PromptFolderName(string promptText, string title, string defaultValue = "")
    {
        using var prompt = new Form
        {
            Text = title,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new Size(S(360), S(150)),
            BackColor = Color.White,
            Font = new Font("Segoe UI", 10F)
        };

        var label = new Label
        {
            Text = promptText,
            Location = new Point(S(20), S(16)),
            AutoSize = true,
            ForeColor = StudyTheme.Ink
        };

        var textBox = new TextBox
        {
            Text = defaultValue,
            Location = new Point(S(20), S(44)),
            Width = S(320)
        };
        textBox.SelectAll();

        var okButton = new Button
        {
            Text = "Lưu",
            DialogResult = DialogResult.OK,
            Location = new Point(S(140), S(90)),
            Size = new Size(S(95), S(36)),
            BackColor = StudyTheme.Teal,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        okButton.FlatAppearance.BorderSize = 0;

        var cancelButton = new Button
        {
            Text = "Hủy",
            DialogResult = DialogResult.Cancel,
            Location = new Point(S(245), S(90)),
            Size = new Size(S(95), S(36)),
            BackColor = StudyTheme.Canvas,
            ForeColor = StudyTheme.Slate,
            FlatStyle = FlatStyle.Flat
        };
        cancelButton.FlatAppearance.BorderColor = StudyTheme.Line;

        prompt.Controls.AddRange(new Control[] { label, textBox, okButton, cancelButton });
        prompt.AcceptButton = okButton;
        prompt.CancelButton = cancelButton;

        return prompt.ShowDialog(this) == DialogResult.OK ? textBox.Text.Trim() : null;
    }

    private void studyFolderButton_Click(object? sender, EventArgs e)
    {
        if (selectedFolder is null || allCardsInFolder.Count == 0)
        {
            MessageBox.Show("Thư mục này chưa có từ vựng để học. Hãy thêm từ trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        (FindForm() as MainWindow)?.ShowScreen(new StudyScreen(selectedFolder.Id));
    }

    private void importButton_Click(object? sender, EventArgs e)
    {
        if (selectedFolder is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một thư mục trước khi nhập từ vựng.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new ImportWordsDialog(selectedFolder.Id);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                UpdateAllFolderCardCounts();
                folderListBox.Invalidate();
                LoadWords(selectedFolder.Id);
            }
            catch (SqlException ex)
            {
                ShowLoadError(ex);
            }
        }
    }

}

