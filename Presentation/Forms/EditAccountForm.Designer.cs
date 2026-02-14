namespace Mehran.PasswordManager.Presentation.Forms;

partial class EditAccountForm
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
        txtTitle = new TextBox();
        lblUrl = new Label();
        txtUrl = new TextBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblCategory = new Label();
        cmbCategory = new ComboBox();
        lblDescription = new Label();
        txtDescription = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();

        SuspendLayout();

        this.Text = "افزودن حساب";
        this.Size = new Size(450, 420);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.Font = new Font("Tahoma", 10F);
        this.BackColor = Color.FromArgb(245, 249, 255);

        lblTitle.Text = "عنوان:";
        lblTitle.Location = new Point(20, 20);
        lblTitle.AutoSize = true;

        txtTitle.Location = new Point(20, 45);
        txtTitle.Size = new Size(390, 24);

        lblUrl.Text = "آدرس سایت:";
        lblUrl.Location = new Point(20, 80);
        lblUrl.AutoSize = true;

        txtUrl.Location = new Point(20, 105);
        txtUrl.Size = new Size(390, 24);

        lblUsername.Text = "نام کاربری:";
        lblUsername.Location = new Point(20, 140);
        lblUsername.AutoSize = true;

        txtUsername.Location = new Point(20, 165);
        txtUsername.Size = new Size(390, 24);

        lblPassword.Text = "رمز عبور:";
        lblPassword.Location = new Point(20, 200);
        lblPassword.AutoSize = true;

        txtPassword.Location = new Point(20, 225);
        txtPassword.Size = new Size(390, 24);
        txtPassword.PasswordChar = '●';

        lblCategory.Text = "دسته‌بندی:";
        lblCategory.Location = new Point(20, 260);
        lblCategory.AutoSize = true;

        cmbCategory.Location = new Point(20, 285);
        cmbCategory.Size = new Size(200, 24);
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDown;

        lblDescription.Text = "توضیحات:";
        lblDescription.Location = new Point(20, 320);
        lblDescription.AutoSize = true;

        txtDescription.Location = new Point(20, 345);
        txtDescription.Size = new Size(390, 50);
        txtDescription.Multiline = true;
        txtDescription.ScrollBars = ScrollBars.Vertical;

        chkConfidential = new CheckBox();
        chkConfidential.Text = "🔒 محرمانه (فقط ادمین)";
        chkConfidential.Location = new Point(20, 402);
        chkConfidential.AutoSize = true;
        chkConfidential.Font = new Font("Tahoma", 9F);

        btnSave.Text = "ذخیره";
        btnSave.Location = new Point(220, 440);
        btnSave.Size = new Size(90, 35);
        btnSave.BackColor = Color.FromArgb(21, 101, 192);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Click += BtnSave_Click;

        btnCancel.Text = "انصراف";
        btnCancel.Location = new Point(320, 440);
        btnCancel.Size = new Size(90, 35);
        btnCancel.DialogResult = DialogResult.Cancel;

        this.ClientSize = new Size(430, 490);
        this.CancelButton = btnCancel;

        Controls.Add(lblTitle);
        Controls.Add(txtTitle);
        Controls.Add(lblUrl);
        Controls.Add(txtUrl);
        Controls.Add(lblUsername);
        Controls.Add(txtUsername);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblCategory);
        Controls.Add(cmbCategory);
        Controls.Add(lblDescription);
        Controls.Add(txtDescription);
        Controls.Add(chkConfidential);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);

        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle = null!;
    private TextBox txtTitle = null!;
    private Label lblUrl = null!;
    private TextBox txtUrl = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblCategory = null!;
    private ComboBox cmbCategory = null!;
    private Label lblDescription = null!;
    private TextBox txtDescription = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
    internal CheckBox chkConfidential = null!;
}
