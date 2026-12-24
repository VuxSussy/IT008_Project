namespace FlashcardsApp;

partial class AdminChallengePanel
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
        todayInfoLabel = new Label();
        saveButton = new StudyButton();
        scheduleGrid = new DataGridView();
        statusLabel = new Label();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudyTheme.Canvas;
        ForeColor = StudyTheme.Ink;
        Size = new Size(960, 600);
        todayInfoLabel.Name = "todayInfoLabel";
        todayInfoLabel.Location = new Point(18, 6);
        todayInfoLabel.Size = new Size(658, 48);
        todayInfoLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        todayInfoLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        todayInfoLabel.TextAlign = ContentAlignment.MiddleCenter;
        todayInfoLabel.UseMnemonic = false;
        saveButton.Name = "saveButton";
        saveButton.Location = new Point(734, 8);
        saveButton.Size = new Size(204, 42);
        saveButton.Text = "Lưu lịch 14 ngày";
        saveButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        saveButton.BackColor = StudyTheme.Teal;
        saveButton.ForeColor = Color.White;
        scheduleGrid.Name = "scheduleGrid";
        scheduleGrid.Location = new Point(18, 64);
        scheduleGrid.Size = new Size(920, 480);
        scheduleGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        scheduleGrid.Font = new Font("Segoe UI", 11F);
        scheduleGrid.AllowUserToAddRows = false;
        scheduleGrid.AllowUserToDeleteRows = false;
        scheduleGrid.RowHeadersVisible = false;
        scheduleGrid.BackgroundColor = Color.White;
        scheduleGrid.BorderStyle = BorderStyle.None;
        scheduleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        scheduleGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        scheduleGrid.MultiSelect = false;
        scheduleGrid.ColumnHeadersHeight = 38;
        scheduleGrid.RowTemplate.Height = 38;
        scheduleGrid.GridColor = StudyTheme.Line;
        statusLabel.Name = "statusLabel";
        statusLabel.Location = new Point(18, 550);
        statusLabel.Size = new Size(920, 42);
        statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        statusLabel.Font = new Font("Segoe UI", 10F);
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.UseMnemonic = false;
        saveButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        saveButton.Enabled = false;
        scheduleGrid.TabIndex = 0;
        saveButton.TabIndex = 1;
        todayInfoLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        scheduleGrid.EditMode = DataGridViewEditMode.EditOnEnter;
        saveButton.Click += Save_Click;
        Controls.Add(todayInfoLabel);
        Controls.Add(saveButton);
        Controls.Add(scheduleGrid);
        Controls.Add(statusLabel);
        ResumeLayout(false);
    }

    private Label todayInfoLabel;
    private StudyButton saveButton;
    private DataGridView scheduleGrid;
    private Label statusLabel;
}
