namespace FlashcardsApp;

partial class LeaderboardScreen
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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        pageLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        emptyLabel = new Label();
        titleLabel = new Label();
        rankGrid = new DataGridView();
        rank = new DataGridViewTextBoxColumn();
        username = new DataGridViewTextBoxColumn();
        score = new DataGridViewTextBoxColumn();
        detail = new DataGridViewTextBoxColumn();
        todayButton = new StudyButton();
        weekButton = new StudyButton();
        rushButton = new StudyButton();
        streakButton = new StudyButton();
        gridPanel = new CardPanel();
        yourRankpanel = new CardPanel();
        flowLayoutPanel1 = new FlowLayoutPanel();
        labelYourRank = new ChipLabel();
        labelRankNumber = new Label();
        ((System.ComponentModel.ISupportInitialize)rankGrid).BeginInit();
        pageLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        gridPanel.SuspendLayout();
        yourRankpanel.SuspendLayout();
        flowLayoutPanel1.SuspendLayout();
        SuspendLayout();
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        titleLabel.Location = new Point(61, 36);
        titleLabel.Margin = new Padding(0);
        titleLabel.Padding = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(299, 51);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Bảng xếp hạng";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // rankGrid
        // 
        rankGrid.AllowUserToAddRows = false;
        rankGrid.AllowUserToDeleteRows = false;
        rankGrid.AllowUserToResizeColumns = false;
        rankGrid.AllowUserToResizeRows = false;
        rankGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        rankGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        rankGrid.BackgroundColor = Color.White;
        rankGrid.BorderStyle = BorderStyle.None;
        rankGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        rankGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.White;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle1.Padding = new Padding(10);
        dataGridViewCellStyle1.SelectionBackColor = Color.White;
        dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
        rankGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        rankGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        rankGrid.Columns.AddRange(new DataGridViewColumn[] { rank, username, score, detail });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle3.Padding = new Padding(10);
        dataGridViewCellStyle3.SelectionBackColor = Color.White;
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        rankGrid.DefaultCellStyle = dataGridViewCellStyle3;
        rankGrid.Dock = DockStyle.Fill;
        rankGrid.EnableHeadersVisualStyles = false;
        rankGrid.GridColor = Color.FromArgb(238, 242, 243);
        rankGrid.Location = new Point(6, 6);
        rankGrid.Name = "rankGrid";
        rankGrid.ReadOnly = true;
        rankGrid.RowHeadersVisible = false;
        rankGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        rankGrid.Size = new Size(900, 404);
        rankGrid.TabIndex = 0;
        // 
        // rank
        // 
        rank.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        rank.DataPropertyName = "Rank";
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        rank.DefaultCellStyle = dataGridViewCellStyle2;
        rank.HeaderText = "HẠNG";
        rank.Name = "rank";
        rank.ReadOnly = true;
        rank.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // username
        // 
        username.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        username.DataPropertyName = "Username";
        username.FillWeight = 400F;
        username.HeaderText = "TÊN";
        username.Name = "username";
        username.ReadOnly = true;
        username.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // score
        // 
        score.DataPropertyName = "Score";
        score.FillWeight = 200F;
        score.HeaderText = "ĐIỂM";
        score.Name = "score";
        score.ReadOnly = true;
        score.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // detail
        // 
        detail.DataPropertyName = "Detail";
        detail.FillWeight = 250F;
        detail.HeaderText = "CHI TIẾT";
        detail.Name = "detail";
        detail.ReadOnly = true;
        detail.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // todayButton
        // 
        todayButton.BackColor = Color.White;
        todayButton.Dock = DockStyle.Fill;
        todayButton.Font = new Font("Segoe UI", 10F);
        todayButton.Margin = new Padding(6, 0, 0, 0);
        todayButton.ForeColor = Color.FromArgb(15, 23, 42);
        todayButton.Name = "todayButton";
        todayButton.TabIndex = 6;
        todayButton.Text = "Hôm nay";
        todayButton.Click += todayButton_Click;
        // 
        // weekButton
        // 
        weekButton.BackColor = Color.White;
        weekButton.Dock = DockStyle.Fill;
        weekButton.Font = new Font("Segoe UI", 10F);
        weekButton.Margin = new Padding(6, 0, 0, 0);
        weekButton.ForeColor = Color.FromArgb(15, 23, 42);
        weekButton.Name = "weekButton";
        weekButton.TabIndex = 7;
        weekButton.Text = "7 ngày";
        weekButton.Click += weekButton_Click;
        // 
        // rushButton
        // 
        rushButton.BackColor = Color.White;
        rushButton.Dock = DockStyle.Fill;
        rushButton.Font = new Font("Segoe UI", 10F);
        rushButton.Margin = new Padding(6, 0, 0, 0);
        rushButton.ForeColor = Color.FromArgb(15, 23, 42);
        rushButton.Name = "rushButton";
        rushButton.TabIndex = 8;
        rushButton.Text = "Đua từ";
        rushButton.Click += rushButton_Click;
        // 
        // streakButton
        // 
        streakButton.BackColor = Color.White;
        streakButton.Dock = DockStyle.Fill;
        streakButton.Font = new Font("Segoe UI", 10F);
        streakButton.Margin = new Padding(6, 0, 0, 0);
        streakButton.ForeColor = Color.FromArgb(15, 23, 42);
        streakButton.Name = "streakButton";
        streakButton.TabIndex = 9;
        streakButton.Text = "Chuỗi ngày";
        streakButton.Click += streakButton_Click;
        // 
        // gridPanel
        // 
        gridPanel.Dock = DockStyle.Fill;
        gridPanel.Margin = new Padding(0);
        gridPanel.BackColor = Color.White;
        gridPanel.Controls.Add(rankGrid);
        gridPanel.Controls.Add(emptyLabel);
        gridPanel.Name = "gridPanel";
        gridPanel.Padding = new Padding(6);
        gridPanel.TabIndex = 10;
        // 
        // yourRankpanel
        // 
        yourRankpanel.Dock = DockStyle.Top;
        yourRankpanel.Margin = new Padding(0, 12, 0, 0);
        yourRankpanel.BackColor = Color.White;
        yourRankpanel.Controls.Add(flowLayoutPanel1);
        yourRankpanel.Name = "yourRankpanel";
        yourRankpanel.Padding = new Padding(10);
        yourRankpanel.Size = new Size(790, 53);
        yourRankpanel.TabIndex = 11;
        // 
        // flowLayoutPanel1
        // 
        flowLayoutPanel1.AutoSize = true;
        flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flowLayoutPanel1.BackColor = Color.White;
        flowLayoutPanel1.Controls.Add(labelYourRank);
        flowLayoutPanel1.Controls.Add(labelRankNumber);
        flowLayoutPanel1.Dock = DockStyle.Left;
        flowLayoutPanel1.ForeColor = SystemColors.ControlText;
        flowLayoutPanel1.Location = new Point(10, 10);
        flowLayoutPanel1.Name = "flowLayoutPanel1";
        flowLayoutPanel1.Size = new Size(213, 33);
        flowLayoutPanel1.TabIndex = 14;
        flowLayoutPanel1.WrapContents = false;
        // 
        // labelYourRank
        // 
        labelYourRank.BackColor = Color.White;
        labelYourRank.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        labelYourRank.ForeColor = Color.FromArgb(15, 23, 42);
        labelYourRank.IconColor = Color.FromArgb(55, 73, 92);
        labelYourRank.IconName = "trophy";
        labelYourRank.Location = new Point(3, 3);
        labelYourRank.Margin = new Padding(3);
        labelYourRank.Name = "labelYourRank";
        labelYourRank.Size = new Size(167, 27);
        labelYourRank.TabIndex = 13;
        labelYourRank.Text = "Bạn đang ở Hạng";
        labelYourRank.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // labelRankNumber
        // 
        labelRankNumber.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        labelRankNumber.AutoSize = true;
        labelRankNumber.BackColor = Color.White;
        labelRankNumber.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        labelRankNumber.ForeColor = Color.FromArgb(15, 23, 42);
        labelRankNumber.Location = new Point(176, 5);
        labelRankNumber.Margin = new Padding(3, 5, 3, 6);
        labelRankNumber.Name = "labelRankNumber";
        labelRankNumber.Size = new Size(34, 25);
        labelRankNumber.TabIndex = 1;
        labelRankNumber.Text = "10";
        // 
        // emptyLabel
        // 
        emptyLabel.Dock = DockStyle.Fill;
        emptyLabel.Font = new Font("Segoe UI", 10.5F);
        emptyLabel.ForeColor = Color.FromArgb(100, 116, 139);
        emptyLabel.Name = "emptyLabel";
        emptyLabel.TabIndex = 1;
        emptyLabel.Text = "Chưa có ai trong bảng này.";
        emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
        emptyLabel.Visible = false;
        // 
        // headerLayout
        // 
        headerLayout.ColumnCount = 5;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(todayButton, 1, 0);
        headerLayout.Controls.Add(weekButton, 2, 0);
        headerLayout.Controls.Add(rushButton, 3, 0);
        headerLayout.Controls.Add(streakButton, 4, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = new Padding(0, 0, 0, 18);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.TabIndex = 0;
        // 
        // pageLayout
        // 
        pageLayout.ColumnCount = 3;
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 790F));
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pageLayout.Controls.Add(headerLayout, 1, 0);
        pageLayout.Controls.Add(gridPanel, 1, 1);
        pageLayout.Controls.Add(yourRankpanel, 1, 2);
        pageLayout.Dock = DockStyle.Fill;
        pageLayout.Name = "pageLayout";
        pageLayout.Padding = new Padding(24, 26, 24, 24);
        pageLayout.RowCount = 3;
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 420F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageLayout.TabIndex = 0;
        pageLayout.Resize += pageLayout_Resize;
        // 
        // LeaderboardScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(pageLayout);
        Name = "LeaderboardScreen";
        Size = new Size(1040, 800);
        Load += LeaderboardScreen_Load;
        ((System.ComponentModel.ISupportInitialize)rankGrid).EndInit();
        gridPanel.ResumeLayout(false);
        yourRankpanel.ResumeLayout(false);
        yourRankpanel.PerformLayout();
        flowLayoutPanel1.ResumeLayout(false);
        flowLayoutPanel1.PerformLayout();
        headerLayout.ResumeLayout(false);
        pageLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
    private TableLayoutPanel pageLayout;
    private TableLayoutPanel headerLayout;
    private Label emptyLabel;
    private Label titleLabel;
    private DataGridView rankGrid;
    private StudyButton todayButton;
    private StudyButton weekButton;
    private StudyButton rushButton;
    private StudyButton streakButton;
    private CardPanel gridPanel;
    private DataGridViewTextBoxColumn rank;
    private DataGridViewTextBoxColumn username;
    private DataGridViewTextBoxColumn score;
    private DataGridViewTextBoxColumn detail;
    private CardPanel yourRankpanel;
    private Label labelRankNumber;
    private ChipLabel labelYourRank;
    private FlowLayoutPanel flowLayoutPanel1;
}
