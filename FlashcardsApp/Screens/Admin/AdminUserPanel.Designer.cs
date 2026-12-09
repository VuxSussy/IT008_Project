using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace FlashcardsApp;

partial class AdminUserPanel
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
        userGrid = new DataGridView();
        username = new DataGridViewTextBoxColumn();
        createdAt = new DataGridViewTextBoxColumn();
        streak = new DataGridViewTextBoxColumn();
        score = new DataGridViewTextBoxColumn();
        bestRush = new DataGridViewTextBoxColumn();
        todayChallenge = new DataGridViewTextBoxColumn();
        pnlTable = new Panel();
        button_ResetPassword = new Button();
        ((System.ComponentModel.ISupportInitialize)userGrid).BeginInit();
        pnlTable.SuspendLayout();
        SuspendLayout();
        // 
        // userGrid
        // 
        userGrid.AllowUserToAddRows = false;
        userGrid.AllowUserToDeleteRows = false;
        userGrid.AllowUserToResizeColumns = false;
        userGrid.AllowUserToResizeRows = false;
        userGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        userGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        userGrid.BackgroundColor = Color.White;
        userGrid.BorderStyle = BorderStyle.None;
        userGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        userGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.White;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle1.Padding = new Padding(15, 12, 15, 12);
        dataGridViewCellStyle1.SelectionBackColor = Color.White;
        dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
        userGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        userGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        userGrid.Columns.AddRange(new DataGridViewColumn[] { username, createdAt, streak, score, bestRush, todayChallenge });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle3.Padding = new Padding(15);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(227, 245, 241);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        userGrid.DefaultCellStyle = dataGridViewCellStyle3;
        userGrid.Dock = DockStyle.Fill;
        userGrid.EnableHeadersVisualStyles = false;
        userGrid.GridColor = Color.FromArgb(238, 242, 243);
        userGrid.Location = new Point(0, 0);
        userGrid.Name = "userGrid";
        userGrid.ReadOnly = true;
        userGrid.RowHeadersVisible = false;
        userGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
        userGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        userGrid.Size = new Size(1038, 363);
        userGrid.TabIndex = 1;
        // 
        // username
        // 
        username.DataPropertyName = "Username";
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.White;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle2.Padding = new Padding(15);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(227, 245, 241);
        dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        username.DefaultCellStyle = dataGridViewCellStyle2;
        username.HeaderText = "TÊN";
        username.Name = "username";
        username.ReadOnly = true;
        // 
        // createdAt
        // 
        createdAt.DataPropertyName = "CreatedAt";
        createdAt.FillWeight = 130F;
        createdAt.HeaderText = "NGÀY TẠO";
        createdAt.Name = "createdAt";
        createdAt.ReadOnly = true;
        // 
        // streak
        // 
        streak.DataPropertyName = "Streak";
        streak.HeaderText = "CHUỖI NGÀY";
        streak.Name = "streak";
        streak.ReadOnly = true;
        // 
        // score
        // 
        score.DataPropertyName = "LearnedCount";
        score.HeaderText = "ĐÃ NHỚ";
        score.Name = "score";
        score.ReadOnly = true;
        // 
        // bestRush
        // 
        bestRush.DataPropertyName = "BestRush";
        bestRush.FillWeight = 130F;
        bestRush.HeaderText = "KỶ LỤC ĐUA TỪ";
        bestRush.Name = "bestRush";
        bestRush.ReadOnly = true;
        // 
        // todayChallenge
        // 
        todayChallenge.DataPropertyName = "TodayScore";
        todayChallenge.FillWeight = 150F;
        todayChallenge.HeaderText = "THỬ THÁCH HÔM NAY";
        todayChallenge.Name = "todayChallenge";
        todayChallenge.ReadOnly = true;
        // 
        // pnlTable
        // 
        pnlTable.AutoScroll = true;
        pnlTable.BackColor = Color.FromArgb(224, 229, 235);
        pnlTable.Controls.Add(userGrid);
        pnlTable.Dock = DockStyle.Top;
        pnlTable.Location = new Point(1, 1);
        pnlTable.Name = "pnlTable";
        pnlTable.Size = new Size(1038, 363);
        pnlTable.TabIndex = 1;
        // 
        // button_ResetPassword
        // 
        button_ResetPassword.BackColor = Color.FromArgb(15, 118, 110);
        button_ResetPassword.FlatAppearance.BorderSize = 0;
        button_ResetPassword.FlatAppearance.MouseDownBackColor = Color.FromArgb(10, 113, 115);
        button_ResetPassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 108, 100);
        button_ResetPassword.FlatStyle = FlatStyle.Flat;
        button_ResetPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        button_ResetPassword.ForeColor = Color.White;
        button_ResetPassword.Location = new Point(4, 391);
        button_ResetPassword.Name = "button_ResetPassword";
        button_ResetPassword.Size = new Size(175, 40);
        button_ResetPassword.TabIndex = 2;
        button_ResetPassword.Text = "Đặt lại mật khẩu";
        button_ResetPassword.UseVisualStyleBackColor = false;
        button_ResetPassword.Click += button_ResetPassword_Click;
        // 
        // AdminUserPanel
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(button_ResetPassword);
        Controls.Add(pnlTable);
        Name = "AdminUserPanel";
        Padding = new Padding(1);
        Size = new Size(1040, 800);
        ((System.ComponentModel.ISupportInitialize)userGrid).EndInit();
        pnlTable.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DataGridView userGrid;
    private Panel pnlTable;
    private DataGridViewTextBoxColumn username;
    private DataGridViewTextBoxColumn createdAt;
    private DataGridViewTextBoxColumn streak;
    private DataGridViewTextBoxColumn score;
    private DataGridViewTextBoxColumn bestRush;
    private DataGridViewTextBoxColumn todayChallenge;
    private Button button_ResetPassword;
}
