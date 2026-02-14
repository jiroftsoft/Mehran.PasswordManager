namespace Mehran.PasswordManager.Presentation.Forms;

partial class AdminPanelForm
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
        lblTitle = new Label();
        dgvLogs = new DataGridView();
        btnBackup = new Button();
        btnChangePassword = new Button();
        btnSeedSample = new Button();

        SuspendLayout();

        this.Text = "پنل مدیریت";
        this.Size = new Size(700, 500);
        this.StartPosition = FormStartPosition.CenterParent;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.Font = new Font("Tahoma", 10F);
        this.BackColor = Color.FromArgb(245, 249, 255);

        lblTitle.Text = "📋 لاگ فعالیت‌ها";
        lblTitle.Location = new Point(20, 15);
        lblTitle.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblTitle.AutoSize = true;

        dgvLogs.Location = new Point(20, 50);
        dgvLogs.Size = new Size(640, 350);
        dgvLogs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvLogs.AllowUserToAddRows = false;
        dgvLogs.ReadOnly = true;
        dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        btnBackup.Text = "💾 بکاپ دیتابیس";
        btnBackup.Location = new Point(20, 415);
        btnBackup.Size = new Size(150, 40);
        btnBackup.BackColor = Color.FromArgb(38, 166, 154);
        btnBackup.ForeColor = Color.White;
        btnBackup.FlatStyle = FlatStyle.Flat;
        btnBackup.Click += BtnBackup_Click;

        btnChangePassword.Text = "🔑 تغییر رمز ادمین";
        btnChangePassword.Location = new Point(185, 415);
        btnChangePassword.Size = new Size(150, 40);
        btnChangePassword.BackColor = Color.FromArgb(21, 101, 192);
        btnChangePassword.ForeColor = Color.White;
        btnChangePassword.FlatStyle = FlatStyle.Flat;
        btnChangePassword.Click += BtnChangePassword_Click;

        btnCategories = new Button();
        btnCategories.Text = "📂 مدیریت دسته‌ها";
        btnCategories.Location = new Point(340, 415);
        btnCategories.Size = new Size(150, 40);
        btnCategories.BackColor = Color.FromArgb(21, 101, 192);
        btnCategories.ForeColor = Color.White;
        btnCategories.FlatStyle = FlatStyle.Flat;
        btnCategories.Click += BtnCategories_Click;

        btnSeedSample = new Button();
        btnSeedSample.Text = "🧪 افزودن داده نمونه (۲۰×دسته)";
        btnSeedSample.Location = new Point(500, 415);
        btnSeedSample.Size = new Size(160, 40);
        btnSeedSample.BackColor = Color.FromArgb(103, 58, 183);
        btnSeedSample.ForeColor = Color.White;
        btnSeedSample.FlatStyle = FlatStyle.Flat;
        btnSeedSample.Click += BtnSeedSample_Click;

        btnDbSettings = new Button();
        btnDbSettings.Text = "📡 مسیر دیتابیس";
        btnDbSettings.Location = new Point(20, 465);
        btnDbSettings.Size = new Size(150, 35);
        btnDbSettings.BackColor = Color.FromArgb(66, 133, 244);
        btnDbSettings.ForeColor = Color.White;
        btnDbSettings.FlatStyle = FlatStyle.Flat;
        btnDbSettings.Click += BtnDbSettings_Click;

        this.Height = 550;

        Controls.Add(lblTitle);
        Controls.Add(btnDbSettings);
        Controls.Add(btnCategories);
        Controls.Add(dgvLogs);
        Controls.Add(btnBackup);
        Controls.Add(btnChangePassword);
        Controls.Add(btnSeedSample);

        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle = null!;
    private DataGridView dgvLogs = null!;
    private Button btnBackup = null!;
    private Button btnChangePassword = null!;
    private Button btnCategories = null!;
    private Button btnSeedSample = null!;
    private Button btnDbSettings = null!;
}
