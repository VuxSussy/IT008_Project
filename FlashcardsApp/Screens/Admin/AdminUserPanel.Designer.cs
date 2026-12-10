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
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        userGrid = new DataGridView();
        username = new DataGridViewTextBoxColumn();
        createdAt = new DataGridViewTextBoxColumn();
        streak = new DataGridViewTextBoxColumn();
        score = new DataGridViewTextBoxColumn();
        bestRush = new DataGridViewTextBoxColumn();
        todayChallenge = new DataGridViewTextBoxColumn();
        button_ResetPassword = new StudyButton();
        cardPanel1 = new CardPanel();
        ((System.ComponentModel.ISupportInitialize)userGrid).BeginInit();
        cardPanel1.SuspendLayout();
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
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = Color.White;
        dataGridViewCellStyle4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle4.ForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle4.Padding = new Padding(10, 10, 15, 12);
        dataGridViewCellStyle4.SelectionBackColor = Color.White;
        dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
        userGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        userGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        userGrid.Columns.AddRange(new DataGridViewColumn[] { username, createdAt, streak, score, bestRush, todayChallenge });
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.White;
        dataGridViewCellStyle6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle6.Padding = new Padding(15);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(227, 245, 241);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        userGrid.DefaultCellStyle = dataGridViewCellStyle6;
        userGrid.Dock = DockStyle.Fill;
        userGrid.EnableHeadersVisualStyles = false;
        userGrid.GridColor = Color.FromArgb(238, 242, 243);
        userGrid.Location = new Point(6, 6);
        userGrid.Name = "userGrid";
        userGrid.ReadOnly = true;
        userGrid.RowHeadersVisible = false;
        userGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
        userGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        userGrid.Size = new Size(906, 372);
        userGrid.TabIndex = 1;
        // 
        // username
        // 
        username.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        username.DataPropertyName = "Username";
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = Color.White;
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle5.ForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle5.Padding = new Padding(15);
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(227, 245, 241);
        dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
        username.DefaultCellStyle = dataGridViewCellStyle5;
        username.HeaderText = "TÊN";
        username.Name = "username";
        username.ReadOnly = true;
        // 
        // createdAt
        // 
        createdAt.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        createdAt.DataPropertyName = "CreatedAt";
        createdAt.FillWeight = 130F;
        createdAt.HeaderText = "NGÀY TẠO";
        createdAt.Name = "createdAt";
        createdAt.ReadOnly = true;
        // 
        // streak
        // 
        streak.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        streak.DataPropertyName = "Streak";
        streak.FillWeight = 130F;
        streak.HeaderText = "CHUỖI NGÀY";
        streak.Name = "streak";
        streak.ReadOnly = true;
        // 
        // score
        // 
        score.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        score.DataPropertyName = "LearnedCount";
        score.HeaderText = "ĐÃ NHỚ";
        score.Name = "score";
        score.ReadOnly = true;
        // 
        // bestRush
        // 
        bestRush.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        bestRush.DataPropertyName = "BestRush";
        bestRush.FillWeight = 130F;
        bestRush.HeaderText = "KỶ LỤC ĐUA TỪ";
        bestRush.Name = "bestRush";
        bestRush.ReadOnly = true;
        // 
        // todayChallenge
        // 
        todayChallenge.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        todayChallenge.DataPropertyName = "TodayScore";
        todayChallenge.FillWeight = 170F;
        todayChallenge.HeaderText = "THỬ THÁCH HÔM NAY";
        todayChallenge.Name = "todayChallenge";
        todayChallenge.ReadOnly = true;
        // 
        // button_ResetPassword
        // 
        button_ResetPassword.AutoSize = true;
        button_ResetPassword.BackColor = Color.White;
        button_ResetPassword.CornerRadius = 10;
        button_ResetPassword.FlatAppearance.BorderSize = 0;
        button_ResetPassword.FlatStyle = FlatStyle.Flat;
        button_ResetPassword.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        button_ResetPassword.ForeColor = Color.FromArgb(15, 23, 42);
        button_ResetPassword.IconName = "review";
        button_ResetPassword.ImageAlign = ContentAlignment.MiddleLeft;
        button_ResetPassword.Location = new Point(54, 443);
        button_ResetPassword.Name = "button_ResetPassword";
        button_ResetPassword.Padding = new Padding(30, 0, 30, 0);
        button_ResetPassword.Size = new Size(222, 48);
        button_ResetPassword.TabIndex = 3;
        button_ResetPassword.Text = "Đặt lại mật khẩu";
        button_ResetPassword.TextAlign = ContentAlignment.MiddleLeft;
        button_ResetPassword.UseVisualStyleBackColor = false;
        button_ResetPassword.Click += button_ResetPassword_Click;
        // 
        // cardPanel1
        // 
        cardPanel1.BackColor = Color.White;
        cardPanel1.Controls.Add(userGrid);
        cardPanel1.Location = new Point(54, 37);
        cardPanel1.Name = "cardPanel1";
        cardPanel1.Padding = new Padding(6);
        cardPanel1.Size = new Size(918, 384);
        cardPanel1.TabIndex = 4;
        // 
        // AdminUserPanel
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(cardPanel1);
        Controls.Add(button_ResetPassword);
        Name = "AdminUserPanel";
        Padding = new Padding(1);
        Size = new Size(1040, 800);
        Load += AdminUserPanel_Load;
        ((System.ComponentModel.ISupportInitialize)userGrid).EndInit();
        cardPanel1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView userGrid;
    private Panel pnlTable;
    private StudyButton button_ResetPassword;
    private CardPanel cardPanel1;
    private DataGridViewTextBoxColumn username;
    private DataGridViewTextBoxColumn createdAt;
    private DataGridViewTextBoxColumn streak;
    private DataGridViewTextBoxColumn score;
    private DataGridViewTextBoxColumn bestRush;
    private DataGridViewTextBoxColumn todayChallenge;
}
