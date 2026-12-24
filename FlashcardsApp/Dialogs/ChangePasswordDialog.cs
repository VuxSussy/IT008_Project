using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

internal sealed class ChangePasswordDialog : Form
{
    private const int PasswordMaxLength = 50;

    private readonly TextBox currentPassword = PasswordField("Mật khẩu hiện tại");
    private readonly TextBox newPassword = PasswordField("Mật khẩu mới");
    private readonly TextBox confirmation = PasswordField("Nhập lại mật khẩu mới");
    private readonly Label errorLabel = new()
    {
        AutoSize = true, MaximumSize = new Size(330, 0), ForeColor = StudyTheme.Error,
        Margin = new Padding(0, 8, 0, 0), Visible = false
    };
    private readonly StudyButton saveButton = new()
    {
        Text = "Lưu mật khẩu", Size = new Size(128, 36), BackColor = StudyTheme.Teal, ForeColor = Color.White
    };
    private readonly StudyButton cancelButton = new() { Text = "Hủy", Size = new Size(78, 36), DialogResult = DialogResult.Cancel };
    private bool saving;

    public ChangePasswordDialog(User user)
    {
        Text = user.MustChangePassword ? "Đặt mật khẩu mới để tiếp tục" : "Flashcards · Đổi mật khẩu";
        if (user.MustChangePassword)
        {
            currentPassword.AccessibleName = "Mật khẩu tạm";
            cancelButton.Text = "Về đăng nhập";
            cancelButton.Width = 150;
        }
        AccessibleName = "Đổi mật khẩu";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        Font = new Font("Segoe UI", 10);
        BackColor = StudyTheme.Surface;
        ForeColor = StudyTheme.Ink;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        var layout = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill,
            ColumnCount = 1, Padding = new Padding(24)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
        AddPasswordRow(layout, currentPassword);
        AddPasswordRow(layout, newPassword);
        AddPasswordRow(layout, confirmation);
        layout.Controls.Add(errorLabel);
        var actions = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 12, 0, 0) };
        actions.Controls.AddRange([ saveButton, cancelButton ]);
        layout.Controls.Add(actions);
        Controls.Add(layout);

        // Đặt sau khi đã có đủ control, nếu không nút và ô nhập không được phóng to trên màn nét
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;

        AcceptButton = saveButton;
        CancelButton = cancelButton;
        ActiveControl = currentPassword;
        saveButton.Click += async (_, _) => await SaveAsync(user);
        StudyTheme.Observe(this);
    }

    private static TextBox PasswordField(string label) => new()
    {
        AccessibleName = label, Dock = DockStyle.Fill, UseSystemPasswordChar = true,
        MaxLength = PasswordMaxLength, Margin = new Padding(0, 3, 0, 0)
    };

    private static void AddPasswordRow(TableLayoutPanel layout, TextBox field)
    {
        layout.Controls.Add(new Label { Text = field.AccessibleName, AutoSize = true, Margin = new Padding(0, 9, 0, 0) });
        layout.Controls.Add(field);
    }

    private async Task SaveAsync(User user)
    {
        if (saving) return;
        errorLabel.Hide();
        string current = currentPassword.Text;
        string proposed = newPassword.Text;
        if (current.Length == 0)
        {
            ShowError("Nhập mật khẩu hiện tại.", currentPassword);
            return;
        }

        if (proposed.Length < 6 || string.IsNullOrWhiteSpace(proposed))
        {
            ShowError("Mật khẩu cần ít nhất 6 ký tự và không được chỉ chứa khoảng trắng.", newPassword);
            return;
        }

        if (proposed == current)
        {
            ShowError("Mật khẩu mới phải khác mật khẩu hiện tại.", newPassword);
            return;
        }

        if (proposed != confirmation.Text)
        {
            ShowError("Mật khẩu xác nhận chưa khớp.", confirmation);
            return;
        }

        saving = UseWaitCursor = true;
        saveButton.Enabled = cancelButton.Enabled = false;
        currentPassword.ReadOnly = newPassword.ReadOnly = confirmation.ReadOnly = true;
        bool changed = false;
        string? storeError = null;
        try
        {
            changed = await Task.Run(() => UserStore.ChangePassword(user, current, proposed));
        }
        catch (Exception ex) when (ex is SqlException or UnauthorizedAccessException)
        {
            Debug.WriteLine(ex);
            storeError = "Không lưu được mật khẩu. Hãy thử lại.";
        }
        finally
        {
            saving = UseWaitCursor = false;
            saveButton.Enabled = cancelButton.Enabled = true;
            currentPassword.ReadOnly = newPassword.ReadOnly = confirmation.ReadOnly = false;
        }

        if (changed)
            DialogResult = DialogResult.OK;
        else
            ShowError(storeError ?? (user.MustChangePassword
                ? "Mật khẩu tạm sai hoặc đã hết hạn. Hãy kiểm tra lại hoặc liên hệ Admin."
                : "Không xác thực được mật khẩu hiện tại. Hãy nhập lại."), currentPassword);
    }

    private void ShowError(string message, Control field)
    {
        errorLabel.Text = message;
        errorLabel.Show();
        field.Focus();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (saving && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        base.OnFormClosing(e);
    }
}
