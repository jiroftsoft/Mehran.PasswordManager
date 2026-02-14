namespace Mehran.PasswordManager.Presentation.Forms;

public static class InputDialog
{
    public static string? Show(string prompt, string title, string defaultValue = "")
    {
        using var form = new Form
        {
            Text = title,
            Size = new Size(400, 130),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent
        };

        var lbl = new Label
        {
            Text = prompt,
            Left = 15,
            Top = 15,
            Width = 360,
            Font = new Font("Tahoma", 9F)
        };

        var txt = new TextBox
        {
            Left = 15,
            Top = 40,
            Width = 360,
            Text = defaultValue,
            Font = new Font("Tahoma", 9F)
        };

        var btnOk = new Button
        {
            Text = "تأیید",
            Left = 200,
            Top = 75,
            Width = 85,
            DialogResult = DialogResult.OK
        };

        var btnCancel = new Button
        {
            Text = "انصراف",
            Left = 290,
            Top = 75,
            Width = 85,
            DialogResult = DialogResult.Cancel
        };

        form.Controls.AddRange([lbl, txt, btnOk, btnCancel]);
        form.AcceptButton = btnOk;
        form.CancelButton = btnCancel;
        form.RightToLeft = RightToLeft.Yes;
        form.RightToLeftLayout = true;

        return form.ShowDialog() == DialogResult.OK ? txt.Text : null;
    }

    /// <summary>نمایش با چک‌باکس «فقط ادمین ببیند» — برای دسته محرمانه</summary>
    public static (string? Name, bool IsConfidential)? ShowWithConfidential(string prompt, string title, string defaultValue = "", bool defaultConfidential = false)
    {
        using var form = new Form
        {
            Text = title,
            Size = new Size(420, 180),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent
        };

        var lbl = new Label
        {
            Text = prompt,
            Left = 15,
            Top = 15,
            Width = 380,
            Font = new Font("Tahoma", 9F)
        };

        var txt = new TextBox
        {
            Left = 15,
            Top = 40,
            Width = 380,
            Text = defaultValue,
            Font = new Font("Tahoma", 9F)
        };

        var chk = new CheckBox
        {
            Text = "🔒 محرمانه (فقط ادمین ببیند)",
            Left = 15,
            Top = 75,
            Width = 250,
            Checked = defaultConfidential,
            Font = new Font("Tahoma", 9F)
        };

        var btnOk = new Button { Text = "تأیید", Left = 210, Top = 115, Width = 85, DialogResult = DialogResult.OK };
        var btnCancel = new Button { Text = "انصراف", Left = 305, Top = 115, Width = 85, DialogResult = DialogResult.Cancel };

        form.Controls.AddRange([lbl, txt, chk, btnOk, btnCancel]);
        form.AcceptButton = btnOk;
        form.CancelButton = btnCancel;
        form.RightToLeft = RightToLeft.Yes;
        form.RightToLeftLayout = true;

        if (form.ShowDialog() != DialogResult.OK) return null;
        var name = txt.Text?.Trim();
        return string.IsNullOrEmpty(name) ? null : (name, chk.Checked);
    }
}
