using Mehran.PasswordManager.Application.Services;
using Mehran.PasswordManager.Core.Interfaces;
using Mehran.PasswordManager.Core.Models;
using Mehran.PasswordManager.Infrastructure.ErrorHandling;

namespace Mehran.PasswordManager.Presentation.Forms;

public partial class CategoryManagementForm : Form
{
    private ICategoryRepository? _categoryRepo;

    public CategoryManagementForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            _categoryRepo ??= AppServiceContext.Instance.CategoryRepository;
            LoadCategories();
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در بارگذاری");
        }
    }

    private void LoadCategories()
    {
        if (_categoryRepo == null) return;
        var categories = _categoryRepo.GetAll();
        dgvCategories.DataSource = categories?.ToList() ?? new List<Category>();
        SetPersianHeaders();
    }

    private void SetPersianHeaders()
    {
        var headers = new Dictionary<string, string>
        {
            ["Id"] = "شناسه",
            ["Name"] = "نام دسته‌بندی"
        };
        foreach (DataGridViewColumn col in dgvCategories.Columns)
            if (headers.TryGetValue(col.Name, out var text))
                col.HeaderText = text;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        var name = InputDialog.Show("نام دسته‌بندی جدید:", "افزودن دسته", "");
        if (string.IsNullOrWhiteSpace(name) || _categoryRepo == null) return;

        try
        {
            _categoryRepo.Insert(name.Trim());
            AppServiceContext.Instance.LogRepository.Log($"افزودن دسته: {name}");
            LoadCategories();
            MessageBox.Show("دسته‌بندی اضافه شد.", "تأیید", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا");
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (dgvCategories.CurrentRow?.DataBoundItem is not Category cat || _categoryRepo == null)
        {
            MessageBox.Show("لطفاً یک دسته را انتخاب کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var name = InputDialog.Show("نام جدید:", "ویرایش دسته", cat.Name);
        if (string.IsNullOrWhiteSpace(name) || name.Trim() == cat.Name) return;

        try
        {
            _categoryRepo.Update(cat.Id, name.Trim());
            AppServiceContext.Instance.LogRepository.Log($"ویرایش دسته: {cat.Name} به {name}");
            LoadCategories();
            MessageBox.Show("ویرایش انجام شد.", "تأیید", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا");
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvCategories.CurrentRow?.DataBoundItem is not Category cat || _categoryRepo == null)
        {
            MessageBox.Show("لطفاً یک دسته را انتخاب کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"آیا از حذف «{cat.Name}» اطمینان دارید؟\n\nتوجه: حساب‌های این دسته بدون دسته‌بندی می‌شوند.", "تأیید حذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _categoryRepo.Delete(cat.Id);
            AppServiceContext.Instance.LogRepository.Log($"حذف دسته: {cat.Name}");
            LoadCategories();
            MessageBox.Show("حذف انجام شد.", "تأیید", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا");
        }
    }
}
