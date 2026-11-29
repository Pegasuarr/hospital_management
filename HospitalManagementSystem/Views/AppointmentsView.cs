using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Views
{
    public class AppointmentsView : UserControl
    {
        private readonly AppointmentDataAccess _appointmentDA = new AppointmentDataAccess();
        private readonly PatientDataAccess _patientDA = new PatientDataAccess();
        private readonly DoctorDataAccess _doctorDA = new DoctorDataAccess();

        // Form fields
        private TextBox txtAppointmentId = null!;
        private ComboBox cmbPatients = null!;
        private ComboBox cmbDoctors = null!;
        private DateTimePicker dtpApptDate = null!;
        private DateTimePicker dtpApptTime = null!;
        private ComboBox cmbStatus = null!;
        private TextBox txtReason = null!;

        // Doctor Card Preview
        private Panel pnlDoctorPreview = null!;
        private PictureBox picDoctorAvatar = null!;
        private Label lblDocName = null!;
        private Label lblDocSpecSeason = null!;
        private Label lblDocRoomStatus = null!;

        // Search & Filters
        private TextBox txtSearch = null!;
        private ComboBox cmbStatusFilter = null!;
        private DateTimePicker dtpFilterDate = null!;
        private CheckBox chkEnableDateFilter = null!;
        private DataGridView dgvAppointments = null!;
        private Label lblTotalCount = null!;

        // Caching
        private List<Patient> _patientsList = new List<Patient>();
        private List<Doctor> _doctorsList = new List<Doctor>();

        public AppointmentsView()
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
                Padding = new Padding(16)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 410));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // --- Left Panel: Appointment Scheduling Form ---
            var pnlFormCard = UITheme.CreateCardPanel();
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Margin = new Padding(0, 0, 15, 0);
            pnlFormCard.AutoScroll = true;

            var lblFormTitle = new Label
            {
                Text = "Appointment Scheduling (Doldam)",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlFormCard.Controls.Add(lblFormTitle);

            int y = 46;
            int fieldWidth = 230;

            // Appointment ID
            var lblId = new Label { Text = "Appointment ID:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtAppointmentId = new TextBox
            {
                Location = new Point(145, y),
                Width = fieldWidth,
                ReadOnly = true,
                BackColor = Color.FromArgb(241, 245, 249),
                Text = "(Auto Generated)",
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblId);
            pnlFormCard.Controls.Add(txtAppointmentId);
            y += 36;

            // Patient Selection
            var lblPatient = new Label { Text = "Patient *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbPatients = new ComboBox
            {
                Location = new Point(145, y),
                Width = fieldWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblPatient);
            pnlFormCard.Controls.Add(cmbPatients);
            y += 36;

            // Doctor Selection
            var lblDoctor = new Label { Text = "Doctor *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbDoctors = new ComboBox
            {
                Location = new Point(145, y),
                Width = fieldWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbDoctors.SelectedIndexChanged += (s, e) => UpdateDoctorPreview();
            pnlFormCard.Controls.Add(lblDoctor);
            pnlFormCard.Controls.Add(cmbDoctors);
            y += 36;

            // Doctor Photo & Info Card
            pnlDoctorPreview = new Panel
            {
                Location = new Point(16, y),
                Size = new Size(360, 85),
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };

            picDoctorAvatar = new PictureBox
            {
                Location = new Point(6, 6),
                Size = new Size(60, 71),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlDoctorPreview.Controls.Add(picDoctorAvatar);

            lblDocName = new Label
            {
                Text = "Selected Doctor: None",
                Location = new Point(74, 8),
                Size = new Size(275, 20),
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue
            };
            pnlDoctorPreview.Controls.Add(lblDocName);

            lblDocSpecSeason = new Label
            {
                Text = "Specialty: General",
                Location = new Point(74, 30),
                Size = new Size(275, 18),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = UITheme.TextDark
            };
            pnlDoctorPreview.Controls.Add(lblDocSpecSeason);

            lblDocRoomStatus = new Label
            {
                Text = "Office: Surgery Suite | Status: Available",
                Location = new Point(74, 52),
                Size = new Size(275, 18),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = UITheme.SuccessGreen
            };
            pnlDoctorPreview.Controls.Add(lblDocRoomStatus);

            pnlFormCard.Controls.Add(pnlDoctorPreview);
            y += 94;

            // Date
            var lblDate = new Label { Text = "Date *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            dtpApptDate = new DateTimePicker
            {
                Location = new Point(145, y),
                Width = fieldWidth,
                Format = DateTimePickerFormat.Short,
                Font = UITheme.BodyFont,
                Value = DateTime.Today
            };
            pnlFormCard.Controls.Add(lblDate);
            pnlFormCard.Controls.Add(dtpApptDate);
            y += 36;

            // Time
            var lblTime = new Label { Text = "Time *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            dtpApptTime = new DateTimePicker
            {
                Location = new Point(145, y),
                Width = fieldWidth,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "hh:mm tt",
                ShowUpDown = true,
                Font = UITheme.BodyFont,
                Value = DateTime.Today.AddHours(9)
            };
            pnlFormCard.Controls.Add(lblTime);
            pnlFormCard.Controls.Add(dtpApptTime);
            y += 36;

            // Status
            var lblStatus = new Label { Text = "Status:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbStatus = new ComboBox
            {
                Location = new Point(145, y),
                Width = fieldWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbStatus.Items.AddRange(new object[] { "Scheduled", "Completed", "Cancelled" });
            cmbStatus.SelectedIndex = 0;
            pnlFormCard.Controls.Add(lblStatus);
            pnlFormCard.Controls.Add(cmbStatus);
            y += 36;

            // Reason / Symptoms
            var lblReason = new Label { Text = "Reason / Notes:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtReason = new TextBox
            {
                Location = new Point(145, y),
                Width = fieldWidth,
                Height = 60,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblReason);
            pnlFormCard.Controls.Add(txtReason);
            y += 70;

            // Action Buttons
            var flowButtons = new FlowLayoutPanel
            {
                Location = new Point(16, y),
                Size = new Size(365, 120),
                WrapContents = true
            };

            var btnBook = UITheme.CreatePrimaryButton("Book Appt", 115, 34);
            btnBook.Click += (s, e) => SaveAppointment(isNew: true);
            flowButtons.Controls.Add(btnBook);

            var btnUpdate = UITheme.CreateSecondaryButton("Reschedule", 115, 34);
            btnUpdate.Click += (s, e) => SaveAppointment(isNew: false);
            flowButtons.Controls.Add(btnUpdate);

            var btnClear = UITheme.CreateSecondaryButton("Clear", 115, 34);
            btnClear.Click += (s, e) => ClearForm();
            flowButtons.Controls.Add(btnClear);

            var btnComplete = UITheme.CreateSuccessButton("Mark Completed", 175, 34);
            btnComplete.Click += (s, e) => ChangeStatus("Completed");
            flowButtons.Controls.Add(btnComplete);

            var btnCancel = UITheme.CreateDangerButton("Cancel Appt", 175, 34);
            btnCancel.Click += (s, e) => ChangeStatus("Cancelled");
            flowButtons.Controls.Add(btnCancel);

            var btnSyncRoster = UITheme.CreateSuccessButton("Sync Doctor Roster", 355, 34, "sync");
            btnSyncRoster.Click += (s, e) =>
            {
                DoctorDataAccess.CleanDummyDoctorsAndSyncRoster();
                LoadData();
                MessageBox.Show("Doctor roster re-synchronized across Seasons 1, 2, and 3!", "Sync Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            flowButtons.Controls.Add(btnSyncRoster);

            pnlFormCard.Controls.Add(flowButtons);
            mainLayout.Controls.Add(pnlFormCard, 0, 0);

            // --- Right Panel: Search Bar and DataGridView ---
            var pnlGridCard = UITheme.CreateCardPanel();
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Padding = new Padding(16);

            var pnlSearch = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50
            };

            var lblSearch = new Label { Text = "Search:", Location = new Point(0, 12), AutoSize = true, Font = UITheme.BodyBold };
            txtSearch = new TextBox { Location = new Point(60, 10), Width = 140, Font = UITheme.BodyFont };
            txtSearch.TextChanged += (s, e) => PerformSearch();

            var lblStatusF = new Label { Text = "Status:", Location = new Point(210, 12), AutoSize = true, Font = UITheme.BodyBold };
            cmbStatusFilter = new ComboBox
            {
                Location = new Point(265, 10),
                Width = 90,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Scheduled", "Completed", "Cancelled" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => PerformSearch();

            chkEnableDateFilter = new CheckBox
            {
                Text = "Date:",
                Location = new Point(365, 12),
                AutoSize = true,
                Font = UITheme.BodyBold
            };
            chkEnableDateFilter.CheckedChanged += (s, e) =>
            {
                dtpFilterDate.Enabled = chkEnableDateFilter.Checked;
                PerformSearch();
            };

            dtpFilterDate = new DateTimePicker
            {
                Location = new Point(425, 10),
                Width = 110,
                Format = DateTimePickerFormat.Short,
                Font = UITheme.BodyFont,
                Enabled = false
            };
            dtpFilterDate.ValueChanged += (s, e) => { if (chkEnableDateFilter.Checked) PerformSearch(); };

            lblTotalCount = new Label
            {
                Text = "Total: 0 appointments",
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue
            };

            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblStatusF);
            pnlSearch.Controls.Add(cmbStatusFilter);
            pnlSearch.Controls.Add(chkEnableDateFilter);
            pnlSearch.Controls.Add(dtpFilterDate);
            pnlSearch.Controls.Add(lblTotalCount);
            pnlGridCard.Controls.Add(pnlSearch);

            dgvAppointments = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvAppointments);
            dgvAppointments.CellClick += DgvAppointments_CellClick;
            pnlGridCard.Controls.Add(dgvAppointments);
            dgvAppointments.BringToFront();

            mainLayout.Controls.Add(pnlGridCard, 1, 0);

            Controls.Add(mainLayout);
        }

        public void LoadData()
        {
            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster();

                // Refresh dropdowns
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

                UpdateDoctorPreview();

                // Load Grid
                DataTable dt = _appointmentDA.GetAllAppointments();
                dgvAppointments.DataSource = dt;
                lblTotalCount.Text = $"Total: {dt.Rows.Count} appointments";

                if (dgvAppointments.Columns.Contains("PatientID") && dgvAppointments.Columns["PatientID"] != null) dgvAppointments.Columns["PatientID"]!.Visible = false;
                if (dgvAppointments.Columns.Contains("DoctorID") && dgvAppointments.Columns["DoctorID"] != null) dgvAppointments.Columns["DoctorID"]!.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading appointments: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDoctorPreview()
        {
            try
            {
                if (cmbDoctors.SelectedItem is Doctor doc)
                {
                    lblDocName.Text = doc.FullName;
                    lblDocSpecSeason.Text = string.IsNullOrWhiteSpace(doc.Season) ? $"Specialty: {doc.Specialization}" : $"Specialty: {doc.Specialization}  |  {doc.Season}";
                    lblDocRoomStatus.Text = $"Office: {doc.RoomNumber ?? "Main Office"}  |  {(doc.IsAvailable ? "Available" : "Busy")}";
                    lblDocRoomStatus.ForeColor = doc.IsAvailable ? UITheme.SuccessGreen : UITheme.WarningAmber;

                    string? resolved = DoctorDataAccess.ResolvePhotoPath(doc.PhotoPath);
                    if (!string.IsNullOrEmpty(resolved) && File.Exists(resolved))
                    {
                        using (var stream = new MemoryStream(File.ReadAllBytes(resolved)))
                        {
                            if (picDoctorAvatar.Image != null)
                            {
                                var old = picDoctorAvatar.Image;
                                picDoctorAvatar.Image = null;
                                old.Dispose();
                            }
                            picDoctorAvatar.Image = Image.FromStream(stream);
                        }
                    }
                    else
                    {
                        picDoctorAvatar.Image = null;
                    }
                }
                else
                {
                    lblDocName.Text = "Selected Doctor: None";
                    lblDocSpecSeason.Text = "Specialty: General";
                    lblDocRoomStatus.Text = "Status: Please select a doctor";
                    picDoctorAvatar.Image = null;
                }
            }
            catch
            {
                picDoctorAvatar.Image = null;
            }
        }

        private void PerformSearch()
        {
            try
            {
                string kw = txtSearch.Text.Trim();
                string st = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
                DateTime? dt = chkEnableDateFilter.Checked ? dtpFilterDate.Value : null;

                DataTable res = _appointmentDA.SearchAppointments(kw, st, dt);
                dgvAppointments.DataSource = res;
                lblTotalCount.Text = $"Found: {res.Rows.Count} appointments";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvAppointments_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvAppointments.Rows.Count)
            {
                DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];
                txtAppointmentId.Text = row.Cells["AppointmentID"].Value?.ToString() ?? "";
                txtReason.Text = row.Cells["Reason"].Value?.ToString() ?? "";

                if (int.TryParse(row.Cells["PatientID"].Value?.ToString(), out int pid))
                {
                    cmbPatients.SelectedValue = pid;
                }

                if (int.TryParse(row.Cells["DoctorID"].Value?.ToString(), out int did))
                {
                    cmbDoctors.SelectedValue = did;
                    UpdateDoctorPreview();
                }

                string st = row.Cells["Status"].Value?.ToString() ?? "Scheduled";
                cmbStatus.SelectedItem = cmbStatus.Items.Contains(st) ? st : "Scheduled";

                if (DateTime.TryParse(row.Cells["AppointmentDateTime"].Value?.ToString(), out DateTime dt))
                {
                    dtpApptDate.Value = dt.Date;
                    dtpApptTime.Value = dt;
                }
            }
        }

        private void SaveAppointment(bool isNew)
        {
            if (cmbPatients.SelectedValue == null)
            {
                MessageBox.Show("Please select a patient.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbDoctors.SelectedValue == null)
            {
                MessageBox.Show("Please select a doctor.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int patientId = Convert.ToInt32(cmbPatients.SelectedValue);
            int doctorId = Convert.ToInt32(cmbDoctors.SelectedValue);
            DateTime apptTime = dtpApptDate.Value.Date + dtpApptTime.Value.TimeOfDay;

            int? currentApptId = null;
            if (!isNew)
            {
                if (!int.TryParse(txtAppointmentId.Text, out int parsedId))
                {
                    MessageBox.Show("Please select an appointment from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                currentApptId = parsedId;
            }

            // Conflict check
            if (_appointmentDA.HasConflict(doctorId, apptTime, currentApptId, out string conflictDetails))
            {
                MessageBox.Show($"Scheduling Conflict Detected!\n\n{conflictDetails}\n\nPlease choose a different time slot or doctor.",
                    "Doctor Schedule Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var appt = new Appointment
            {
                PatientID = patientId,
                DoctorID = doctorId,
                AppointmentDateTime = apptTime,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Scheduled",
                Reason = txtReason.Text.Trim()
            };

            try
            {
                if (isNew)
                {
                    int id = _appointmentDA.BookAppointment(appt);
                    MessageBox.Show($"Appointment #{id} booked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    appt.AppointmentID = currentApptId!.Value;
                    if (_appointmentDA.UpdateAppointment(appt))
                    {
                        MessageBox.Show($"Appointment #{appt.AppointmentID} updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update appointment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChangeStatus(string newStatus)
        {
            if (!int.TryParse(txtAppointmentId.Text, out int id))
            {
                MessageBox.Show("Please select an appointment from the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_appointmentDA.UpdateStatus(id, newStatus))
                {
                    MessageBox.Show($"Appointment #{id} marked as {newStatus}.", "Status Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update status: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtAppointmentId.Text = "(Auto Generated)";
            if (cmbPatients.Items.Count > 0) cmbPatients.SelectedIndex = 0;
            if (cmbDoctors.Items.Count > 0) cmbDoctors.SelectedIndex = 0;
            dtpApptDate.Value = DateTime.Today;
            dtpApptTime.Value = DateTime.Today.AddHours(9);
            cmbStatus.SelectedIndex = 0;
            txtReason.Clear();
            UpdateDoctorPreview();
        }
    }
}
