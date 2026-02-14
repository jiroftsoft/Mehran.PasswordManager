namespace Mehran.PasswordManager.Presentation.Forms;

partial class AboutForm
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
        txtCredits = new TextBox();
        btnClose = new Button();

        var bgDark = Color.FromArgb(13, 17, 23);
        var greenAccent = Color.FromArgb(48, 209, 88);
        var fontMono = new Font("Consolas", 10F);

        this.Text = "Developer Credits";
        this.Size = new Size(580, 460);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = bgDark;
        this.RightToLeft = RightToLeft.No;
        this.Font = new Font("Consolas", 9F);

        var creditsText = """
            ##############################################################
            ##                                                          ##
            ##    #   #  #####  #   #  ####   ###   #   #                ##
            ##    ## ##  #      #   #  #   # #   #  ##  #                ##
            ##    # # #  ####   #   #  ####  #####  # # #                ##
            ##    #   #  #      #   #  #  #  #   #  #  ##                ##
            ##    #   #  #####  #   #  #   # #   #  #   #                ##
            ##            M     E     H     R     A     N               ##
            ##                                                          ##
            ##         P A S S W O R D   M A N A G E R   v 1 . 0         ##
            ##                                                          ##
            ##############################################################
            
            +------------------------------------------------------------+
            | DEVELOPER                                                  |
            | ----------                                                |
            | Eng. Mehran Soltanipour                                    |
            | Security Engineer  |  Software Architect                   |
            +------------------------------------------------------------+
            
            +------------------------------------------------------------+
            | ORGANIZATION                                               |
            | ------------                                               |
            | Kashani Hospital - Jiroft                                  |
            | بيمارستان كاشاني جيرفت                                     |
            +------------------------------------------------------------+
            
            +------------------------------------------------------------+
            | CONTACT                                                    |
            | -------                                                    |
            | +98 913 638 1995                                           |
            +------------------------------------------------------------+
            
            [ Clean Architecture ] [ DPAPI ] [ SQLite ] [ Enterprise ]
            
            ##############################################################
            """;

        txtCredits.Multiline = true;
        txtCredits.ReadOnly = true;
        txtCredits.ScrollBars = ScrollBars.Both;
        txtCredits.WordWrap = false;
        txtCredits.Dock = DockStyle.Fill;
        txtCredits.Font = fontMono;
        txtCredits.BackColor = bgDark;
        txtCredits.ForeColor = greenAccent;
        txtCredits.BorderStyle = BorderStyle.None;
        txtCredits.Text = creditsText;

        btnClose.Text = "[ CLOSE ]";
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.BackColor = Color.FromArgb(33, 38, 45);
        btnClose.ForeColor = greenAccent;
        btnClose.Font = new Font("Consolas", 9F);
        btnClose.Size = new Size(100, 32);
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.FlatAppearance.BorderColor = greenAccent;
        btnClose.Click += (_, _) => Close();

        var pnlBottom = new Panel { Height = 48, Dock = DockStyle.Bottom, BackColor = bgDark };
        pnlBottom.Controls.Add(btnClose);
        btnClose.Location = new Point(pnlBottom.Width - 116, 8);

        this.Controls.Add(txtCredits);
        this.Controls.Add(pnlBottom);
        pnlBottom.BringToFront();

        this.Load += (_, _) => btnClose.Left = pnlBottom.Width - 116;
        this.Resize += (_, _) => btnClose.Left = pnlBottom.Width - 116;
    }

    private TextBox txtCredits = null!;
    private Button btnClose = null!;
}
