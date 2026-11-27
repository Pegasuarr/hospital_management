using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Helpers;

namespace HospitalManagementSystem.Forms
{
    public class ConnectionSettingsDialog : Form
    {
        private ComboBox cmbEngineType = null!;
        private TextBox txtHost = null!;
        private TextBox txtPort = null!;
        private TextBox txtDatabaseName = null!;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private TextBox txtFullConnectionString = null!;
        private Label lblStatus = null!;
        private Button btnTest = null!;
        private Button btnInitDb = null!;
        private Button btnSave = null!;

        public ConnectionSettingsDialog()
        {
            InitializeComponent();
            LoadCurrentSettings();
        }

        private void InitializeComponent()
        {
            Text = "Doldam Hospital - Database Connection Settings";
            Size = new Size(680, 580);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = UITheme.BodyFont;

            var pnlContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 20, 24, 20),
                AutoScroll = true
            };

            var lblTitle = new Label
            {
                Text = "Database Connection Configuration",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(20, 16),
                AutoSize = true
            };
            pnlContainer.Controls.Add(lblTitle);

            var lblDesc = new Label
            {
                Text = "Configure PostgreSQL (Docker container) or Microsoft SQL Server connection.",
                Font = UITheme.SmallFont,
                ForeColor = UITheme.TextMuted,
                Location = new Point(22, 42),
                AutoSize = true
            };
            pnlContainer.Controls.Add(lblDesc);

            int y = 75;
            int labelWidth = 140;
            int inputWidth = 340;

            // Engine / Preset
            var lblPreset = new Label { Text = "Database Engine:", Location = new Point(22, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbEngineType = new ComboBox
            {
                Location = new Point(labelWidth + 20, y),
                Width = inputWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbEngineType.Items.AddRange(new object[] {
                "PostgreSQL via Docker (Host: localhost, Port: 5433) [Recommended]",
                "Microsoft SQL Server (Local Express: .\\SQLEXPRESS)",
                "Custom Connection String"
            });
            cmbEngineType.SelectedIndex = 0;
            cmbEngineType.SelectedIndexChanged += CmbEngineType_SelectedIndexChanged;
            pnlContainer.Controls.Add(lblPreset);
            pnlContainer.Controls.Add(cmbEngineType);
            y += 38;

            // Host / Server
            var lblHost = new Label { Text = "Host / Server:", Location = new Point(22, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtHost = new TextBox
            {
                Location = new Point(labelWidth + 20, y),
                Width = inputWidth,
                Font = UITheme.BodyFont,
                Text = "localhost"
            };
            txtHost.TextChanged += (s, e) => UpdateConnectionStringPreview();
            pnlContainer.Controls.Add(lblHost);
            pnlContainer.Controls.Add(txtHost);
            y += 36;

            // Port
            var lblPort = new Label { Text = "Port:", Location = new Point(22, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtPort = new TextBox
            {
                Location = new Point(labelWidth + 20, y),
                Width = 120,
                Font = UITheme.BodyFont,
                Text = "5432"
            };
            txtPort.TextChanged += (s, e) => UpdateConnectionStringPreview();
            pnlContainer.Controls.Add(lblPort);
            pnlContainer.Controls.Add(txtPort);
            y += 36;

            // Database Name
            var lblDb = new Label { Text = "Database Name:", Location = new Point(22, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtDatabaseName = new TextBox
            {
                Location = new Point(labelWidth + 20, y),
                Width = inputWidth,
                Font = UITheme.BodyFont,
                Text = "doldam_hospital_db"
            };
            txtDatabaseName.TextChanged += (s, e) => UpdateConnectionStringPreview();
            pnlContainer.Controls.Add(lblDb);
            pnlContainer.Controls.Add(txtDatabaseName);
            y += 36;

            // Username
            var lblUser = new Label { Text = "Username:", Location = new Point(22, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtUsername = new TextBox
            {
                Location = new Point(labelWidth + 20, y),
                Width = inputWidth,
                Font = UITheme.BodyFont,
                Text = "postgres"
            };
            txtUsername.TextChanged += (s, e) => UpdateConnectionStringPreview();
            pnlContainer.Controls.Add(lblUser);
            pnlContainer.Controls.Add(txtUsername);
            y += 36;

            // Password
            var lblPass = new Label { Text = "Password:", Location = new Point(22, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtPassword = new TextBox
            {
                Location = new Point(labelWidth + 20, y),
                Width = inputWidth,
                Font = UITheme.BodyFont,
                PasswordChar = '•',
                Text = "doldam123"
            };
            txtPassword.TextChanged += (s, e) => UpdateConnectionStringPreview();
            pnlContainer.Controls.Add(lblPass);
            pnlContainer.Controls.Add(txtPassword);
            y += 38;

            // Connection String Preview
            var lblPreview = new Label { Text = "Active Connection String:", Location = new Point(22, y), AutoSize = true, Font = UITheme.SmallFont, ForeColor = UITheme.TextMuted };
            pnlContainer.Controls.Add(lblPreview);
            y += 20;

            txtFullConnectionString = new TextBox
            {
                Location = new Point(22, y),
                Width = 615,
                Height = 50,
                Multiline = true,
                Font = new Font("Consolas", 8.5F),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            pnlContainer.Controls.Add(txtFullConnectionString);
            y += 58;

            // Status label
            lblStatus = new Label
            {
                Text = "Status: Ready to test connection.",
                Location = new Point(22, y),
                Width = 615,
                Height = 35,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.TextMuted
            };
            pnlContainer.Controls.Add(lblStatus);
            y += 40;

            // Buttons: Test, Initialize DB, Save, Cancel
            var flowButtons = new FlowLayoutPanel
            {
                Location = new Point(22, y),
                Size = new Size(620, 50),
                FlowDirection = FlowDirection.LeftToRight
            };

            btnTest = UITheme.CreateSecondaryButton("Test Connection", 140, 36);
            btnTest.Click += BtnTest_Click;
            flowButtons.Controls.Add(btnTest);

            btnInitDb = UITheme.CreateSuccessButton("Execute Init Script", 160, 36);
            btnInitDb.Click += BtnInitDb_Click;
            flowButtons.Controls.Add(btnInitDb);

            btnSave = UITheme.CreatePrimaryButton("Save & Apply", 130, 36);
            btnSave.Click += BtnSave_Click;
            flowButtons.Controls.Add(btnSave);

            var btnCancel = UITheme.CreateSecondaryButton("Cancel", 100, 36);
            btnCancel.Click += (s, e) => Close();
            flowButtons.Controls.Add(btnCancel);

            pnlContainer.Controls.Add(flowButtons);

            Controls.Add(pnlContainer);
        }

        private void CmbEngineType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbEngineType.SelectedIndex == 0) // PostgreSQL Docker
            {
                txtHost.Text = "localhost";
                txtPort.Text = "5433";
                txtPort.Enabled = true;
                txtDatabaseName.Text = "doldam_hospital_db";
                txtUsername.Text = "postgres";
                txtPassword.Text = "doldam123";
                txtUsername.Enabled = true;
                txtPassword.Enabled = true;
            }
            else if (cmbEngineType.SelectedIndex == 1) // SQL Server Express
            {
                txtHost.Text = @".\SQLEXPRESS";
                txtPort.Text = "";
                txtPort.Enabled = false;
                txtDatabaseName.Text = "DoldamHospitalDB";
                txtUsername.Text = "";
                txtPassword.Text = "";
                txtUsername.Enabled = false;
                txtPassword.Enabled = false;
            }
            UpdateConnectionStringPreview();
        }

        private string BuildConnectionString()
        {
            if (cmbEngineType.SelectedIndex == 0 || (!string.IsNullOrWhiteSpace(txtPort.Text) && txtPort.Text.Trim() != ""))
            {
                string port = string.IsNullOrWhiteSpace(txtPort.Text) ? "5432" : txtPort.Text.Trim();
                return $"Host={txtHost.Text.Trim()};Port={port};Database={txtDatabaseName.Text.Trim()};Username={txtUsername.Text.Trim()};Password={txtPassword.Text.Trim()};";
            }
            else
            {
                return $@"Server={txtHost.Text.Trim()};Database={txtDatabaseName.Text.Trim()};Integrated Security=True;TrustServerCertificate=True;";
            }
        }

        private void UpdateConnectionStringPreview()
        {
            txtFullConnectionString.Text = BuildConnectionString();
        }

        private void LoadCurrentSettings()
        {
            txtFullConnectionString.Text = DatabaseHelper.ConnectionString;
            if (DatabaseHelper.IsPostgreSql)
            {
                cmbEngineType.SelectedIndex = 0;
            }
            else
            {
                cmbEngineType.SelectedIndex = 1;
            }
        }

        private void BtnTest_Click(object? sender, EventArgs e)
        {
            lblStatus.Text = "Testing connection to database...";
            lblStatus.ForeColor = UITheme.PrimaryBlue;
            Refresh();

            string prevConn = DatabaseHelper.ConnectionString;
            DatabaseHelper.ConnectionString = BuildConnectionString();

            if (DatabaseHelper.TestConnection(out string error))
            {
                lblStatus.Text = "[SUCCESS] Connected to database successfully!";
                lblStatus.ForeColor = UITheme.SuccessGreen;
                MessageBox.Show("Connection established successfully!\n\nDatabase is online and responsive.",
                    "Connection Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DatabaseHelper.ConnectionString = prevConn;
                lblStatus.Text = "[FAILED] " + error;
                lblStatus.ForeColor = UITheme.DangerRed;
                MessageBox.Show($"Could not connect to database:\n\n{error}\n\nIf using PostgreSQL in Docker, ensure Docker Desktop is started and 'start_postgres_docker.bat' was executed.",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnInitDb_Click(object? sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Executing database schema & seed script...";
                lblStatus.ForeColor = UITheme.PrimaryBlue;
                Refresh();

                string scriptFile = DatabaseHelper.IsPostgreSql ? "init_postgres.sql" : "HospitalDB.sql";
                string[] candidates = new[]
                {
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "docker", scriptFile),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, scriptFile),
                    Path.Combine(Application.StartupPath, "..", "..", "..", "docker", scriptFile),
                    Path.Combine(Application.StartupPath, "..", "..", "..", scriptFile)
                };

                string? foundPath = null;
                foreach (var p in candidates)
                {
                    if (File.Exists(p)) { foundPath = p; break; }
                }

                if (foundPath == null)
                {
                    MessageBox.Show($"Could not find '{scriptFile}' script file.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string script = File.ReadAllText(foundPath);
                DatabaseHelper.ConnectionString = BuildConnectionString();
                DatabaseHelper.ExecuteSqlScript(script, out int batches, out string? err);

                if (err == null)
                {
                    DatabaseHelper.SaveConnectionString(DatabaseHelper.ConnectionString);
                    lblStatus.Text = $"[SUCCESS] Database initialized successfully!";
                    lblStatus.ForeColor = UITheme.SuccessGreen;
                    MessageBox.Show($"Database initialized and seeded successfully!\n\nYou can now sign in.",
                        "Database Initialized", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.Text = "[ERROR] " + err;
                    lblStatus.ForeColor = UITheme.DangerRed;
                    MessageBox.Show($"Script error:\n\n{err}", "Script Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "[ERROR] " + ex.Message;
                lblStatus.ForeColor = UITheme.DangerRed;
                MessageBox.Show($"Database initialization failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string newConnStr = BuildConnectionString();
            DatabaseHelper.ConnectionString = newConnStr;
            DatabaseHelper.SaveConnectionString(newConnStr);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
