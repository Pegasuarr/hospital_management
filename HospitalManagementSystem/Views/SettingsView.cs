using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Presenters;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.Views
{
    public class SettingsView : BaseHospitalView, ISettingsView
    {
        private readonly SettingsPresenter _presenter;

        // Hospital Info Fields
        private TextBox txtHospitalName = null!;
        private TextBox txtAddress = null!;
        private TextBox txtPhone = null!;
        private TextBox txtEmail = null!;
        private TextBox txtEmergencyHotline = null!;

        // Password Change Fields
        private TextBox txtCurrentPass = null!;
        private TextBox txtNewPass = null!;
        private TextBox txtConfirmPass = null!;

        // Database Config Fields
        private TextBox txtConnectionString = null!;
        private Label lblDbStatus = null!;

        public SettingsView()
        {
            _presenter = new SettingsPresenter(this);
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = UITheme.Background;
            AutoScroll = true;
            Padding = new Padding(20);

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                AutoScroll = true
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 340));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 320));

            // --- 1. Hospital Information Card ---
            var pnlHospitalCard = UITheme.CreateCardPanel();
            pnlHospitalCard.Dock = DockStyle.Fill;
            pnlHospitalCard.Margin = new Padding(0, 0, 10, 10);
            pnlHospitalCard.AutoScroll = true;

            var lblHospTitle = new Label
            {
                Text = "Hospital Identity & Contact Details",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(16, 16),
                AutoSize = true
            };
            pnlHospitalCard.Controls.Add(lblHospTitle);

            int y = 50;
            int fieldWidth = 260;

            AddField(pnlHospitalCard, "Hospital Name:", ref y, out txtHospitalName, fieldWidth);
            AddField(pnlHospitalCard, "Address:", ref y, out txtAddress, fieldWidth);
            AddField(pnlHospitalCard, "Phone Number:", ref y, out txtPhone, fieldWidth);
            AddField(pnlHospitalCard, "Official Email:", ref y, out txtEmail, fieldWidth);
            AddField(pnlHospitalCard, "Emergency Line:", ref y, out txtEmergencyHotline, fieldWidth);

            var btnSaveHosp = UITheme.CreatePrimaryButton("Save Hospital Info", 160, 36);
            btnSaveHosp.Location = new Point(140, y + 10);
            btnSaveHosp.Click += (s, e) => SaveHospitalInfo();
            pnlHospitalCard.Controls.Add(btnSaveHosp);

            mainLayout.Controls.Add(pnlHospitalCard, 0, 0);

            // --- 2. My Profile & Password Security ---
            var pnlSecurityCard = UITheme.CreateCardPanel();
            pnlSecurityCard.Dock = DockStyle.Fill;
            pnlSecurityCard.Margin = new Padding(10, 0, 0, 10);
            pnlSecurityCard.AutoScroll = true;

            var lblSecTitle = new Label
            {
                Text = "User Profile & Security Settings",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(16, 16),
                AutoSize = true
            };
            pnlSecurityCard.Controls.Add(lblSecTitle);

            y = 50;
            var lblCurrentAccount = new Label
            {
                Text = $"Logged in as: {AuthService.CurrentUser?.FullName ?? "User"} ({AuthService.CurrentUser?.Role ?? "Unknown"})",
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue,
                Location = new Point(16, y),
                AutoSize = true
            };
            pnlSecurityCard.Controls.Add(lblCurrentAccount);
            y += 35;

            AddField(pnlSecurityCard, "Current Password:", ref y, out txtCurrentPass, fieldWidth);
            txtCurrentPass.PasswordChar = '•';

            AddField(pnlSecurityCard, "New Password:", ref y, out txtNewPass, fieldWidth);
            txtNewPass.PasswordChar = '•';

            AddField(pnlSecurityCard, "Confirm Password:", ref y, out txtConfirmPass, fieldWidth);
            txtConfirmPass.PasswordChar = '•';

            var btnChangePass = UITheme.CreatePrimaryButton("Update Password", 160, 36);
            btnChangePass.Location = new Point(140, y + 10);
            btnChangePass.Click += (s, e) => ChangePassword();
            pnlSecurityCard.Controls.Add(btnChangePass);

            mainLayout.Controls.Add(pnlSecurityCard, 1, 0);

            // --- 3. Database Connection Configuration ---
            var pnlDbCard = UITheme.CreateCardPanel();
            pnlDbCard.Dock = DockStyle.Fill;
            pnlDbCard.Margin = new Padding(0, 10, 10, 0);
            pnlDbCard.AutoScroll = true;

            var lblDbTitle = new Label
            {
                Text = "Database Configuration & Tools",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(16, 16),
                AutoSize = true
            };
            pnlDbCard.Controls.Add(lblDbTitle);

            y = 50;
            var lblConn = new Label { Text = "Connection String:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtConnectionString = new TextBox
            {
                Location = new Point(16, y + 25),
                Width = 420,
                Height = 55,
                Multiline = true,
                Text = DatabaseHelper.ConnectionString,
                Font = new Font("Consolas", 9F)
            };
            pnlDbCard.Controls.Add(lblConn);
            pnlDbCard.Controls.Add(txtConnectionString);
            y += 90;

            // Presets
            var lblPresets = new Label { Text = "Quick Presets:", Location = new Point(16, y), AutoSize = true, Font = UITheme.SmallFont, ForeColor = UITheme.TextMuted };
            pnlDbCard.Controls.Add(lblPresets);

            var btnPresetLocal = new LinkLabel { Text = "Localhost", Location = new Point(100, y), AutoSize = true };
            btnPresetLocal.LinkClicked += (s, e) => txtConnectionString.Text = @"Server=localhost;Database=HospitalManagementDB;Integrated Security=True;TrustServerCertificate=True;";
            pnlDbCard.Controls.Add(btnPresetLocal);

            var btnPresetExpress = new LinkLabel { Text = @".\SQLEXPRESS", Location = new Point(170, y), AutoSize = true };
            btnPresetExpress.LinkClicked += (s, e) => txtConnectionString.Text = @"Server=.\SQLEXPRESS;Database=HospitalManagementDB;Integrated Security=True;TrustServerCertificate=True;";
            pnlDbCard.Controls.Add(btnPresetExpress);

            var btnPresetLocalDb = new LinkLabel { Text = "(localdb)", Location = new Point(270, y), AutoSize = true };
            btnPresetLocalDb.LinkClicked += (s, e) => txtConnectionString.Text = @"Server=(localdb)\MSSQLLocalDB;Database=HospitalManagementDB;Integrated Security=True;TrustServerCertificate=True;";
            pnlDbCard.Controls.Add(btnPresetLocalDb);
            y += 28;

            var btnTestConn = UITheme.CreateSecondaryButton("Test Connection", 130, 36);
            btnTestConn.Location = new Point(16, y);
            btnTestConn.Click += (s, e) => TestDatabaseConnection();
            pnlDbCard.Controls.Add(btnTestConn);

            var btnSaveConn = UITheme.CreatePrimaryButton("Apply String", 120, 36);
            btnSaveConn.Location = new Point(155, y);
            btnSaveConn.Click += (s, e) =>
            {
                DatabaseHelper.ConnectionString = txtConnectionString.Text.Trim();
                MessageBox.Show("Connection string applied.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            pnlDbCard.Controls.Add(btnSaveConn);

            var btnInitDb = UITheme.CreateDangerButton("Run Schema Script", 145, 36);
            btnInitDb.Location = new Point(285, y);
            btnInitDb.Click += (s, e) => RunSchemaScript();
            pnlDbCard.Controls.Add(btnInitDb);

            y += 45;
            lblDbStatus = new Label
            {
                Text = "Connection Status: Ready to test",
                Location = new Point(16, y),
                AutoSize = true,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.TextMuted
            };
            pnlDbCard.Controls.Add(lblDbStatus);

            mainLayout.Controls.Add(pnlDbCard, 0, 1);

            // --- 4. Application Preferences & About ---
            var pnlAboutCard = UITheme.CreateCardPanel();
            pnlAboutCard.Dock = DockStyle.Fill;
            pnlAboutCard.Margin = new Padding(10, 10, 0, 0);
            pnlAboutCard.AutoScroll = true;

            var lblAboutTitle = new Label
            {
                Text = "Application Information & System Health",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(16, 16),
                AutoSize = true
            };
            pnlAboutCard.Controls.Add(lblAboutTitle);

            var lblAboutText = new Label
            {
                Text = "Doldam Hospital & Regional Trauma Center (돌담병원)\n" +
                       "Hospital Information System (HIS / EMR)\n" +
                       "Framework: C# .NET 9.0 Windows Forms\n" +
                       "Database Engine: Microsoft SQL Server (ADO.NET)\n" +
                       "Chief Surgeon: Master Kim (Dr. Boo Yong-joo)\n" +
                       "Director: Dr. Park Min-guk / Administration: Chief Jang Gi-tae\n\n" +
                       "Dedicated to saving patients without giving up.",
                Location = new Point(16, 50),
                Size = new Size(420, 150),
                Font = UITheme.BodyFont,
                ForeColor = UITheme.TextDark
            };
            pnlAboutCard.Controls.Add(lblAboutText);

            var btnSyncDoctors = UITheme.CreateSuccessButton("Sync Doctor Roster (18 Doctors across 3 Seasons)", 420, 36, "sync");
            btnSyncDoctors.Location = new Point(16, 205);
            btnSyncDoctors.Click += (s, e) => _presenter.SyncDoctors();
            pnlAboutCard.Controls.Add(btnSyncDoctors);

            mainLayout.Controls.Add(pnlAboutCard, 1, 1);

            Controls.Add(mainLayout);
        }

        private void AddField(Panel pnl, string labelText, ref int y, out TextBox tb, int width)
        {
            var lbl = new Label { Text = labelText, Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            tb = new TextBox { Location = new Point(140, y), Width = width, Font = UITheme.BodyFont };
            pnl.Controls.Add(lbl);
            pnl.Controls.Add(tb);
            y += 38;
        }

        public void LoadSettings() => _presenter.LoadSettings();

        public void BindSettings(Dictionary<string, string> settings, string connectionString)
        {
            txtHospitalName.Text = settings.GetValueOrDefault("HospitalName", "Doldam Hospital & Regional Trauma Center (돌담병원)");
            txtAddress.Text = settings.GetValueOrDefault("HospitalAddress", "118 Doldam-gil, Jeongseon-gun, Gangwon-do, South Korea");
            txtPhone.Text = settings.GetValueOrDefault("HospitalPhone", "+82 33-560-1114");
            txtEmail.Text = settings.GetValueOrDefault("HospitalEmail", "contact@doldam-hospital.kr");
            txtEmergencyHotline.Text = settings.GetValueOrDefault("EmergencyHotline", "+82 33-560-9119 (Doldam ER / Trauma Center)");
            txtConnectionString.Text = connectionString;
        }

        public void SetConnectionStatus(string message, bool isSuccess)
        {
            lblDbStatus.Text = $"Connection Status: {message}";
            lblDbStatus.ForeColor = isSuccess ? UITheme.SuccessGreen : UITheme.DangerRed;
            if (isSuccess) ShowInfo(message, "Database Connection");
            else ShowError(message, "Connection Error");
        }

        private void SaveHospitalInfo()
        {
            _presenter.SaveHospitalSettings(
                txtHospitalName.Text.Trim(),
                txtAddress.Text.Trim(),
                txtPhone.Text.Trim(),
                txtEmail.Text.Trim(),
                txtEmergencyHotline.Text.Trim());
        }

        private void ChangePassword()
        {
            if (AuthService.CurrentUser == null) return;

            if (string.IsNullOrWhiteSpace(txtCurrentPass.Text))
            {
                ShowWarning("Please enter your current password.", "Validation Error");
                return;
            }

            if (!PasswordHelper.VerifyPassword(txtCurrentPass.Text, AuthService.CurrentUser.Password))
            {
                ShowError("The current password entered is incorrect.", "Authentication Failed");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewPass.Text) || txtNewPass.Text.Length < 4)
            {
                ShowWarning("New password must be at least 4 characters long.", "Validation Error");
                return;
            }

            if (txtNewPass.Text != txtConfirmPass.Text)
            {
                ShowWarning("New password and confirmation password do not match.", "Validation Error");
                return;
            }

            _presenter.ChangePassword(txtNewPass.Text);
            AuthService.CurrentUser.Password = PasswordHelper.HashPassword(txtNewPass.Text);
            txtCurrentPass.Clear();
            txtNewPass.Clear();
            txtConfirmPass.Clear();
        }

        private void TestDatabaseConnection()
        {
            _presenter.TestAndSaveConnection(txtConnectionString.Text.Trim());
        }

        private void RunSchemaScript()
        {
            var res = MessageBox.Show("Are you sure you want to execute the database creation script against the current database connection?\n\nThis will verify/create tables and sample data.",
                "Execute Script", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                try
                {
                    string scriptName = DatabaseHelper.IsPostgreSql ? "init_postgres.sql" : "HospitalDB.sql";
                    string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, scriptName);
                    if (!File.Exists(scriptPath))
                    {
                        string altPath = Path.Combine(Application.StartupPath, "..", "..", "..", scriptName);
                        if (File.Exists(altPath)) scriptPath = altPath;
                    }

                    if (File.Exists(scriptPath))
                    {
                        _presenter.ExecuteSqlScript(File.ReadAllText(scriptPath));
                    }
                    else
                    {
                        ShowWarning($"Could not locate '{scriptName}' at {scriptPath}", "File Not Found");
                    }
                }
                catch (Exception ex)
                {
                    ShowError($"Execution failed: {ex.Message}");
                }
            }
        }
    }
}

