namespace FlashcardsApp;

internal static class ConfirmationDialog
{
    public static bool Ask(IWin32Window owner, string message, string title,
        string confirmText = "Xác nhận", string cancelText = "Hủy")
    {
        using var dialog = new Form
        {
            Text = title,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = StudyTheme.Surface
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(16)
        };
        layout.Controls.Add(new Label
        {
            AutoSize = true, MaximumSize = new Size(360, 0), Text = message,
            UseMnemonic = false, ForeColor = StudyTheme.Ink
        });
        var actions = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 12, 0, 0) };
        var cancel = new StudyButton { Text = cancelText, Size = new Size(112, 36), DialogResult = DialogResult.Cancel };
        var confirm = new StudyButton { Text = confirmText, Size = new Size(112, 36), DialogResult = DialogResult.OK };
        actions.Controls.AddRange([cancel, confirm]);
        layout.Controls.Add(actions);
        dialog.Controls.Add(layout);
        dialog.AutoScaleDimensions = new SizeF(96, 96);
        dialog.AutoScaleMode = AutoScaleMode.Dpi;
        dialog.AcceptButton = dialog.CancelButton = cancel;
        dialog.ActiveControl = cancel;
        StudyTheme.Observe(dialog);
        return dialog.ShowDialog(owner) == DialogResult.OK;
    }
}
