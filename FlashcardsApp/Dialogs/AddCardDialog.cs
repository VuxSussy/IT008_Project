namespace FlashcardsApp;

// Hộp thoại thêm hoặc sửa một từ. Giao diện kéo thả trong Designer (nhấp đúp AddCardDialog.cs để mở).
// Cách dùng (docs/02-quy-uoc-code.md mục 3):
//     using var dialog = new AddCardDialog(cards); // hoặc new AddCardDialog(cards, cardToEdit);
//     if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Card != null) { ... lưu dialog.Card ... }
// Trong Designer đã đặt sẵn: phím Enter = nút Thêm thẻ/Lưu (AcceptButton), phím Esc = nút Hủy (CancelButton).
public partial class AddCardDialog : Form
{
    // Các từ đã có, để báo khi thêm trùng
    private readonly IReadOnlyList<Flashcard> existingCards;

    // Thẻ đang sửa (null nếu là thêm mới)
    private readonly Flashcard? editingCard;

    // Từ người dùng vừa nhập. Chỉ có giá trị khi hộp thoại đóng bằng nút Thêm thẻ/Lưu.
    public Flashcard? Card { get; private set; }

    public AddCardDialog(IReadOnlyList<Flashcard> existingCards)
        : this(existingCards, null, null)
    {
    }

    public AddCardDialog(IReadOnlyList<Flashcard> existingCards, Flashcard? cardToEdit)
        : this(existingCards, cardToEdit, cardToEdit?.FolderId)
    {
    }

    public AddCardDialog(IReadOnlyList<Flashcard> existingCards, Flashcard? cardToEdit, int? folderId)
    {
        InitializeComponent();
        StudyTheme.Observe(this);
        this.existingCards = existingCards;
        this.editingCard = cardToEdit;

        try
        {
            var myFolders = FolderStore.GetMine();
            folderComboBox.DisplayMember = "Name";
            folderComboBox.ValueMember = "Id";
            folderComboBox.DataSource = myFolders;

            int targetFolderId = folderId ?? cardToEdit?.FolderId ?? 0;
            if (targetFolderId > 0)
            {
                int index = myFolders.FindIndex(f => f.Id == targetFolderId);
                if (index >= 0) folderComboBox.SelectedIndex = index;
            }
            else if (myFolders.Count > 0)
            {
                folderComboBox.SelectedIndex = 0;
            }
        }
        catch
        {
        }

        folderComboBox.SelectedIndexChanged += (_, _) =>
        {
            if (editingCard == null && folderComboBox.SelectedItem is Folder f)
            {
                Text = $"Thêm từ vào \"{f.Name}\"";
            }
        };

        if (cardToEdit != null)
        {
            Text = "Sửa từ";
            saveButton.Text = "Lưu";
            wordTextBox.Text = cardToEdit.Word;
            meaningTextBox.Text = cardToEdit.Meaning;
            pronunciationTextBox.Text = cardToEdit.Pronunciation;
            exampleTextBox.Text = cardToEdit.Example;
            translationTextBox.Text = cardToEdit.ExampleTranslation;
            memoryNoteTextBox.Text = cardToEdit.MemoryNote;
        }
        else if (folderComboBox.SelectedItem is Folder curFolder)
        {
            Text = $"Thêm từ vào \"{curFolder.Name}\"";
        }
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        var word = wordTextBox.Text.Trim();
        var meaning = meaningTextBox.Text.Trim();

        // Kiểm tra 1: phải có từ và nghĩa
        if (word == "" || meaning == "")
        {
            errorLabel.Text = "Vui lòng nhập từ tiếng Anh và nghĩa tiếng Việt.";
            if (word == "")
                wordTextBox.Focus();
            else
                meaningTextBox.Focus();
            return;
        }

        bool isCurrentCard = editingCard != null &&
            string.Equals(editingCard.Word, word, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(editingCard.Meaning, meaning, StringComparison.OrdinalIgnoreCase);

        if (!isCurrentCard)
        {
            try
            {
                if (FlashcardStore.Exists(word, meaning))
                {
                    errorLabel.Text = "Từ này đã có trong danh sách";
                    wordTextBox.Focus();
                    return;
                }
            }
            catch
            {
            }
        }

        // Kiểm tra 2: từ chưa có trong bộ thẻ (không phân biệt hoa thường, bỏ qua chính thẻ đang sửa)
        var isDuplicate = existingCards.Any(card =>
            (editingCard == null || card.Id != editingCard.Id) &&
            string.Equals(card.Word, word, StringComparison.OrdinalIgnoreCase));

        if (isDuplicate)
        {
            errorLabel.Text = "Từ này đã có trong bộ thẻ.";
            wordTextBox.Focus();
            return;
        }

        int selectedFolderId = folderComboBox.SelectedValue is int fId ? fId :
            (folderComboBox.SelectedItem as Folder)?.Id ?? (editingCard?.FolderId ?? 0);

        if (editingCard != null)
        {
            editingCard.FolderId = selectedFolderId > 0 ? selectedFolderId : editingCard.FolderId;
            editingCard.Word = word;
            editingCard.Meaning = meaning;
            editingCard.Pronunciation = pronunciationTextBox.Text.Trim();
            editingCard.Example = exampleTextBox.Text.Trim();
            editingCard.ExampleTranslation = translationTextBox.Text.Trim();
            editingCard.MemoryNote = memoryNoteTextBox.Text.Trim();
            Card = editingCard;
        }
        else
        {
            Card = new Flashcard
            {
                FolderId = selectedFolderId,
                Word = word,
                Meaning = meaning,
                Pronunciation = pronunciationTextBox.Text.Trim(),
                Example = exampleTextBox.Text.Trim(),
                ExampleTranslation = translationTextBox.Text.Trim(),
                MemoryNote = memoryNoteTextBox.Text.Trim()
            };
        }

        // Đặt DialogResult thì hộp thoại tự đóng, ShowDialog() trả về OK
        DialogResult = DialogResult.OK;
    }
}
