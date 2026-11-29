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
    public class DoctorsView : UserControl
    {
        private readonly DoctorDataAccess _doctorDA = new DoctorDataAccess();

        // Doctor Avatar & Profile
        private PictureBox picAvatar = null!;
        private Label lblSeasonBadge = null!;
        private Label lblAvailabilityBadge = null!;

        // Form fields
        private TextBox txtDoctorId = null!;
        private TextBox txtFullName = null!;
        private ComboBox cmbGender = null!;
        private ComboBox cmbSpecialization = null!;
        private TextBox txtPhone = null!;
        private TextBox txtEmail = null!;
        private TextBox txtRoomNumber = null!;
        private ComboBox cmbSeason = null!;
        private TextBox txtPhotoFile = null!;
        private CheckBox chkIsActive = null!;
        private CheckBox chkIsAvailable = null!;

        // Search & filter
        private TextBox txtSearch = null!;
        private ComboBox cmbSpecFilter = null!;
        private ComboBox cmbStatusFilter = null!;
        private DataGridView dgvDoctors = null!;
        private Label lblTotalCount = null!;

        public DoctorsView()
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
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // --- Left Panel: Doctor Profile & Form ---
            var pnlFormCard = UITheme.CreateCardPanel();
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Margin = new Padding(0, 0, 15, 0);
            pnlFormCard.AutoScroll = true;

            var lblFormTitle = new Label
            {
                Text = "Doctor Specialist Profile",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlFormCard.Controls.Add(lblFormTitle);

            // Avatar Container
            var pnlAvatarBox = new Panel
            {
                Location = new Point(16, 44),
                Size = new Size(370, 150),
                BackColor = Color.FromArgb(248, 250, 252)
            };

            picAvatar = new PictureBox
            {
                Location = new Point(10, 8),
                Size = new Size(110, 134),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            pnlAvatarBox.Controls.Add(picAvatar);

            lblSeasonBadge = new Label
            {
                Text = "Doldam Hospital Staff",
                Location = new Point(130, 18),
                Size = new Size(230, 24),
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue
            };
            pnlAvatarBox.Controls.Add(lblSeasonBadge);

            lblAvailabilityBadge = new Label
            {
                Text = "Status: Available for Assignment",
                Location = new Point(130, 48),
                Size = new Size(230, 22),
                Font = UITheme.BodyFont,
                ForeColor = UITheme.SuccessGreen
            };
            pnlAvatarBox.Controls.Add(lblAvailabilityBadge);

            var lblDoldamBadge = new Label
            {
                Text = "Hospital: Doldam Trauma Center\nLogic: Heart, Lung, Cancer, General",
                Location = new Point(130, 78),
                Size = new Size(230, 36),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = UITheme.TextMuted
            };
            pnlAvatarBox.Controls.Add(lblDoldamBadge);

            pnlFormCard.Controls.Add(pnlAvatarBox);

            int y = 205;
            int fieldWidth = 220;

            // Doctor ID
            AddField(pnlFormCard, "Doctor ID:", ref y, out txtDoctorId, fieldWidth);
            txtDoctorId.ReadOnly = true;
            txtDoctorId.BackColor = Color.FromArgb(241, 245, 249);
            txtDoctorId.Text = "(Auto Generated)";

            // Full Name
            AddField(pnlFormCard, "Full Name *:", ref y, out txtFullName, fieldWidth);

            // Gender
            var lblGender = new Label { Text = "Gender *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbGender = new ComboBox
            {
                Location = new Point(140, y),
                Width = fieldWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0;
            pnlFormCard.Controls.Add(lblGender);
            pnlFormCard.Controls.Add(cmbGender);
            y += 36;

            // Specialization
            var lblSpec = new Label { Text = "Specialty *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbSpecialization = new ComboBox
            {
                Location = new Point(140, y),
                Width = fieldWidth,
                Font = UITheme.BodyFont
            };
            cmbSpecialization.Items.AddRange(new object[] {
                "Heart", "Lung", "Cancer", "General",
                "Cardiothoracic Surgery", "General Surgery", "Emergency Medicine",
                "Orthopedic Surgery", "Anesthesiology & Pain Medicine", "Internal Medicine"
            });
            cmbSpecialization.SelectedIndex = 0;
            pnlFormCard.Controls.Add(lblSpec);
            pnlFormCard.Controls.Add(cmbSpecialization);
            y += 36;

            // Season
            var lblSeason = new Label { Text = "Season:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbSeason = new ComboBox
            {
                Location = new Point(140, y),
                Width = fieldWidth,
                Font = UITheme.BodyFont
            };
            cmbSeason.Items.AddRange(new object[] {
                "Seasons 1, 2 & 3", "Season 1 & Season 3", "Season 2 & Season 3", "Season 3", "Season 1 & Season 2", "Season 2"
            });
            cmbSeason.SelectedIndex = 0;
            pnlFormCard.Controls.Add(lblSeason);
            pnlFormCard.Controls.Add(cmbSeason);
            y += 36;

            // Phone
            AddField(pnlFormCard, "Phone *:", ref y, out txtPhone, fieldWidth);

            // Email
            AddField(pnlFormCard, "Email:", ref y, out txtEmail, fieldWidth);

            // Room Number
            AddField(pnlFormCard, "Room / Office:", ref y, out txtRoomNumber, fieldWidth);

            // Photo File Name
            AddField(pnlFormCard, "Photo File:", ref y, out txtPhotoFile, fieldWidth);
            txtPhotoFile.TextChanged += (s, e) => LoadAvatarImage(txtPhotoFile.Text.Trim());

            // Availability Checkboxes
            chkIsAvailable = new CheckBox
            {
                Text = "Available for Assignment (Patient Case 2)",
                Location = new Point(140, y),
                AutoSize = true,
                Checked = true,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue
            };
            pnlFormCard.Controls.Add(chkIsAvailable);
            y += 28;

            chkIsActive = new CheckBox
            {
                Text = "Active Doctor in Hospital System",
                Location = new Point(140, y),
                AutoSize = true,
                Checked = true,
                Font = UITheme.BodyFont,
                ForeColor = UITheme.SuccessGreen
            };
            pnlFormCard.Controls.Add(chkIsActive);
            y += 38;

            // Action buttons
            var flowButtons = new FlowLayoutPanel
            {
                Location = new Point(16, y),
                Size = new Size(370, 115),
                WrapContents = true
            };

            var btnAdd = UITheme.CreatePrimaryButton("Add Doctor", 115, 34);
            btnAdd.Click += (s, e) => SaveDoctor(isNew: true);
            flowButtons.Controls.Add(btnAdd);

            var btnUpdate = UITheme.CreateSecondaryButton("Update", 115, 34);
            btnUpdate.Click += (s, e) => SaveDoctor(isNew: false);
            flowButtons.Controls.Add(btnUpdate);

            var btnDelete = UITheme.CreateDangerButton("Delete", 115, 34);
            btnDelete.Click += (s, e) => DeleteDoctor();
            flowButtons.Controls.Add(btnDelete);

            var btnClear = UITheme.CreateSecondaryButton("Clear Form", 115, 34);
            btnClear.Click += (s, e) => ClearForm();
            flowButtons.Controls.Add(btnClear);

            // Roster Sync Button
            var btnSyncRoster = UITheme.CreateSuccessButton("Sync Doctor Roster (All 3 Seasons)", 355, 34, "sync");
            btnSyncRoster.Click += (s, e) => SyncDoctorRoster();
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
            txtSearch = new TextBox { Location = new Point(60, 10), Width = 150, Font = UITheme.BodyFont };
            txtSearch.TextChanged += (s, e) => PerformSearch();

            var lblFilterSpec = new Label { Text = "Spec:", Location = new Point(220, 12), AutoSize = true, Font = UITheme.BodyBold };
            cmbSpecFilter = new ComboBox
            {
                Location = new Point(265, 10),
                Width = 110,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbSpecFilter.Items.Add("All");
            cmbSpecFilter.SelectedIndex = 0;
            cmbSpecFilter.SelectedIndexChanged += (s, e) => PerformSearch();

            var lblStatus = new Label { Text = "Status:", Location = new Point(385, 12), AutoSize = true, Font = UITheme.BodyBold };
            cmbStatusFilter = new ComboBox
            {
                Location = new Point(435, 10),
                Width = 90,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Active", "Inactive" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => PerformSearch();

            lblTotalCount = new Label
            {
                Text = "Total: 0 doctors",
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue
            };

            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblFilterSpec);
            pnlSearch.Controls.Add(cmbSpecFilter);
            pnlSearch.Controls.Add(lblStatus);
            pnlSearch.Controls.Add(cmbStatusFilter);
            pnlSearch.Controls.Add(lblTotalCount);
            pnlGridCard.Controls.Add(pnlSearch);

            dgvDoctors = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvDoctors);
            dgvDoctors.CellClick += DgvDoctors_CellClick;
            pnlGridCard.Controls.Add(dgvDoctors);
            dgvDoctors.BringToFront();

            mainLayout.Controls.Add(pnlGridCard, 1, 0);

            Controls.Add(mainLayout);
        }

        private void AddField(Panel pnl, string labelText, ref int y, out TextBox tb, int width)
        {
            var lbl = new Label { Text = labelText, Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            tb = new TextBox { Location = new Point(140, y), Width = width, Font = UITheme.BodyFont };
            pnl.Controls.Add(lbl);
            pnl.Controls.Add(tb);
            y += 36;
        }

        public void LoadDoctors()
        {
            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster();

                DataTable dt = _doctorDA.GetAllDoctors();
                dgvDoctors.DataSource = dt;
                lblTotalCount.Text = $"Total: {dt.Rows.Count} doctors (Doldam)";

                // Refresh filter options
                string currentSel = cmbSpecFilter.SelectedItem?.ToString() ?? "All";
                cmbSpecFilter.Items.Clear();
                cmbSpecFilter.Items.Add("All");
                foreach (string sp in _doctorDA.GetSpecializations())
                {
                    cmbSpecFilter.Items.Add(sp);
                }
                cmbSpecFilter.SelectedItem = cmbSpecFilter.Items.Contains(currentSel) ? currentSel : "All";

                // Select Master Kim by default if present
                if (dgvDoctors.Rows.Count > 0)
                {
                    SelectDoctorRow(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformSearch()
        {
            try
            {
                string kw = txtSearch.Text.Trim();
                string spec = cmbSpecFilter.SelectedItem?.ToString() ?? "All";
                string st = cmbStatusFilter.SelectedItem?.ToString() ?? "All";

                DataTable dt = _doctorDA.SearchDoctors(kw, spec, st);
                dgvDoctors.DataSource = dt;
                lblTotalCount.Text = $"Found: {dt.Rows.Count} doctors";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDoctors_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDoctors.Rows.Count)
            {
                SelectDoctorRow(e.RowIndex);
            }
        }

        private void SelectDoctorRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvDoctors.Rows.Count) return;

            DataGridViewRow row = dgvDoctors.Rows[rowIndex];
            txtDoctorId.Text = row.Cells["DoctorID"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            txtRoomNumber.Text = row.Cells["RoomNumber"].Value?.ToString() ?? "";

            string g = row.Cells["Gender"].Value?.ToString() ?? "Male";
            cmbGender.SelectedItem = cmbGender.Items.Contains(g) ? g : "Male";

            string sp = row.Cells["Specialization"].Value?.ToString() ?? "";
            if (cmbSpecialization.Items.Contains(sp))
                cmbSpecialization.SelectedItem = sp;
            else
                cmbSpecialization.Text = sp;

            string season = row.Cells["Season"].Value?.ToString() ?? "Seasons 1-3";
            if (cmbSeason.Items.Contains(season))
                cmbSeason.SelectedItem = season;
            else
                cmbSeason.Text = season;

            string photo = row.Cells["PhotoPath"].Value?.ToString() ?? "";
            txtPhotoFile.Text = photo;

            bool isAvail = row.DataGridView?.Columns.Contains("IsAvailable") == true && row.Cells["IsAvailable"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["IsAvailable"].Value);
            chkIsAvailable.Checked = isAvail;

            bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value);
            chkIsActive.Checked = isActive;

            lblSeasonBadge.Text = $"{txtFullName.Text}\n{season}";
            lblAvailabilityBadge.Text = isAvail ? "Status: Available for Assignment" : "Status: Assigned to Inpatient / Busy";
            lblAvailabilityBadge.ForeColor = isAvail ? UITheme.SuccessGreen : UITheme.WarningAmber;

            LoadAvatarImage(photo);
        }

        private void LoadAvatarImage(string photoFile)
        {
            try
            {
                if (picAvatar.Image != null)
                {
                    var oldImg = picAvatar.Image;
                    picAvatar.Image = null;
                    oldImg.Dispose();
                }

                string? resolved = DoctorDataAccess.ResolvePhotoPath(photoFile);
                if (!string.IsNullOrEmpty(resolved) && File.Exists(resolved))
                {
                    using (var stream = new MemoryStream(File.ReadAllBytes(resolved)))
                    {
                        picAvatar.Image = Image.FromStream(stream);
                    }
                }
                else
                {
                    picAvatar.Image = null;
                }
            }
            catch
            {
                picAvatar.Image = null;
            }
        }

        private void SaveDoctor(bool isNew)
        {
            if (!ValidationHelper.IsNotEmpty(txtFullName.Text, "Doctor Full Name", out string err))
            {
                MessageBox.Show(err, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (!ValidationHelper.IsNotEmpty(cmbSpecialization.Text, "Specialization", out err))
            {
                MessageBox.Show(err, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSpecialization.Focus();
                return;
            }

            if (!ValidationHelper.IsNotEmpty(txtPhone.Text, "Phone Number", out err))
            {
                MessageBox.Show(err, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            var doctor = new Doctor
            {
                FullName = txtFullName.Text.Trim(),
                Gender = cmbGender.SelectedItem?.ToString() ?? "Male",
                Specialization = cmbSpecialization.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                RoomNumber = txtRoomNumber.Text.Trim(),
                Season = cmbSeason.Text.Trim(),
                PhotoPath = txtPhotoFile.Text.Trim(),
                IsAvailable = chkIsAvailable.Checked,
                IsActive = chkIsActive.Checked
            };

            try
            {
                if (isNew)
                {
                    int id = _doctorDA.AddDoctor(doctor);
                    MessageBox.Show($"Doctor '{doctor.FullName}' added successfully with ID #{id}!", "Doctor Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (!int.TryParse(txtDoctorId.Text, out int docId))
                    {
                        MessageBox.Show("Please select a doctor to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    doctor.DoctorID = docId;
                    if (_doctorDA.UpdateDoctor(doctor))
                    {
                        MessageBox.Show($"Doctor #{docId} '{doctor.FullName}' updated successfully!", "Doctor Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update doctor. Please try again.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                LoadDoctors();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error while saving doctor:\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteDoctor()
        {
            if (!int.TryParse(txtDoctorId.Text, out int docId))
            {
                MessageBox.Show("Please select a doctor to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to delete Doctor #{docId} ({txtFullName.Text})?\n\nNote: If this doctor has appointments or patients, delete or reassign them first.",
                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    if (_doctorDA.DeleteDoctor(docId))
                    {
                        MessageBox.Show($"Doctor #{docId} was deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadDoctors();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete doctor. It may be referenced by appointments or patient records.", "Deletion Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Cannot delete doctor:\n\n{ex.Message}", "Foreign Key Constraint", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SyncDoctorRoster()
        {
            var res = MessageBox.Show(
                "This will clean legacy dummy doctors (such as Dr. Smith) and synchronize all 18 Doldam doctors across Seasons 1, 2, and 3.\n\nProceed?",
                "Synchronize Doctor Roster",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                bool success = DoctorDataAccess.CleanDummyDoctorsAndSyncRoster();
                if (success)
                {
                    MessageBox.Show("Doldam medical specialists across all 3 seasons synchronized successfully!\n\n18 Doctors available with photos, specialties, and rooms.",
                        "Roster Synchronized", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDoctors();
                }
                else
                {
                    MessageBox.Show("Could not synchronize roster. Please check database connection.", "Sync Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearForm()
        {
            txtDoctorId.Text = "(Auto Generated)";
            txtFullName.Clear();
            cmbGender.SelectedIndex = 0;
            cmbSpecialization.SelectedIndex = 0;
            cmbSeason.SelectedIndex = 0;
            txtPhone.Clear();
            txtEmail.Clear();
            txtRoomNumber.Clear();
            txtPhotoFile.Clear();
            chkIsActive.Checked = true;
            chkIsAvailable.Checked = true;
            lblSeasonBadge.Text = "Doldam Hospital Staff";
            lblAvailabilityBadge.Text = "Status: Available for Assignment";
            lblAvailabilityBadge.ForeColor = UITheme.SuccessGreen;
            if (picAvatar.Image != null)
            {
                var old = picAvatar.Image;
                picAvatar.Image = null;
                old.Dispose();
            }
            txtFullName.Focus();
        }
    }
}
