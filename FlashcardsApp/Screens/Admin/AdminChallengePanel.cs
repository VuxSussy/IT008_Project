using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public partial class AdminChallengePanel : UserControl
{
    private const int ScheduleDays = 14;
    private Dictionary<int, int> counts = [];

    internal bool HasUnsavedChanges { get; private set; }

    public AdminChallengePanel()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || Session.CurrentUser?.IsAdmin != true) return;
        try
        {
            LoadSchedule();
        }
        catch (SqlException)
        {
            statusLabel.Text = "Chưa tải được lịch. Hãy mở lại tab Thử thách.";
        }
    }

    private void LoadSchedule()
    {
        var today = DateTime.Today;
        var schedule = ChallengeStore.GetSchedule(today, ScheduleDays);
        var choices = FolderStore.GetMine();
        choices.Insert(0, new Folder { Name = "Tự chọn" });
        counts = FlashcardStore.GetAll().GroupBy(c => c.FolderId).ToDictionary(g => g.Key, g => g.Count());
        var ranking = ChallengeStore.GetRanking(today);
        todayInfoLabel.Text = $"Hôm nay {ranking.Count} người đã làm, cao nhất {ranking.FirstOrDefault()?.Score ?? 0}/10";

        scheduleGrid.Columns.Clear();
        scheduleGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ngày", ReadOnly = true });
        scheduleGrid.Columns.Add(new DataGridViewComboBoxColumn
        {
            HeaderText = "Thư mục", DataSource = choices, DisplayMember = nameof(Folder.Name),
            ValueMember = nameof(Folder.Id), FillWeight = 180
        });
        scheduleGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số từ", ReadOnly = true });
        foreach (var day in schedule)
        {
            int id = day.FolderId ?? 0;
            if (!choices.Any(f => f.Id == id))
            {
                statusLabel.Text = "Lịch có thư mục của quản trị viên khác. Không thể ghi đè.";
                return;
            }
            int row = scheduleGrid.Rows.Add(day.Date.ToString("dd/MM/yyyy"), id, CountText(id));
            scheduleGrid.Rows[row].Tag = day.Date;
        }
        scheduleGrid.Rows[0].DefaultCellStyle.BackColor = StudyTheme.SoftTeal;
        scheduleGrid.ClearSelection();
        scheduleGrid.CurrentCellDirtyStateChanged += CommitChoice;
        scheduleGrid.CellValueChanged += UpdateCount;
        saveButton.Enabled = false;
        statusLabel.Text = "Chọn Tự chọn để app lấy từ các bài học và thư mục theo mùa đang diễn ra.";
    }

    private string CountText(int id)
    {
        if (id == 0) return "—";
        int count = counts.GetValueOrDefault(id);
        return count < ChallengeStore.MinimumWordCount ? $"{count} · Chưa đủ (cần {ChallengeStore.MinimumWordCount})" : count.ToString();
    }

    private void CommitChoice(object? sender, EventArgs e)
    {
        if (scheduleGrid.IsCurrentCellDirty) scheduleGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void UpdateCount(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != 1) return;
        var cells = scheduleGrid.Rows[e.RowIndex].Cells;
        cells[2].Value = CountText((int)cells[1].Value!);
        HasUnsavedChanges = true;
        saveButton.Enabled = true;
        statusLabel.Text = "Có thay đổi chưa lưu. Bấm Lưu lịch để áp dụng.";
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        if (!scheduleGrid.EndEdit() || !HasUnsavedChanges) return;
        var schedule = new List<ChallengeDay>();
        foreach (DataGridViewRow row in scheduleGrid.Rows)
        {
            int id = (int)row.Cells[1].Value!;
            schedule.Add(new ChallengeDay { Date = (DateTime)row.Tag!, FolderId = id == 0 ? null : id });
        }
        try
        {
            ChallengeStore.SaveSchedule(schedule);
            HasUnsavedChanges = false;
            saveButton.Enabled = false;
            statusLabel.Text = "Đã lưu lịch thử thách cho 14 ngày.";
        }
        catch (SqlException)
        {
            statusLabel.Text = "Chưa lưu được lịch. Kiểm tra kết nối và thư mục rồi thử lại.";
        }
    }
}
