using Mehran.PasswordManager.Application.Services;
using Mehran.PasswordManager.Infrastructure.ErrorHandling;

namespace Mehran.PasswordManager.Presentation.Forms;

public partial class AdminLoginForm : Form
{
    public AdminLoginForm()
    {
        InitializeComponent();
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        var password = txtPassword?.Text ?? "";
        if (string.IsNullOrEmpty(password))
        {
            MessageBox.Show("لطفاً رمز عبور را وارد کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (AppServiceContext.Instance.AdminService.VerifyAdminPassword(password))
            {
                AppServiceContext.Instance.LogRepository.Log("ورود ادمین");
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("رمز عبور اشتباه است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword?.Clear();
                txtPassword?.Focus();
            }
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در ورود");
        }
    }
}
