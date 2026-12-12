namespace FlashcardsApp;

partial class FolderScreen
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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        leftPanel = new Panel();
        deleteFolderButton = new Button();
        renameFolderButton = new Button();
        newFolderButton = new StudyButton();
        folderListBox = new ListBox();
        labelFolder = new Label();
        rightPanel = new Panel();
        cardPanel = new CardPanel();
        searchPanel = new InputPanel();
        emptyLabel = new Label();
        wordGrid = new DataGridView();
        colWord = new DataGridViewTextBoxColumn();
        colMean = new DataGridViewTextBoxColumn();
        colPronunciation = new DataGridViewTextBoxColumn();
        colRating = new DataGridViewTextBoxColumn();
        editColumn = new DataGridViewButtonColumn();
        deleteColumn = new DataGridViewButtonColumn();
        searchTextBox = new TextBox();
        addWordButton = new StudyButton();
        importButton = new StudyButton();
        folderInfoLabel = new Label();
        folderTitleLabel = new Label();
        countLabel = new Label();
        studyFolderButton = new StudyButton();
        leftPanel.SuspendLayout();
        rightPanel.SuspendLayout();
        cardPanel.SuspendLayout();
        searchPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)wordGrid).BeginInit();
        SuspendLayout();
        // 
        // leftPanel
        // 
        leftPanel.BackColor = Color.FromArgb(247, 249, 250);
        leftPanel.Controls.Add(deleteFolderButton);
        leftPanel.Controls.Add(renameFolderButton);
        leftPanel.Controls.Add(newFolderButton);
        leftPanel.Controls.Add(folderListBox);
        leftPanel.Controls.Add(labelFolder);
        leftPanel.Dock = DockStyle.Left;
        leftPanel.Location = new Point(0, 0);
        leftPanel.Name = "leftPanel";
        leftPanel.Padding = new Padding(16);
        leftPanel.Size = new Size(260, 640);
        leftPanel.TabIndex = 0;
        // 
        // deleteFolderButton
        // 
        deleteFolderButton.AccessibleName = "Xóa thư mục";
        deleteFolderButton.BackColor = Color.FromArgb(227, 245, 241);
        deleteFolderButton.Cursor = Cursors.Hand;
        deleteFolderButton.FlatAppearance.BorderSize = 0;
        deleteFolderButton.FlatStyle = FlatStyle.Flat;
        deleteFolderButton.Font = new Font("Segoe UI", 9F);
        deleteFolderButton.ForeColor = Color.FromArgb(220, 38, 38);
        deleteFolderButton.Location = new Point(176, 62);
        deleteFolderButton.Name = "deleteFolderButton";
        deleteFolderButton.Size = new Size(24, 24);
        deleteFolderButton.TabIndex = 6;
        deleteFolderButton.UseVisualStyleBackColor = false;
        deleteFolderButton.Visible = false;
        // 
        // renameFolderButton
        // 
        renameFolderButton.AccessibleName = "Đổi tên thư mục";
        renameFolderButton.BackColor = Color.FromArgb(227, 245, 241);
        renameFolderButton.Cursor = Cursors.Hand;
        renameFolderButton.FlatAppearance.BorderSize = 0;
        renameFolderButton.FlatStyle = FlatStyle.Flat;
        renameFolderButton.Font = new Font("Segoe UI", 9F);
        renameFolderButton.ForeColor = Color.FromArgb(71, 85, 105);
        renameFolderButton.Location = new Point(150, 62);
        renameFolderButton.Name = "renameFolderButton";
        renameFolderButton.Size = new Size(24, 24);
        renameFolderButton.TabIndex = 5;
        renameFolderButton.UseVisualStyleBackColor = false;
        renameFolderButton.Visible = false;
        // 
        // newFolderButton
        // 
        newFolderButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        newFolderButton.BackColor = Color.White;
        newFolderButton.Font = new Font("Segoe UI", 9.5F);
        newFolderButton.ForeColor = Color.FromArgb(51, 65, 85);
        newFolderButton.Location = new Point(16, 450);
        newFolderButton.Name = "newFolderButton";
        newFolderButton.Size = new Size(228, 40);
        newFolderButton.TabIndex = 3;
        newFolderButton.Text = "+ Thư mục mới";
        // 
        // folderListBox
        // 
        folderListBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        folderListBox.BackColor = Color.FromArgb(247, 249, 250);
        folderListBox.BorderStyle = BorderStyle.None;
        folderListBox.DrawMode = DrawMode.OwnerDrawFixed;
        folderListBox.Font = new Font("Segoe UI", 10F);
        folderListBox.FormattingEnabled = true;
        folderListBox.ItemHeight = 48;
        folderListBox.Location = new Point(16, 58);
        folderListBox.Name = "folderListBox";
        folderListBox.Size = new Size(228, 370);
        folderListBox.TabIndex = 2;
        // 
        // labelFolder
        // 
        labelFolder.AutoSize = true;
        labelFolder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        labelFolder.ForeColor = Color.FromArgb(100, 116, 139);
        labelFolder.Location = new Point(16, 34);
        labelFolder.Name = "labelFolder";
        labelFolder.Size = new Size(62, 15);
        labelFolder.TabIndex = 1;
        labelFolder.Text = "THƯ MỤC";
        // 
        // rightPanel
        // 
        rightPanel.BackColor = Color.FromArgb(247, 249, 250);
        rightPanel.Controls.Add(folderTitleLabel);
        rightPanel.Controls.Add(folderInfoLabel);
        rightPanel.Controls.Add(studyFolderButton);
        rightPanel.Controls.Add(searchPanel);
        rightPanel.Controls.Add(importButton);
        rightPanel.Controls.Add(addWordButton);
        rightPanel.Controls.Add(cardPanel);
        rightPanel.Dock = DockStyle.Fill;
        rightPanel.Location = new Point(260, 0);
        rightPanel.Name = "rightPanel";
        rightPanel.Size = new Size(640, 640);
        rightPanel.TabIndex = 1;
        // 
        // cardPanel
        // 
        cardPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        cardPanel.BackColor = Color.White;
        cardPanel.Controls.Add(wordGrid);
        cardPanel.Controls.Add(emptyLabel);
        cardPanel.Location = new Point(32, 152);
        cardPanel.Name = "cardPanel";
        cardPanel.Padding = new Padding(10, 8, 10, 10);
        cardPanel.Size = new Size(576, 464);
        cardPanel.TabIndex = 0;
        // 
        // wordGrid
        // 
        wordGrid.AllowUserToAddRows = false;
        wordGrid.AllowUserToDeleteRows = false;
        wordGrid.Dock = DockStyle.Fill;
        wordGrid.BackgroundColor = Color.White;
        wordGrid.BorderStyle = BorderStyle.None;
        wordGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        wordGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.White;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 116, 139);
        dataGridViewCellStyle1.Padding = new Padding(8, 0, 8, 0);
        dataGridViewCellStyle1.SelectionBackColor = Color.White;
        dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(100, 116, 139);
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
        wordGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        wordGrid.ColumnHeadersHeight = 38;
        wordGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        wordGrid.Columns.AddRange(new DataGridViewColumn[] { colWord, colMean, colPronunciation, colRating, editColumn, deleteColumn });
        wordGrid.EnableHeadersVisualStyles = false;
        wordGrid.GridColor = Color.FromArgb(241, 245, 249);
        wordGrid.Location = new Point(10, 8);
        wordGrid.Name = "wordGrid";
        wordGrid.ReadOnly = true;
        wordGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        wordGrid.RowHeadersVisible = false;
        dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle7.BackColor = Color.White;
        dataGridViewCellStyle7.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle7.ForeColor = Color.FromArgb(30, 41, 59);
        dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(15, 23, 42);
        wordGrid.DefaultCellStyle = dataGridViewCellStyle7;
        wordGrid.RowTemplate.Height = 44;
        wordGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        wordGrid.Size = new Size(556, 446);
        wordGrid.TabIndex = 6;
        // 
        // colWord
        // 
        colWord.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
        colWord.DefaultCellStyle = dataGridViewCellStyle2;
        colWord.FillWeight = 30F;
        colWord.HeaderText = "TỪ";
        colWord.Name = "colWord";
        colWord.ReadOnly = true;
        // 
        // colMean
        // 
        colMean.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dataGridViewCellStyle8.Padding = new Padding(8, 0, 8, 0);
        colMean.DefaultCellStyle = dataGridViewCellStyle8;
        colMean.FillWeight = 28F;
        colMean.HeaderText = "NGHĨA";
        colMean.Name = "colMean";
        colMean.ReadOnly = true;
        // 
        // colPronunciation
        // 
        colPronunciation.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(100, 116, 139);
        dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
        colPronunciation.DefaultCellStyle = dataGridViewCellStyle3;
        colPronunciation.FillWeight = 24F;
        colPronunciation.HeaderText = "PHIÊN ÂM";
        colPronunciation.Name = "colPronunciation";
        colPronunciation.ReadOnly = true;
        // 
        // colRating
        // 
        colRating.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colRating.MinimumWidth = 104;
        colRating.Width = 104;
        colRating.HeaderText = "MỨC NHỚ";
        colRating.Name = "colRating";
        colRating.ReadOnly = true;
        // 
        // editColumn
        // 
        editColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle5.ForeColor = Color.FromArgb(71, 85, 105);
        editColumn.DefaultCellStyle = dataGridViewCellStyle5;
        editColumn.FlatStyle = FlatStyle.Flat;
        editColumn.HeaderText = "";
        editColumn.MinimumWidth = 44;
        editColumn.Name = "editColumn";
        editColumn.ReadOnly = true;
        editColumn.Text = "Sửa";
        editColumn.UseColumnTextForButtonValue = true;
        editColumn.Width = 44;
        // 
        // deleteColumn
        // 
        deleteColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(220, 38, 38);
        deleteColumn.DefaultCellStyle = dataGridViewCellStyle6;
        deleteColumn.FlatStyle = FlatStyle.Flat;
        deleteColumn.HeaderText = "";
        deleteColumn.MinimumWidth = 44;
        deleteColumn.Name = "deleteColumn";
        deleteColumn.ReadOnly = true;
        deleteColumn.Text = "Xóa";
        deleteColumn.UseColumnTextForButtonValue = true;
        deleteColumn.Width = 44;
        // 
        // emptyLabel
        // 
        emptyLabel.Dock = DockStyle.Fill;
        emptyLabel.Font = new Font("Segoe UI", 10.5F);
        emptyLabel.ForeColor = Color.FromArgb(100, 116, 139);
        emptyLabel.Location = new Point(12, 12);
        emptyLabel.Name = "emptyLabel";
        emptyLabel.Size = new Size(552, 440);
        emptyLabel.TabIndex = 7;
        emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
        emptyLabel.UseMnemonic = false;
        emptyLabel.Visible = false;
        // 
        // searchPanel
        // 
        searchPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        searchPanel.BackColor = Color.White;
        searchPanel.Controls.Add(searchTextBox);
        searchPanel.Controls.Add(countLabel);
        searchPanel.IconName = "search";
        searchPanel.Padding = new Padding(4, 4, 14, 4);
        searchPanel.Location = new Point(32, 98);
        searchPanel.Name = "searchPanel";
        searchPanel.Size = new Size(318, 40);
        searchPanel.TabIndex = 5;
        // 
        // searchTextBox
        // 
        searchTextBox.AccessibleName = "Tìm từ";
        searchTextBox.BackColor = Color.White;
        searchTextBox.BorderStyle = BorderStyle.None;
        searchTextBox.Font = new Font("Segoe UI", 10F);
        searchTextBox.Location = new Point(40, 10);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "Tìm theo từ hoặc nghĩa, ví dụ: tò mò";
        searchTextBox.Size = new Size(262, 18);
        searchTextBox.TabIndex = 0;
        // 
        // addWordButton
        // 
        addWordButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        addWordButton.BackColor = Color.White;
        addWordButton.Font = new Font("Segoe UI", 9.5F);
        addWordButton.ForeColor = Color.FromArgb(51, 65, 85);
        addWordButton.Location = new Point(502, 98);
        addWordButton.Name = "addWordButton";
        addWordButton.Size = new Size(106, 40);
        addWordButton.TabIndex = 4;
        addWordButton.Text = "+ Thêm từ";
        // 
        // importButton
        // 
        importButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        importButton.BackColor = Color.White;
        importButton.Font = new Font("Segoe UI", 9.5F);
        importButton.ForeColor = Color.FromArgb(51, 65, 85);
        importButton.Location = new Point(362, 98);
        importButton.Name = "importButton";
        importButton.Size = new Size(128, 40);
        importButton.TabIndex = 3;
        importButton.Text = "Nhập nhiều từ";
        // 
        // folderInfoLabel
        // 
        folderInfoLabel.AutoSize = true;
        folderInfoLabel.Font = new Font("Segoe UI", 9.5F);
        folderInfoLabel.ForeColor = Color.FromArgb(100, 116, 139);
        folderInfoLabel.Location = new Point(30, 60);
        folderInfoLabel.Name = "folderInfoLabel";
        folderInfoLabel.Size = new Size(218, 17);
        folderInfoLabel.TabIndex = 2;
        folderInfoLabel.Text = "0 từ · đã nhớ 0 · đang trong sổ lỗi 0";
        // 
        // folderTitleLabel
        // 
        folderTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        folderTitleLabel.AutoEllipsis = true;
        folderTitleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        folderTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        folderTitleLabel.Location = new Point(27, 22);
        folderTitleLabel.Name = "folderTitleLabel";
        folderTitleLabel.Size = new Size(400, 36);
        folderTitleLabel.UseMnemonic = false;
        folderTitleLabel.TabIndex = 0;
        folderTitleLabel.Text = "Tên thư mục";
        // 
        // countLabel
        // 
        countLabel.Dock = DockStyle.Right;
        countLabel.Font = new Font("Segoe UI", 9.5F);
        countLabel.ForeColor = Color.FromArgb(100, 116, 139);
        countLabel.Location = new Point(234, 0);
        countLabel.Padding = new Padding(8, 0, 0, 0);
        countLabel.TextAlign = ContentAlignment.MiddleRight;
        countLabel.Name = "countLabel";
        countLabel.Size = new Size(96, 32);
        countLabel.TabIndex = 0;
        countLabel.Text = "8 / 24 từ";
        countLabel.Visible = false;
        // 
        // studyFolderButton
        // 
        studyFolderButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        studyFolderButton.BackColor = Color.FromArgb(15, 118, 110);
        studyFolderButton.BorderVisible = false;
        studyFolderButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        studyFolderButton.ForeColor = Color.White;
        studyFolderButton.Location = new Point(440, 28);
        studyFolderButton.Name = "studyFolderButton";
        studyFolderButton.Size = new Size(168, 42);
        studyFolderButton.TabIndex = 1;
        studyFolderButton.Text = "Học thư mục này";
        // 
        // FolderScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(rightPanel);
        Controls.Add(leftPanel);
        Name = "FolderScreen";
        Size = new Size(900, 640);
        leftPanel.ResumeLayout(false);
        leftPanel.PerformLayout();
        rightPanel.ResumeLayout(false);
        rightPanel.PerformLayout();
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        cardPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)wordGrid).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel leftPanel;
    private Panel rightPanel;
    private CardPanel cardPanel;
    private InputPanel searchPanel;
    private Label emptyLabel;
    private Label labelFolder;
    private ListBox folderListBox;
    private StudyButton newFolderButton;
    private Button renameFolderButton;
    private Button deleteFolderButton;
    private Label folderTitleLabel;
    private Label folderInfoLabel;
    private StudyButton addWordButton;
    private StudyButton importButton;
    private TextBox searchTextBox;
    private DataGridView wordGrid;
    private Label countLabel;
    private StudyButton studyFolderButton;
    private DataGridViewTextBoxColumn colWord;
    private DataGridViewTextBoxColumn colMean;
    private DataGridViewTextBoxColumn colPronunciation;
    private DataGridViewTextBoxColumn colRating;
    private DataGridViewButtonColumn editColumn;
    private DataGridViewButtonColumn deleteColumn;
}
