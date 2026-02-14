namespace Mehran.PasswordManager.Presentation.Forms;

partial class AdminLoginForm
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
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnCancel = new Button();

        SuspendLayout();

        this.Text = "ورود ادمین";
        this.Size = new Size(350, 200);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.Font = new Font("Tahoma", 10F);
        this.BackColor = Color.FromArgb(245, 249, 255);

        lblTitle.Text = "رمز عبور ادمین:";
        lblTitle.Location = new Point(20, 25);
        lblTitle.Size = new Size(300, 25);
        lblTitle.Font = new Font("Tahoma", 10F);

        txtPassword.Location = new Point(20, 55);
        txtPassword.Size = new Size(290, 24);
        txtPassword.PasswordChar = '●';
        txtPassword.Font = new Font("Tahoma", 10F);

        btnLogin.Text = "ورود";
        btnLogin.Location = new Point(110, 95);
        btnLogin.Size = new Size(90, 35);
        btnLogin.BackColor = Color.FromArgb(21, 101, 192);
        btnLogin.ForeColor = Color.White;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Click += BtnLogin_Click;

        btnCancel.Text = "انصراف";
        btnCancel.Location = new Point(210, 95);
        btnCancel.Size = new Size(90, 35);
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Click += (_, _) => Close();

        this.CancelButton = btnCancel;
        this.AcceptButton = btnLogin;

        Controls.Add(lblTitle);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(btnCancel);

        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Button btnCancel = null!;
}
