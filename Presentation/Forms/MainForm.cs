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

    private void LoadData()
    {
        try
        {
            if (_accountService == null) return;
            var category = lstCategories.SelectedItem?.ToString();
            if (category == "همه") category = null;
            var search = txtSearch?.Text?.Trim() ?? "";
            var accounts = _accountService.GetAccounts(category, search);

            dgvAccounts.DataSource = accounts ?? new List<Account>();
            SetPersianHeaders();
            if (dgvAccounts.Columns.Contains("Password"))
                dgvAccounts.Columns["Password"].Visible = false;

            if (lstCategories != null && !lstCategories.Items.Contains("همه"))
            {
                lstCategories.Items.Clear();
                foreach (var cat in _accountService.GetCategories())
                    lstCategories.Items.Add(cat);
                lstCategories.Items.Add("همه");
                if (lstCategories.Items.Count > 0)
                    lstCategories.SelectedIndex = 0;
            }

            this.BeginInvoke(SyncDetailsPanelState);
        }
        catch (Exception ex)
        {
            dgvAccounts.DataSource = new List<Account>();
            try { lblStatus.Text = "خطا در بارگذاری داده"; } catch { }
            SafeGuard.ShowError(ex, "خطا در بارگذاری اطلاعات");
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
            using var form = new EditAccountForm(null);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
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
            if (dgvAccounts.CurrentRow?.DataBoundItem is Account account)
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
            if (dgvAccounts.CurrentRow?.DataBoundItem is not Account account) return;
            if (MessageBox.Show($"آیا از حذف «{account.Title}» اطمینان دارید؟", "تأیید حذف",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _accountService?.DeleteAccount(account.Id);
                LoadData();
                ShowToast("حذف شد");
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
            if (txtUsername?.Text?.Length > 0 == true)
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
            if (dgvAccounts.CurrentRow?.DataBoundItem is Account account)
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

    private void SyncDetailsPanelState()
    {
        try
        {
        if (dgvAccounts?.CurrentRow?.DataBoundItem is Account account)
        {
            lblSelectHint.Visible = false;
            foreach (Control c in pnlDetails.Controls)
                if (c != lblSelectHint) c.Visible = true;
            txtTitle.Text = account.Title;
            txtUsername.Text = account.Username ?? "";
            txtPassword.Text = account.Password ?? "●●●●●●●●";
            txtUrl.Text = account.Url ?? "";
            txtDescription.Text = account.Description ?? "";
            UpdateFavoriteButton(account.Id);
        }
        else
        {
            lblSelectHint.Visible = true;
            var isFavorites = lstCategories.SelectedItem?.ToString() == AccountService.FavoritesCategory;
            lblSelectHint.Text = isFavorites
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

    private void LstCategories_SelectedIndexChanged(object? sender, EventArgs e) => LoadData();

    private void TxtSearch_TextChanged(object? sender, EventArgs e) => LoadData();

    private void BtnSettings_Click(object? sender, EventArgs e)
    {
        try
        {
            if (AppServiceContext.Instance.IsAdmin)
            {
                using var form = new AdminPanelForm();
                form.ShowDialog();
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
