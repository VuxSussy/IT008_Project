namespace FlashcardsApp;

partial class AdminSeasonPanel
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

    #region Component Designer generated code

    private void InitializeComponent()
    {
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle defaultStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle folderColStyle = new DataGridViewCellStyle();
        gridCardPanel = new CardPanel();
        seasonGrid = new DataGridView();
        colFolder = new DataGridViewTextBoxColumn();
        colStartDate = new DataGridViewTextBoxColumn();
        colEndDate = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        spacerPanel = new Panel();
        formCardPanel = new CardPanel();
        noteLabel = new Label();
        errorLabel = new Label();
        clearButton = new StudyButton();
        saveButton = new StudyButton();
        endDatePicker = new DateTimePicker();
        endCaptionLabel = new Label();
        startDatePicker = new DateTimePicker();
        startCaptionLabel = new Label();
        folderComboBox = new ComboBox();
        folderCaptionLabel = new Label();
        formTitleLabel = new Label();
        gridCardPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)seasonGrid).BeginInit();
        formCardPanel.SuspendLayout();
        SuspendLayout();
        // 
        // gridCardPanel
        // 
        gridCardPanel.BackColor = Color.White;
        gridCardPanel.Controls.Add(seasonGrid);
        gridCardPanel.Dock = DockStyle.Fill;
        gridCardPanel.Location = new Point(24, 16);
        gridCardPanel.Name = "gridCardPanel";
        gridCardPanel.Padding = new Padding(12);
        gridCardPanel.Size = new Size(992, 556);
        gridCardPanel.TabIndex = 0;
        // 
        // seasonGrid
        // 
        seasonGrid.AllowUserToAddRows = false;
        seasonGrid.AllowUserToDeleteRows = false;
        seasonGrid.AllowUserToResizeRows = false;
        seasonGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        seasonGrid.BackgroundColor = Color.White;
        seasonGrid.BorderStyle = BorderStyle.None;
        seasonGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        seasonGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = Color.White;
        headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        headerStyle.ForeColor = Color.FromArgb(93, 105, 125);
        headerStyle.Padding = new Padding(12, 6, 12, 6);
        headerStyle.SelectionBackColor = Color.White;
        headerStyle.SelectionForeColor = Color.FromArgb(93, 105, 125);
        seasonGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        seasonGrid.ColumnHeadersHeight = 42;
        seasonGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        seasonGrid.Columns.AddRange(new DataGridViewColumn[] { colFolder, colStartDate, colEndDate, colStatus });
        defaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        defaultStyle.BackColor = Color.White;
        defaultStyle.Font = new Font("Segoe UI", 10F);
        defaultStyle.ForeColor = Color.FromArgb(51, 65, 85);
        defaultStyle.Padding = new Padding(12, 4, 12, 4);
        defaultStyle.SelectionBackColor = Color.FromArgb(227, 245, 241);
        defaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        seasonGrid.DefaultCellStyle = defaultStyle;
        seasonGrid.Dock = DockStyle.Fill;
        seasonGrid.EnableHeadersVisualStyles = false;
        seasonGrid.GridColor = Color.FromArgb(238, 242, 243);
        seasonGrid.Location = new Point(12, 12);
        seasonGrid.MultiSelect = false;
        seasonGrid.Name = "seasonGrid";
        seasonGrid.ReadOnly = true;
        seasonGrid.RowHeadersVisible = false;
        seasonGrid.RowTemplate.Height = 48;
        seasonGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        seasonGrid.Size = new Size(968, 532);
        seasonGrid.TabIndex = 0;
        // 
        // colFolder
        // 
        folderColStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        folderColStyle.ForeColor = Color.FromArgb(15, 23, 42);
        colFolder.DefaultCellStyle = folderColStyle;
        colFolder.FillWeight = 32F;
        colFolder.HeaderText = "THƯ MỤC";
        colFolder.Name = "colFolder";
        colFolder.ReadOnly = true;
        // 
        // colStartDate
        // 
        colStartDate.FillWeight = 22F;
        colStartDate.HeaderText = "TỪ NGÀY";
        colStartDate.Name = "colStartDate";
        colStartDate.ReadOnly = true;
        // 
        // colEndDate
        // 
        colEndDate.FillWeight = 22F;
        colEndDate.HeaderText = "ĐẾN NGÀY";
        colEndDate.Name = "colEndDate";
        colEndDate.ReadOnly = true;
        // 
        // colStatus
        // 
        colStatus.FillWeight = 24F;
        colStatus.HeaderText = "TRẠNG THÁI";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        // 
        // spacerPanel
        // 
        spacerPanel.BackColor = Color.Transparent;
        spacerPanel.Dock = DockStyle.Bottom;
        spacerPanel.Location = new Point(24, 572);
        spacerPanel.Name = "spacerPanel";
        spacerPanel.Size = new Size(992, 16);
        spacerPanel.TabIndex = 1;
        // 
        // formCardPanel
        // 
        formCardPanel.BackColor = Color.White;
        formCardPanel.Controls.Add(noteLabel);
        formCardPanel.Controls.Add(errorLabel);
        formCardPanel.Controls.Add(clearButton);
        formCardPanel.Controls.Add(saveButton);
        formCardPanel.Controls.Add(endDatePicker);
        formCardPanel.Controls.Add(endCaptionLabel);
        formCardPanel.Controls.Add(startDatePicker);
        formCardPanel.Controls.Add(startCaptionLabel);
        formCardPanel.Controls.Add(folderComboBox);
        formCardPanel.Controls.Add(folderCaptionLabel);
        formCardPanel.Controls.Add(formTitleLabel);
        formCardPanel.Dock = DockStyle.Bottom;
        formCardPanel.Location = new Point(24, 588);
        formCardPanel.Name = "formCardPanel";
        formCardPanel.Size = new Size(992, 188);
        formCardPanel.TabIndex = 2;
        // 
        // noteLabel
        // 
        noteLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        noteLabel.Font = new Font("Segoe UI", 8.5F);
        noteLabel.ForeColor = Color.FromArgb(93, 105, 125);
        noteLabel.Location = new Point(24, 152);
        noteLabel.Name = "noteLabel";
        noteLabel.Size = new Size(944, 30);
        noteLabel.TabIndex = 10;
        noteLabel.Text = "Chọn thư mục để đặt lịch.";
        // 
        // errorLabel
        // 
        errorLabel.AutoSize = true;
        errorLabel.BackColor = Color.FromArgb(255, 237, 222);
        errorLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        errorLabel.ForeColor = Color.FromArgb(194, 65, 12);
        errorLabel.Location = new Point(24, 152);
        errorLabel.Name = "errorLabel";
        errorLabel.Padding = new Padding(10, 5, 10, 5);
        errorLabel.Size = new Size(0, 27);
        errorLabel.TabIndex = 9;
        errorLabel.Visible = false;
        // 
        // clearButton
        // 
        clearButton.BackColor = Color.White;
        clearButton.BorderVisible = true;
        clearButton.CornerRadius = 8;
        clearButton.Cursor = Cursors.Hand;
        clearButton.FlatAppearance.BorderSize = 0;
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        clearButton.ForeColor = Color.FromArgb(15, 23, 42);
        clearButton.Location = new Point(174, 106);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(136, 36);
        clearButton.TabIndex = 8;
        clearButton.Text = "Gỡ lịch";
        clearButton.Enabled = false;
        clearButton.UseVisualStyleBackColor = false;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(15, 118, 110);
        saveButton.BorderVisible = false;
        saveButton.CornerRadius = 8;
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(24, 106);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(136, 36);
        saveButton.TabIndex = 7;
        saveButton.Text = "Lưu lịch";
        saveButton.Enabled = false;
        saveButton.UseVisualStyleBackColor = false;
        // 
        // endDatePicker
        // 
        endDatePicker.CustomFormat = "dd/MM/yyyy";
        endDatePicker.Font = new Font("Segoe UI", 10F);
        endDatePicker.Format = DateTimePickerFormat.Custom;
        endDatePicker.Location = new Point(499, 66);
        endDatePicker.Name = "endDatePicker";
        endDatePicker.Size = new Size(175, 25);
        endDatePicker.TabIndex = 6;
        // 
        // endCaptionLabel
        // 
        endCaptionLabel.AutoSize = true;
        endCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        endCaptionLabel.ForeColor = Color.FromArgb(15, 23, 42);
        endCaptionLabel.Location = new Point(499, 44);
        endCaptionLabel.Name = "endCaptionLabel";
        endCaptionLabel.Size = new Size(65, 17);
        endCaptionLabel.TabIndex = 5;
        endCaptionLabel.Text = "Đến ngày";
        // 
        // startDatePicker
        // 
        startDatePicker.CustomFormat = "dd/MM/yyyy";
        startDatePicker.Font = new Font("Segoe UI", 10F);
        startDatePicker.Format = DateTimePickerFormat.Custom;
        startDatePicker.Location = new Point(304, 66);
        startDatePicker.Name = "startDatePicker";
        startDatePicker.Size = new Size(175, 25);
        startDatePicker.TabIndex = 4;
        // 
        // startCaptionLabel
        // 
        startCaptionLabel.AutoSize = true;
        startCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        startCaptionLabel.ForeColor = Color.FromArgb(15, 23, 42);
        startCaptionLabel.Location = new Point(304, 44);
        startCaptionLabel.Name = "startCaptionLabel";
        startCaptionLabel.Size = new Size(59, 17);
        startCaptionLabel.TabIndex = 3;
        startCaptionLabel.Text = "Từ ngày";
        // 
        // folderComboBox
        // 
        folderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        folderComboBox.Font = new Font("Segoe UI", 10F);
        folderComboBox.FormattingEnabled = true;
        folderComboBox.Location = new Point(24, 66);
        folderComboBox.Name = "folderComboBox";
        folderComboBox.Size = new Size(260, 25);
        folderComboBox.TabIndex = 2;
        // 
        // folderCaptionLabel
        // 
        folderCaptionLabel.AutoSize = true;
        folderCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        folderCaptionLabel.ForeColor = Color.FromArgb(15, 23, 42);
        folderCaptionLabel.Location = new Point(24, 44);
        folderCaptionLabel.Name = "folderCaptionLabel";
        folderCaptionLabel.Size = new Size(63, 17);
        folderCaptionLabel.TabIndex = 1;
        folderCaptionLabel.Text = "Thư mục";
        // 
        // formTitleLabel
        // 
        formTitleLabel.AutoSize = true;
        formTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        formTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        formTitleLabel.Location = new Point(24, 14);
        formTitleLabel.Name = "formTitleLabel";
        formTitleLabel.Size = new Size(165, 20);
        formTitleLabel.TabIndex = 0;
        formTitleLabel.Text = "Đặt ngày cho thư mục";
        // 
        // AdminSeasonPanel
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(gridCardPanel);
        Controls.Add(spacerPanel);
        Controls.Add(formCardPanel);
        Name = "AdminSeasonPanel";
        Padding = new Padding(24, 16, 24, 24);
        Size = new Size(1040, 800);
        gridCardPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)seasonGrid).EndInit();
        formCardPanel.ResumeLayout(false);
        formCardPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private CardPanel gridCardPanel;
    private DataGridView seasonGrid;
    private DataGridViewTextBoxColumn colFolder;
    private DataGridViewTextBoxColumn colStartDate;
    private DataGridViewTextBoxColumn colEndDate;
    private DataGridViewTextBoxColumn colStatus;
    private Panel spacerPanel;
    private CardPanel formCardPanel;
    private Label formTitleLabel;
    private Label folderCaptionLabel;
    private ComboBox folderComboBox;
    private Label startCaptionLabel;
    private DateTimePicker startDatePicker;
    private Label endCaptionLabel;
    private DateTimePicker endDatePicker;
    private StudyButton saveButton;
    private StudyButton clearButton;
    private Label errorLabel;
    private Label noteLabel;
}
