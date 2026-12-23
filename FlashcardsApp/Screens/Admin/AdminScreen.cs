using System.Diagnostics;

namespace FlashcardsApp;

public partial class AdminScreen : UserControl
{
    private Button? selectedTab;

    public AdminScreen()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            ShowTab(courseButton, () => new AdminCoursePanel());
    }

    private void ShowTab(Button button, Func<UserControl> createPanel)
    {
        if (selectedTab == button) return;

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

        if (tabContentPanel.Controls.Count > 0)
            tabContentPanel.Controls[0].Dispose();

        panel.Dock = DockStyle.Fill;
        tabContentPanel.Controls.Add(panel);
        if (selectedTab != null)
        {
            selectedTab.BackColor = StudyTheme.Surface;
            selectedTab.ForeColor = StudyTheme.Ink;
            selectedTab.FlatAppearance.BorderColor = StudyTheme.Line;
        }

        selectedTab = button;
        selectedTab.BackColor = StudyTheme.SoftTeal;
        selectedTab.ForeColor = StudyTheme.DarkTeal;
        selectedTab.FlatAppearance.BorderColor = StudyTheme.Teal;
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
