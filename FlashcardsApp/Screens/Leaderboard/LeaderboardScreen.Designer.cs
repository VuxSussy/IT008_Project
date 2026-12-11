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
        label_tittle = new Label();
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
        gridPanel.SuspendLayout();
        yourRankpanel.SuspendLayout();
        flowLayoutPanel1.SuspendLayout();
        SuspendLayout();
        // 
        // label_tittle
        // 
        label_tittle.AutoSize = true;
        label_tittle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label_tittle.ForeColor = SystemColors.ControlText;
        label_tittle.Location = new Point(61, 36);
        label_tittle.Margin = new Padding(0);
        label_tittle.Name = "label_tittle";
        label_tittle.Size = new Size(299, 51);
        label_tittle.TabIndex = 1;
        label_tittle.Text = "Bảng Xếp Hạng";
        label_tittle.TextAlign = ContentAlignment.MiddleLeft;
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
        todayButton.CornerRadius = 14;
        todayButton.FlatAppearance.BorderSize = 0;
        todayButton.FlatStyle = FlatStyle.Flat;
        todayButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
        todayButton.ForeColor = Color.FromArgb(15, 23, 42);
        todayButton.Location = new Point(57, 134);
        todayButton.Name = "todayButton";
        todayButton.Size = new Size(124, 40);
        todayButton.TabIndex = 6;
        todayButton.Text = "Hôm nay";
        todayButton.UseVisualStyleBackColor = false;
        todayButton.Click += todayButton_Click;
        // 
        // weekButton
        // 
        weekButton.BackColor = Color.White;
        weekButton.CornerRadius = 14;
        weekButton.FlatAppearance.BorderSize = 0;
        weekButton.FlatStyle = FlatStyle.Flat;
        weekButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
        weekButton.ForeColor = Color.FromArgb(15, 23, 42);
        weekButton.Location = new Point(187, 134);
        weekButton.Name = "weekButton";
        weekButton.Size = new Size(124, 40);
        weekButton.TabIndex = 7;
        weekButton.Text = "7 ngày";
        weekButton.UseVisualStyleBackColor = false;
        weekButton.Click += weekButton_Click;
        // 
        // rushButton
        // 
        rushButton.BackColor = Color.White;
        rushButton.CornerRadius = 14;
        rushButton.FlatAppearance.BorderSize = 0;
        rushButton.FlatStyle = FlatStyle.Flat;
        rushButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
        rushButton.ForeColor = Color.FromArgb(15, 23, 42);
        rushButton.Location = new Point(317, 134);
        rushButton.Name = "rushButton";
        rushButton.Size = new Size(124, 40);
        rushButton.TabIndex = 8;
        rushButton.Text = "Đua từ";
        rushButton.UseVisualStyleBackColor = false;
        rushButton.Click += rushButton_Click;
        // 
        // streakButton
        // 
        streakButton.BackColor = Color.White;
        streakButton.CornerRadius = 14;
        streakButton.FlatAppearance.BorderSize = 0;
        streakButton.FlatStyle = FlatStyle.Flat;
        streakButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
        streakButton.ForeColor = Color.FromArgb(15, 23, 42);
        streakButton.Location = new Point(447, 134);
        streakButton.Name = "streakButton";
        streakButton.Size = new Size(124, 40);
        streakButton.TabIndex = 9;
        streakButton.Text = "Chuỗi ngày";
        streakButton.UseVisualStyleBackColor = false;
        streakButton.Click += streakButton_Click;
        // 
        // gridPanel
        // 
        gridPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        gridPanel.BackColor = Color.White;
        gridPanel.Controls.Add(rankGrid);
        gridPanel.Location = new Point(63, 194);
        gridPanel.Name = "gridPanel";
        gridPanel.Padding = new Padding(6);
        gridPanel.Size = new Size(912, 416);
        gridPanel.TabIndex = 10;
        // 
        // yourRankpanel
        // 
        yourRankpanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        yourRankpanel.BackColor = Color.White;
        yourRankpanel.Controls.Add(flowLayoutPanel1);
        yourRankpanel.Location = new Point(63, 625);
        yourRankpanel.Name = "yourRankpanel";
        yourRankpanel.Padding = new Padding(10);
        yourRankpanel.Size = new Size(912, 53);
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
        // LeaderboardScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(yourRankpanel);
        Controls.Add(gridPanel);
        Controls.Add(streakButton);
        Controls.Add(rushButton);
        Controls.Add(weekButton);
        Controls.Add(todayButton);
        Controls.Add(label_tittle);
        Name = "LeaderboardScreen";
        Padding = new Padding(6);
        Size = new Size(1040, 800);
        Load += LeaderboardScreen_Load;
        ((System.ComponentModel.ISupportInitialize)rankGrid).EndInit();
        gridPanel.ResumeLayout(false);
        yourRankpanel.ResumeLayout(false);
        yourRankpanel.PerformLayout();
        flowLayoutPanel1.ResumeLayout(false);
        flowLayoutPanel1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
    private Label label_tittle;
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
