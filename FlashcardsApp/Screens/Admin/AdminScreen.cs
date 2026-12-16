using System.Diagnostics;

namespace FlashcardsApp;

public partial class AdminScreen : UserControl
{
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

    private void ShowTab(StudyButton button, Func<UserControl> createPanel)
    {
        if (button.Selected) return;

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
        courseButton.Selected = button == courseButton;
        seasonButton.Selected = button == seasonButton;
        challengeButton.Selected = button == challengeButton;
        usersButton.Selected = button == usersButton;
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
