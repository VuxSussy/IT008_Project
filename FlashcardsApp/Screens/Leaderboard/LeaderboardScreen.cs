using Microsoft.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FlashcardsApp;

// Màn Bảng xếp hạng: 4 tab, mỗi tab một kiểu thi đua. Màn trống từ #35, phần bên trong làm ở #45. Xem docs/04-gui.md.
// Chỉ tính tài khoản User.
public partial class LeaderboardScreen : UserControl
{
    // Tên 4 tab, màn khác dùng khi gọi ShowTab
    public const string TodayTab = "today";
    public const string WeekTab = "week";
    public const string RushTab = "rush";
    public const string StreakTab = "streak";

    public LeaderboardScreen()
    {
        InitializeComponent();
        ConfigFormat();
    }

    private void ConfigFormat()
    {
        // ===== Cột HẠNG: căn giữa =====
        rank.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        rank.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

        // ===== Cột CHI TIẾT: chữ xám nhạt hơn =====
        detail.DefaultCellStyle.ForeColor = Color.FromArgb(148, 163, 184);
        detail.DefaultCellStyle.SelectionForeColor = Color.FromArgb(148, 163, 184);
        detail.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Regular);

        // ===== Vẽ hình tròn vàng - bạc - đồng cho hạng 1, 2, 3 =====
        rankGrid.CellPainting -= RankGrid_CellPainting;
        rankGrid.CellPainting += RankGrid_CellPainting;
    }

    private void RankGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
    {

        // Chỉ xử lý cột rank, bỏ qua header
        if (e.RowIndex < 0 || e.ColumnIndex != rank.Index) return;

        if (!int.TryParse(Convert.ToString(e.Value), out int rankValue)
            || rankValue < 1 || rankValue > 3)
            return; // hạng 4+ để mặc định

        // Màu nền hình tròn + màu chữ
        Color circleColor;
        Color textColor;
        switch (rankValue)
        {
            case 1:
                circleColor = Color.FromArgb(250, 219, 110); // vàng
                textColor = Color.FromArgb(120, 83, 9);
                break;
            case 2:
                circleColor = Color.FromArgb(226, 232, 240); // bạc
                textColor = Color.FromArgb(71, 85, 105);
                break;
            default:
                circleColor = Color.FromArgb(235, 187, 150); // đồng
                textColor = Color.FromArgb(124, 69, 30);
                break;
        }

        // Vẽ nền + viền của ô (giữ nguyên hiệu ứng selection)
        e.Paint(e.CellBounds, DataGridViewPaintParts.Background
                            | DataGridViewPaintParts.Border
                            | DataGridViewPaintParts.SelectionBackground);

        // Hình tròn nằm giữa ô
        int size = 26;
        var circle = new Rectangle(
            e.CellBounds.X + (e.CellBounds.Width - size) / 2,
            e.CellBounds.Y + (e.CellBounds.Height - size) / 2,
            size, size);

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (var brush = new SolidBrush(circleColor))
            e.Graphics.FillEllipse(brush, circle);

        // Số hạng nằm giữa hình tròn
        TextRenderer.DrawText(
            e.Graphics,
            rankValue.ToString(),
            e.CellStyle.Font,
            circle,
            textColor,
            TextFormatFlags.HorizontalCenter
            | TextFormatFlags.VerticalCenter
            | TextFormatFlags.NoPadding);

        e.Handled = true;
    }



    // Mở đúng một tab. Ai gọi: 4 nút tab, màn Thử thách và Đua từ (nút Xem bảng xếp hạng), dòng Bảng xếp hạng ở Tổng quan.
    public void ShowTab(string tab)
    {
        List<RankRow> rows;
        formatButton(todayButton);
        formatButton(weekButton);
        formatButton(rushButton);
        formatButton(streakButton);
        try
        {
            switch (tab)
            {
                case TodayTab:
                    rows = ChallengeStore.GetRanking(DateTime.Today);
                    formatButton_activate(todayButton);
                    break;
                case WeekTab:
                    rows = ChallengeStore.GetWeekRanking();
                    formatButton_activate(weekButton);
                    break;
                case RushTab:
                    rows = RushStore.GetRanking();
                    formatButton_activate(rushButton);
                    break;
                default:
                    rows = ActivityStore.GetStreakRanking();
                    formatButton_activate(streakButton);
                    break;
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, "Không đọc được dữ liệu\n\n" + ex.Message,
                "Bảng xếp hạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        // TODO (#45):
        //   - tô nút tab đang chọn (Selected = true như nút menu)
        //   - đổ 10 dòng đầu của rows vào rankGrid: Hạng, Tên, Điểm, Chi tiết. Hạng 1 đến 3 chữ đậm.
        //     Dòng có IsMe nền StudyTheme.SoftTeal
        //   - người đang đăng nhập ngoài top 10 thì myRankLabel ghi "Bạn đang hạng 14", không thì ẩn
        //   Làm tab Chuỗi ngày trước vì hàm đã có từ #38

        rankGrid.Rows.Clear();
        HideUserRank();
        for (int i = 0;i < rows.Count(); i++)
        {
            if (i < 10 || Session.CurrentUser!.IsAdmin)
            {
                rankGrid.Rows.Add(rows[i].Rank, rows[i].Username, rows[i].Score, rows[i].Detail);
                if (rows[i].Rank > 0 && rows[i].Rank < 4)
                {
                    rankGrid.Rows[i].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0); ;
                }
            }

            if (rows[i].IsMe)
            {
                if(i < 10)
                    rankGrid.Rows[i].DefaultCellStyle.BackColor = StudyTheme.SoftTeal;
                else
                    ShowUserRank(rows[i].Rank);
            }
        }
        rankGrid.ClearSelection();
    }
    //Tô màu button đang chọn
    private void formatButton_activate(System.Windows.Forms.Button button)
    {
        button.BackColor = StudyTheme.DarkTeal;
        button.ForeColor = StudyTheme.Canvas;
    }
    //Reset màu button đang chọn
    private void formatButton(System.Windows.Forms.Button button)
    {
        button.BackColor = StudyTheme.Surface;
        button.ForeColor = StudyTheme.Ink;
    }
    //Ẩn/Hiện rank người đăng nhập
    private void HideUserRank()
    {
        yourRankpanel.Visible = false;
        labelYourRank.Visible = false;
        labelRankNumber.Visible = false;
    }
    private void ShowUserRank(int rank)
    {
        labelRankNumber.Text = rank.ToString();
        yourRankpanel.Visible = true;
        labelYourRank.Visible = true;
        labelRankNumber.Visible = true;
    }
    private void todayButton_Click(object sender, EventArgs e)
    {
        ShowTab(TodayTab);
    }

    private void weekButton_Click(object sender, EventArgs e)
    {
        ShowTab(WeekTab);
    }

    private void rushButton_Click(object sender, EventArgs e)
    {
        ShowTab(RushTab);
    }

    private void streakButton_Click(object sender, EventArgs e)
    {
        ShowTab(StreakTab);
    }

    private void LeaderboardScreen_Load(object sender, EventArgs e)
    {
        ShowTab(TodayTab);
        rankGrid.Enabled = Session.CurrentUser!.IsAdmin;
    }
}
