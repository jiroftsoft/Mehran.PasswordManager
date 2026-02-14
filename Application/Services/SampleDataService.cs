using Mehran.PasswordManager.Core.Interfaces;
using Mehran.PasswordManager.Core.Models;

namespace Mehran.PasswordManager.Application.Services;

public static class SampleDataService
{
    private static readonly string[] SampleDomains =
    [
        "portal.insurance.ir", "bimetehran.ir", "salamat.gov.ir",
        "lab.medical.ir", "labtest.ir", "pathology.center",
        "his.hospital.ir", "emr.medical.ir", "patient.portal",
        "finance.hospital.ir", "accounting.ir", "payroll.medical"
    ];

    public static (int Added, string Message) SeedSampleData(ICategoryRepository categoryRepo,
        IAccountRepository accountRepo, ISecurityService securityService)
    {
        var categories = categoryRepo.GetAll();
        if (categories.Count == 0)
            return (0, "هیچ دسته‌بندی وجود ندارد. ابتدا دسته‌ها را ایجاد کنید.");

        var count = 0;
        foreach (var category in categories)
        {
            for (var i = 1; i <= 20; i++)
            {
                var domain = SampleDomains[(category.Id + i) % SampleDomains.Length];
                var account = new Account
                {
                    Title = $"{category.Name} - سایت {i}",
                    Url = $"https://{domain}/category{i}",
                    Username = $"user_{category.Name}_{i}",
                    Password = $"Pass_{category.Id}_{i}",
                    Category = category.Name,
                    Description = $"حساب نمونه {i} برای تست عملکرد"
                };

                var encrypted = securityService.Encrypt(account.Password);
                var toSave = new Account
                {
                    Title = account.Title,
                    Url = account.Url,
                    Username = account.Username,
                    Password = encrypted,
                    Category = account.Category,
                    Description = account.Description
                };

                accountRepo.Insert(toSave);
                count++;
            }
        }

        return (count, $"{count} حساب نمونه در {categories.Count} دسته اضافه شد.");
    }
}
