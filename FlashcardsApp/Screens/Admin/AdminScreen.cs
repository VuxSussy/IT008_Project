using System.Diagnostics;

namespace FlashcardsApp;

public partial class AdminScreen : UserControl
{
    private StudyButton? selectedTab;

    private int? selectedCourseId;

    public AdminScreen() : this(null) { }

    internal AdminScreen(int? initialCourseId)
    {
        selectedCourseId = initialCourseId;
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            courseButton_Click(this, EventArgs.Empty);
    }

    private void ShowTab(StudyButton button, string help, Func<UserControl> createPanel)
    {
        if (selectedTab == button) return;
        if (!ConfirmLeave()) return;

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
        {
            if (tabContentPanel.Controls[0] is AdminCoursePanel coursePanel)
                selectedCourseId = coursePanel.SelectedCourseId;
            tabContentPanel.Controls[0].Dispose();
        }

        panel.Dock = DockStyle.Fill;
        tabContentPanel.Controls.Add(panel);
        if (selectedTab != null) selectedTab.Selected = false;
        selectedTab = button;
        selectedTab.Selected = true;
        tabHelpLabel.Text = help;
    }

    internal bool ConfirmLeave()
    {
        return tabContentPanel.Controls.Count == 0
            || tabContentPanel.Controls[0] is not AdminChallengePanel { HasUnsavedChanges: true }
            || MessageBox.Show(this, "Lịch thử thách có thay đổi chưa lưu. Bạn muốn rời đi và bỏ thay đổi?",
                "Lịch thử thách", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    private void courseButton_Click(object? sender, EventArgs e)
        => ShowTab(courseButton, "Tạo hoặc chọn khóa ở bên trái, rồi chọn thư mục để thêm thành bài học.", () => new AdminCoursePanel(selectedCourseId));

    private void seasonButton_Click(object? sender, EventArgs e)
        => ShowTab(seasonButton, "Chọn thư mục và khoảng ngày hiển thị. Chọn một dòng trong bảng để sửa lịch đã lưu.", () => new AdminSeasonPanel());

    private void challengeButton_Click(object? sender, EventArgs e)
        => ShowTab(challengeButton, "Chọn nguồn từ trong từng ô của cột Thư mục, sau đó bấm Lưu lịch.", () => new AdminChallengePanel());

    private void usersButton_Click(object? sender, EventArgs e)
        => ShowTab(usersButton, "Chọn một tài khoản trong bảng để đổi gói hoặc đặt lại mật khẩu.", () => new AdminUserPanel());
}
