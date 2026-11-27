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

            // Main layout container
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(24, 20, 24, 20),
                AutoScroll = true
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // Header & actions
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130)); // 4 KPI Cards
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Today appts + chart
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));  // spacing

            // 1. Header & Quick Actions Bar
            var headerPanel = new Panel { Dock = DockStyle.Fill };
            var lblTitle = new Label
            {
                Text = "Hospital Overview & Statistics",
                Font = UITheme.HeaderFont,
                ForeColor = UITheme.TextDark,
                AutoSize = true,
                Location = new Point(0, 8)
            };
            headerPanel.Controls.Add(lblTitle);

            var actionFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            var btnNewPatient = UITheme.CreatePrimaryButton("+ New Patient", 120, 36);
            btnNewPatient.Click += (s, e) => NavigationRequested?.Invoke("patients");
            actionFlow.Controls.Add(btnNewPatient);

            var btnNewAppt = UITheme.CreatePrimaryButton("+ Book Appt", 120, 36);
            btnNewAppt.Click += (s, e) => NavigationRequested?.Invoke("appointments");
            actionFlow.Controls.Add(btnNewAppt);

            var btnRefresh = UITheme.CreateSecondaryButton("🔄 Refresh", 100, 36);
            btnRefresh.Click += (s, e) => LoadDashboardData();
            actionFlow.Controls.Add(btnRefresh);

            headerPanel.Controls.Add(actionFlow);
            mainLayout.Controls.Add(headerPanel, 0, 0);

            // 2. KPI Cards Row (4 cards)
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

            var card1 = CreateMetricCard("Total Patients", "0", "👥", Color.FromArgb(37, 99, 235), out lblTotalPatients);
            var card2 = CreateMetricCard("Total Doctors", "0", "👨‍⚕️", Color.FromArgb(16, 185, 129), out lblTotalDoctors);
            var card3 = CreateMetricCard("Total Appointments", "0", "📅", Color.FromArgb(139, 92, 246), out lblTotalAppointments);
            var card4 = CreateMetricCard("Today's Appointments", "0", "⏰", Color.FromArgb(245, 158, 11), out lblTodayAppointments);

            cardsLayout.Controls.Add(card1, 0, 0);
            cardsLayout.Controls.Add(card2, 1, 0);
            cardsLayout.Controls.Add(card3, 2, 0);
            cardsLayout.Controls.Add(card4, 3, 0);
            mainLayout.Controls.Add(cardsLayout, 0, 1);

            // 3. Bottom Row: Today's Appointments (60%) and System Statistics Chart (40%)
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
            pnlAppointments.Padding = new Padding(16);

            var lblApptHeader = new Label
            {
                Text = "Today's Scheduled Appointments",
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
                ChartTitle = "Monthly Appointments Trends"
            };
            bottomLayout.Controls.Add(chart, 1, 0);

            mainLayout.Controls.Add(bottomLayout, 0, 2);

            Controls.Add(mainLayout);
        }

        private Panel CreateMetricCard(string title, string initialValue, string iconText, Color accentColor, out Label valueLabel)
        {
            var pnl = UITheme.CreateCardPanel();
            pnl.Dock = DockStyle.Fill;
            pnl.Margin = new Padding(6);
            pnl.Padding = new Padding(16, 14, 16, 14);

            // Accent bar on top
            pnl.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(accentColor))
                {
                    e.Graphics.FillRectangle(brush, 0, 0, pnl.Width, 4);
                }
            };

            var lblT = new Label
            {
                Text = title,
                Font = UITheme.SmallFont,
                ForeColor = UITheme.TextMuted,
                Location = new Point(14, 14),
                AutoSize = true
            };
            pnl.Controls.Add(lblT);

            valueLabel = new Label
            {
                Text = initialValue,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = UITheme.TextDark,
                Location = new Point(12, 38),
                AutoSize = true
            };
            pnl.Controls.Add(valueLabel);

            var lblIcon = new Label
            {
                Text = iconText,
                Font = new Font("Segoe UI Emoji", 20),
                ForeColor = accentColor,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(pnl.Width - 55, 20),
                Size = new Size(45, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnl.Resize += (s, e) => lblIcon.Location = new Point(pnl.Width - 55, 20);
            pnl.Controls.Add(lblIcon);

            var lblSub = new Label
            {
                Text = "Live database metric",
                Font = new Font("Segoe UI", 8F),
                ForeColor = UITheme.SuccessGreen,
                Location = new Point(14, 82),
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

                // Load today's appointment grid
                DataTable dtToday = _appointmentDA.GetTodayAppointments();
                dgvToday.DataSource = dtToday;

                if (dgvToday.Columns.Contains("PatientID") && dgvToday.Columns["PatientID"] != null) dgvToday.Columns["PatientID"]!.Visible = false;
                if (dgvToday.Columns.Contains("DoctorID") && dgvToday.Columns["DoctorID"] != null) dgvToday.Columns["DoctorID"]!.Visible = false;

                // Load Chart data
                chart.SetData(stats.MonthlyAppointments, "Monthly Appointments Trends");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load dashboard data:\n{ex.Message}", "Dashboard Notice", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
