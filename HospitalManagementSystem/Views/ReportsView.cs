using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Presenters;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.Views
{
    public class ReportsView : BaseHospitalView, IReportsView
    {
        private readonly ReportsPresenter _presenter;
        private ComboBox cmbReportType = null!;
        private DateTimePicker dtpFromDate = null!;
        private DateTimePicker dtpToDate = null!;
        private DataGridView dgvReportResults = null!;
        private Label lblReportSummary = null!;
        private DataTable? _currentReportTable;

        public ReportsView()
        {
            _presenter = new ReportsPresenter(this);
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = UITheme.Background;
            Padding = new Padding(20);

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110)); // Controls Card
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Grid Card
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));   // Summary Footer

            // --- 1. Top Controls Card ---
            var pnlFilterCard = UITheme.CreateCardPanel();
            pnlFilterCard.Dock = DockStyle.Fill;
            pnlFilterCard.Padding = new Padding(16, 12, 16, 12);

            var lblHeader = new Label
            {
                Text = "Hospital Analytics & Management Reports Generator",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(14, 10),
                AutoSize = true
            };
            pnlFilterCard.Controls.Add(lblHeader);

            int y = 42;

            // Report Type Selection
            var lblType = new Label { Text = "Report Module:", Location = new Point(14, y + 4), AutoSize = true, Font = UITheme.BodyBold };
            cmbReportType = new ComboBox
            {
                Location = new Point(125, y),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbReportType.Items.AddRange(new object[] {
                "Appointments Report",
                "Patients Registry Report",
                "Doctors Directory Report",
                "Medical Records & Treatments",
                "Daily Hospital Statistics"
            });
            cmbReportType.SelectedIndex = 0;
            pnlFilterCard.Controls.Add(lblType);
            pnlFilterCard.Controls.Add(cmbReportType);

            // From Date
            var lblFrom = new Label { Text = "From:", Location = new Point(340, y + 4), AutoSize = true, Font = UITheme.BodyBold };
            dtpFromDate = new DateTimePicker
            {
                Location = new Point(385, y),
                Width = 110,
                Format = DateTimePickerFormat.Short,
                Font = UITheme.BodyFont,
                Value = DateTime.Today.AddDays(-30)
            };
            pnlFilterCard.Controls.Add(lblFrom);
            pnlFilterCard.Controls.Add(dtpFromDate);

            // To Date
            var lblTo = new Label { Text = "To:", Location = new Point(505, y + 4), AutoSize = true, Font = UITheme.BodyBold };
            dtpToDate = new DateTimePicker
            {
                Location = new Point(535, y),
                Width = 110,
                Format = DateTimePickerFormat.Short,
                Font = UITheme.BodyFont,
                Value = DateTime.Today.AddDays(7)
            };
            pnlFilterCard.Controls.Add(lblTo);
            pnlFilterCard.Controls.Add(dtpToDate);

            // Action Buttons
            var btnGenerate = UITheme.CreatePrimaryButton("Generate Report", 130, 32);
            btnGenerate.Location = new Point(660, y - 2);
            btnGenerate.Click += (s, e) => GenerateReport();
            pnlFilterCard.Controls.Add(btnGenerate);

            var btnExport = UITheme.CreateSuccessButton("Export CSV", 122, 32, "export");
            btnExport.Location = new Point(796, y - 2);
            btnExport.Click += (s, e) => ExportReport();
            pnlFilterCard.Controls.Add(btnExport);

            var btnPrint = UITheme.CreateSecondaryButton("Print", 96, 32, "print");
            btnPrint.Location = new Point(926, y - 2);
            btnPrint.Click += (s, e) => PrintReportSummary();
            pnlFilterCard.Controls.Add(btnPrint);

            mainLayout.Controls.Add(pnlFilterCard, 0, 0);

            // --- 2. DataGridView Card ---
            var pnlGridCard = UITheme.CreateCardPanel();
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Padding = new Padding(16);
            pnlGridCard.Margin = new Padding(0, 10, 0, 0);

            dgvReportResults = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvReportResults);
            pnlGridCard.Controls.Add(dgvReportResults);

            mainLayout.Controls.Add(pnlGridCard, 0, 1);

            // --- 3. Summary Footer ---
            lblReportSummary = new Label
            {
                Text = "Ready to generate reports. Select parameters above and click 'Generate Report'.",
                Dock = DockStyle.Fill,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.TextMuted,
                TextAlign = ContentAlignment.MiddleLeft
            };
            mainLayout.Controls.Add(lblReportSummary, 0, 2);

            Controls.Add(mainLayout);
        }

        public void GenerateReport()
        {
            string reportType = cmbReportType.SelectedItem?.ToString() ?? "Appointments Report";
            DateTime from = dtpFromDate.Value.Date;
            DateTime to = dtpToDate.Value.Date.AddDays(1).AddTicks(-1);

            try
            {
                string query;
                switch (reportType)
                {
                    case "Appointments Report":
                        query = $@"SELECT a.AppointmentID, a.AppointmentDateTime, a.Status, 
                                          p.FullName AS PatientName, p.PhoneNumber AS PatientPhone,
                                          d.FullName AS DoctorName, d.Specialization, a.Reason
                                   FROM Appointments a
                                   INNER JOIN Patients p ON a.PatientID = p.PatientID
                                   INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                                   WHERE a.AppointmentDateTime BETWEEN '{from:yyyy-MM-dd HH:mm:ss}' AND '{to:yyyy-MM-dd HH:mm:ss}'
                                   ORDER BY a.AppointmentDateTime DESC";
                        break;

                    case "Patients Registry Report":
                        query = $@"SELECT PatientID, FullName, Gender, DateOfBirth, PhoneNumber, BloodGroup, Address, RegisteredDate
                                   FROM Patients
                                   WHERE RegisteredDate >= '{from:yyyy-MM-dd}'
                                   ORDER BY RegisteredDate DESC";
                        break;

                    case "Doctors Directory Report":
                        query = @"SELECT DoctorID, FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, 
                                         CASE WHEN IsActive = TRUE THEN 'Active' ELSE 'Inactive' END AS Status
                                  FROM Doctors
                                  ORDER BY Specialization, FullName";
                        break;

                    case "Medical Records & Treatments":
                        query = $@"SELECT m.RecordID, m.RecordDate, p.FullName AS PatientName, d.FullName AS DoctorName,
                                          m.Diagnosis, m.Symptoms, m.Treatment, m.Prescription
                                   FROM MedicalRecords m
                                   INNER JOIN Patients p ON m.PatientID = p.PatientID
                                   INNER JOIN Doctors d ON m.DoctorID = d.DoctorID
                                   WHERE m.RecordDate BETWEEN '{from:yyyy-MM-dd}' AND '{to:yyyy-MM-dd}'
                                   ORDER BY m.RecordDate DESC";
                        break;

                    case "Daily Hospital Statistics":
                        query = $@"SELECT CAST(AppointmentDateTime AS DATE) AS AppointmentDate,
                                          COUNT(*) AS TotalBookings,
                                          SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedVisits,
                                          SUM(CASE WHEN Status = 'Scheduled' THEN 1 ELSE 0 END) AS PendingScheduled,
                                          SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END) AS Cancelled
                                   FROM Appointments
                                   WHERE AppointmentDateTime BETWEEN '{from:yyyy-MM-dd}' AND '{to:yyyy-MM-dd}'
                                   GROUP BY CAST(AppointmentDateTime AS DATE)
                                   ORDER BY AppointmentDate DESC";
                        break;

                    default:
                        query = "SELECT 1";
                        break;
                }

                _presenter.RunReport(query, reportType);
            }
            catch (Exception ex)
            {
                ShowError($"Failed to generate report: {ex.Message}", "Report Error");
            }
        }

        public void BindReport(DataTable table, string summaryText)
        {
            string reportType = cmbReportType.SelectedItem?.ToString() ?? "Report";
            DateTime from = dtpFromDate.Value.Date;
            DateTime to = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1);
            _currentReportTable = table;
            dgvReportResults.DataSource = _currentReportTable;
            lblReportSummary.Text = $"Report Generated: {reportType} | Records: {_currentReportTable.Rows.Count} | Date Range: {from:yyyy-MM-dd} to {to:yyyy-MM-dd}";
            lblReportSummary.ForeColor = UITheme.PrimaryBlue;
        }

        private void ExportReport()
        {
            string reportType = cmbReportType.SelectedItem?.ToString() ?? "Report";
            string fileName = reportType.Replace(" ", "_");
            ExportService.ExportToCsv(dgvReportResults, fileName);
        }

        private void PrintReportSummary()
        {
            if (_currentReportTable == null || _currentReportTable.Rows.Count == 0)
            {
                MessageBox.Show("Please generate a report first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string reportType = cmbReportType.SelectedItem?.ToString() ?? "Report";
            var sb = new StringBuilder();
            sb.AppendLine("=========================================================================");
            sb.AppendLine("                  HEALTHCARE PLUS MEDICAL CENTER                         ");
            sb.AppendLine($"                 OFFICIAL REPORT: {reportType.ToUpper()}                 ");
            sb.AppendLine("=========================================================================");
            sb.AppendLine($"GENERATED ON:    {DateTime.Now:yyyy-MM-dd hh:mm tt}");
            sb.AppendLine($"PERIOD:          {dtpFromDate.Value:yyyy-MM-dd} to {dtpToDate.Value:yyyy-MM-dd}");
            sb.AppendLine($"TOTAL ENTRIES:   {_currentReportTable.Rows.Count}");
            sb.AppendLine("-------------------------------------------------------------------------");

            foreach (DataRow row in _currentReportTable.Rows)
            {
                for (int c = 0; c < _currentReportTable.Columns.Count; c++)
                {
                    sb.Append($"{_currentReportTable.Columns[c].ColumnName}: {row[c]} | ");
                }
                sb.AppendLine();
                sb.AppendLine("-------------------------------------------------------------------------");
            }

            ExportService.PrintFormattedDocument(reportType, sb.ToString());
        }
    }
}
