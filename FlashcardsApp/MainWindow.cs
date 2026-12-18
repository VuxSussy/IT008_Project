using Microsoft.Data.SqlClient;
using Microsoft.Win32;

namespace FlashcardsApp;

// Cửa sổ chính: cột menu bên trái và chỗ hiện màn hình con (contentPanel). Xem docs/04-gui.md mục 0.
public partial class MainWindow : Form
{
    // Màn đang hiện trong contentPanel
    private UserControl? currentScreen;
    private DimPanel overlayPanel = null!;
    private readonly System.Windows.Forms.Timer backdropTimer = new() { Interval = 150 };
    private SettingsScreen? settingsScreen; // khác null khi Cài đặt đang mở

    public MainWindow()
    {
        InitializeComponent();
        InitializeOverlay();
        Icon = StudyTheme.AppIcon;
        menuPanel.Resize += (_, _) => UpdateMenuHeight();
        StudyTheme.Observe(this);
        SystemEvents.UserPreferenceChanged += SystemPreferenceChanged;
    }

    // Windows vừa đổi sáng, tối: app đang để "Theo hệ thống" thì đổi theo
    private void SystemPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category != UserPreferenceCategory.General) return;

        using var pause = new PaintPause(rootPanel);
        StudyTheme.Refresh(this);
        RefreshBackdrop();
    }

    // Đổi sáng, tối cho cả cửa sổ trong một lần vẽ. Trả về false khi không lưu được lựa chọn trên máy.
    public bool ChangeTheme(ThemeMode mode)
    {
        using var pause = new PaintPause(rootPanel);
        var saved = StudyTheme.SetMode(mode, this);
        RefreshBackdrop();
        return saved;
    }

    // SystemEvents sống suốt đời app, không hủy đăng ký thì cửa sổ đã đóng vẫn bị giữ lại
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        SystemEvents.UserPreferenceChanged -= SystemPreferenceChanged;
        backdropTimer.Dispose();
        base.OnFormClosed(e);
    }

    private void MainWindow_Load(object? sender, EventArgs e)
    {
        // Mở cao khoảng 80% màn hình, rộng theo tỉ lệ 16:10 để không bị bè trên màn siêu rộng.
        // Không nhỏ hơn cỡ thiết kế và không tràn ra ngoài (laptop màn nhỏ).
        var screenArea = Screen.FromControl(this).WorkingArea;
        var height = Math.Min(Math.Max(Height, screenArea.Height * 4 / 5), screenArea.Height - 24);
        var width = Math.Min(Math.Max(Width, height * 16 / 10), screenArea.Width - 24);
        Size = new Size(width, height);
        CenterToScreen();

        ShowUser();
        ShowScreen(new OverviewScreen());
    }

    // Cửa sổ thấp thì các mục menu thu lại (từ 42 xuống ít nhất 32) để nút Quản trị không đè lên ô tài khoản
    private void UpdateMenuHeight()
    {
        var buttons = menuLayout.Controls.OfType<StudyButton>().ToList();
        var otherRows = StudyTheme.Scale(this, 72 + 3 * 28 + 12 + 52); // tên app, 3 tên nhóm, khoảng trống trên Quản trị, ô tài khoản
        var available = menuPanel.ClientSize.Height - menuPanel.Padding.Vertical - otherRows;
        var height = Math.Clamp(available / buttons.Count, StudyTheme.Scale(this, 32), StudyTheme.Scale(this, 42));

        menuLayout.SuspendLayout();
        foreach (var button in buttons)
            menuLayout.RowStyles[menuLayout.GetRow(button)].Height = (int)height;
        menuLayout.ResumeLayout();
    }

    // Ô tài khoản cuối menu, và nút Quản trị chỉ hiện với tài khoản Admin
    private void ShowUser()
    {
        var user = Session.CurrentUser;
        if (user == null) return;

        accountButton.Text = user.Username;
        accountButton.Role = user.IsAdmin ? "Admin" : "User";
        adminButton.Visible = user.IsAdmin;
    }

    // Xóa màn cũ, đặt màn mới vào contentPanel. Màn khác muốn chuyển màn thì gọi:
    // (FindForm() as MainWindow)?.ShowScreen(new StudyScreen());
    public void ShowScreen(UserControl screen)
    {
        var oldScreen = currentScreen;
        currentScreen = screen;
        SelectMenuButton(); // sáng mục menu ngay để cú bấm có phản hồi, nội dung tới sau

        // Màn cũ vẫn hiện trên màn hình cho tới khi màn mới đọc xong dữ liệu và xếp xong chỗ
        screen.Dock = DockStyle.Fill;
        using (new PaintPause(contentPanel))
        {
            contentPanel.SuspendLayout();
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(screen);
            contentPanel.ResumeLayout();
        }

        // Hủy màn cũ sau khi cú bấm xử lý xong, vì nút "Học ngay" vừa được bấm nằm trong chính màn cũ
        if (oldScreen != null)
        {
            BeginInvoke(oldScreen.Dispose);
        }

        screen.Focus();
        RefreshMistakeBadge();
    }

    // Tô nút menu của màn đang mở và vẽ lại ngay, không đợi màn mới dựng xong
    private void SelectMenuButton()
    {
        overviewButton.Selected = currentScreen is OverviewScreen;
        courseButton.Selected = currentScreen is CourseScreen;
        folderButton.Selected = currentScreen is FolderScreen;
        studyButton.Selected = currentScreen is StudyScreen;
        typeButton.Selected = currentScreen is TypeAnswerScreen;
        mistakeButton.Selected = currentScreen is MistakeScreen;
        challengeButton.Selected = currentScreen is ChallengeScreen;
        rushButton.Selected = currentScreen is RushScreen;
        leaderboardButton.Selected = currentScreen is LeaderboardScreen;
        matchButton.Selected = currentScreen is MatchScreen;
        adminButton.Selected = currentScreen is AdminScreen;
        accountButton.Selected = currentScreen is ProfileScreen;

        foreach (Control button in menuLayout.Controls)
            button.Update();
        accountButton.Update();
    }

    // Lớp phủ làm mờ cả cửa sổ, kể cả menu. Dùng cho Cài đặt và hộp thoại.
    private void InitializeOverlay()
    {
        overlayPanel = new DimPanel { Name = "overlayPanel", Visible = false };
        overlayPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        overlayPanel.Click += (_, _) => CloseSettings(); // bấm ra ngoài khung Cài đặt thì đóng
        overlayPanel.Resize += (_, _) =>
        {
            PlaceSettings();
            backdropTimer.Stop();
            backdropTimer.Start(); // kéo cửa sổ xong mới chụp lại, chụp liên tục thì giật
        };
        backdropTimer.Tick += (_, _) => RefreshBackdrop();
        rootPanel.Controls.Add(overlayPanel);
    }

    public void ShowOverlay(bool isShow)
    {
        if (isShow) PrepareOverlay(); // chụp trước khi ngừng vẽ

        using (new PaintPause(rootPanel))
        {
            if (isShow) overlayPanel.BringToFront();
            overlayPanel.Visible = isShow;
        }
    }

    private void PrepareOverlay()
    {
        overlayPanel.Bounds = rootPanel.ClientRectangle;
        overlayPanel.TakeScreenshot();
    }

    // Cửa sổ đổi cỡ hoặc đổi sáng, tối khi Cài đặt đang mở: chụp lại phần app bên dưới
    public void RefreshBackdrop()
    {
        backdropTimer.Stop();
        if (settingsScreen == null || WindowState == FormWindowState.Minimized) return;

        SetMainVisible(true);
        overlayPanel.TakePicture(menuPanel, menuBorder, contentPanel);
        SetMainVisible(false);
    }

    internal void RefreshMistakeBadge()
    {
        try
        {
            int mistakeCount = StudyStore.GetMistakes().Count;
            mistakeButton.Badge = mistakeCount > 0 ? mistakeCount.ToString() : "";
        }
        catch (SqlException)
        {
            mistakeButton.Badge = "";
        }
    }

    // Mỗi nút menu tạo một màn mới, nên số liệu trên màn luôn được đọc lại
    private void overviewButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new OverviewScreen());
    }

    private void folderButton_Click(object? sender, EventArgs e)
    {
        FolderScreen folderscreen = new FolderScreen();

        folderscreen.OverlayRequested += ShowOverlay;

        ShowScreen(folderscreen);
    }

    private void studyButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new StudyScreen());
    }

    private void typeButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new TypeAnswerScreen());
    }

    private void mistakeButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new MistakeScreen());
    }

    private void matchButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new MatchScreen());
    }

    private void courseButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new CourseScreen());
    }

    private void challengeButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new ChallengeScreen());
    }

    private void rushButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new RushScreen());
    }

    private void leaderboardButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new LeaderboardScreen());
    }

    private void adminButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new AdminScreen());
    }

    private void settingsButton_Click(object? sender, EventArgs e)
    {
        OpenSettings();
    }

    private void accountButton_Click(object? sender, EventArgs e)
    {
        ShowScreen(new ProfileScreen());
    }

    // Cài đặt là khung nổi giữa cửa sổ, phần app phía sau mờ đi.
    // Màn đang mở vẫn nằm bên dưới nên đóng lại là học tiếp được ngay.
    public void OpenSettings()
    {
        if (settingsScreen != null) return;

        PrepareOverlay();
        settingsScreen = new SettingsScreen();
        using (new PaintPause(rootPanel))
        {
            overlayPanel.Controls.Add(settingsScreen);
            PlaceSettings();
            overlayPanel.BringToFront();
            overlayPanel.Visible = true;
            SetMainVisible(false); // ẩn đi để phím Tab không chạy xuống các nút bên dưới
        }
        settingsScreen.Focus();
    }

    public void CloseSettings()
    {
        if (settingsScreen == null) return;

        var closed = settingsScreen;
        settingsScreen = null;
        using (new PaintPause(rootPanel))
        {
            SetMainVisible(true);
            overlayPanel.Visible = false;
            overlayPanel.Controls.Remove(closed);
        }
        BeginInvoke(closed.Dispose); // nút vừa bấm nằm trong chính màn này nên hủy sau
        currentScreen?.Focus();
    }

    // Đặt khung Cài đặt vào giữa, cách mép cửa sổ ít nhất 28
    private void PlaceSettings()
    {
        if (settingsScreen == null) return;

        var margin = 2 * StudyTheme.Scale(this, 28);
        var width = (int)Math.Min(StudyTheme.Scale(this, 1080), overlayPanel.Width - margin);
        var height = (int)Math.Min(StudyTheme.Scale(this, 700), overlayPanel.Height - margin);
        settingsScreen.Bounds = new Rectangle((overlayPanel.Width - width) / 2, (overlayPanel.Height - height) / 2, width, height);
        settingsScreen.PerformLayout(); // cỡ mới trùng cỡ thiết kế thì WinForms không tự xếp lại các phần bên trong
        overlayPanel.Invalidate();
    }

    private void SetMainVisible(bool visible)
    {
        menuPanel.Visible = visible;
        menuBorder.Visible = visible;
        contentPanel.Visible = visible;
    }

    // Esc để đóng Cài đặt.
    // Phím tắt của màn Học: Space để lật thẻ, 1–4 để chọn Quên/Khó/Nhớ/Dễ.
    // Ở màn khác thì không bắt phím, Space và số vẫn gõ vào ô như thường.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (settingsScreen != null)
        {
            if (keyData != Keys.Escape) return base.ProcessCmdKey(ref msg, keyData);
            CloseSettings();
            return true;
        }

        if (!settingsButton.Focused && !accountButton.Focused && currentScreen is StudyScreen studyScreen && !studyScreen.FolderPickerOpen)
        {
            if (keyData == Keys.Space && studyScreen.CanFlip)
            {
                studyScreen.Flip();
                return true; // true = đã xử lý phím này, không chuyển tiếp cho control khác
            }

            var rating = GetRating(keyData);
            if (rating > 0)
            {
                studyScreen.Rate(rating);
                return true;
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    // Phím 1–4 (hàng số hoặc bàn phím số bên phải) thành mức nhớ 1–4; phím khác trả về 0
    private static int GetRating(Keys key)
    {
        switch (key)
        {
            case Keys.D1:
            case Keys.NumPad1:
                return 1;
            case Keys.D2:
            case Keys.NumPad2:
                return 2;
            case Keys.D3:
            case Keys.NumPad3:
                return 3;
            case Keys.D4:
            case Keys.NumPad4:
                return 4;
            default:
                return 0;
        }
    }
}
