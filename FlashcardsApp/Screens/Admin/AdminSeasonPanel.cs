using System.Drawing.Drawing2D;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Tab Quản trị · Theo mùa. Màn trống từ #35, phần bên trong làm ở #43. Xem docs/04-gui.md.
public partial class AdminSeasonPanel : UserControl
{
    private bool isBinding;

    public AdminSeasonPanel()
    {
        InitializeComponent();
        seasonGrid.CellPainting += seasonGrid_CellPainting;
        seasonGrid.CellClick += seasonGrid_CellClick;
        folderComboBox.SelectedIndexChanged += folderComboBox_SelectedIndexChanged;
        startDatePicker.ValueChanged += (_, _) => HideError();
        endDatePicker.ValueChanged += (_, _) => HideError();
        saveButton.Click += saveButton_Click;
        clearButton.Click += clearButton_Click;
        Load += AdminSeasonPanel_Load;
    }

    private void AdminSeasonPanel_Load(object? sender, EventArgs e)
    {
        if (DesignMode) return;
        LoadSeasons();
    }

    private int S(float value) => (int)StudyTheme.Scale(this, value);

    // seasonGrid: Thư mục, Từ ngày, Đến ngày, Trạng thái (Sắp tới / Đang diễn ra / Đã hết)
    private void LoadSeasons()
    {
        // TODO (#43): các thư mục của Admin (FolderStore.GetMine()) có StartDate; Trạng thái tính bằng GetStatus
        LoadSeasons(null);
    }

    private void LoadSeasons(int? selectedFolderId)
    {
        List<Folder> myFolders;
        Dictionary<int, int> cardCounts;
        try
        {
            myFolders = FolderStore.GetMine().Where(f => !f.IsDefault).ToList();
            cardCounts = FlashcardStore.GetAll()
                .GroupBy(c => c.FolderId)
                .ToDictionary(g => g.Key, g => g.Count());
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không đọc được danh sách thư mục theo mùa. Hãy kiểm tra SQL Server rồi thử lại.\n\n" + ex.Message,
                "Theo mùa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        seasonGrid.Rows.Clear();
        foreach (var folder in myFolders)
        {
            if (!folder.StartDate.HasValue || !folder.EndDate.HasValue) continue;

            string status = GetStatus(folder.StartDate.Value, folder.EndDate.Value);
            int rowIndex = seasonGrid.Rows.Add(
                folder.Name,
                folder.StartDate.Value.ToString("dd/MM/yyyy"),
                folder.EndDate.Value.ToString("dd/MM/yyyy"),
                status);
            seasonGrid.Rows[rowIndex].Tag = folder;
        }

        isBinding = true;
        var options = myFolders
            .Select(f => new FolderOption(f, cardCounts.GetValueOrDefault(f.Id)))
            .ToList();
        folderComboBox.DataSource = null;
        folderComboBox.DataSource = options;

        if (options.Count > 0)
        {
            int targetIndex = selectedFolderId.HasValue
                ? options.FindIndex(o => o.Folder.Id == selectedFolderId.Value)
                : -1;
            folderComboBox.SelectedIndex = targetIndex;
        }
        isBinding = false;
        seasonGrid.ClearSelection();

        SyncPickersWithSelectedFolder();
    }

    // Nút Lưu
    private void SaveSeason(Folder folder, DateTime start, DateTime end)
    {
        // TODO (#43): end trước start thì báo "Ngày kết thúc phải bằng hoặc sau ngày bắt đầu." và không lưu;
        // còn lại FolderStore.SetSeason(folderId, start, end) rồi LoadSeasons(). Nút Bỏ ngày gọi FolderStore.ClearSeason(folderId)
        if (end.Date < start.Date)
        {
            errorLabel.Text = "Ngày kết thúc phải bằng hoặc sau ngày bắt đầu.";
            noteLabel.Visible = false;
            errorLabel.Visible = true;
            return;
        }

        if (folder.CourseId.HasValue && MessageBox.Show(this,
            $"Đặt lịch theo mùa cho “{folder.Name}” sẽ gỡ thư mục khỏi khóa học hiện tại. Bạn muốn tiếp tục?",
            "Lưu lịch theo mùa", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        HideError();

        try
        {
            FolderStore.SetSeason(folder.Id, start, end);
            LoadSeasons(folder.Id);
            noteLabel.Text = $"Đã lưu lịch cho “{folder.Name}”.";
        }
        catch (Exception ex) when (ex is SqlException or UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MessageBox.Show(this, "Không lưu được lịch theo mùa. Kiểm tra thư mục rồi thử lại.",
                "Theo mùa", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Tính cả ngày đầu và ngày cuối
    private static string GetStatus(DateTime start, DateTime end)
    {
        var today = DateTime.Today;
        if (today < start.Date) return "Sắp tới";
        if (today > end.Date) return "Đã hết";
        return "Đang diễn ra";
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (folderComboBox.SelectedItem is not FolderOption option) return;
        SaveSeason(option.Folder, startDatePicker.Value, endDatePicker.Value);
    }

    private void clearButton_Click(object? sender, EventArgs e)
    {
        if (folderComboBox.SelectedItem is not FolderOption option) return;

        if (MessageBox.Show(this, $"Gỡ lịch của “{option.Folder.Name}”? Thư mục sẽ ngừng hiện theo mùa.",
            "Gỡ lịch theo mùa", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        HideError();

        try
        {
            FolderStore.ClearSeason(option.Folder.Id);
            LoadSeasons(option.Folder.Id);
            noteLabel.Text = $"Đã gỡ lịch của “{option.Folder.Name}”.";
        }
        catch (Exception ex) when (ex is SqlException or UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MessageBox.Show(this, "Không bỏ được lịch theo mùa. Kiểm tra thư mục rồi thử lại.",
                "Theo mùa", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void seasonGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (seasonGrid.Rows[e.RowIndex].Tag is not Folder folder) return;

        if (folderComboBox.DataSource is List<FolderOption> options)
        {
            int idx = options.FindIndex(o => o.Folder.Id == folder.Id);
            if (idx >= 0)
            {
                folderComboBox.SelectedIndex = idx;
            }
        }
    }

    private void folderComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (isBinding) return;
        SyncPickersWithSelectedFolder();
    }

    private void SyncPickersWithSelectedFolder()
    {
        HideError();

        var option = folderComboBox.SelectedItem as FolderOption;
        saveButton.Enabled = startDatePicker.Enabled = endDatePicker.Enabled = option != null;
        clearButton.Enabled = option?.Folder.StartDate != null;
        if (option == null)
        {
            noteLabel.Text = folderComboBox.Items.Count > 0
                ? "Chọn thư mục hoặc chọn một dòng trong bảng để sửa lịch."
                : "Tạo thư mục trong Thư mục của tôi để đặt lịch.";
            return;
        }

        noteLabel.Text = option.Folder.CourseId.HasValue
            ? "Thư mục đang là một bài học. Lưu lịch sẽ chuyển thư mục sang Theo mùa."
            : "Lịch hiển thị bao gồm cả ngày bắt đầu và ngày kết thúc.";

        if (option.Folder.StartDate.HasValue &&
            option.Folder.EndDate.HasValue)
        {
            startDatePicker.Value = option.Folder.StartDate.Value.Date;
            endDatePicker.Value = option.Folder.EndDate.Value.Date;
        }
        else
        {
            startDatePicker.Value = DateTime.Today;
            endDatePicker.Value = DateTime.Today;
        }
    }

    private void HideError()
    {
        errorLabel.Visible = false;
        noteLabel.Visible = true;
        errorLabel.Text = "";
    }

    private void seasonGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Graphics is null) return;
        if (e.ColumnIndex != colStatus.Index || e.Value is null) return;

        e.PaintBackground(e.ClipBounds, true);
        string text = e.Value.ToString() ?? "";

        var (bg, fg) = text switch
        {
            "Đang diễn ra" => (StudyTheme.SoftTeal, StudyTheme.DarkTeal),
            "Sắp tới" => (StudyTheme.SoftBlue, StudyTheme.Blue),
            _ => (StudyTheme.Divider, StudyTheme.Muted)
        };

        using var font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        var textSize = TextRenderer.MeasureText(e.Graphics, text, font, Size.Empty, TextFormatFlags.NoPadding);
        int pillWidth = Math.Max(S(74), textSize.Width + S(20));
        int pillHeight = S(26);
        int pillX = e.CellBounds.X + S(12);
        int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2;
        var pillRect = new Rectangle(pillX, pillY, pillWidth, pillHeight);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(bg);
        using var path = StudyTheme.RoundedRectangle(pillRect, S(13));
        e.Graphics.FillPath(brush, path);

        TextRenderer.DrawText(e.Graphics, text, font, pillRect, fg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        e.Handled = true;
    }

    private sealed class FolderOption
    {
        public Folder Folder { get; }
        public int WordCount { get; }

        public FolderOption(Folder folder, int wordCount)
        {
            Folder = folder;
            WordCount = wordCount;
        }

        public override string ToString() => $"{Folder.Name} · {WordCount} từ";
    }
}
