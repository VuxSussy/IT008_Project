namespace FlashcardsApp;

partial class ImportWordsDialog
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        titleLabel = new Label();
        instructionLabel = new Label();
        inputCaptionLabel = new Label();
        inputTextBox = new TextBox();
        previewCaptionLabel = new Label();
        previewCardPanel = new CardPanel();
        previewListBox = new ListBox();
        summaryLabel = new Label();
        cancelButton = new StudyButton();
        importButton = new StudyButton();
        previewCardPanel.SuspendLayout();
        SuspendLayout();
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        titleLabel.Location = new Point(28, 22);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(255, 30);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Nhập nhiều từ cùng lúc";
        // 
        // instructionLabel
        // 
        instructionLabel.AutoSize = true;
        instructionLabel.Font = new Font("Segoe UI", 9.5F);
        instructionLabel.ForeColor = Color.FromArgb(93, 105, 125);
        instructionLabel.Location = new Point(28, 56);
        instructionLabel.Name = "instructionLabel";
        instructionLabel.Size = new Size(502, 17);
        instructionLabel.TabIndex = 1;
        instructionLabel.Text = "Mỗi dòng một từ, viết theo dạng: Từ = Nghĩa. Dán thẳng từ Word, Excel hay ghi chú.";
        // 
        // inputCaptionLabel
        // 
        inputCaptionLabel.AutoSize = true;
        inputCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        inputCaptionLabel.ForeColor = Color.FromArgb(15, 23, 42);
        inputCaptionLabel.Location = new Point(28, 92);
        inputCaptionLabel.Name = "inputCaptionLabel";
        inputCaptionLabel.Size = new Size(72, 17);
        inputCaptionLabel.TabIndex = 2;
        inputCaptionLabel.Text = "Danh sách";
        // 
        // inputTextBox
        // 
        inputTextBox.AcceptsReturn = true;
        inputTextBox.Font = new Font("Segoe UI", 10F);
        inputTextBox.Location = new Point(28, 116);
        inputTextBox.Multiline = true;
        inputTextBox.Name = "inputTextBox";
        inputTextBox.ScrollBars = ScrollBars.Vertical;
        inputTextBox.Size = new Size(348, 296);
        inputTextBox.TabIndex = 3;
        // 
        // previewCaptionLabel
        // 
        previewCaptionLabel.AutoSize = true;
        previewCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        previewCaptionLabel.ForeColor = Color.FromArgb(15, 23, 42);
        previewCaptionLabel.Location = new Point(396, 92);
        previewCaptionLabel.Name = "previewCaptionLabel";
        previewCaptionLabel.Size = new Size(73, 17);
        previewCaptionLabel.TabIndex = 4;
        previewCaptionLabel.Text = "Xem trước";
        // 
        // previewCardPanel
        // 
        previewCardPanel.BackColor = Color.White;
        previewCardPanel.Controls.Add(previewListBox);
        previewCardPanel.Location = new Point(396, 116);
        previewCardPanel.Name = "previewCardPanel";
        previewCardPanel.Padding = new Padding(8, 6, 8, 6);
        previewCardPanel.Size = new Size(356, 296);
        previewCardPanel.TabIndex = 5;
        // 
        // previewListBox
        // 
        previewListBox.BackColor = Color.White;
        previewListBox.BorderStyle = BorderStyle.None;
        previewListBox.Dock = DockStyle.Fill;
        previewListBox.DrawMode = DrawMode.OwnerDrawFixed;
        previewListBox.Font = new Font("Segoe UI", 9.5F);
        previewListBox.FormattingEnabled = true;
        previewListBox.IntegralHeight = false;
        previewListBox.ItemHeight = 38;
        previewListBox.Location = new Point(8, 6);
        previewListBox.Name = "previewListBox";
        previewListBox.SelectionMode = SelectionMode.None;
        previewListBox.Size = new Size(340, 284);
        previewListBox.TabIndex = 0;
        // 
        // summaryLabel
        // 
        summaryLabel.AutoEllipsis = true;
        summaryLabel.Font = new Font("Segoe UI", 9.5F);
        summaryLabel.ForeColor = Color.FromArgb(51, 65, 85);
        summaryLabel.Location = new Point(28, 438);
        summaryLabel.Name = "summaryLabel";
        summaryLabel.Size = new Size(476, 24);
        summaryLabel.TabIndex = 6;
        summaryLabel.Text = "Sẽ thêm 0 từ · bỏ qua 0 dòng lỗi";
        summaryLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cancelButton
        // 
        cancelButton.BackColor = Color.White;
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        cancelButton.ForeColor = Color.FromArgb(15, 23, 42);
        cancelButton.Location = new Point(522, 430);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(96, 40);
        cancelButton.TabIndex = 7;
        cancelButton.Text = "Hủy";
        cancelButton.UseVisualStyleBackColor = false;
        // 
        // importButton
        // 
        importButton.BackColor = Color.FromArgb(15, 118, 110);
        importButton.BorderVisible = false;
        importButton.Cursor = Cursors.Hand;
        importButton.Enabled = false;
        importButton.FlatAppearance.BorderSize = 0;
        importButton.FlatStyle = FlatStyle.Flat;
        importButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        importButton.ForeColor = Color.White;
        importButton.Location = new Point(628, 430);
        importButton.Name = "importButton";
        importButton.Size = new Size(124, 40);
        importButton.TabIndex = 8;
        importButton.Text = "Thêm 0 từ";
        importButton.UseVisualStyleBackColor = false;
        // 
        // ImportWordsDialog
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        CancelButton = cancelButton;
        ClientSize = new Size(780, 494);
        Controls.Add(titleLabel);
        Controls.Add(instructionLabel);
        Controls.Add(inputCaptionLabel);
        Controls.Add(inputTextBox);
        Controls.Add(previewCaptionLabel);
        Controls.Add(previewCardPanel);
        Controls.Add(summaryLabel);
        Controls.Add(cancelButton);
        Controls.Add(importButton);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ImportWordsDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nhập nhiều từ cùng lúc";
        previewCardPanel.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label titleLabel;
    private Label instructionLabel;
    private Label inputCaptionLabel;
    private TextBox inputTextBox;
    private Label previewCaptionLabel;
    private CardPanel previewCardPanel;
    private ListBox previewListBox;
    private Label summaryLabel;
    private StudyButton cancelButton;
    private StudyButton importButton;
}
