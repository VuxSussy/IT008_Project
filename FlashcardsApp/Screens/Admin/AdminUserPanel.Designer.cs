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
        accountActions = new FlowLayoutPanel();
        selectionLabel = new Label();
        userFilters = new TableLayoutPanel();
        userSearch = new TextBox();
        planFilter = new ComboBox();
        button_ResetPassword = new StudyButton();
        changePlanButton = new StudyButton();
        accountRole = new DataGridViewTextBoxColumn();
        cardPanel1 = new CardPanel();
        username = new DataGridViewTextBoxColumn();
        createdAt = new DataGridViewTextBoxColumn();
        streak = new DataGridViewTextBoxColumn();
        score = new DataGridViewTextBoxColumn();
        bestRush = new DataGridViewTextBoxColumn();
        todayChallenge = new DataGridViewTextBoxColumn();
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
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.White;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle1.Padding = new Padding(10, 10, 15, 12);
        dataGridViewCellStyle1.SelectionBackColor = Color.White;
        dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
        userGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        userGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        userGrid.Columns.AddRange(new DataGridViewColumn[] { username, accountRole, createdAt, streak, score, bestRush, todayChallenge });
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
        userGrid.Location = new Point(6, 6);
        userGrid.Name = "userGrid";
        userGrid.ReadOnly = true;
        userGrid.RowHeadersVisible = false;
        userGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
        userGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        userGrid.Size = new Size(1026, 424);
        userGrid.TabIndex = 1;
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
        button_ResetPassword.Location = new Point(0, 443);
        button_ResetPassword.Name = "button_ResetPassword";
        button_ResetPassword.Padding = new Padding(30, 0, 30, 0);
        button_ResetPassword.Size = new Size(222, 48);
        button_ResetPassword.TabIndex = 1;
        button_ResetPassword.Enabled = false;
        button_ResetPassword.Text = "Tạo mật khẩu tạm";
        button_ResetPassword.TextAlign = ContentAlignment.MiddleLeft;
        button_ResetPassword.UseVisualStyleBackColor = false;
        button_ResetPassword.Click += button_ResetPassword_Click;
        // 
        // changePlanButton
        //
        changePlanButton.Location = new Point(234, 443);
        changePlanButton.Name = "changePlanButton";
        changePlanButton.Size = new Size(184, 48);
        changePlanButton.TabIndex = 0;
        changePlanButton.Enabled = false;
        changePlanButton.Text = "Đổi gói tài khoản";
        changePlanButton.Click += changePlanButton_Click;
        //
        // accountRole
        //
        accountRole.DataPropertyName = "Role";
        accountRole.HeaderText = "GÓI";
        accountRole.Name = "accountRole";
        accountRole.ReadOnly = true;
        //
        // cardPanel1
        // 
        cardPanel1.BackColor = Color.White;
        cardPanel1.Controls.Add(userGrid);
        cardPanel1.Dock = DockStyle.Fill;
        cardPanel1.Location = new Point(1, 1);
        cardPanel1.Name = "cardPanel1";
        cardPanel1.Padding = new Padding(6);
        cardPanel1.Size = new Size(1038, 436);
        cardPanel1.TabIndex = 1;
        // 
        // username
        // 
        username.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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
        username.FillWeight = 120F;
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
        // accountActions
        //
        accountActions.Controls.Add(changePlanButton);
        accountActions.Controls.Add(button_ResetPassword);
        accountActions.Dock = DockStyle.Top;
        accountActions.Height = 56;
        accountActions.Name = "accountActions";
        accountActions.TabIndex = 2;
        //
        // selectionLabel
        //
        selectionLabel.Dock = DockStyle.Top;
        selectionLabel.ForeColor = Color.FromArgb(93, 105, 125);
        selectionLabel.Height = 32;
        selectionLabel.Name = "selectionLabel";
        selectionLabel.TextAlign = ContentAlignment.MiddleLeft;
        selectionLabel.UseMnemonic = false;
        //
        // userFilters
        //
        userFilters.ColumnCount = 2;
        userFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        userFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 158F));
        userFilters.Controls.Add(userSearch, 0, 0);
        userFilters.Controls.Add(planFilter, 1, 0);
        userFilters.Dock = DockStyle.Top;
        userFilters.Height = 40;
        userFilters.Name = "userFilters";
        userFilters.TabIndex = 0;
        userSearch.AccessibleName = "Tìm tên đăng nhập";
        userSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        userSearch.PlaceholderText = "Tìm tên đăng nhập";
        userSearch.TabIndex = 0;
        planFilter.AccessibleName = "Lọc theo gói";
        planFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        planFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        planFilter.TabIndex = 1;
        //
        // AdminUserPanel
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 250);
        Controls.Add(cardPanel1);
        Controls.Add(accountActions);
        Controls.Add(selectionLabel);
        Controls.Add(userFilters);
        Name = "AdminUserPanel";
        Padding = new Padding(1);
        Size = new Size(1040, 800);

        ((System.ComponentModel.ISupportInitialize)userGrid).EndInit();
        cardPanel1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView userGrid;
    private FlowLayoutPanel accountActions;
    private Label selectionLabel;
    private TableLayoutPanel userFilters;
    private TextBox userSearch;
    private ComboBox planFilter;
    private Panel pnlTable;
    private StudyButton button_ResetPassword;
    private StudyButton changePlanButton;
    private DataGridViewTextBoxColumn accountRole;
    private CardPanel cardPanel1;
    private DataGridViewTextBoxColumn username;
    private DataGridViewTextBoxColumn createdAt;
    private DataGridViewTextBoxColumn streak;
    private DataGridViewTextBoxColumn score;
    private DataGridViewTextBoxColumn bestRush;
    private DataGridViewTextBoxColumn todayChallenge;
}
