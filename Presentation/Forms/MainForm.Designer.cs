namespace Mehran.PasswordManager.Presentation.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop = new Panel();
        lblAdminMode = new Label();
        lblStatus = new Label();
        btnHelp = new Button();
        btnSettings = new Button();
        btnRefresh = new Button();
        btnDelete = new Button();
        btnEdit = new Button();
        btnAdd = new Button();
        txtSearch = new TextBox();
        lblSearch = new Label();
        pnlSidebar = new Panel();
        lblCategories = new Label();
        lstCategories = new ListBox();
        dgvAccounts = new DataGridView();
        pnlDetails = new Panel();
        lblSelectHint = new Label();
        btnFavorite = new Button();
        lblHelp = new Label();
        btnOpenRdp = new Button();
        btnOpenSite = new Button();
        btnCopyPass = new Button();
        btnCopyUser = new Button();
        txtDescription = new TextBox();
        txtUrl = new TextBox();
        txtPassword = new TextBox();
        txtUsername = new TextBox();
        txtTitle = new TextBox();
        lblDesc = new Label();
        lblUrl = new Label();
        lblPass = new Label();
        lblUser = new Label();
        lblTitle = new Label();
        pnlTop.SuspendLayout();
        pnlSidebar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
        pnlDetails.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTop
        // 
        pnlTop.BackColor = Color.FromArgb(21, 101, 192);
        pnlTop.Controls.Add(lblAdminMode);
        pnlTop.Controls.Add(lblStatus);
        pnlTop.Controls.Add(btnHelp);
        pnlTop.Controls.Add(btnAbout);
        pnlTop.Controls.Add(btnSettings);
        pnlTop.Controls.Add(btnRefresh);
        pnlTop.Controls.Add(btnDelete);
        pnlTop.Controls.Add(btnEdit);
        pnlTop.Controls.Add(btnAdd);
        pnlTop.Controls.Add(txtSearch);
        pnlTop.Controls.Add(lblSearch);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(12, 8, 12, 8);
        pnlTop.Size = new Size(1184, 60);
        pnlTop.TabIndex = 3;
        // 
        // lblAdminMode
        // 
        lblAdminMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblAdminMode.AutoSize = true;
        lblAdminMode.Font = new Font("Tahoma", 9F);
        lblAdminMode.ForeColor = Color.FromArgb(255, 255, 0);
        lblAdminMode.Location = new Point(1884, 15);
        lblAdminMode.Name = "lblAdminMode";
        lblAdminMode.Size = new Size(83, 14);
        lblAdminMode.TabIndex = 0;
        lblAdminMode.Text = "🔓 حالت ادمین";
        // 
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Tahoma", 8F);
        lblStatus.ForeColor = Color.White;
        lblStatus.Location = new Point(1724, 15);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 13);
        lblStatus.TabIndex = 1;
        // 
        // btnHelp
        // 
        btnHelp.FlatAppearance.BorderColor = Color.White;
        btnHelp.FlatStyle = FlatStyle.Flat;
        btnHelp.Font = new Font("Tahoma", 8F);
        btnHelp.ForeColor = Color.White;
        btnHelp.Location = new Point(735, 11);
        btnHelp.Name = "btnHelp";
        btnHelp.Size = new Size(50, 30);
        btnHelp.TabIndex = 2;
        btnHelp.Text = "❓ راهنمای استفاده";
        btnHelp.Click += BtnHelp_Click;
        // 
        // btnSettings
        // 
        btnAbout = new Button();
        btnAbout.FlatAppearance.BorderColor = Color.White;
        btnAbout.FlatStyle = FlatStyle.Flat;
        btnAbout.Font = new Font("Tahoma", 8F);
        btnAbout.ForeColor = Color.White;
        btnAbout.Location = new Point(675, 11);
        btnAbout.Name = "btnAbout";
        btnAbout.Size = new Size(50, 30);
        btnAbout.TabIndex = 10;
        btnAbout.Text = "👨‍💻 درباره";
        btnAbout.Click += BtnAbout_Click;
        pnlTop.Controls.Add(btnAbout);

        btnSettings.FlatAppearance.BorderColor = Color.White;
        btnSettings.FlatStyle = FlatStyle.Flat;
        btnSettings.ForeColor = Color.White;
        btnSettings.Location = new Point(781, 11);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(40, 30);
        btnSettings.TabIndex = 3;
        btnSettings.Text = "⚙️";
        btnSettings.Click += BtnSettings_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.FlatAppearance.BorderColor = Color.White;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 9F);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(574, 11);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(100, 30);
        btnRefresh.TabIndex = 4;
        btnRefresh.Text = "🔄 بروزرسانی";
        btnRefresh.Click += BtnRefresh_Click;
        // 
        // btnDelete
        // 
        btnDelete.FlatAppearance.BorderColor = Color.White;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Tahoma", 9F);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(478, 11);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 30);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "🗑️ حذف";
        btnDelete.Click += BtnDelete_Click;
        // 
        // btnEdit
        // 
        btnEdit.FlatAppearance.BorderColor = Color.White;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Tahoma", 9F);
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(382, 11);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(90, 30);
        btnEdit.TabIndex = 6;
        btnEdit.Text = "✏️ ویرایش";
        btnEdit.Click += BtnEdit_Click;
        // 
        // btnAdd
        // 
        btnAdd.FlatAppearance.BorderColor = Color.White;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Tahoma", 9F);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(286, 11);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 30);
        btnAdd.TabIndex = 7;
        btnAdd.Text = "➕ افزودن";
        btnAdd.Click += BtnAdd_Click;
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Tahoma", 11F);
        txtSearch.Location = new Point(809, 14);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(223, 25);
        txtSearch.TabIndex = 8;
        txtSearch.TextChanged += TxtSearch_TextChanged;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("B Nazanin", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
        lblSearch.ForeColor = Color.White;
        lblSearch.Location = new Point(1038, 18);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(140, 20);
        lblSearch.TabIndex = 9;
        lblSearch.Text = "🔍 جستجو (عنوان، نام کاربری)";
        lblSearch.Click += lblSearch_Click;
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Color.FromArgb(227, 242, 253);
        pnlSidebar.Controls.Add(lblCategories);
        pnlSidebar.Controls.Add(lstCategories);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 60);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Padding = new Padding(5);
        pnlSidebar.Size = new Size(200, 601);
        pnlSidebar.TabIndex = 2;
        // 
        // lblCategories
        // 
        lblCategories.AutoSize = true;
        lblCategories.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblCategories.Location = new Point(10, 10);
        lblCategories.Name = "lblCategories";
        lblCategories.Size = new Size(130, 19);
        lblCategories.TabIndex = 0;
        lblCategories.Text = "📂 انتخاب دسته";
        // 
        // lstCategories
        // 
        lstCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        lstCategories.Font = new Font("B Nazanin", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 178);
        lstCategories.ItemHeight = 23;
        lstCategories.Location = new Point(10, 45);
        lstCategories.Name = "lstCategories";
        lstCategories.Size = new Size(180, 855);
        lstCategories.TabIndex = 1;
        lstCategories.SelectedIndexChanged += LstCategories_SelectedIndexChanged;
        // 
        // dgvAccounts
        // 
        dgvAccounts.AllowUserToAddRows = false;
        dgvAccounts.AllowUserToDeleteRows = false;
        dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAccounts.Dock = DockStyle.Fill;
        dgvAccounts.Font = new Font("Tahoma", 11F);
        dgvAccounts.Location = new Point(200, 60);
        dgvAccounts.MultiSelect = false;
        dgvAccounts.Name = "dgvAccounts";
        dgvAccounts.ReadOnly = true;
        dgvAccounts.RowHeadersVisible = false;
        dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAccounts.Size = new Size(644, 601);
        dgvAccounts.TabIndex = 0;
        dgvAccounts.SelectionChanged += DgvAccounts_SelectionChanged;
        // 
        // pnlDetails
        // 
        pnlDetails.BackColor = Color.White;
        pnlDetails.Controls.Add(lblSelectHint);
        pnlDetails.Controls.Add(btnFavorite);
        pnlDetails.Controls.Add(lblHelp);
        pnlDetails.Controls.Add(btnOpenRdp);
        pnlDetails.Controls.Add(btnOpenSite);
        pnlDetails.Controls.Add(btnCopyPass);
        pnlDetails.Controls.Add(btnCopyUser);
        pnlDetails.Controls.Add(txtDescription);
        pnlDetails.Controls.Add(txtUrl);
        pnlDetails.Controls.Add(txtPassword);
        pnlDetails.Controls.Add(txtUsername);
        pnlDetails.Controls.Add(txtTitle);
        pnlDetails.Controls.Add(lblDesc);
        pnlDetails.Controls.Add(lblUrl);
        pnlDetails.Controls.Add(lblPass);
        pnlDetails.Controls.Add(lblUser);
        pnlDetails.Controls.Add(lblTitle);
        pnlDetails.Dock = DockStyle.Right;
        pnlDetails.Location = new Point(844, 60);
        pnlDetails.Name = "pnlDetails";
        pnlDetails.Padding = new Padding(15);
        pnlDetails.Size = new Size(340, 601);
        pnlDetails.TabIndex = 1;
        // 
        // lblSelectHint
        // 
        lblSelectHint.Dock = DockStyle.Fill;
        lblSelectHint.Font = new Font("B Nazanin", 12F, FontStyle.Regular, GraphicsUnit.Point, 178);
        lblSelectHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblSelectHint.Location = new Point(15, 15);
        lblSelectHint.Name = "lblSelectHint";
        lblSelectHint.Padding = new Padding(20);
        lblSelectHint.Size = new Size(310, 571);
        lblSelectHint.TabIndex = 0;
        lblSelectHint.Text = "👈 یک سایت از جدول وسط\nانتخاب کنید";
        lblSelectHint.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnFavorite
        // 
        btnFavorite.FlatStyle = FlatStyle.Flat;
        btnFavorite.Font = new Font("Tahoma", 9F);
        btnFavorite.Location = new Point(15, 395);
        btnFavorite.Name = "btnFavorite";
        btnFavorite.Size = new Size(300, 32);
        btnFavorite.TabIndex = 1;
        btnFavorite.Click += BtnFavorite_Click;
        // 
        // lblHelp
        // 
        lblHelp.Font = new Font("Tahoma", 9F);
        lblHelp.ForeColor = Color.Gray;
        lblHelp.Location = new Point(15, 435);
        lblHelp.Name = "lblHelp";
        lblHelp.Size = new Size(300, 45);
        lblHelp.TabIndex = 0;
        lblHelp.Text = "در صورت تغییر رمز توسط IT،\r\nاطلاعات این صفحه خودکار بروزرسانی می‌شود.";
        // 
        // btnOpenRdp
        // 
        btnOpenRdp.BackColor = Color.FromArgb(0, 122, 204);
        btnOpenRdp.FlatStyle = FlatStyle.Flat;
        btnOpenRdp.Font = new Font("Tahoma", 9.5F);
        btnOpenRdp.ForeColor = Color.White;
        btnOpenRdp.Location = new Point(15, 298);
        btnOpenRdp.Name = "btnOpenRdp";
        btnOpenRdp.Size = new Size(300, 36);
        btnOpenRdp.TabIndex = 11;
        btnOpenRdp.Text = "🖥️ باز کردن RDP";
        btnOpenRdp.UseVisualStyleBackColor = false;
        btnOpenRdp.Visible = false;
        btnOpenRdp.Click += BtnOpenRdp_Click;
        // 
        // btnOpenSite
        // 
        btnOpenSite.BackColor = Color.FromArgb(38, 166, 154);
        btnOpenSite.FlatStyle = FlatStyle.Flat;
        btnOpenSite.Font = new Font("Tahoma", 9.5F);
        btnOpenSite.ForeColor = Color.White;
        btnOpenSite.Location = new Point(15, 255);
        btnOpenSite.Name = "btnOpenSite";
        btnOpenSite.Size = new Size(300, 36);
        btnOpenSite.TabIndex = 1;
        btnOpenSite.Text = "باز کردن سایت";
        btnOpenSite.UseVisualStyleBackColor = false;
        btnOpenSite.Click += BtnOpenSite_Click;
        // 
        // btnCopyPass
        // 
        btnCopyPass.BackColor = Color.FromArgb(38, 166, 154);
        btnCopyPass.FlatStyle = FlatStyle.Flat;
        btnCopyPass.Font = new Font("Tahoma", 9.5F);
        btnCopyPass.ForeColor = Color.White;
        btnCopyPass.Location = new Point(200, 155);
        btnCopyPass.Name = "btnCopyPass";
        btnCopyPass.Size = new Size(115, 28);
        btnCopyPass.TabIndex = 2;
        btnCopyPass.Text = "کپی رمز";
        btnCopyPass.UseVisualStyleBackColor = false;
        btnCopyPass.Click += BtnCopyPass_Click;
        // 
        // btnCopyUser
        // 
        btnCopyUser.BackColor = Color.FromArgb(38, 166, 154);
        btnCopyUser.FlatStyle = FlatStyle.Flat;
        btnCopyUser.Font = new Font("Tahoma", 9.5F);
        btnCopyUser.ForeColor = Color.White;
        btnCopyUser.Location = new Point(200, 90);
        btnCopyUser.Name = "btnCopyUser";
        btnCopyUser.Size = new Size(115, 28);
        btnCopyUser.TabIndex = 3;
        btnCopyUser.Text = "کپی یوزر";
        btnCopyUser.UseVisualStyleBackColor = false;
        btnCopyUser.Click += BtnCopyUser_Click;
        // 
        // txtDescription
        // 
        txtDescription.Font = new Font("Tahoma", 10F);
        txtDescription.Location = new Point(15, 318);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.ReadOnly = true;
        txtDescription.ScrollBars = ScrollBars.Vertical;
        txtDescription.Size = new Size(300, 65);
        txtDescription.TabIndex = 4;
        // 
        // txtUrl
        // 
        txtUrl.Font = new Font("Tahoma", 10F);
        txtUrl.Location = new Point(15, 218);
        txtUrl.Name = "txtUrl";
        txtUrl.ReadOnly = true;
        txtUrl.Size = new Size(300, 24);
        txtUrl.TabIndex = 5;
        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Tahoma", 10F);
        txtPassword.Location = new Point(15, 157);
        txtPassword.Name = "txtPassword";
        txtPassword.ReadOnly = true;
        txtPassword.Size = new Size(178, 24);
        txtPassword.TabIndex = 6;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // txtUsername
        // 
        txtUsername.Font = new Font("Tahoma", 10F);
        txtUsername.Location = new Point(15, 92);
        txtUsername.Name = "txtUsername";
        txtUsername.ReadOnly = true;
        txtUsername.Size = new Size(178, 24);
        txtUsername.TabIndex = 7;
        // 
        // txtTitle
        // 
        txtTitle.Font = new Font("Tahoma", 10F);
        txtTitle.Location = new Point(15, 38);
        txtTitle.Name = "txtTitle";
        txtTitle.ReadOnly = true;
        txtTitle.Size = new Size(300, 24);
        txtTitle.TabIndex = 8;
        // 
        // lblDesc
        // 
        lblDesc.Font = new Font("Tahoma", 10F);
        lblDesc.Location = new Point(15, 300);
        lblDesc.Name = "lblDesc";
        lblDesc.Size = new Size(100, 23);
        lblDesc.TabIndex = 9;
        lblDesc.Text = "توضیحات";
        // 
        // lblUrl
        // 
        lblUrl.Font = new Font("Tahoma", 10F);
        lblUrl.Location = new Point(15, 198);
        lblUrl.Name = "lblUrl";
        lblUrl.Size = new Size(100, 23);
        lblUrl.TabIndex = 10;
        lblUrl.Text = "آدرس سایت";
        // 
        // lblPass
        // 
        lblPass.Font = new Font("Tahoma", 10F);
        lblPass.Location = new Point(15, 135);
        lblPass.Name = "lblPass";
        lblPass.Size = new Size(100, 23);
        lblPass.TabIndex = 11;
        lblPass.Text = "رمز عبور";
        // 
        // lblUser
        // 
        lblUser.Font = new Font("Tahoma", 10F);
        lblUser.Location = new Point(15, 70);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(100, 23);
        lblUser.TabIndex = 12;
        lblUser.Text = "نام کاربری";
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblTitle.Location = new Point(15, 15);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(100, 23);
        lblTitle.TabIndex = 13;
        lblTitle.Text = "عنوان";
        // 
        // MainForm
        // 
        ClientSize = new Size(1184, 661);
        Controls.Add(dgvAccounts);
        Controls.Add(pnlDetails);
        Controls.Add(pnlSidebar);
        Controls.Add(pnlTop);
        Font = new Font("Tahoma", 11F);
        MinimumSize = new Size(900, 500);
        Name = "MainForm";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Text = "مدیریت رمزهای عبور - بیمارستان (منشی / پرستار)";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlSidebar.ResumeLayout(false);
        pnlSidebar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit();
        pnlDetails.ResumeLayout(false);
        pnlDetails.PerformLayout();
        ResumeLayout(false);
    }

    private void BtnHelp_Click(object? sender, EventArgs e)
    {
        using var form = new GuideForm();
        form.ShowDialog();
    }

    private void BtnAbout_Click(object? sender, EventArgs e)
    {
        using var form = new AboutForm();
        form.ShowDialog();
    }

    private Panel pnlTop = null!;
    private Button btnHelp = null!;
    private Button btnAbout = null!;
    private Label lblAdminMode = null!;
    private Label lblStatus = null!;
    private Button btnSettings = null!;
    private Button btnRefresh = null!;
    private Button btnDelete = null!;
    private Button btnEdit = null!;
    private Button btnAdd = null!;
    private TextBox txtSearch = null!;
    private Label lblSearch = null!;
    private Panel pnlSidebar = null!;
    private Label lblCategories = null!;
    private ListBox lstCategories = null!;
    private DataGridView dgvAccounts = null!;
    private Panel pnlDetails = null!;
    private Label lblHelp = null!;
    private Button btnOpenRdp = null!;
    private Button btnOpenSite = null!;
    private Button btnCopyPass = null!;
    private Button btnCopyUser = null!;
    private TextBox txtDescription = null!;
    private TextBox txtUrl = null!;
    private TextBox txtPassword = null!;
    private TextBox txtUsername = null!;
    private TextBox txtTitle = null!;
    private Label lblDesc = null!;
    private Label lblUrl = null!;
    private Label lblPass = null!;
    private Label lblUser = null!;
    private Label         lblTitle = null!;
    private Label lblSelectHint = null!;
    private Button btnFavorite = null!;
}
