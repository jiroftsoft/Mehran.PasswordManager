namespace Mehran.PasswordManager.Presentation.Forms;

partial class DatabaseSettingsForm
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
        lblDbPath = new Label();
        txtDbPath = new TextBox();
        lblBackupPath = new Label();
        txtBackupPath = new TextBox();
        lblSshClient = new Label();
        txtSshClient = new TextBox();
        lblHint = new Label();
        btnSave = new Button();
        btnCancel = new Button();

        SuspendLayout();

        this.Text = "تنظیمات";
        this.Size = new Size(550, 350);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.Font = new Font("Tahoma", 10F);

        lblDbPath.Text = "مسیر دیتابیس (UNC):";
        lblDbPath.Location = new Point(20, 20);
        lblDbPath.AutoSize = true;

        txtDbPath.Location = new Point(20, 45);
        txtDbPath.Size = new Size(490, 24);
        txtDbPath.Font = new Font("Tahoma", 9F);

        lblBackupPath.Text = "پوشه بکاپ:";
        lblBackupPath.Location = new Point(20, 85);
        lblBackupPath.AutoSize = true;

        txtBackupPath.Location = new Point(20, 110);
        txtBackupPath.Size = new Size(490, 24);
        txtBackupPath.Font = new Font("Tahoma", 9F);

        lblSshClient.Text = "مسیر کلاینت SSH (vshare / PuTTY) - اختیاری:";
        lblSshClient.Location = new Point(20, 150);
        lblSshClient.AutoSize = true;

        txtSshClient.Location = new Point(20, 175);
        txtSshClient.Size = new Size(490, 24);
        txtSshClient.Font = new Font("Tahoma", 9F);
        txtSshClient.PlaceholderText = "خالی = جستجوی خودکار PuTTY یا ssh";

        lblHint.Text = "مثال دیتابیس: \\\\172.25.5.9\\SharedDB\\Passwords.db";
        lblHint.Location = new Point(20, 210);
        lblHint.Size = new Size(490, 35);
        lblHint.ForeColor = Color.Gray;
        lblHint.Font = new Font("Tahoma", 9F);
        lblHint.AutoSize = false;

        btnSave.Text = "ذخیره";
        btnSave.Location = new Point(320, 265);
        btnSave.Size = new Size(90, 35);
        btnSave.BackColor = Color.FromArgb(21, 101, 192);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Click += BtnSave_Click;

        btnCancel.Text = "انصراف";
        btnCancel.Location = new Point(420, 265);
        btnCancel.Size = new Size(90, 35);
        btnCancel.DialogResult = DialogResult.Cancel;

        this.CancelButton = btnCancel;

        Controls.Add(lblDbPath);
        Controls.Add(txtDbPath);
        Controls.Add(lblBackupPath);
        Controls.Add(txtBackupPath);
        Controls.Add(lblSshClient);
        Controls.Add(txtSshClient);
        Controls.Add(lblHint);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);

        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblDbPath = null!;
    private TextBox txtDbPath = null!;
    private Label lblBackupPath = null!;
    private TextBox txtBackupPath = null!;
    private Label lblSshClient = null!;
    private TextBox txtSshClient = null!;
    private Label lblHint = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
}
