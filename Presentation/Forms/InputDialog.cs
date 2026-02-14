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
}
