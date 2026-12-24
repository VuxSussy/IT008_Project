using Microsoft.Data.SqlClient;
using Microsoft.Win32;

namespace FlashcardsApp;

// Cửa sổ chính: cột menu bên trái và chỗ hiện màn hình con (contentPanel). Xem docs/04-gui.md mục 0.
public partial class MainWindow : Form
{
    // Màn đang hiện trong contentPanel
    private UserControl? currentScreen;
    private int? adminCourseToResume;
    private Panel overlayPanel;

    public MainWindow()
    {
        InitializeComponent();
        Icon = StudyTheme.AppIcon;
        InitializeOverlay();
        menuScrollPanel.Resize += (_, _) => UpdateMenuHeight();
        StudyTheme.Observe(this);
    }

    private void MainWindow_Load(object? sender, EventArgs e)
    {
        // Lấy vùng làm việc để cửa sổ vừa màn hình, kể cả trên laptop có DPI cao.
        Rectangle area = Screen.FromControl(this).WorkingArea;
        int inset = (int)StudyTheme.Scale(this, 24);
        int maxWidth = Math.Max(1, area.Width - inset);
        int maxHeight = Math.Max(1, area.Height - inset);

        MinimumSize = new Size(Math.Min(MinimumSize.Width, maxWidth), Math.Min(MinimumSize.Height, maxHeight));
        int height = Math.Min(Math.Max(Height, area.Height * 4 / 5), maxHeight);
        int width = Math.Min(Math.Max(Width, height * 16 / 10), maxWidth);
        Bounds = new Rectangle(area.X + (area.Width - width) / 2, area.Y + (area.Height - height) / 2,
            width, height);

        SystemEvents.UserPreferenceChanged += SystemPreferenceChanged;
        ShowUser();
        UpdateMenuHeight();
        ShowScreen(new OverviewScreen());
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (!e.Cancel && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = !ConfirmScreenLeave(this);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        SystemEvents.UserPreferenceChanged -= SystemPreferenceChanged;
        base.OnFormClosed(e);
    }

    private void SystemPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category == UserPreferenceCategory.General && IsHandleCreated)
            BeginInvoke(() => StudyTheme.Refresh(this));
    }

    internal bool ChangeTheme(ThemeMode mode) => StudyTheme.SetMode(mode, this);

    // Thu gọn các hàng trên cửa sổ thấp. Ô tài khoản nằm ngoài vùng cuộn.
    private void UpdateMenuHeight()
    {
        var buttons = menuLayout.Controls.OfType<StudyButton>()
            .Where(button => button != adminButton)
            .ToList();
        bool isAdmin = Session.CurrentUser?.IsAdmin == true;
        int buttonCount = buttons.Count + (isAdmin ? 1 : 0);
        int adminGap = isAdmin ? adminButton.Margin.Top : 0;
        float headingHeight = StudyTheme.Scale(this, 72 + 3 * 28);
        float availableHeight = menuScrollPanel.ClientSize.Height - headingHeight - adminGap;
        int buttonHeight = (int)Math.Clamp(
            availableHeight / buttonCount, StudyTheme.Scale(this, 32), StudyTheme.Scale(this, 42));

        menuLayout.SuspendLayout();
        foreach (var button in buttons)
            menuLayout.RowStyles[menuLayout.GetRow(button)].Height = buttonHeight;

        menuLayout.RowStyles[menuLayout.GetRow(adminButton)].Height = isAdmin ? buttonHeight + adminGap : 0;
        menuLayout.ResumeLayout();
    }

    // Ô tài khoản cuối menu và mục Quản trị dành cho Admin.
    private void ShowUser()
    {
        var user = Session.CurrentUser;
        if (user == null) return;

        avatarBox.Text = user.Username;
        userLabel.Text = user.Username + "\n" + user.Role;
        adminButton.Visible = user.IsAdmin;
    }

    // Xóa màn cũ, đặt màn mới vào contentPanel. Màn khác muốn chuyển màn thì gọi:
    // (FindForm() as MainWindow)?.ShowScreen(new StudyScreen());
    public void ShowScreen(UserControl screen)
    {
        var oldScreen = currentScreen;
        if (!ConfirmScreenLeave(this))
        {
            screen.Dispose();
            return;
        }

        currentScreen = screen;

        screen.Dock = DockStyle.Fill;
        contentPanel.SuspendLayout(); // tạm dừng sắp xếp để màn không bị nháy khi đổi
        contentPanel.Controls.Clear();
        contentPanel.Controls.Add(screen);
        contentPanel.ResumeLayout();

        // Hủy màn cũ sau khi cú bấm xử lý xong, vì nút "Học ngay" vừa được bấm nằm trong chính màn cũ
        if (oldScreen != null)
        {
            BeginInvoke(oldScreen.Dispose);
        }

        screen.Focus();
        UpdateMenu();
    }

    internal bool ConfirmScreenLeave(IWin32Window owner) => currentScreen switch
    {
        AdminScreen admin => admin.ConfirmLeave(owner),
        ChallengeScreen challenge => challenge.ConfirmLeave(owner),
        _ => true
    };

    // Tô nút menu của màn đang mở, cập nhật số từ trên nút Sổ lỗi
    private void UpdateMenu()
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

        RefreshMistakeBadge();
    }

    private void InitializeOverlay() //Hiệu ứng làm mờ cửa sổ cha (MainWindow)
    {
        overlayPanel = new Panel();

        overlayPanel.Dock = DockStyle.Fill;
        overlayPanel.BackColor = Color.FromArgb(120, 247, 249, 250);
        overlayPanel.Visible = false;

        this.Controls.Add(overlayPanel);
        overlayPanel.BringToFront();
    }

    public void ShowOverlay(bool isShow)
    {
        overlayPanel.Visible = isShow;
        if (isShow)
        {
            overlayPanel.BringToFront();
        }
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

    private void folderButton_Click(object? sender, EventArgs e) => OpenFolders();

    internal void OpenFolders(int? folderId = null, int? resumeCourseId = null)
    {
        var folderScreen = new FolderScreen(folderId);
        if (folderId.HasValue && folderScreen.SelectedFolderId != folderId)
        {
            folderScreen.Dispose();
            MessageBox.Show(this, "Không mở được thư mục của bài. Hãy tải lại khóa học rồi thử lại.",
                "Sửa từ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        folderScreen.OverlayRequested += ShowOverlay;
        ShowScreen(folderScreen);
        if (ReferenceEquals(currentScreen, folderScreen) && resumeCourseId.HasValue)
            adminCourseToResume = resumeCourseId;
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
        if (currentScreen is not ChallengeScreen)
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
        var adminScreen = new AdminScreen(adminCourseToResume);
        ShowScreen(adminScreen);
        if (ReferenceEquals(currentScreen, adminScreen))
            adminCourseToResume = null;
    }

    private void settingsButton_Click(object? sender, EventArgs e)
    {
        int margin = (int)StudyTheme.Scale(this, 24);
        var screen = Screen.FromControl(this).WorkingArea;
        var settings = new SettingsScreen { Dock = DockStyle.Fill };
        using var dialog = new Form
        {
            Text = "Flashcards · Cài đặt",
            Icon = StudyTheme.AppIcon,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new Size(
                Math.Min((int)StudyTheme.Scale(this, 1080), screen.Width - 2 * margin),
                Math.Min((int)StudyTheme.Scale(this, 700), screen.Height - 2 * margin))
        };
        dialog.Controls.Add(settings);
        StudyTheme.Observe(dialog);
        dialog.ShowDialog(this);
    }

    // Phím tắt của màn Học: Space để lật thẻ, 1–4 để chọn Quên/Khó/Nhớ/Dễ.
    // Ở màn khác thì không bắt phím, Space và số vẫn gõ vào ô như thường.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (!settingsButton.Focused && currentScreen is StudyScreen studyScreen && !studyScreen.FolderPickerOpen)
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
