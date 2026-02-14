namespace Mehran.PasswordManager.Presentation.Forms;

partial class CategoryManagementForm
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
        dgvCategories = new DataGridView();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();

        SuspendLayout();

        this.Text = "مدیریت دسته‌بندی‌ها";
        this.Size = new Size(450, 400);
        this.StartPosition = FormStartPosition.CenterParent;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.Font = new Font("Tahoma", 10F);
        this.BackColor = Color.FromArgb(245, 249, 255);

        lblTitle.Text = "📂 دسته‌بندی‌ها";
        lblTitle.Location = new Point(20, 15);
        lblTitle.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblTitle.AutoSize = true;

        dgvCategories.Location = new Point(20, 50);
        dgvCategories.Size = new Size(400, 280);
        dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.ReadOnly = true;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        btnAdd.Text = "➕ افزودن";
        btnAdd.Location = new Point(20, 345);
        btnAdd.Size = new Size(100, 35);
        btnAdd.BackColor = Color.FromArgb(21, 101, 192);
        btnAdd.ForeColor = Color.White;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Click += BtnAdd_Click;

        btnEdit.Text = "✏️ ویرایش";
        btnEdit.Location = new Point(130, 345);
        btnEdit.Size = new Size(100, 35);
        btnEdit.BackColor = Color.FromArgb(38, 166, 154);
        btnEdit.ForeColor = Color.White;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Click += BtnEdit_Click;

        btnDelete.Text = "🗑️ حذف";
        btnDelete.Location = new Point(240, 345);
        btnDelete.Size = new Size(100, 35);
        btnDelete.BackColor = Color.FromArgb(198, 40, 40);
        btnDelete.ForeColor = Color.White;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Click += BtnDelete_Click;

        Controls.Add(lblTitle);
        Controls.Add(dgvCategories);
        Controls.Add(btnAdd);
        Controls.Add(btnEdit);
        Controls.Add(btnDelete);

        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle = null!;
    private DataGridView dgvCategories = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDelete = null!;
}
