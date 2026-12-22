namespace FlashcardsApp;

partial class MistakeScreen
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        titleLabel = new Label();
        subtitleLabel = new Label();
        filterAllButton = new StudyButton();
        filterTypedButton = new StudyButton();
        filterForgotButton = new StudyButton();
        retryButton = new StudyButton();
        mistakeGrid = new DataGridView();
        rulesLabel = new Label();
        statusLabel = new Label();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudyTheme.Canvas;
        ForeColor = StudyTheme.Ink;
        Size = new Size(960, 600);
        titleLabel.Name = "titleLabel";
        titleLabel.Location = new Point(24, 14);
        titleLabel.Size = new Size(270, 48);
        titleLabel.Text = "Sổ lỗi";
        titleLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        titleLabel.UseMnemonic = false;
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Location = new Point(24, 64);
        subtitleLabel.Size = new Size(900, 32);
        subtitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        subtitleLabel.Text = "Những từ bạn gõ sai hoặc chọn Quên / Khó. Trả lời đúng để đưa từ ra khỏi sổ.";
        subtitleLabel.Font = new Font("Segoe UI", 11F);
        subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        subtitleLabel.UseMnemonic = false;
        filterAllButton.Name = "filterAllButton";
        filterAllButton.Location = new Point(24, 112);
        filterAllButton.Size = new Size(126, 40);
        filterAllButton.Font = new Font("Segoe UI", 11F);
        filterAllButton.BackColor = StudyTheme.Teal;
        filterAllButton.ForeColor = Color.White;
        filterTypedButton.Name = "filterTypedButton";
        filterTypedButton.Location = new Point(160, 112);
        filterTypedButton.Size = new Size(140, 40);
        filterTypedButton.Font = new Font("Segoe UI", 11F);
        filterTypedButton.BackColor = StudyTheme.Teal;
        filterTypedButton.ForeColor = Color.White;
        filterForgotButton.Name = "filterForgotButton";
        filterForgotButton.Location = new Point(310, 112);
        filterForgotButton.Size = new Size(164, 40);
        filterForgotButton.Font = new Font("Segoe UI", 11F);
        filterForgotButton.BackColor = StudyTheme.Teal;
        filterForgotButton.ForeColor = Color.White;
        retryButton.Name = "retryButton";
        retryButton.Location = new Point(702, 18);
        retryButton.Size = new Size(232, 44);
        retryButton.Text = "Luyện lại các từ sai";
        retryButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        retryButton.BackColor = StudyTheme.Teal;
        retryButton.ForeColor = Color.White;
        mistakeGrid.Name = "mistakeGrid";
        mistakeGrid.Location = new Point(24, 168);
        mistakeGrid.Size = new Size(624, 408);
        mistakeGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        mistakeGrid.Font = new Font("Segoe UI", 10F);
        mistakeGrid.AllowUserToAddRows = false;
        mistakeGrid.AllowUserToDeleteRows = false;
        mistakeGrid.RowHeadersVisible = false;
        mistakeGrid.BackgroundColor = Color.White;
        mistakeGrid.BorderStyle = BorderStyle.None;
        mistakeGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        mistakeGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        mistakeGrid.MultiSelect = false;
        mistakeGrid.ColumnHeadersHeight = 38;
        mistakeGrid.RowTemplate.Height = 38;
        mistakeGrid.GridColor = StudyTheme.Line;
        rulesLabel.Name = "rulesLabel";
        rulesLabel.Location = new Point(666, 168);
        rulesLabel.Size = new Size(270, 164);
        rulesLabel.Text = "Khi nào từ ra khỏi sổ?\n\nGõ đúng khi luyện lại hoặc chọn Nhớ / Dễ khi lật thẻ.";
        rulesLabel.Font = new Font("Segoe UI", 11F);
        rulesLabel.TextAlign = ContentAlignment.MiddleCenter;
        rulesLabel.UseMnemonic = false;
        statusLabel.Name = "statusLabel";
        statusLabel.Location = new Point(666, 340);
        statusLabel.Size = new Size(270, 100);
        statusLabel.Font = new Font("Segoe UI", 11F);
        statusLabel.TextAlign = ContentAlignment.MiddleCenter;
        statusLabel.UseMnemonic = false;
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        retryButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        rulesLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        rulesLabel.BackColor = StudyTheme.SoftTeal;
        rulesLabel.Padding = new Padding(14);
        mistakeGrid.ReadOnly = true;
        filterAllButton.Click += Filter_Click;
        filterTypedButton.Click += Filter_Click;
        filterForgotButton.Click += Filter_Click;
        retryButton.Click += Retry_Click;
        Controls.Add(titleLabel);
        Controls.Add(subtitleLabel);
        Controls.Add(filterAllButton);
        Controls.Add(filterTypedButton);
        Controls.Add(filterForgotButton);
        Controls.Add(retryButton);
        Controls.Add(mistakeGrid);
        Controls.Add(rulesLabel);
        Controls.Add(statusLabel);
        ResumeLayout(false);
    }

    private Label titleLabel;
    private Label subtitleLabel;
    private StudyButton filterAllButton;
    private StudyButton filterTypedButton;
    private StudyButton filterForgotButton;
    private StudyButton retryButton;
    private DataGridView mistakeGrid;
    private Label rulesLabel;
    private Label statusLabel;
}
