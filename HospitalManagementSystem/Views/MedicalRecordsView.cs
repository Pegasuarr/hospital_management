using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.Views
{
    public class MedicalRecordsView : UserControl
    {
        private readonly MedicalRecordDataAccess _recordDA = new MedicalRecordDataAccess();
        private readonly PatientDataAccess _patientDA = new PatientDataAccess();
        private readonly DoctorDataAccess _doctorDA = new DoctorDataAccess();

        // Form fields
        private TextBox txtRecordId = null!;
        private ComboBox cmbPatients = null!;
        private ComboBox cmbDoctors = null!;
        private DateTimePicker dtpVisitDate = null!;
        private TextBox txtSymptoms = null!;
        private TextBox txtDiagnosis = null!;
        private TextBox txtTreatment = null!;
        private TextBox txtPrescription = null!;

        // Search & DataGrid
        private TextBox txtSearch = null!;
        private DataGridView dgvRecords = null!;
        private Label lblTotalCount = null!;

        // Cache
        private List<Patient> _patientsList = new List<Patient>();
        private List<Doctor> _doctorsList = new List<Doctor>();

        public MedicalRecordsView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = UITheme.Background;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // --- Left Panel: Medical Record Form ---
            var pnlFormCard = UITheme.CreateCardPanel();
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Margin = new Padding(0, 0, 15, 0);
            pnlFormCard.AutoScroll = true;

            var lblFormTitle = new Label
            {
                Text = "Patient Medical Record & Prescription",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(16, 16),
                AutoSize = true
            };
            pnlFormCard.Controls.Add(lblFormTitle);

            int y = 50;
            int fieldWidth = 250;

            // Record ID
            var lblId = new Label { Text = "Record ID:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtRecordId = new TextBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                ReadOnly = true,
                BackColor = Color.FromArgb(241, 245, 249),
                Text = "(Auto Generated)",
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblId);
            pnlFormCard.Controls.Add(txtRecordId);
            y += 38;

            // Patient
            var lblPat = new Label { Text = "Patient *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbPatients = new ComboBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblPat);
            pnlFormCard.Controls.Add(cmbPatients);
            y += 38;

            // Doctor
            var lblDoc = new Label { Text = "Doctor *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbDoctors = new ComboBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblDoc);
            pnlFormCard.Controls.Add(cmbDoctors);
            y += 38;

            // Visit Date
            var lblDate = new Label { Text = "Visit Date *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            dtpVisitDate = new DateTimePicker
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                Format = DateTimePickerFormat.Short,
                Font = UITheme.BodyFont,
                Value = DateTime.Today
            };
            pnlFormCard.Controls.Add(lblDate);
            pnlFormCard.Controls.Add(dtpVisitDate);
            y += 38;

            // Symptoms
            var lblSymp = new Label { Text = "Symptoms:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtSymptoms = new TextBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                Height = 45,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblSymp);
            pnlFormCard.Controls.Add(txtSymptoms);
            y += 55;

            // Diagnosis
            var lblDiag = new Label { Text = "Diagnosis *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtDiagnosis = new TextBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                Height = 45,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblDiag);
            pnlFormCard.Controls.Add(txtDiagnosis);
            y += 55;

            // Treatment
            var lblTreat = new Label { Text = "Treatment:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtTreatment = new TextBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                Height = 45,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblTreat);
            pnlFormCard.Controls.Add(txtTreatment);
            y += 55;

            // Prescription
            var lblRx = new Label { Text = "Prescription:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtPrescription = new TextBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                Height = 55,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblRx);
            pnlFormCard.Controls.Add(txtPrescription);
            y += 65;

            // Action Buttons
            var flowButtons = new FlowLayoutPanel
            {
                Location = new Point(16, y),
                Size = new Size(380, 110),
                WrapContents = true
            };

            var btnAdd = UITheme.CreatePrimaryButton("Save Record", 175, 36);
            btnAdd.Click += (s, e) => SaveRecord(isNew: true);
            flowButtons.Controls.Add(btnAdd);

            var btnUpdate = UITheme.CreateSecondaryButton("Update", 175, 36);
            btnUpdate.Click += (s, e) => SaveRecord(isNew: false);
            flowButtons.Controls.Add(btnUpdate);

            var btnPrint = UITheme.CreateSuccessButton("Print Prescription", 175, 36, "print");
            btnPrint.Click += (s, e) => PrintMedicalRecord();
            flowButtons.Controls.Add(btnPrint);

            var btnClear = UITheme.CreateSecondaryButton("Clear Form", 175, 36);
            btnClear.Click += (s, e) => ClearForm();
            flowButtons.Controls.Add(btnClear);

            pnlFormCard.Controls.Add(flowButtons);
            mainLayout.Controls.Add(pnlFormCard, 0, 0);

            // --- Right Panel: Search Bar and Medical History Grid ---
            var pnlGridCard = UITheme.CreateCardPanel();
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Padding = new Padding(16);

            var pnlSearch = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50
            };

            var lblSearch = new Label { Text = "Search Patient History:", Location = new Point(0, 12), AutoSize = true, Font = UITheme.BodyBold };
            txtSearch = new TextBox { Location = new Point(160, 10), Width = 220, Font = UITheme.BodyFont };
            txtSearch.TextChanged += (s, e) => PerformSearch();

            var btnFilterByPatient = UITheme.CreateSecondaryButton("Filter Selected Patient", 170, 30);
            btnFilterByPatient.Location = new Point(390, 8);
            btnFilterByPatient.Click += (s, e) => FilterBySelectedPatient();

            lblTotalCount = new Label
            {
                Text = "Total: 0 records",
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue
            };

            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(btnFilterByPatient);
            pnlSearch.Controls.Add(lblTotalCount);
            pnlGridCard.Controls.Add(pnlSearch);

            dgvRecords = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvRecords);
            dgvRecords.CellClick += DgvRecords_CellClick;
            pnlGridCard.Controls.Add(dgvRecords);
            dgvRecords.BringToFront();

            mainLayout.Controls.Add(pnlGridCard, 1, 0);

            Controls.Add(mainLayout);
        }

        public void LoadData()
        {
            try
            {
                _patientsList = _patientDA.GetPatientsList();
                cmbPatients.DataSource = null;
                cmbPatients.DisplayMember = "DisplayText";
                cmbPatients.ValueMember = "PatientID";
                cmbPatients.DataSource = _patientsList;

                _doctorsList = _doctorDA.GetActiveDoctors();
                cmbDoctors.DataSource = null;
                cmbDoctors.DisplayMember = "DisplayText";
                cmbDoctors.ValueMember = "DoctorID";
                cmbDoctors.DataSource = _doctorsList;

                DataTable dt = _recordDA.GetAllRecords();
                dgvRecords.DataSource = dt;
                lblTotalCount.Text = $"Total: {dt.Rows.Count} records";

                if (dgvRecords.Columns.Contains("PatientID") && dgvRecords.Columns["PatientID"] != null) dgvRecords.Columns["PatientID"]!.Visible = false;
                if (dgvRecords.Columns.Contains("DoctorID") && dgvRecords.Columns["DoctorID"] != null) dgvRecords.Columns["DoctorID"]!.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading medical records: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformSearch()
        {
            try
            {
                string kw = txtSearch.Text.Trim();
                DataTable dt = _recordDA.SearchRecords(kw);
                dgvRecords.DataSource = dt;
                lblTotalCount.Text = $"Found: {dt.Rows.Count} records";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterBySelectedPatient()
        {
            if (cmbPatients.SelectedValue == null) return;
            int pid = Convert.ToInt32(cmbPatients.SelectedValue);
            try
            {
                DataTable dt = _recordDA.GetRecordsByPatient(pid);
                dgvRecords.DataSource = dt;
                lblTotalCount.Text = $"History: {dt.Rows.Count} records for Patient #{pid}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"History filter error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvRecords_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvRecords.Rows.Count)
            {
                DataGridViewRow row = dgvRecords.Rows[e.RowIndex];
                txtRecordId.Text = row.Cells["RecordID"].Value?.ToString() ?? "";
                txtSymptoms.Text = row.Cells["Symptoms"].Value?.ToString() ?? "";
                txtDiagnosis.Text = row.Cells["Diagnosis"].Value?.ToString() ?? "";
                txtTreatment.Text = row.Cells["Treatment"].Value?.ToString() ?? "";
                txtPrescription.Text = row.Cells["Prescription"].Value?.ToString() ?? "";

                if (int.TryParse(row.Cells["PatientID"].Value?.ToString(), out int pid))
                {
                    cmbPatients.SelectedValue = pid;
                }

                if (int.TryParse(row.Cells["DoctorID"].Value?.ToString(), out int did))
                {
                    cmbDoctors.SelectedValue = did;
                }

                if (DateTime.TryParse(row.Cells["RecordDate"].Value?.ToString(), out DateTime dt))
                {
                    dtpVisitDate.Value = dt;
                }
            }
        }

        private void SaveRecord(bool isNew)
        {
            if (cmbPatients.SelectedValue == null)
            {
                MessageBox.Show("Please select a patient.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbDoctors.SelectedValue == null)
            {
                MessageBox.Show("Please select an attending doctor.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidationHelper.IsNotEmpty(txtDiagnosis.Text, "Diagnosis", out string err))
            {
                MessageBox.Show(err, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiagnosis.Focus();
                return;
            }

            var rec = new MedicalRecord
            {
                PatientID = Convert.ToInt32(cmbPatients.SelectedValue),
                DoctorID = Convert.ToInt32(cmbDoctors.SelectedValue),
                RecordDate = dtpVisitDate.Value,
                Symptoms = txtSymptoms.Text.Trim(),
                Diagnosis = txtDiagnosis.Text.Trim(),
                Treatment = txtTreatment.Text.Trim(),
                Prescription = txtPrescription.Text.Trim()
            };

            try
            {
                if (isNew)
                {
                    int id = _recordDA.AddRecord(rec);
                    MessageBox.Show($"Medical record #{id} created successfully!", "Record Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (!int.TryParse(txtRecordId.Text, out int rid))
                    {
                        MessageBox.Show("Please select a medical record from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    rec.RecordID = rid;
                    _recordDA.UpdateRecord(rec);
                    MessageBox.Show($"Medical record #{rec.RecordID} updated successfully!", "Update Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save medical record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintMedicalRecord()
        {
            if (!int.TryParse(txtRecordId.Text, out int rid))
            {
                MessageBox.Show("Please select a medical record to print.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rec = _recordDA.GetRecordById(rid);
            if (rec == null)
            {
                MessageBox.Show("Record not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("=========================================================================");
            sb.AppendLine("                  HEALTHCARE PLUS MEDICAL CENTER                         ");
            sb.AppendLine("                 OFFICIAL MEDICAL VISIT & PRESCRIPTION                   ");
            sb.AppendLine("=========================================================================");
            sb.AppendLine($"RECORD ID:         #{rec.RecordID}");
            sb.AppendLine($"VISIT DATE:        {rec.RecordDate:yyyy-MM-dd hh:mm tt}");
            sb.AppendLine("-------------------------------------------------------------------------");
            sb.AppendLine($"PATIENT NAME:      {rec.PatientName}");
            sb.AppendLine($"PATIENT ID:        #{rec.PatientID}     GENDER: {rec.PatientGender}     BLOOD: {rec.PatientBloodGroup}");
            sb.AppendLine($"ATTENDING DOCTOR:  {rec.DoctorName} ({rec.DoctorSpecialization})");
            sb.AppendLine("=========================================================================");
            sb.AppendLine("CLINICAL SYMPTOMS:");
            sb.AppendLine(string.IsNullOrWhiteSpace(rec.Symptoms) ? "None documented." : rec.Symptoms);
            sb.AppendLine();
            sb.AppendLine("FINAL DIAGNOSIS:");
            sb.AppendLine(rec.Diagnosis);
            sb.AppendLine();
            sb.AppendLine("RECOMMENDED TREATMENT & INSTRUCTIONS:");
            sb.AppendLine(string.IsNullOrWhiteSpace(rec.Treatment) ? "Standard supportive care." : rec.Treatment);
            sb.AppendLine();
            sb.AppendLine("Rx - MEDICAL PRESCRIPTION:");
            sb.AppendLine(string.IsNullOrWhiteSpace(rec.Prescription) ? "No medications prescribed." : rec.Prescription);
            sb.AppendLine("=========================================================================");
            sb.AppendLine("Authorized Doctor Signature: _____________________________________________");
            sb.AppendLine();

            ExportService.PrintFormattedDocument($"Medical_Record_{rec.RecordID}_{rec.PatientName}", sb.ToString());
        }

        private void ClearForm()
        {
            txtRecordId.Text = "(Auto Generated)";
            txtSymptoms.Clear();
            txtDiagnosis.Clear();
            txtTreatment.Clear();
            txtPrescription.Clear();
            dtpVisitDate.Value = DateTime.Today;
            if (cmbPatients.Items.Count > 0) cmbPatients.SelectedIndex = 0;
            if (cmbDoctors.Items.Count > 0) cmbDoctors.SelectedIndex = 0;
        }
    }
}
