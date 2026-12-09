namespace FlashcardsApp;

// Tab Quản trị · Người dùng: xem số liệu của từng User, đặt lại mật khẩu. Màn trống từ #35, phần bên trong làm ở #44.
// Xem docs/04-gui.md.
public partial class AdminUserPanel : UserControl
{
    List<UserSummary> users;
    public AdminUserPanel()
    {
        InitializeComponent();

        ApplyColumnFormats();

        StyleTableBorder();

        pnlTable.Resize += (s, e) => StyleTableBorder();

        userGrid.AutoGenerateColumns = false;
        LoadUsers();

    }

    // userGrid: Tên, Ngày tạo, Đã nhớ, Chuỗi ngày, Kỷ lục đua từ, Thử thách hôm nay
    private void LoadUsers()
    {
        // TODO (#44): userGrid.DataSource = UserStore.GetAllUsers();
        users = UserStore.GetAllUsers();
        userGrid.DataSource = users;
    }

    // Nút Đặt lại mật khẩu, với dòng đang chọn trong userGrid
    private void ResetPassword(UserSummary user)
    {
        var answer = MessageBox.Show(this, $"Đặt lại mật khẩu của {user.Username} về 123456?", "Đặt lại mật khẩu",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        // TODO (#44): gọi UserStore.ResetPassword(user.UserId) trong try/catch, lỗi thì báo bằng câu tiếng Việt (docs/02 quy tắc 3)
    }

    // Thêm đơn vị sau số, ví dụ SetUnitFormat(score, "từ") => 25 hiện thành "25 từ"
    private static void SetUnitFormat(DataGridViewColumn column, string unit)
    {
        column.DefaultCellStyle.Format = $"0' {unit}'";
    }

    private void ApplyColumnFormats()
    {
        createdAt.DefaultCellStyle.Format = "dd/MM/yy"; // MM là tháng, mm là phút
        SetUnitFormat(score, "từ");
        SetUnitFormat(streak, "ngày");
    }
    //RoundDataGridView
    private void StyleTableBorder()
    {
        // Bo góc khung ngoài
        using var path = StudyTheme.RoundedRectangle(
            new RectangleF(0, 0, pnlTable.Width, pnlTable.Height),
            StudyTheme.Scale(pnlTable, 12)
        );

        var oldRegion = pnlTable.Region;
        pnlTable.Region = new Region(path);
        oldRegion?.Dispose();

        // Bo góc phần DataGridView bên trong
        using var innerPath = StudyTheme.RoundedRectangle(
            new RectangleF(
                0, 0,
                userGrid.Width,
                userGrid.Height
            ),
            StudyTheme.Scale(userGrid, 11)
        );

        var oldGridRegion = userGrid.Region;
        userGrid.Region = new Region(innerPath);
        oldGridRegion?.Dispose();
    }


}
