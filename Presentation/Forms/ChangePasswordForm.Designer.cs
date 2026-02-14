namespace Mehran.PasswordManager.Presentation.Forms;

partial class ChangePasswordForm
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
        lblCurrent = new Label();
        txtCurrent = new TextBox();
        lblNew = new Label();
        txtNew = new TextBox();
        lblConfirm = new Label();
        txtConfirm = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();

        SuspendLayout();

        this.Text = "تغییر رمز ادمین";
        this.Size = new Size(400, 260);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.Font = new Font("Tahoma", 10F);

        lblCurrent.Text = "رمز فعلی:";
        lblCurrent.Location = new Point(20, 20);
        lblCurrent.AutoSize = true;

        txtCurrent.Location = new Point(20, 45);
        txtCurrent.Size = new Size(340, 24);
        txtCurrent.PasswordChar = '●';

        lblNew.Text = "رمز جدید:";
        lblNew.Location = new Point(20, 80);
        lblNew.AutoSize = true;

        txtNew.Location = new Point(20, 105);
        txtNew.Size = new Size(340, 24);
        txtNew.PasswordChar = '●';

        lblConfirm.Text = "تکرار رمز جدید:";
        lblConfirm.Location = new Point(20, 140);
        lblConfirm.AutoSize = true;

        txtConfirm.Location = new Point(20, 165);
        txtConfirm.Size = new Size(340, 24);
        txtConfirm.PasswordChar = '●';

        btnSave.Text = "ذخیره";
        btnSave.Location = new Point(180, 200);
        btnSave.Size = new Size(85, 32);
        btnSave.BackColor = Color.FromArgb(21, 101, 192);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Click += BtnSave_Click;

        btnCancel.Text = "انصراف";
        btnCancel.Location = new Point(275, 200);
        btnCancel.Size = new Size(85, 32);
        btnCancel.DialogResult = DialogResult.Cancel;

        this.CancelButton = btnCancel;

        Controls.Add(lblCurrent);
        Controls.Add(txtCurrent);
        Controls.Add(lblNew);
        Controls.Add(txtNew);
        Controls.Add(lblConfirm);
        Controls.Add(txtConfirm);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);

        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblCurrent = null!;
    private TextBox txtCurrent = null!;
    private Label lblNew = null!;
    private TextBox txtNew = null!;
    private Label lblConfirm = null!;
    private TextBox txtConfirm = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
}
