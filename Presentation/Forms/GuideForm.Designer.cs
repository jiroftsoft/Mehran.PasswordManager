namespace Mehran.PasswordManager.Presentation.Forms;

partial class GuideForm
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
        txtGuide = new TextBox();

        SuspendLayout();

        this.Text = "راهنمای استفاده - برای منشی و پرستار";
        this.Size = new Size(550, 520);
        this.StartPosition = FormStartPosition.CenterParent;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.Font = new Font("Tahoma", 11F);
        this.BackColor = Color.FromArgb(248, 250, 252);

        txtGuide.Multiline = true;
        txtGuide.ReadOnly = true;
        txtGuide.ScrollBars = ScrollBars.Vertical;
        txtGuide.Dock = DockStyle.Fill;
        txtGuide.Font = new Font("Tahoma", 12F);
        txtGuide.BackColor = Color.White;
        txtGuide.BorderStyle = BorderStyle.None;
        txtGuide.Margin = new Padding(20);
        txtGuide.Text = """
            📖 راهنمای ساده - بدون نیاز به دانش فنی

            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            مرحله ۱: انتخاب دسته
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            «علاقه‌مندی» سایات پرکاربرد شماست (حداکثر ۱۰ تا).
            با انتخاب یک سایت و زدن «اضافه به علاقه‌مندی» پر کنید.
            یا از لیست (بیمه، آزمایشگاه، HIS و ...) انتخاب کنید.
            یا در باکس جستجو بنویسید تا فیلتر شود.

            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            مرحله ۲: انتخاب سایت
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            روی هر ردیف از جدول وسط کلیک کنید.
            اطلاعات آن سایت در پنل سمت راست نمایش داده می‌شود.

            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            مرحله ۳: کپی یا باز کردن
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            • دکمه سبز «کپی نام کاربری» → یوزر کپی می‌شود
            • دکمه سبز «کپی رمز عبور» → پسورد کپی می‌شود
            • دکمه سبز «باز کردن سایت» → سایت در مرورگر باز می‌شود

            سپس در سایت paste کنید (Ctrl+V) و وارد شوید.

            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            نکات مهم
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            ✓ اطلاعات هر ۳۰ ثانیه خودکار بروزرسانی می‌شود
            ✓ در صورت تغییر رمز توسط IT، همان‌جا بروزرسانی می‌شود
            ✓ سوالی داشتید با پشتیبانی IT تماس بگیرید

            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            🛡️ طراحی و توسعه
            ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
            مهندس مهران سلطانی‌پور | بیمارستان کاشانی جیرفت
            تلفن: 0913 638 1995
            """;

        Controls.Add(txtGuide);

        ResumeLayout(false);
    }

    private TextBox txtGuide = null!;
}
