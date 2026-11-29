using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Views;

namespace HospitalManagementSystem.Forms
{
    public class MainDashboardForm : Form
    {
        // Layout Panels
        private Panel pnlSidebar = null!;
        private Panel pnlTopBar = null!;
        private Panel pnlContent = null!;

        // Header controls
        private Label lblModuleTitle = null!;
        private Label lblClock = null!;
        private Label lblDbStatusBadge = null!;
        private System.Windows.Forms.Timer clockTimer = null!;

        // Sidebar Navigation Buttons
        private Button btnNavDashboard = null!;
        private Button btnNavPatients = null!;
        private Button btnNavDoctors = null!;
        private Button btnNavAppointments = null!;
        private Button btnNavRecords = null!;
        private Button btnNavUsers = null!;
        private Button btnNavReports = null!;
        private Button btnNavSettings = null!;
        private Button? _currentActiveButton;

        // Views
        private DashboardView _dashboardView = null!;
        private PatientsView _patientsView = null!;
        private DoctorsView _doctorsView = null!;
        private AppointmentsView _appointmentsView = null!;
        private MedicalRecordsView _recordsView = null!;
        private UsersView _usersView = null!;
        private ReportsView _reportsView = null!;
        private SettingsView _settingsView = null!;

        public MainDashboardForm()
        {
            InitializeComponent();
            InitializeViews();
            ShowView("dashboard", btnNavDashboard);
        }

        private void InitializeComponent()
        {
            Text = "Doldam Hospital & Regional Trauma Center (돌담병원)";
            Size = new Size(1280, 820);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.Background;
            Font = UITheme.BodyFont;

            // --- 1. Left Sidebar Panel (Dark Navy) ---
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = UITheme.NavyDark
            };

            // Hospital Logo & Brand Box
            var pnlBrand = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.FromArgb(10, 15, 30),
                Padding = new Padding(16, 16, 16, 16)
            };

            var pbLogo = new PictureBox
            {
                Image = IconHelper.CreateHospitalLogo(42),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Size = new Size(44, 44),
                Location = new Point(14, 20),
                BackColor = Color.Transparent
            };
            pnlBrand.Controls.Add(pbLogo);

            var lblBrand = new Label
            {
                Text = "Doldam Hospital",
                Font = UITheme.SubheaderFont,
                ForeColor = Color.White,
                Location = new Point(64, 18),
                AutoSize = true
            };
            pnlBrand.Controls.Add(lblBrand);

            var lblBrandSub = new Label
            {
                Text = "Trauma & Surgical Center",
                Font = UITheme.SmallFont,
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(66, 44),
                AutoSize = true
            };
            pnlBrand.Controls.Add(lblBrandSub);
            pnlSidebar.Controls.Add(pnlBrand);

            // User Profile Section
            var pnlProfile = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(20, 29, 47),
                Padding = new Padding(16, 12, 16, 12)
            };

            // Avatar circle
            var lblAvatar = new Label
            {
                Text = GetUserInitials(),
                Font = UITheme.SubheaderFont,
                ForeColor = Color.White,
                BackColor = UITheme.PrimaryBlue,
                Size = new Size(42, 42),
                Location = new Point(16, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlProfile.Controls.Add(lblAvatar);

            var lblUserName = new Label
            {
                Text = AuthService.CurrentUser?.FullName ?? "Administrator",
                Font = UITheme.BodyBold,
                ForeColor = Color.White,
                Location = new Point(68, 18),
                Width = 165,
                AutoEllipsis = true
            };
            pnlProfile.Controls.Add(lblUserName);

            var lblUserRole = new Label
            {
                Text = (AuthService.CurrentUser?.Role ?? "Admin").ToUpper(),
                Font = UITheme.CaptionFont,
                ForeColor = Color.FromArgb(125, 211, 252),
                BackColor = UITheme.NavyMedium,
                Padding = new Padding(6, 2, 6, 2),
                Location = new Point(68, 40),
                AutoSize = true
            };
            pnlProfile.Controls.Add(lblUserRole);
            pnlSidebar.Controls.Add(pnlProfile);

            // Navigation Menu Container
            var pnlMenu = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(8, 12, 8, 12)
            };

            int navY = 10;
            btnNavDashboard = CreateNavButton("Command Center", "dashboard", ref navY, pnlMenu, (s, e) => ShowView("dashboard", btnNavDashboard));
            btnNavPatients = CreateNavButton("Patient & Ward Ops", "patients", ref navY, pnlMenu, (s, e) => ShowView("patients", btnNavPatients));
            btnNavDoctors = CreateNavButton("Medical Staff", "doctors", ref navY, pnlMenu, (s, e) => ShowView("doctors", btnNavDoctors));
            btnNavAppointments = CreateNavButton("Appointments", "appointments", ref navY, pnlMenu, (s, e) => ShowView("appointments", btnNavAppointments));
            btnNavRecords = CreateNavButton("Medical Records", "records", ref navY, pnlMenu, (s, e) => ShowView("records", btnNavRecords));

            // User Management (Admin Only)
            if (AuthService.IsAdmin)
            {
                btnNavUsers = CreateNavButton("User Management", "users", ref navY, pnlMenu, (s, e) => ShowView("users", btnNavUsers));
            }

            btnNavReports = CreateNavButton("Reports & Analytics", "reports", ref navY, pnlMenu, (s, e) => ShowView("reports", btnNavReports));
            btnNavSettings = CreateNavButton("Settings", "settings", ref navY, pnlMenu, (s, e) => ShowView("settings", btnNavSettings));

            pnlSidebar.Controls.Add(pnlMenu);

            // Bottom Logout Button
            var pnlBottomNav = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                Padding = new Padding(12, 8, 12, 12)
            };
            var btnLogout = new Button
            {
                Text = "  Logout",
                Image = IconHelper.CreateNavIcon("logout", Color.FromArgb(248, 113, 113), 18),
                ImageAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(248, 113, 113),
                Font = UITheme.BodyBold,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Are you sure you want to sign out?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AuthService.Logout();
                    Close();
                }
            };
            pnlBottomNav.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(pnlBottomNav);

            Controls.Add(pnlSidebar);

            // --- 2. Top Header Bar ---
            pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(24, 14, 24, 14)
            };
            pnlTopBar.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.BorderColor, 1))
                {
                    e.Graphics.DrawLine(pen, 0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1);
                }
            };

            lblModuleTitle = new Label
            {
                Text = "Dashboard Overview",
                Font = UITheme.HeaderFont,
                ForeColor = UITheme.TextDark,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlTopBar.Controls.Add(lblModuleTitle);

            // Right header section: Clock + DB Status badge
            var pnlTopRight = new Panel
            {
                Dock = DockStyle.Right,
                AutoSize = true
            };

            lblDbStatusBadge = new Label
            {
                Text = DatabaseHelper.IsPostgreSql ? "PostgreSQL Connected" : "SQL Server Connected",
                Font = UITheme.CaptionFont,
                ForeColor = UITheme.ClinicalTeal,
                BackColor = UITheme.SuccessBg,
                Padding = new Padding(10, 5, 10, 5),
                Location = new Point(0, 5),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lblDbStatusBadge.Click += (s, e) =>
            {
                using (var dlg = new ConnectionSettingsDialog())
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        lblDbStatusBadge.Text = DatabaseHelper.IsPostgreSql ? "PostgreSQL Connected" : "SQL Server Connected";
                    }
                }
            };
            pnlTopRight.Controls.Add(lblDbStatusBadge);

            lblClock = new Label
            {
                Text = DateTime.Now.ToString("ddd, MMM dd, yyyy  HH:mm:ss"),
                Font = UITheme.MonoFont,
                ForeColor = UITheme.TextMuted,
                Location = new Point(165, 9),
                AutoSize = true
            };
            pnlTopRight.Controls.Add(lblClock);

            pnlTopBar.Controls.Add(pnlTopRight);
            Controls.Add(pnlTopBar);

            // Timer for clock and periodic connection check
            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("ddd, MMM dd, yyyy  HH:mm:ss");
            };
            clockTimer.Start();

            // --- 3. Main Content Area ---
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.Background
            };
            Controls.Add(pnlContent);
            pnlContent.BringToFront();
        }

        private void InitializeViews()
        {
            _dashboardView = new DashboardView();
            _dashboardView.NavigationRequested += (target) =>
            {
                switch (target.ToLowerInvariant())
                {
                    case "patients":
                        ShowView("patients", btnNavPatients);
                        break;
                    case "appointments":
                        ShowView("appointments", btnNavAppointments);
                        break;
                }
            };

            _patientsView = new PatientsView();
            _doctorsView = new DoctorsView();
            _appointmentsView = new AppointmentsView();
            _recordsView = new MedicalRecordsView();
            _usersView = new UsersView();
            _reportsView = new ReportsView();
            _settingsView = new SettingsView();
        }

        private Button CreateNavButton(string text, string iconType, ref int y, Panel container, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = "  " + text,
                Tag = iconType,
                Image = IconHelper.CreateNavIcon(iconType, Color.FromArgb(148, 163, 184), 18),
                ImageAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Location = new Point(8, y),
                Size = new Size(216, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = UITheme.BodyFont,
                Cursor = Cursors.Hand,
                Padding = new Padding(10, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Paint += (s, e) =>
            {
                if (btn == _currentActiveButton)
                {
                    using (var accentBrush = new SolidBrush(UITheme.ClinicalTeal))
                    {
                        e.Graphics.FillRectangle(accentBrush, 0, 6, 4, btn.Height - 12);
                    }
                }
            };
            btn.MouseEnter += (s, e) =>
            {
                if (btn != _currentActiveButton)
                    btn.BackColor = UITheme.NavyHover;
            };
            btn.MouseLeave += (s, e) =>
            {
                if (btn != _currentActiveButton)
                    btn.BackColor = Color.Transparent;
            };
            btn.Click += onClick;
            container.Controls.Add(btn);
            y += 48;
            return btn;
        }

        private void SetActiveButton(Button btn)
        {
            if (_currentActiveButton != null)
            {
                _currentActiveButton.BackColor = Color.Transparent;
                _currentActiveButton.ForeColor = Color.FromArgb(203, 213, 225);
                _currentActiveButton.Font = UITheme.BodyFont;
                if (_currentActiveButton.Tag is string oldIcon)
                {
                    _currentActiveButton.Image = IconHelper.CreateNavIcon(oldIcon, Color.FromArgb(148, 163, 184), 18);
                }
                _currentActiveButton.Invalidate();
            }

            _currentActiveButton = btn;
            _currentActiveButton.BackColor = UITheme.NavyMedium;
            _currentActiveButton.ForeColor = Color.White;
            _currentActiveButton.Font = UITheme.BodyBold;
            if (_currentActiveButton.Tag is string newIcon)
            {
                _currentActiveButton.Image = IconHelper.CreateNavIcon(newIcon, Color.White, 18);
            }
            _currentActiveButton.Invalidate();
        }

        public void ShowView(string viewName, Button? sourceBtn)
        {
            if (sourceBtn != null)
            {
                SetActiveButton(sourceBtn);
            }

            pnlContent.Controls.Clear();

            switch (viewName.ToLowerInvariant())
            {
                case "dashboard":
                    lblModuleTitle.Text = "Doldam Clinical Command";
                    pnlContent.Controls.Add(_dashboardView);
                    _dashboardView.LoadDashboardData();
                    break;

                case "patients":
                    lblModuleTitle.Text = "Triage, Ward & Patient Operations";
                    pnlContent.Controls.Add(_patientsView);
                    _patientsView.LoadPatients();
                    break;

                case "doctors":
                    lblModuleTitle.Text = "Medical Staff & Trauma Roster";
                    pnlContent.Controls.Add(_doctorsView);
                    _doctorsView.LoadDoctors();
                    break;

                case "appointments":
                    lblModuleTitle.Text = "Outpatient & OR Scheduling";
                    pnlContent.Controls.Add(_appointmentsView);
                    _appointmentsView.LoadData();
                    break;

                case "records":
                    lblModuleTitle.Text = "Electronic Health Records & Rx";
                    pnlContent.Controls.Add(_recordsView);
                    _recordsView.LoadData();
                    break;

                case "users":
                    lblModuleTitle.Text = "Staff Access & Role Control";
                    pnlContent.Controls.Add(_usersView);
                    _usersView.LoadUsers();
                    break;

                case "reports":
                    lblModuleTitle.Text = "Clinical Census & Revenue Reports";
                    pnlContent.Controls.Add(_reportsView);
                    _reportsView.GenerateReport();
                    break;

                case "settings":
                    lblModuleTitle.Text = "Workstation & Database Settings";
                    pnlContent.Controls.Add(_settingsView);
                    _settingsView.LoadSettings();
                    break;
            }
        }

        private string GetUserInitials()
        {
            string name = AuthService.CurrentUser?.FullName ?? "Admin";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            }
            return name.Length > 0 ? name.Substring(0, 1).ToUpper() : "A";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            clockTimer.Stop();
            base.OnFormClosing(e);
        }
    }
}

