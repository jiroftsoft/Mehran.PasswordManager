namespace Mehran.PasswordManager.Presentation.Forms;

partial class EditITAssetForm
{
    private void InitializeComponent()
    {
        lblTitle = new Label();
        txtTitle = new TextBox();
        lblIP = new Label();
        txtIP = new TextBox();
        lblType = new Label();
        cmbType = new ComboBox();
        lblOS = new Label();
        cmbOS = new ComboBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblDescription = new Label();
        txtDescription = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();

        this.Text = "افزودن سرور/VM";
        this.Size = new Size(450, 460);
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

        lblIP.Text = "IP / آدرس:";
        lblIP.Location = new Point(20, 80);
        lblIP.AutoSize = true;

        txtIP.Location = new Point(20, 105);
        txtIP.Size = new Size(390, 24);

        lblType.Text = "نوع:";
        lblType.Location = new Point(20, 140);
        lblType.AutoSize = true;

        cmbType.Location = new Point(20, 165);
        cmbType.Size = new Size(170, 24);
        cmbType.DropDownStyle = ComboBoxStyle.DropDownList;

        lblOS.Text = "سیستم‌عامل:";
        lblOS.Location = new Point(210, 140);
        lblOS.AutoSize = true;

        cmbOS.Location = new Point(210, 165);
        cmbOS.Size = new Size(200, 24);
        cmbOS.DropDownStyle = ComboBoxStyle.DropDownList;

        lblUsername.Text = "نام کاربری:";
        lblUsername.Location = new Point(20, 210);
        lblUsername.AutoSize = true;

        txtUsername.Location = new Point(20, 235);
        txtUsername.Size = new Size(390, 24);

        lblPassword.Text = "رمز عبور:";
        lblPassword.Location = new Point(20, 270);
        lblPassword.AutoSize = true;

        txtPassword.Location = new Point(20, 295);
        txtPassword.Size = new Size(390, 24);
        txtPassword.PasswordChar = '●';

        lblDescription.Text = "توضیحات:";
        lblDescription.Location = new Point(20, 330);
        lblDescription.AutoSize = true;

        txtDescription.Location = new Point(20, 355);
        txtDescription.Size = new Size(390, 65);
        txtDescription.Multiline = true;
        txtDescription.ScrollBars = ScrollBars.Vertical;

        btnSave.Text = "ذخیره";
        btnSave.Location = new Point(220, 435);
        btnSave.Size = new Size(90, 35);
        btnSave.BackColor = Color.FromArgb(21, 101, 192);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Click += BtnSave_Click;

        btnCancel.Text = "انصراف";
        btnCancel.Location = new Point(320, 435);
        btnCancel.Size = new Size(90, 35);
        btnCancel.DialogResult = DialogResult.Cancel;

        this.ClientSize = new Size(430, 485);
        this.CancelButton = btnCancel;

        Controls.Add(lblTitle);
        Controls.Add(txtTitle);
        Controls.Add(lblIP);
        Controls.Add(txtIP);
        Controls.Add(lblType);
        Controls.Add(cmbType);
        Controls.Add(lblOS);
        Controls.Add(cmbOS);
        Controls.Add(lblUsername);
        Controls.Add(txtUsername);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblDescription);
        Controls.Add(txtDescription);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
    }

    private Label lblTitle = null!;
    private TextBox txtTitle = null!;
    private Label lblIP = null!;
    private TextBox txtIP = null!;
    private Label lblType = null!;
    private ComboBox cmbType = null!;
    private Label lblOS = null!;
    private ComboBox cmbOS = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblDescription = null!;
    private TextBox txtDescription = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
}
