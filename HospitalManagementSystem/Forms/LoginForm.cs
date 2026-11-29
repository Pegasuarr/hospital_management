using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtPassword = null!;
        private ComboBox cmbRole = null!;
        private Label lblError = null!;
        private Button btnLogin = null!;
        private Button btnCancel = null!;
        private CheckBox chkShowPassword = null!;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Doldam Hospital — Clinical Workstation";
            Size = new Size(940, 580);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = UITheme.CardBg;
            Font = UITheme.BodyFont;

            // Main split container: Left (Full-bleed Doldam Photo), Right (Clinical Sign-In)
            var splitLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
            splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));

            // --- Left Panel: Full-Bleed Real Photography ---
            var pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.NavyDark,
                Margin = new Padding(0)
            };

            var buildingPhoto = LoadBuildingImage();
            FormClosed += (s, e) => buildingPhoto?.Dispose();

            pnlLeft.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                if (buildingPhoto != null)
                {
                    int imgW = pnlLeft.Width;
                    int imgH = pnlLeft.Height;
                    var targetRect = new Rectangle(0, 0, imgW, imgH);

                    float targetAspect = (float)imgW / imgH;
                    float srcAspect = (float)buildingPhoto.Width / buildingPhoto.Height;
                    Rectangle srcRect;
                    if (srcAspect > targetAspect)
                    {
                        int cropW = (int)(buildingPhoto.Height * targetAspect);
                        int cropX = (buildingPhoto.Width - cropW) / 2;
                        srcRect = new Rectangle(cropX, 0, cropW, buildingPhoto.Height);
                    }
                    else
                    {
                        int cropH = (int)(buildingPhoto.Width / targetAspect);
                        int cropY = (buildingPhoto.Height - cropH) / 2;
                        srcRect = new Rectangle(0, cropY, buildingPhoto.Width, cropH);
                    }

                    e.Graphics.DrawImage(buildingPhoto, targetRect, srcRect, GraphicsUnit.Pixel);

                    // Top & bottom solid translucent scrims (no purple gradient)
                    using (var topScrim = new SolidBrush(Color.FromArgb(195, 11, 25, 44)))
                    {
                        e.Graphics.FillRectangle(topScrim, 0, 0, imgW, 96);
                    }
                    using (var bottomScrim = new SolidBrush(Color.FromArgb(215, 11, 25, 44)))
                    {
                        e.Graphics.FillRectangle(bottomScrim, 0, imgH - 56, imgW, 56);
                    }
                }
                else
                {
                    using (var buildingBmp = IconHelper.CreateHospitalBuildingGraphic(pnlLeft.Width, pnlLeft.Height))
                    {
                        e.Graphics.DrawImage(buildingBmp, 0, 0);
                    }
                }
            };

            var pbLogo = new PictureBox
            {
                Image = IconHelper.CreateHospitalLogo(44),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Size = new Size(48, 48),
                Location = new Point(24, 22),
                BackColor = Color.FromArgb(195, 11, 25, 44)
            };
            pnlLeft.Controls.Add(pbLogo);

            var lblBrandTitle = new Label
            {
                Text = "Doldam Hospital",
                Font = UITheme.DisplayFont,
                ForeColor = Color.White,
                Location = new Point(82, 20),
                AutoSize = true,
                BackColor = Color.FromArgb(195, 11, 25, 44)
            };
            pnlLeft.Controls.Add(lblBrandTitle);

            var lblBrandSub = new Label
            {
                Text = "Regional Trauma & Surgical Center",
                Font = UITheme.SmallFont,
                ForeColor = Color.FromArgb(203, 213, 225),
                Location = new Point(84, 52),
                AutoSize = true,
                BackColor = Color.FromArgb(195, 11, 25, 44)
            };
            pnlLeft.Controls.Add(lblBrandSub);

            var pbLocIcon = new PictureBox
            {
                Image = IconHelper.CreateNavIcon("location", Color.FromArgb(56, 189, 248), 16),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Size = new Size(20, 20),
                Location = new Point(22, 505),
                BackColor = Color.FromArgb(215, 11, 25, 44)
            };
            pnlLeft.Controls.Add(pbLocIcon);

            var lblLocation = new Label
            {
                Text = "Sanjeong-ho, Pocheon-si  |  Gangwon Trauma Network",
                Font = UITheme.SmallFont,
                ForeColor = Color.FromArgb(226, 232, 240),
                Location = new Point(46, 507),
                AutoSize = true,
                BackColor = Color.FromArgb(215, 11, 25, 44)
            };
            pnlLeft.Controls.Add(lblLocation);

            splitLayout.Controls.Add(pnlLeft, 0, 0);

            // --- Right Panel: Clinical Sign-In Form ---
            var pnlRight = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.CardBg,
                Padding = new Padding(48, 36, 48, 28),
                AutoScroll = true,
                Margin = new Padding(0)
            };

            var lblKicker = new Label
            {
                Text = "CLINICAL WORKSTATION ACCESS",
                Font = UITheme.CaptionFont,
                ForeColor = UITheme.PrimaryBlue,
                Location = new Point(48, 38),
                AutoSize = true
            };
            pnlRight.Controls.Add(lblKicker);

            var lblLoginHeader = new Label
            {
                Text = "Sign in to Doldam Operations",
                Font = UITheme.DisplayFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(46, 58),
                AutoSize = true
            };
            pnlRight.Controls.Add(lblLoginHeader);

            var lblLoginSub = new Label
            {
                Text = "Authenticate with your staff role to manage triage, OR schedules, and patient charts.",
                Font = UITheme.BodyFont,
                ForeColor = UITheme.TextMuted,
                Location = new Point(48, 94),
                MaximumSize = new Size(380, 0),
                AutoSize = true
            };
            pnlRight.Controls.Add(lblLoginSub);

            int y = 152;
            int inputWidth = 370;

            // 1. Role Selection
            var lblRole = new Label { Text = "Staff Role", Location = new Point(48, y), AutoSize = true, Font = UITheme.BodyBold, ForeColor = UITheme.TextDark };
            pnlRight.Controls.Add(lblRole);
            y += 24;

            cmbRole = new ComboBox
            {
                Location = new Point(48, y),
                Width = inputWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font(UITheme.BodyFont.FontFamily, 10.5F),
                Height = 36
            };
            cmbRole.Items.AddRange(new object[] { "Admin", "Doctor", "Nurse", "Receptionist", "Manager" });
            cmbRole.SelectedIndex = 0;
            pnlRight.Controls.Add(cmbRole);
            y += 50;

            // 2. Password Field
            var lblPass = new Label { Text = "Workstation Password", Location = new Point(48, y), AutoSize = true, Font = UITheme.BodyBold, ForeColor = UITheme.TextDark };
            pnlRight.Controls.Add(lblPass);
            y += 24;

            txtPassword = new TextBox
            {
                Location = new Point(48, y),
                Width = inputWidth,
                PasswordChar = '•',
                Font = new Font(UITheme.BodyFont.FontFamily, 10.5F),
                PlaceholderText = "Enter staff password",
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlRight.Controls.Add(txtPassword);
            y += 34;

            chkShowPassword = new CheckBox
            {
                Text = "Show password",
                Location = new Point(48, y),
                AutoSize = true,
                Font = UITheme.SmallFont,
                ForeColor = UITheme.TextMuted
            };
            chkShowPassword.CheckedChanged += (s, e) => txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '•';
            pnlRight.Controls.Add(chkShowPassword);
            y += 32;

            // Error Label
            lblError = new Label
            {
                Text = "",
                ForeColor = UITheme.DangerRed,
                Location = new Point(48, y),
                Width = inputWidth,
                Height = 42,
                Font = UITheme.SmallFont
            };
            pnlRight.Controls.Add(lblError);
            y += 46;

            // Buttons: Login and Cancel
            btnLogin = UITheme.CreatePrimaryButton("Sign In", 180, 42);
            btnLogin.Location = new Point(48, y);
            btnLogin.Click += BtnLogin_Click;
            pnlRight.Controls.Add(btnLogin);

            btnCancel = UITheme.CreateSecondaryButton("Exit", 180, 42);
            btnCancel.Location = new Point(238, y);
            btnCancel.Click += (s, e) => Application.Exit();
            pnlRight.Controls.Add(btnCancel);

            // Database connection settings link at bottom
            var lnkDbSettings = new LinkLabel
            {
                Text = "Database Connection Settings",
                Font = UITheme.SmallFont,
                LinkColor = UITheme.PrimaryBlue,
                ActiveLinkColor = UITheme.PrimaryBlueHover,
                Location = new Point(48, y + 60),
                AutoSize = true
            };
            lnkDbSettings.LinkClicked += (s, e) => OpenDatabaseSettings();
            pnlRight.Controls.Add(lnkDbSettings);

            splitLayout.Controls.Add(pnlRight, 1, 0);

            Controls.Add(splitLayout);
            AcceptButton = btnLogin;
            CancelButton = btnCancel;

            Shown += (s, e) =>
            {
                txtPassword.Clear();
                txtPassword.Focus();
                System.Threading.Tasks.Task.Run(() => DoctorDataAccess.EnsureDrRomanticRoster());
            };
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Text = "Connecting to database...";
            lblError.ForeColor = UITheme.PrimaryBlue;
            Refresh();

            string role = cmbRole.SelectedItem?.ToString() ?? "Admin";
            string password = txtPassword.Text.Trim();

            if (AuthService.LoginByRole(role, password, out string error))
            {
                lblError.Text = "Login successful!";
                lblError.ForeColor = UITheme.SuccessGreen;

                var mainForm = new MainDashboardForm();
                mainForm.FormClosed += (s, args) => Close();
                Hide();
                mainForm.Show();
            }
            else
            {
                lblError.Text = error;
                lblError.ForeColor = UITheme.DangerRed;

                if (error.IndexOf("network-related", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    error.IndexOf("connection", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    error.IndexOf("instance-specific", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    error.IndexOf("failed to connect", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    error.IndexOf("refused", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    error.IndexOf("timeout", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    var res = MessageBox.Show(
                        "Cannot connect to the database:\n\n" +
                        error + "\n\n" +
                        "If you are running PostgreSQL in Docker:\n" +
                        "1. Ensure Docker Desktop is running.\n" +
                        "2. Run 'start_postgres_docker.bat' in the project folder to start the container.\n\n" +
                        "Would you like to open 'Database Connection Settings' to test or change settings?",
                        "Database Connection Notice",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (res == DialogResult.Yes)
                    {
                        OpenDatabaseSettings();
                    }
                }
            }
        }

        private void OpenDatabaseSettings()
        {
            using (var dlg = new ConnectionSettingsDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    lblError.Text = "Connection string updated. Ready to sign in.";
                    lblError.ForeColor = UITheme.SuccessGreen;
                }
            }
        }

        private static Image? LoadBuildingImage()
        {
            try
            {
                string? imgPath = ResolveBuildingImagePath();
                if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                {
                    using (var stream = new MemoryStream(File.ReadAllBytes(imgPath)))
                    {
                        return Image.FromStream(stream);
                    }
                }
            }
            catch { }
            return null;
        }

        private static string? ResolveBuildingImagePath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = new[]
            {
                Path.Combine(baseDir, "Resources", "doldam_building.jpg"),
                Path.Combine(baseDir, @"..\..\..\Resources", "doldam_building.jpg"),
                Path.Combine(Directory.GetCurrentDirectory(), "Resources", "doldam_building.jpg"),
                Path.Combine(Directory.GetCurrentDirectory(), "HospitalManagementSystem", "Resources", "doldam_building.jpg")
            };

            foreach (var p in candidates)
            {
                if (File.Exists(p)) return Path.GetFullPath(p);
            }
            return null;
        }
    }
}
