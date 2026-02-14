using Mehran.PasswordManager.Application.Services;
using Mehran.PasswordManager.Core.Models;
using Mehran.PasswordManager.Infrastructure.ErrorHandling;

namespace Mehran.PasswordManager.Presentation.Forms;

public partial class EditITAssetForm : Form
{
    private readonly ITAsset? _asset;

    public EditITAssetForm(ITAsset? asset)
    {
        _asset = asset;
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        cmbType.Items.AddRange(new object[] { "سرور", "VM", "سوئیچ/شبکه" });
        cmbType.SelectedIndex = 0;
        cmbOS.Items.AddRange(new object[] { "Windows", "Linux" });
        cmbOS.SelectedIndex = 0;

        if (_asset != null)
        {
            this.Text = "ویرایش سرور/VM";
            txtTitle.Text = _asset.Title;
            txtIP.Text = _asset.IP ?? "";
            txtUsername.Text = _asset.Username ?? "";
            txtPassword.Text = DecryptPassword(_asset.Password);
            txtDescription.Text = _asset.Description ?? "";
            var type = _asset.Type ?? "";
            var idx = cmbType.Items.IndexOf(type);
            if (idx >= 0) cmbType.SelectedIndex = idx;
            else cmbType.Text = type;
            var os = _asset.OS ?? "Windows";
            var osIdx = cmbOS.Items.IndexOf(os);
            if (osIdx >= 0) cmbOS.SelectedIndex = osIdx;
            else cmbOS.Text = os;
        }
        else
        {
            this.Text = "افزودن سرور/VM";
        }
    }

    private static string DecryptPassword(string? encrypted)
    {
        if (string.IsNullOrEmpty(encrypted)) return "";
        try
        {
            return AppServiceContext.Instance.SecurityService.Decrypt(encrypted);
        }
        catch { return ""; }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            MessageBox.Show("عنوان الزامی است.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(txtIP.Text))
        {
            MessageBox.Show("IP یا آدرس الزامی است.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        static string? TrimOrNull(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        var plainPassword = txtPassword.Text;
        var encryptedPassword = !string.IsNullOrEmpty(plainPassword)
            ? AppServiceContext.Instance.SecurityService.Encrypt(plainPassword)
            : null;

        var asset = new ITAsset
        {
            Id = _asset?.Id ?? 0,
            Title = txtTitle.Text.Trim(),
            IP = TrimOrNull(txtIP.Text),
            Type = TrimOrNull(cmbType.Text) ?? "سرور",
            OS = TrimOrNull(cmbOS.Text) ?? "Windows",
            Username = TrimOrNull(txtUsername.Text),
            Password = encryptedPassword,
            Description = TrimOrNull(txtDescription.Text)
        };

        try
        {
            var repo = AppServiceContext.Instance.ITAssetRepository;
            var log = AppServiceContext.Instance.LogRepository;

            if (_asset == null)
            {
                repo.Insert(asset);
                log.Log($"افزودن سرور/VM: {asset.Title}");
            }
            else
            {
                repo.Update(asset);
                log.Log($"ویرایش سرور/VM: {asset.Title}");
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در ذخیره");
        }
    }
}
