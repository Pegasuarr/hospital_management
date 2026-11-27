using System;
using System.Drawing;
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
            Text = "Doldam Hospital";
            Size = new Size(920, 580);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;
            Font = UITheme.BodyFont;

            // Main split container: Left (Branding & Building Graphic), Right (Form)
            var splitLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44f));
            splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56f));

            // --- Left Panel: Hospital Branding & Illustration ---
            var pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.NavyDark
            };

            var buildingPhoto = LoadBuildingImage();
            FormClosed += (s, e) => buildingPhoto?.Dispose();

            pnlLeft.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                if (buildingPhoto != null)
                {
                    int imgX = 20;
                    int imgY = 100;
                    int imgW = pnlLeft.Width - 40;
                    int imgH = pnlLeft.Height - imgY - 42;

                    if (imgW > 50 && imgH > 50)
                    {
                        var targetRect = new Rectangle(imgX, imgY, imgW, imgH);

                        // Center-crop source aspect ratio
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

                        // Clean photo border
                        using (var borderPen = new Pen(Color.FromArgb(80, 255, 255, 255), 1.5f))
                        {
                            e.Graphics.DrawRectangle(borderPen, targetRect);
                        }
                    }
                }
                else
                {
                    using (var buildingBmp = IconHelper.CreateHospitalBuildingGraphic(pnlLeft.Width, pnlLeft.Height - 160))
                    {
                        e.Graphics.DrawImage(buildingBmp, 0, 160);
                    }
                }
            };

            var pbLogo = new PictureBox
            {
                Image = IconHelper.CreateHospitalLogo(56),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Size = new Size(60, 60),
                Location = new Point(28, 24),
                BackColor = Color.Transparent
            };
            pnlLeft.Controls.Add(pbLogo);

            var lblBrandTitle = new Label
            {
                Text = "Doldam Hospital",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(96, 22),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlLeft.Controls.Add(lblBrandTitle);

            var lblBrandSub = new Label
            {
                Text = "Regional Trauma Center",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(98, 54),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlLeft.Controls.Add(lblBrandSub);

            var lblLocation = new Label
            {
                Text = "📍 Doldam Hospital | Sanjeong-ho, Pocheon-si",
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(22, 542),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlLeft.Controls.Add(lblLocation);

            splitLayout.Controls.Add(pnlLeft, 0, 0);

            // --- Right Panel: Login Credentials Form ---
            var pnlRight = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(45, 30, 45, 25),
                AutoScroll = true
            };

            var lblLoginHeader = new Label
            {
                Text = "Account Login",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = UITheme.TextDark,
                Location = new Point(45, 25),
                AutoSize = true
            };
            pnlRight.Controls.Add(lblLoginHeader);

            var lblLoginSub = new Label
            {
                Text = "Please select your hospital role and enter password to sign in.",
                Font = UITheme.BodyFont,
                ForeColor = UITheme.TextMuted,
                Location = new Point(47, 60),
                AutoSize = true
            };
            pnlRight.Controls.Add(lblLoginSub);

            int y = 110;
            int inputWidth = 360;

            // 1. Role Selection
            var lblRole = new Label { Text = "Select Role:", Location = new Point(47, y), AutoSize = true, Font = UITheme.BodyBold };
            pnlRight.Controls.Add(lblRole);
            y += 24;

            cmbRole = new ComboBox
            {
                Location = new Point(47, y),
                Width = inputWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10.5F),
                Height = 36
            };
            cmbRole.Items.AddRange(new object[] { "Admin", "Doctor", "Nurse", "Receptionist", "Manager" });
            cmbRole.SelectedIndex = 0; // Default Admin
            pnlRight.Controls.Add(cmbRole);
            y += 48;

            // 2. Password Field
            var lblPass = new Label { Text = "Password:", Location = new Point(47, y), AutoSize = true, Font = UITheme.BodyBold };
            pnlRight.Controls.Add(lblPass);
            y += 24;

            txtPassword = new TextBox
            {
                Location = new Point(47, y),
                Width = inputWidth,
                PasswordChar = '•',
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Enter password"
            };
            pnlRight.Controls.Add(txtPassword);
            y += 36;

            chkShowPassword = new CheckBox
            {
                Text = "Show Password",
                Location = new Point(47, y),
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
                Location = new Point(47, y),
                Width = inputWidth,
                Height = 45,
                Font = UITheme.SmallFont
            };
            pnlRight.Controls.Add(lblError);
            y += 50;

            // Buttons: Login and Cancel
            btnLogin = UITheme.CreatePrimaryButton("Sign In", 175, 42);
            btnLogin.Location = new Point(47, y);
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;
            pnlRight.Controls.Add(btnLogin);

            btnCancel = UITheme.CreateSecondaryButton("Cancel", 175, 42);
            btnCancel.Location = new Point(232, y);
            btnCancel.Click += (s, e) => Application.Exit();
            pnlRight.Controls.Add(btnCancel);

            splitLayout.Controls.Add(pnlRight, 1, 0);

            Controls.Add(splitLayout);
            AcceptButton = btnLogin;
            CancelButton = btnCancel;

            // Focus on password box on startup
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
