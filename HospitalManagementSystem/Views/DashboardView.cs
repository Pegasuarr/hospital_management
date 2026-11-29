using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Views
{
    public class DashboardView : UserControl
    {
        private readonly DashboardDataAccess _dashboardDA = new DashboardDataAccess();
        private readonly AppointmentDataAccess _appointmentDA = new AppointmentDataAccess();

        // Cards
        private Label lblTotalPatients = null!;
        private Label lblTotalDoctors = null!;
        private Label lblTotalAppointments = null!;
        private Label lblTodayAppointments = null!;

        // DataGridView
        private DataGridView dgvToday = null!;
        private HospitalChartControl chart = null!;

        public event Action<string>? NavigationRequested;

        public DashboardView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = UITheme.Background;
            AutoScroll = true;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(24, 18, 24, 20),
                AutoScroll = true
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));  // Header & actions
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 132)); // 4 KPI Cards
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Today appts + chart
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));   // spacing

            // 1. Specific Doldam Header & Quick Actions Bar
            var headerPanel = UITheme.CreateModuleHeader(
                "Doldam Clinical Operations",
                "Real-time patient census, trauma bay schedule, and monthly visit volume.",
                out var actionFlow);

            var btnNewPatient = UITheme.CreatePrimaryButton("New Patient", 132, 36, "plus");
            btnNewPatient.Margin = new Padding(0, 0, 8, 0);
            btnNewPatient.Click += (s, e) => NavigationRequested?.Invoke("patients");
            actionFlow.Controls.Add(btnNewPatient);

            var btnNewAppt = UITheme.CreateSuccessButton("Book Visit", 122, 36, "appointments");
            btnNewAppt.Margin = new Padding(0, 0, 8, 0);
            btnNewAppt.Click += (s, e) => NavigationRequested?.Invoke("appointments");
            actionFlow.Controls.Add(btnNewAppt);

            var btnRefresh = UITheme.CreateSecondaryButton("Refresh", 106, 36, "refresh");
            btnRefresh.Click += (s, e) => LoadDashboardData();
            actionFlow.Controls.Add(btnRefresh);

            mainLayout.Controls.Add(headerPanel, 0, 0);

            // 2. KPI Cards Row (4 cards — zero purple, zero emoji, real vector badges)
            var cardsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1
            };
            for (int i = 0; i < 4; i++)
            {
                cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            }

            var card1 = CreateMetricCard("Total Patients", "0", "Registered patient charts", "patients", UITheme.AccentBlue, out lblTotalPatients);
            var card2 = CreateMetricCard("Medical Staff", "0", "Attending & trauma roster", "doctors", UITheme.ClinicalTeal, out lblTotalDoctors);
            var card3 = CreateMetricCard("All Visits", "0", "Scheduled & completed", "appointments", UITheme.PrimaryBlue, out lblTotalAppointments);
            var card4 = CreateMetricCard("Today's Queue", "0", "Active triage & OPD", "clock", UITheme.WarningAmber, out lblTodayAppointments);

            cardsLayout.Controls.Add(card1, 0, 0);
            cardsLayout.Controls.Add(card2, 1, 0);
            cardsLayout.Controls.Add(card3, 2, 0);
            cardsLayout.Controls.Add(card4, 3, 0);
            mainLayout.Controls.Add(cardsLayout, 0, 1);

            // 3. Bottom Row: Today's Appointments (58%) and Monthly Visit Volume (42%)
            var bottomLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));

            // Today's appointments container
            var pnlAppointments = UITheme.CreateCardPanel();
            pnlAppointments.Dock = DockStyle.Fill;
            pnlAppointments.Margin = new Padding(0, 6, 8, 0);
            pnlAppointments.Padding = new Padding(16);

            var lblApptHeader = new Label
            {
                Text = "Today's Trauma & Outpatient Schedule",
                Font = UITheme.TitleFont,
                ForeColor = UITheme.TextDark,
                Dock = DockStyle.Top,
                Height = 30
            };
            pnlAppointments.Controls.Add(lblApptHeader);

            dgvToday = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvToday);
            pnlAppointments.Controls.Add(dgvToday);
            dgvToday.BringToFront();

            bottomLayout.Controls.Add(pnlAppointments, 0, 0);

            // Chart container
            chart = new HospitalChartControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 6, 0, 0),
                ChartTitle = "Monthly Outpatient & Trauma Volume"
            };
            bottomLayout.Controls.Add(chart, 1, 0);

            mainLayout.Controls.Add(bottomLayout, 0, 2);

            Controls.Add(mainLayout);
        }

        private Panel CreateMetricCard(string title, string initialValue, string subtitle, string iconType, Color accentColor, out Label valueLabel)
        {
            var pnl = UITheme.CreateCardPanel();
            pnl.Dock = DockStyle.Fill;
            pnl.Margin = new Padding(6);
            pnl.Padding = new Padding(16, 14, 16, 14);

            // Crisp top accent bar
            pnl.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(accentColor))
                {
                    e.Graphics.FillRectangle(brush, 0, 0, pnl.Width, 3);
                }
            };

            var lblT = new Label
            {
                Text = title.ToUpperInvariant(),
                Font = UITheme.CaptionFont,
                ForeColor = UITheme.TextMuted,
                Location = new Point(14, 14),
                AutoSize = true
            };
            pnl.Controls.Add(lblT);

            valueLabel = new Label
            {
                Text = initialValue,
                Font = UITheme.KpiValueFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(12, 36),
                AutoSize = true
            };
            pnl.Controls.Add(valueLabel);

            var pbIcon = new PictureBox
            {
                Image = IconHelper.CreateKpiBadge(iconType, accentColor, 42),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(pnl.Width - 58, 18),
                Size = new Size(42, 42),
                BackColor = Color.Transparent
            };
            pnl.Resize += (s, e) => pbIcon.Location = new Point(pnl.Width - 58, 18);
            pnl.Controls.Add(pbIcon);

            var lblSub = new Label
            {
                Text = subtitle,
                Font = UITheme.SmallFont,
                ForeColor = UITheme.TextMuted,
                Location = new Point(14, 84),
                AutoSize = true
            };
            pnl.Controls.Add(lblSub);

            return pnl;
        }

        public void LoadDashboardData()
        {
            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster();
                var stats = _dashboardDA.GetDashboardStats();
                lblTotalPatients.Text = stats.TotalPatients.ToString("N0");
                lblTotalDoctors.Text = stats.TotalDoctors.ToString("N0");
                lblTotalAppointments.Text = stats.TotalAppointments.ToString("N0");
                lblTodayAppointments.Text = stats.TodayAppointments.ToString("N0");

                DataTable dtToday = _appointmentDA.GetTodayAppointments();
                dgvToday.DataSource = dtToday;

                if (dgvToday.Columns.Contains("PatientID") && dgvToday.Columns["PatientID"] != null) dgvToday.Columns["PatientID"]!.Visible = false;
                if (dgvToday.Columns.Contains("DoctorID") && dgvToday.Columns["DoctorID"] != null) dgvToday.Columns["DoctorID"]!.Visible = false;

                chart.SetData(stats.MonthlyAppointments, "Monthly Outpatient & Trauma Volume");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load dashboard data:\n{ex.Message}", "Dashboard Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
