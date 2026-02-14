using Mehran.PasswordManager.Application.Services;
using Mehran.PasswordManager.Core.Models;
using Mehran.PasswordManager.Infrastructure.ErrorHandling;
using Mehran.PasswordManager.Presentation;

namespace Mehran.PasswordManager.Presentation.Forms;

public partial class MainForm : Form
{
    private AccountService _accountService = null!;
    private System.Windows.Forms.Timer _refreshTimer = null!;
    private readonly Color _primaryColor = Color.FromArgb(21, 101, 192);
    private readonly Color _accentColor = Color.FromArgb(38, 166, 154);
    private readonly Color _bgColor = Color.FromArgb(245, 249, 255);

    public MainForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            _accountService = AppServiceContext.Instance.CreateAccountService();
            ApplyTheme();
            LoadData();
            SyncDetailsPanelState();
            SetupRefreshTimer();
            UpdateAdminButtonsVisibility();
            lblStatus.Text = GetNetworkStatus();
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در بارگذاری برنامه");
        }
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.Shift && e.KeyCode == Keys.A)
        {
            e.Handled = true;
            ShowAdminLogin();
        }
    }

    private void ApplyTheme()
    {
        this.BackColor = UITheme.BgColor;
        pnlTop.BackColor = _primaryColor;
        pnlSidebar.BackColor = UITheme.SidebarColor;
        lstCategories.BackColor = UITheme.SidebarColor;
        lstCategories.Font = UITheme.FontNormal;
        dgvAccounts.BackgroundColor = Color.White;
        dgvAccounts.DefaultCellStyle.BackColor = Color.White;
        dgvAccounts.DefaultCellStyle.Font = UITheme.FontNormal;
        dgvAccounts.RowTemplate.Height = UITheme.RowHeight;
        dgvAccounts.EnableHeadersVisualStyles = false;
        dgvAccounts.ColumnHeadersDefaultCellStyle.BackColor = _primaryColor;
        dgvAccounts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvAccounts.ColumnHeadersDefaultCellStyle.Font = UITheme.FontLarge;
        pnlDetails.BackColor = Color.White;
    }

    private void SetPersianHeaders()
    {
        var headers = new Dictionary<string, string>
        {
            ["Id"] = "شناسه",
            ["Title"] = "عنوان",
            ["Url"] = "آدرس",
            ["Username"] = "نام کاربری",
            ["Password"] = "رمز عبور",
            ["Category"] = "دسته‌بندی",
            ["Description"] = "توضیحات",
            ["CreatedAt"] = "تاریخ ایجاد"
        };
        foreach (DataGridViewColumn col in dgvAccounts.Columns)
            if (headers.TryGetValue(col.Name, out var text))
                col.HeaderText = text;
    }

    private void SetITAssetHeaders()
    {
        var headers = new Dictionary<string, string>
        {
            ["Id"] = "شناسه",
            ["Title"] = "عنوان",
            ["IP"] = "IP / آدرس",
            ["Type"] = "نوع",
            ["OS"] = "سیستم‌عامل",
            ["Username"] = "نام کاربری",
            ["Description"] = "توضیحات"
        };
        foreach (DataGridViewColumn col in dgvAccounts.Columns)
        {
            if (headers.TryGetValue(col.Name, out var text))
                col.HeaderText = text;
            if (col.Name == "Password")
                col.Visible = false;
        }
    }

    private bool IsITAssetsMode => lstCategories?.SelectedItem?.ToString() == AccountService.ITAssetsCategory;

    private void LoadData()
    {
        try
        {
            if (_accountService == null) return;
            var category = lstCategories.SelectedItem?.ToString();
            if (category == "همه") category = null;
            var search = txtSearch?.Text?.Trim() ?? "";

            if (category == AccountService.ITAssetsCategory)
            {
                if (!AppServiceContext.Instance.IsAdmin) return;
                var assets = AppServiceContext.Instance.ITAssetRepository.GetAll(search);
                dgvAccounts.DataSource = assets ?? new List<ITAsset>();
                SetITAssetHeaders();
                if (dgvAccounts.Columns.Contains("Id"))
                    dgvAccounts.Columns["Id"].Visible = false;
            }
            else
            {
                var accounts = _accountService.GetAccounts(category, search);
                dgvAccounts.DataSource = accounts ?? new List<Account>();
                SetPersianHeaders();
                if (dgvAccounts.Columns.Contains("Password"))
                    dgvAccounts.Columns["Password"].Visible = false;
            }

            RefreshCategoryListIfNeeded();

            this.BeginInvoke(SyncDetailsPanelState);
        }
        catch (Exception ex)
        {
            if (IsITAssetsMode)
                dgvAccounts.DataSource = new List<ITAsset>();
            else
                dgvAccounts.DataSource = new List<Account>();
            try { lblStatus.Text = "خطا در بارگذاری داده"; } catch { }
            SafeGuard.ShowError(ex, "خطا در بارگذاری اطلاعات");
        }
    }

    private void RefreshCategoryListForce()
    {
        if (lstCategories == null) return;
        var selected = lstCategories.SelectedItem?.ToString();
        lstCategories.Items.Clear();
        foreach (var cat in _accountService.GetCategories())
            lstCategories.Items.Add(cat);
        lstCategories.Items.Add("همه");
        if (lstCategories.Items.Count > 0)
        {
            var idx = !string.IsNullOrEmpty(selected) ? lstCategories.Items.IndexOf(selected) : -1;
            lstCategories.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }

    private void RefreshCategoryListIfNeeded()
    {
        if (lstCategories == null) return;
        var isAdmin = AppServiceContext.Instance.IsAdmin;
        var hasAll = lstCategories.Items.Contains("همه");
        var hasITAssets = lstCategories.Items.Contains(AccountService.ITAssetsCategory);
        var needRefresh = !hasAll || (isAdmin && !hasITAssets);
        if (!needRefresh) return;

        var selected = lstCategories.SelectedItem?.ToString();
        lstCategories.Items.Clear();
        foreach (var cat in _accountService.GetCategories())
            lstCategories.Items.Add(cat);
        lstCategories.Items.Add("همه");
        if (lstCategories.Items.Count > 0)
        {
            var idx = !string.IsNullOrEmpty(selected) ? lstCategories.Items.IndexOf(selected) : -1;
            lstCategories.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }

    private void SetupRefreshTimer()
    {
        _refreshTimer = new System.Windows.Forms.Timer { Interval = 30000 };
        _refreshTimer.Tick += (_, _) => LoadData();
        _refreshTimer.Start();
    }

    private void UpdateAdminButtonsVisibility()
    {
        var isAdmin = AppServiceContext.Instance.IsAdmin;
        btnAdd.Visible = isAdmin;
        btnEdit.Visible = isAdmin;
        btnDelete.Visible = isAdmin;
        lblAdminMode.Visible = isAdmin;
        lblAdminMode.Text = isAdmin ? "🔓 Admin Mode فعال" : "🔓 حالت ادمین";
    }

    private void ShowAdminLogin()
    {
        try
        {
            using var loginForm = new AdminLoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                AppServiceContext.Instance.IsAdmin = true;
                _accountService = AppServiceContext.Instance.CreateAccountService();
                UpdateAdminButtonsVisibility();
                RefreshCategoryListIfNeeded();
                LoadData();
                ShowToast("ورود به پنل ادمین موفق");
            }
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در ورود ادمین");
        }
    }

    private void ShowToast(string message)
    {
        lblStatus.Text = $"✔ {message}";
        lblStatus.ForeColor = _accentColor;
        var t = new System.Windows.Forms.Timer { Interval = 2000 };
        t.Tick += (_, _) => { lblStatus.Text = GetNetworkStatus(); lblStatus.ForeColor = Color.White; t.Stop(); t.Dispose(); };
        t.Start();
    }

    private string GetNetworkStatus()
    {
        try
        {
            var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    return $"IP: {ip} | متصل به شبکه";
            }
        }
        catch { }
        return "وضعیت شبکه";
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsITAssetsMode)
            {
                using var form = new EditITAssetForm(null);
                if (form.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
            else
            {
                using var form = new EditAccountForm(null);
                if (form.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا");
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsITAssetsMode)
            {
                if (dgvAccounts.CurrentRow?.DataBoundItem is ITAsset asset)
                {
                    using var form = new EditITAssetForm(asset);
                    if (form.ShowDialog() == DialogResult.OK)
                        LoadData();
                }
                else
                    MessageBox.Show("لطفاً یک مورد را انتخاب کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (dgvAccounts.CurrentRow?.DataBoundItem is Account account)
            {
                var fullAccount = _accountService?.GetAccount(account.Id);
                if (fullAccount != null)
                {
                    using var form = new EditAccountForm(fullAccount);
                    if (form.ShowDialog() == DialogResult.OK)
                        LoadData();
                }
            }
            else
                MessageBox.Show("لطفاً یک مورد را انتخاب کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا");
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsITAssetsMode)
            {
                if (dgvAccounts.CurrentRow?.DataBoundItem is not ITAsset asset) return;
                if (MessageBox.Show($"آیا از حذف «{asset.Title}» اطمینان دارید؟", "تأیید حذف",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AppServiceContext.Instance.ITAssetRepository.Delete(asset.Id);
                    AppServiceContext.Instance.LogRepository.Log($"حذف سرور/VM: {asset.Title}");
                    LoadData();
                    ShowToast("حذف شد");
                }
            }
            else if (dgvAccounts.CurrentRow?.DataBoundItem is Account account)
            {
                if (MessageBox.Show($"آیا از حذف «{account.Title}» اطمینان دارید؟", "تأیید حذف",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _accountService?.DeleteAccount(account.Id);
                    LoadData();
                    ShowToast("حذف شد");
                }
            }
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در حذف");
        }
    }

    private void BtnRefresh_Click(object? sender, EventArgs e) => LoadData();

    private void BtnCopyUser_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsITAssetsMode)
            {
                if (txtUrl?.Text?.Length > 0 == true)
                {
                    Clipboard.SetText(txtUrl.Text);
                    ShowToast("IP کپی شد");
                }
                else if (txtUsername?.Text?.Length > 0 == true)
                {
                    Clipboard.SetText(txtUsername.Text);
                    ShowToast("نام کاربری کپی شد");
                }
            }
            else if (txtUsername?.Text?.Length > 0 == true)
            {
                Clipboard.SetText(txtUsername.Text);
                ShowToast("نام کاربری کپی شد");
            }
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در کپی");
        }
    }

    private void BtnCopyPass_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsITAssetsMode && dgvAccounts.CurrentRow?.DataBoundItem is ITAsset asset)
            {
                var password = DecryptITAssetPassword(asset.Password);
                if (!string.IsNullOrEmpty(password))
                {
                    Clipboard.SetText(password);
                    ShowToast("رمز عبور کپی شد");
                }
            }
            else if (dgvAccounts.CurrentRow?.DataBoundItem is Account account)
            {
                var password = _accountService?.GetDecryptedPassword(account.Id);
                if (!string.IsNullOrEmpty(password))
                {
                    Clipboard.SetText(password);
                    ShowToast("رمز عبور کپی شد");
                }
            }
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در کپی");
        }
    }

    private void BtnOpenSite_Click(object? sender, EventArgs e)
    {
        try
        {
            var url = txtUrl?.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(url)) return;
            if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase)) url = "https://" + url;
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در باز کردن آدرس");
        }
    }

    private void BtnOpenRdp_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsITAssetsMode && dgvAccounts?.CurrentRow?.DataBoundItem is ITAsset asset)
            {
                OpenITAssetConnection(asset);
                return;
            }
            var host = txtUrl?.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(host)) return;
            host = host.Split('/', '\\')[0].Trim();
            if (AppServiceContext.Instance.IsAdmin)
                AppServiceContext.Instance.LogRepository.Log($"شروع RDP به {host}");
            System.Diagnostics.Process.Start("mstsc", $"/v:{host}");
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در اتصال");
        }
    }

    private void OpenITAssetConnection(ITAsset asset)
    {
        var host = (asset.IP ?? "").Trim().Split('/', '\\')[0];
        if (string.IsNullOrEmpty(host)) return;
        var user = asset.Username?.Trim() ?? "";
        var pass = DecryptITAssetPassword(asset.Password);
        var isWindows = string.Equals(asset.OS, "Windows", StringComparison.OrdinalIgnoreCase);

        if (AppServiceContext.Instance.IsAdmin)
            AppServiceContext.Instance.LogRepository.Log($"شروع {(isWindows ? "RDP" : "SSH")} به {asset.Title} ({host})");

        if (isWindows)
        {
            if (!string.IsNullOrEmpty(pass)) Clipboard.SetText(pass);
            System.Diagnostics.Process.Start("mstsc", $"/v:{host}");
            if (!string.IsNullOrEmpty(pass))
                ShowToast("رمز در کلیپبورد کپی شد. در پنجره RDP وارد کنید.");
        }
        else
        {
            OpenSshConnection(host, user, pass);
        }
    }

    private static void OpenSshConnection(string host, string user, string? password)
    {
        var target = string.IsNullOrEmpty(user) ? host : $"{user}@{host}";
        var customPath = Mehran.PasswordManager.Infrastructure.Config.AppConfig.GetSshClientPath();
        string? exe = null;
        string? args = null;

        if (!string.IsNullOrWhiteSpace(customPath) && File.Exists(customPath))
        {
            exe = customPath;
            args = Path.GetFileName(customPath).Contains("putty", StringComparison.OrdinalIgnoreCase)
                ? $"-ssh {target}"
                : target;
        }
        else
        {
            var puttyPaths = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "PuTTY", "putty.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "PuTTY", "putty.exe"),
                "putty.exe"
            };
            var puttyExe = puttyPaths.FirstOrDefault(File.Exists);
            if (puttyExe != null)
            {
                exe = puttyExe;
                args = $"-ssh {target}";
            }
            else
            {
                exe = "cmd";
                args = $"/c start ssh {target}";
            }
        }

        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = exe,
            Arguments = args ?? "",
            UseShellExecute = exe.EndsWith("cmd", StringComparison.OrdinalIgnoreCase)
        };

        if (!string.IsNullOrEmpty(password))
            Clipboard.SetText(password);

        System.Diagnostics.Process.Start(psi);
        if (!string.IsNullOrEmpty(password))
            MessageBox.Show("رمز عبور در کلیپبورد کپی شد. در پنجره اتصال وارد کنید.", "اطلاع", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static string? DecryptITAssetPassword(string? encrypted)
    {
        if (string.IsNullOrEmpty(encrypted)) return null;
        try
        {
            return AppServiceContext.Instance.SecurityService.Decrypt(encrypted);
        }
        catch { return null; }
    }

    private void SyncDetailsPanelState()
    {
        try
        {
        if (IsITAssetsMode && dgvAccounts?.CurrentRow?.DataBoundItem is ITAsset asset)
        {
            lblSelectHint.Visible = false;
            foreach (Control c in pnlDetails.Controls)
                if (c != lblSelectHint) c.Visible = true;
            txtTitle.Text = asset.Title;
            lblUser.Text = "نام کاربری:";
            txtUsername.Text = asset.Username ?? "";
            txtUsername.Visible = true;
            lblUser.Visible = true;
            lblPass.Text = "رمز عبور:";
            txtPassword.Text = string.IsNullOrEmpty(asset.Password) ? "" : "●●●●●●●●";
            txtPassword.Visible = true;
            lblPass.Visible = true;
            txtPassword.Tag = DecryptITAssetPassword(asset.Password);
            txtUrl.Text = asset.IP ?? "";
            lblUrl.Text = "IP / آدرس:";
            txtDescription.Text = asset.Description ?? "";
            if (lblDesc != null) { lblDesc.Location = new Point(15, 300); lblDesc.Visible = true; }
            if (txtDescription != null) { txtDescription.Location = new Point(15, 318); txtDescription.Size = new Size(300, 55); }
            var isWindows = string.Equals(asset.OS, "Windows", StringComparison.OrdinalIgnoreCase);
            if (btnOpenRdp != null)
            {
                btnOpenRdp.Location = new Point(15, 380);
                btnOpenRdp.Visible = !string.IsNullOrEmpty(asset.IP);
                btnOpenRdp.Text = isWindows ? "🖥️ اتصال RDP" : "🔐 اتصال SSH";
                btnOpenRdp.Tag = asset;
                btnOpenRdp.BringToFront();
            }
            if (lblHelp != null)
                lblHelp.Text = $"نوع: {asset.Type ?? "-"} | سیستم‌عامل: {asset.OS ?? "Windows"}\n{(isWindows ? "RDP (mstsc) برای ویندوز." : "SSH برای لینوکس. از vshare، PuTTY یا کلاینت تنظیم‌شده استفاده می‌شود.")}";
            if (btnFavorite != null) btnFavorite.Visible = false;
            if (btnOpenSite != null) btnOpenSite.Visible = false;
            if (btnCopyUser != null) { btnCopyUser.Visible = true; btnCopyUser.Text = "کپی IP"; }
            if (btnCopyPass != null) { btnCopyPass.Visible = true; btnCopyPass.Text = "کپی رمز"; }
        }
        else if (dgvAccounts?.CurrentRow?.DataBoundItem is Account account)
        {
            lblSelectHint.Visible = false;
            foreach (Control c in pnlDetails.Controls)
                if (c != lblSelectHint) c.Visible = true;
            if (txtPassword != null) txtPassword.Tag = null;
            if (lblDesc != null) { lblDesc.Location = new Point(15, 300); lblDesc.Visible = true; }
            if (txtDescription != null) { txtDescription.Location = new Point(15, 318); txtDescription.Size = new Size(300, 65); }
            if (btnOpenRdp != null) { btnOpenRdp.Location = new Point(15, 298); btnOpenRdp.Text = "اتصال RDP"; }
            lblUser.Text = "نام کاربری:";
            txtTitle.Text = account.Title;
            txtUsername.Text = account.Username ?? "";
            txtUsername.Visible = true;
            lblUser.Visible = true;
            txtPassword.Text = account.Password ?? "●●●●●●●●";
            txtPassword.Visible = true;
            lblPass.Visible = true;
            txtUrl.Text = account.Url ?? "";
            lblUrl.Text = "آدرس:";
            txtDescription.Text = account.Description ?? "";
            if (lblHelp != null) lblHelp.Text = "در صورت تغییر رمز توسط IT،\r\nاطلاعات این صفحه خودکار بروزرسانی می‌شود.";
            UpdateFavoriteButton(account.Id);
            if (btnFavorite != null) btnFavorite.Visible = true;
            if (btnCopyUser != null) { btnCopyUser.Visible = true; btnCopyUser.Text = "کپی یوزر"; }
            if (btnCopyPass != null) btnCopyPass.Visible = true;
            var url = account.Url?.Trim() ?? "";
            var isRdpTarget = !string.IsNullOrEmpty(url) && !url.StartsWith("http", StringComparison.OrdinalIgnoreCase);
            if (btnOpenRdp != null) btnOpenRdp.Visible = isRdpTarget;
            if (btnOpenSite != null) { btnOpenSite.Visible = true; btnOpenSite.Text = isRdpTarget ? "باز کردن در مرورگر" : "باز کردن سایت"; }
        }
        else
        {
            lblSelectHint.Visible = true;
            var isFavorites = lstCategories?.SelectedItem?.ToString() == AccountService.FavoritesCategory;
            var isIT = lstCategories?.SelectedItem?.ToString() == AccountService.ITAssetsCategory;
            lblSelectHint.Text = isIT
                ? "👈 یک سرور یا VM از جدول انتخاب کنید\n\nیا با دکمه افزودن رکورد جدید اضافه کنید."
                : isFavorites
                ? "علاقه‌مندی خالی است.\nاز دسته‌ها یک سایت انتخاب کنید\nو «اضافه به علاقه‌مندی» بزنید."
                : "👈 یک سایت از جدول وسط\nانتخاب کنید";
            lblSelectHint.BringToFront();
            foreach (Control c in pnlDetails.Controls)
                if (c != lblSelectHint) c.Visible = false;
        }
        }
        catch { /* اجتناب از خرابی UI */ }
    }

    private void DgvAccounts_SelectionChanged(object? sender, EventArgs e) => SyncDetailsPanelState();

    private void UpdateFavoriteButton(int accountId)
    {
        if (_accountService == null || btnFavorite == null) return;
        var isFav = _accountService.IsFavorite(accountId);
        btnFavorite.BackColor = isFav ? Color.FromArgb(255, 193, 7) : Color.FromArgb(233, 236, 239);
        btnFavorite.ForeColor = isFav ? Color.Black : Color.FromArgb(73, 80, 87);
        btnFavorite.Text = isFav ? "★ حذف از علاقه‌مندی" : "☆ اضافه به علاقه‌مندی";
    }

    private void BtnFavorite_Click(object? sender, EventArgs e)
    {
        try
        {
            if (dgvAccounts.CurrentRow?.DataBoundItem is not Account account) return;
            if (_accountService == null) return;

            if (_accountService.IsFavorite(account.Id))
            {
                _accountService.RemoveFavorite(account.Id);
                ShowToast("از علاقه‌مندی حذف شد");
            }
            else
            {
                var count = AppServiceContext.Instance.FavoriteRepository.GetFavoriteIds().Count;
                if (count >= 10)
                {
                    MessageBox.Show("حداکثر ۱۰ سایت در علاقه‌مندی امکان دارد.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                _accountService.AddFavorite(account.Id);
                ShowToast("به علاقه‌مندی اضافه شد");
            }
            UpdateFavoriteButton(account.Id);
            LoadData();
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا");
        }
    }

    private void LstCategories_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstCategories?.SelectedItem?.ToString() == AccountService.ITAssetsCategory && AppServiceContext.Instance.IsAdmin)
            AppServiceContext.Instance.LogRepository.Log("مشاهده بخش سرورها و VM");
        LoadData();
    }

    private void TxtSearch_TextChanged(object? sender, EventArgs e) => LoadData();

    private void BtnSettings_Click(object? sender, EventArgs e)
    {
        try
        {
            if (AppServiceContext.Instance.IsAdmin)
            {
                using var form = new AdminPanelForm();
                form.ShowDialog();
                RefreshCategoryListForce();
                LoadData();
            }
            else
            {
                ShowAdminLogin();
            }
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا");
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _refreshTimer?.Stop();
        _refreshTimer?.Dispose();
        base.OnFormClosing(e);
    }

    private void lblSearch_Click(object sender, EventArgs e)
    {

    }
}
