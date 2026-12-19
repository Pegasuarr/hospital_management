using System.Drawing;
using System.Windows.Forms;

namespace DoldamHospital;

public sealed class LoginForm : Form
{
    private readonly TextBox _txtUsername;
    private readonly TextBox _txtPassword;
    private readonly Button _btnLogin;
    private readonly Button _btnExit;

    public string LoggedInUser { get; private set; } = string.Empty;

    public LoginForm()
    {
        Text = "Doldam Hospital - Login";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(680, 360);
        BackColor = UI.ContentBg;

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = UI.Primary
        };

        var lblBrand = new Label
        {
            Text = "DOLDAM HOSPITAL",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Top,
            Height = 42,
            TextAlign = ContentAlignment.BottomCenter
        };

        var lblSub = new Label
        {
            Text = "Hospital Management System",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            ForeColor = UI.PrimaryLight,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopCenter
        };

        header.Controls.Add(lblSub);
        header.Controls.Add(lblBrand);

        var card = new Panel
        {
            Location = new Point(28, 96),
            Size = new Size(624, 236),
            BackColor = Color.White
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UI.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var imgPanel = new Panel
        {
            Location = new Point(1, 1),
            Size = new Size(220, 234),
            BackColor = UI.PrimaryLight
        };

        var picLogo = new PictureBox
        {
            Location = new Point(10, 14),
            Size = new Size(200, 168),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };
        var logoPath = Path.Combine(AppContext.BaseDirectory, "doldam_building.jpg");
        if (!File.Exists(logoPath))
        {
            logoPath = Path.Combine(AppContext.BaseDirectory, "assets", "hospital_logo.png");
        }
        if (File.Exists(logoPath))
        {
            using var fs = new FileStream(logoPath, FileMode.Open, FileAccess.Read);
            picLogo.Image = Image.FromStream(fs);
        }

        var lblWelcome = new Label
        {
            Text = "Doldam Hospital",
            Font = UI.FontBold,
            ForeColor = UI.PrimaryDark,
            Location = new Point(10, 190),
            Size = new Size(200, 26),
            TextAlign = ContentAlignment.MiddleCenter
        };

        imgPanel.Controls.Add(picLogo);
        imgPanel.Controls.Add(lblWelcome);

        var lblUser = UI.MakeLabel("Username", true);
        lblUser.Location = new Point(252, 26);

        _txtUsername = UI.MakeTextBox(340);
        _txtUsername.Location = new Point(252, 52);
        _txtUsername.Text = "admin";

        var lblPass = UI.MakeLabel("Password", true);
        lblPass.Location = new Point(252, 92);

        _txtPassword = UI.MakeTextBox(340, password: true);
        _txtPassword.Location = new Point(252, 118);

        var chkShowPassword = new CheckBox
        {
            Text = "Show password",
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            ForeColor = UI.TextMuted,
            Location = new Point(252, 148),
            AutoSize = true,
            Cursor = Cursors.Hand
        };
        chkShowPassword.CheckedChanged += (_, _) =>
        {
            _txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        };

        _btnLogin = UI.MakeButton("Log In", UI.Primary, 162, 38);
        _btnLogin.Location = new Point(252, 180);
        _btnLogin.Click += OnLoginClick;

        _btnExit = UI.MakeSecondaryButton("Exit", 162, 38);
        _btnExit.Location = new Point(430, 180);
        _btnExit.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        card.Controls.AddRange([imgPanel, lblUser, _txtUsername, lblPass, _txtPassword, chkShowPassword, _btnLogin, _btnExit]);

        Controls.Add(card);
        Controls.Add(header);

        AcceptButton = _btnLogin;
        CancelButton = _btnExit;
    }

    private void OnLoginClick(object? sender, EventArgs e)
    {
        var username = _txtUsername.Text.Trim();
        var password = _txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            UI.ShowWarning("Please enter both username and password.");
            return;
        }

        try
        {
            var result = Db.Scalar(
                "SELECT full_name FROM users WHERE username = @u AND password_hash = crypt(@p, password_hash)",
                ("u", username),
                ("p", password));

            if (result is null)
            {
                UI.ShowWarning("Invalid username or password.");
                _txtPassword.SelectAll();
                _txtPassword.Focus();
                return;
            }

            LoggedInUser = result.ToString() ?? username;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to connect to PostgreSQL database. Make sure Docker is running.", ex);
        }
    }

    private void InitializeComponent()
    {

    }
}
