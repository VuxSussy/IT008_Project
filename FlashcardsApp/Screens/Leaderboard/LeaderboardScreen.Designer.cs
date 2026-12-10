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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        panelGrid = new Panel();
        label_tittle = new Label();
        todayButton = new Button();
        weekButton = new Button();
        rushButton = new Button();
        streakButton = new Button();
        rankGrid = new DataGridView();
        rank = new DataGridViewTextBoxColumn();
        username = new DataGridViewTextBoxColumn();
        score = new DataGridViewTextBoxColumn();
        detail = new DataGridViewTextBoxColumn();
        panelGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)rankGrid).BeginInit();
        SuspendLayout();
        // 
        // panelGrid
        // 
        panelGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        panelGrid.BackColor = Color.FromArgb(224, 229, 235);
        panelGrid.Controls.Add(rankGrid);
        panelGrid.Location = new Point(55, 195);
        panelGrid.Name = "panelGrid";
        panelGrid.Padding = new Padding(1);
        panelGrid.Size = new Size(929, 423);
        panelGrid.TabIndex = 0;
        // 
        // label_tittle
        // 
        label_tittle.AutoSize = true;
        label_tittle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label_tittle.ForeColor = SystemColors.ControlText;
        label_tittle.Location = new Point(55, 29);
        label_tittle.Margin = new Padding(0);
        label_tittle.Name = "label_tittle";
        label_tittle.Size = new Size(299, 51);
        label_tittle.TabIndex = 1;
        label_tittle.Text = "Bảng Xếp Hạng";
        label_tittle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // todayButton
        // 
        todayButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        todayButton.Location = new Point(55, 132);
        todayButton.Name = "todayButton";
        todayButton.Size = new Size(113, 41);
        todayButton.TabIndex = 2;
        todayButton.Text = "Hôm nay";
        todayButton.UseVisualStyleBackColor = true;
        todayButton.Click += todayButton_Click;
        // 
        // weekButton
        // 
        weekButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        weekButton.Location = new Point(185, 132);
        weekButton.Name = "weekButton";
        weekButton.Size = new Size(113, 41);
        weekButton.TabIndex = 3;
        weekButton.Text = "7 ngày";
        weekButton.UseVisualStyleBackColor = true;
        weekButton.Click += weekButton_Click;
        // 
        // rushButton
        // 
        rushButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        rushButton.Location = new Point(315, 132);
        rushButton.Name = "rushButton";
        rushButton.Size = new Size(113, 41);
        rushButton.TabIndex = 4;
        rushButton.Text = "Đua từ";
        rushButton.UseVisualStyleBackColor = true;
        rushButton.Click += rushButton_Click;
        // 
        // streakButton
        // 
        streakButton.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        streakButton.Location = new Point(445, 132);
        streakButton.Name = "streakButton";
        streakButton.Size = new Size(113, 41);
        streakButton.TabIndex = 5;
        streakButton.Text = "Chuỗi ngày";
        streakButton.UseVisualStyleBackColor = true;
        streakButton.Click += streakButton_Click;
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
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle3.Padding = new Padding(10);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(227, 245, 241);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        rankGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
        rankGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        rankGrid.Columns.AddRange(new DataGridViewColumn[] { rank, username, score, detail });
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = Color.White;
        dataGridViewCellStyle4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle4.ForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle4.Padding = new Padding(10);
        dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(207, 225, 221);
        dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
        rankGrid.DefaultCellStyle = dataGridViewCellStyle4;
        rankGrid.Dock = DockStyle.Fill;
        rankGrid.EnableHeadersVisualStyles = false;
        rankGrid.GridColor = Color.FromArgb(238, 242, 243);
        rankGrid.Location = new Point(1, 1);
        rankGrid.Name = "rankGrid";
        rankGrid.ReadOnly = true;
        rankGrid.RowHeadersVisible = false;
        rankGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        rankGrid.Size = new Size(927, 421);
        rankGrid.TabIndex = 0;
        rankGrid.CellContentClick += userGrid_CellContentClick;
        // 
        // rank
        // 
        rank.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        rank.FillWeight = 150F;
        rank.HeaderText = "HẠNG";
        rank.Name = "rank";
        rank.ReadOnly = true;
        // 
        // username
        // 
        username.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        username.FillWeight = 400F;
        username.HeaderText = "TÊN";
        username.Name = "username";
        username.ReadOnly = true;
        // 
        // score
        // 
        score.FillWeight = 200F;
        score.HeaderText = "ĐIỂM";
        score.Name = "score";
        score.ReadOnly = true;
        // 
        // detail
        // 
        detail.FillWeight = 250F;
        detail.HeaderText = "CHI TIẾT";
        detail.Name = "detail";
        detail.ReadOnly = true;
        // 
        // LeaderboardScreen
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(streakButton);
        Controls.Add(rushButton);
        Controls.Add(weekButton);
        Controls.Add(todayButton);
        Controls.Add(label_tittle);
        Controls.Add(panelGrid);
        Name = "LeaderboardScreen";
        Size = new Size(1040, 800);
        panelGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)rankGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel panelGrid;
    private Label label_tittle;
    private Button todayButton;
    private Button weekButton;
    private Button rushButton;
    private Button streakButton;
    private DataGridView rankGrid;
    private DataGridViewTextBoxColumn rank;
    private DataGridViewTextBoxColumn username;
    private DataGridViewTextBoxColumn score;
    private DataGridViewTextBoxColumn detail;
}
