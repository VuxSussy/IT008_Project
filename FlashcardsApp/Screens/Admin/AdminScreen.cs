using System.Diagnostics;

namespace FlashcardsApp;

public partial class AdminScreen : UserControl
{
    private StudyButton? selectedTab;

    public AdminScreen()
    {
        InitializeComponent();

        var bannerButton = new StudyButton
        {
            Text = "Banner", Dock = DockStyle.Fill, Margin = courseButton.Margin,
            Font = courseButton.Font, TabIndex = 5
        };
        headerLayout.ColumnCount++;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, StudyTheme.Scale(this, 90)));
        headerLayout.Controls.Add(bannerButton, 5, 0);
        bannerButton.Click += (_, _) => ShowTab(bannerButton, () => new AdminBannerPanel());
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode && Session.CurrentUser?.IsAdmin == true)
            ShowTab(courseButton, () => new AdminCoursePanel());
    }

    private void ShowTab(StudyButton button, Func<UserControl> createPanel)
    {
        if (selectedTab == button || Session.CurrentUser?.IsAdmin != true) return;

        UserControl panel;
        try
        {
            panel = createPanel();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(this, "Không thể mở tab quản trị. Vui lòng thử lại.", "Quản trị",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var pause = new PaintPause(tabContentPanel);
        if (tabContentPanel.Controls.Count > 0)
            tabContentPanel.Controls[0].Dispose();

        panel.Dock = DockStyle.Fill;
        tabContentPanel.Controls.Add(panel);
        if (selectedTab != null) selectedTab.Selected = false;
        selectedTab = button;
        selectedTab.Selected = true;
    }

    private void courseButton_Click(object? sender, EventArgs e)
        => ShowTab(courseButton, () => new AdminCoursePanel());

    private void seasonButton_Click(object? sender, EventArgs e)
        => ShowTab(seasonButton, () => new AdminSeasonPanel());

    private void challengeButton_Click(object? sender, EventArgs e)
        => ShowTab(challengeButton, () => new AdminChallengePanel());

    private void usersButton_Click(object? sender, EventArgs e)
        => ShowTab(usersButton, () => new AdminUserPanel());
}
