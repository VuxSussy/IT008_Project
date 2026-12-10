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
        cardPanel1 = new CardPanel();
        ((System.ComponentModel.ISupportInitialize)rankGrid).BeginInit();
        cardPanel1.SuspendLayout();
        SuspendLayout();
        // 
        // label_tittle
        // 
        label_tittle.AutoSize = true;
        label_tittle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label_tittle.ForeColor = SystemColors.ControlText;
        label_tittle.Location = new Point(55, 30);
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
        dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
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
        rankGrid.Size = new Size(912, 404);
        rankGrid.TabIndex = 0;
        // 
        // rank
        // 
        rank.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        rank.DataPropertyName = "Rank";
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        rank.DefaultCellStyle = dataGridViewCellStyle2;
        rank.FillWeight = 150F;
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
        // cardPanel1
        // 
        cardPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cardPanel1.BackColor = Color.White;
        cardPanel1.Controls.Add(rankGrid);
        cardPanel1.Location = new Point(57, 188);
        cardPanel1.Name = "cardPanel1";
        cardPanel1.Padding = new Padding(6);
        cardPanel1.Size = new Size(924, 416);
        cardPanel1.TabIndex = 10;
        // 
        // LeaderboardScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(cardPanel1);
        Controls.Add(streakButton);
        Controls.Add(rushButton);
        Controls.Add(weekButton);
        Controls.Add(todayButton);
        Controls.Add(label_tittle);
        Name = "LeaderboardScreen";
        Size = new Size(1040, 800);
        Load += LeaderboardScreen_Load;
        ((System.ComponentModel.ISupportInitialize)rankGrid).EndInit();
        cardPanel1.ResumeLayout(false);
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
    private CardPanel cardPanel1;
    private DataGridViewTextBoxColumn rank;
    private DataGridViewTextBoxColumn username;
    private DataGridViewTextBoxColumn score;
    private DataGridViewTextBoxColumn detail;
}
