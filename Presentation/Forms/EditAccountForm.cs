using Mehran.PasswordManager.Application.Services;
using Mehran.PasswordManager.Core.Models;
using Mehran.PasswordManager.Infrastructure.ErrorHandling;

namespace Mehran.PasswordManager.Presentation.Forms;

public partial class EditAccountForm : Form
{
    private readonly Account? _account;
    private AccountService? _accountService;

    public EditAccountForm(Account? account)
    {
        _account = account;
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            _accountService ??= AppServiceContext.Instance.CreateAccountService();
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در بارگذاری");
            DialogResult = DialogResult.Cancel;
            Close();
            return;
        }

        var categories = _accountService!.GetCategories().ToList();
        if (_account != null && !string.IsNullOrEmpty(_account.Category) && !categories.Contains(_account.Category))
            categories.Add(_account.Category);
        cmbCategory.Items.Clear();
        cmbCategory.Items.AddRange(categories.ToArray());

        if (_account != null)
        {
            this.Text = "ویرایش حساب";
            txtTitle.Text = _account.Title;
            txtUrl.Text = _account.Url ?? "";
            txtUsername.Text = _account.Username ?? "";
            txtPassword.Text = _account.Password ?? "";
            txtDescription.Text = _account.Description ?? "";
            chkConfidential.Checked = _account.AccessLevel == 1;
            if (!string.IsNullOrEmpty(_account.Category))
                cmbCategory.Text = _account.Category;
            else if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }
        else
        {
            this.Text = "افزودن حساب";
            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            MessageBox.Show("عنوان الزامی است.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        static string? TrimOrNull(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        var account = new Account
        {
            Id = _account?.Id ?? 0,
            Title = txtTitle.Text.Trim(),
            Url = TrimOrNull(txtUrl.Text),
            Username = TrimOrNull(txtUsername.Text),
            Password = txtPassword.Text,
            Category = TrimOrNull(cmbCategory.Text),
            Description = TrimOrNull(txtDescription.Text),
            AccessLevel = chkConfidential.Checked ? 1 : 0
        };

        try
        {
            if (_accountService == null) return;
            if (_account == null)
                _accountService.AddAccount(account);
            else
                _accountService.UpdateAccount(account);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در ذخیره");
        }
    }
}
