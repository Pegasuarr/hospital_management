using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.Views
{
    public class UsersView : UserControl
    {
        private readonly UserDataAccess _userDA = new UserDataAccess();

        // Form fields
        private TextBox txtUserId = null!;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private TextBox txtFullName = null!;
        private ComboBox cmbRole = null!;
        private CheckBox chkIsActive = null!;

        // Grid
        private DataGridView dgvUsers = null!;
        private Label lblTotalCount = null!;

        public UsersView()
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
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // --- Left Panel: User Account Form ---
            var pnlFormCard = UITheme.CreateCardPanel();
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Margin = new Padding(0, 0, 15, 0);
            pnlFormCard.AutoScroll = true;

            var lblFormTitle = new Label
            {
                Text = "User Account & Role Control",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.TextDark,
                Location = new Point(16, 16),
                AutoSize = true
            };
            pnlFormCard.Controls.Add(lblFormTitle);

            int y = 50;
            int fieldWidth = 210;

            // User ID
            var lblId = new Label { Text = "User ID:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtUserId = new TextBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                ReadOnly = true,
                BackColor = Color.FromArgb(241, 245, 249),
                Text = "(Auto Generated)",
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblId);
            pnlFormCard.Controls.Add(txtUserId);
            y += 38;

            // Username
            var lblUser = new Label { Text = "Username *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtUsername = new TextBox { Location = new Point(135, y), Width = fieldWidth, Font = UITheme.BodyFont };
            pnlFormCard.Controls.Add(lblUser);
            pnlFormCard.Controls.Add(txtUsername);
            y += 38;

            // Password
            var lblPass = new Label { Text = "Password *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtPassword = new TextBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                PasswordChar = '•',
                Font = UITheme.BodyFont
            };
            pnlFormCard.Controls.Add(lblPass);
            pnlFormCard.Controls.Add(txtPassword);
            y += 38;

            // Full Name
            var lblName = new Label { Text = "Full Name *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtFullName = new TextBox { Location = new Point(135, y), Width = fieldWidth, Font = UITheme.BodyFont };
            pnlFormCard.Controls.Add(lblName);
            pnlFormCard.Controls.Add(txtFullName);
            y += 38;

            // Role
            var lblRole = new Label { Text = "System Role *:", Location = new Point(16, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbRole = new ComboBox
            {
                Location = new Point(135, y),
                Width = fieldWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbRole.Items.AddRange(new object[] { "Admin", "Doctor", "Receptionist" });
            cmbRole.SelectedIndex = 2; // Default Receptionist
            pnlFormCard.Controls.Add(lblRole);
            pnlFormCard.Controls.Add(cmbRole);
            y += 38;

            // Is Active
            chkIsActive = new CheckBox
            {
                Text = "Account Status: Active / Can Log In",
                Location = new Point(135, y),
                AutoSize = true,
                Checked = true,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.SuccessGreen
            };
            pnlFormCard.Controls.Add(chkIsActive);
            y += 45;

            // Action Buttons
            var flowButtons = new FlowLayoutPanel
            {
                Location = new Point(16, y),
                Size = new Size(335, 80),
                WrapContents = true
            };

            var btnCreate = UITheme.CreatePrimaryButton("Create Account", 155, 36);
            btnCreate.Click += (s, e) => SaveUser(isNew: true);
            flowButtons.Controls.Add(btnCreate);

            var btnUpdate = UITheme.CreateSecondaryButton("Update Info", 155, 36);
            btnUpdate.Click += (s, e) => SaveUser(isNew: false);
            flowButtons.Controls.Add(btnUpdate);

            var btnDelete = UITheme.CreateDangerButton("Delete User", 155, 36);
            btnDelete.Click += (s, e) => DeleteUser();
            flowButtons.Controls.Add(btnDelete);

            var btnClear = UITheme.CreateSecondaryButton("Clear Form", 155, 36);
            btnClear.Click += (s, e) => ClearForm();
            flowButtons.Controls.Add(btnClear);

            pnlFormCard.Controls.Add(flowButtons);
            mainLayout.Controls.Add(pnlFormCard, 0, 0);

            // --- Right Panel: User Accounts Grid ---
            var pnlGridCard = UITheme.CreateCardPanel();
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Padding = new Padding(16);

            var pnlGridHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40
            };
            var lblGridTitle = new Label
            {
                Text = "Registered System Accounts & Roles",
                Font = UITheme.TitleFont,
                ForeColor = UITheme.TextDark,
                Dock = DockStyle.Left,
                AutoSize = true
            };
            lblTotalCount = new Label
            {
                Text = "Total: 0 users",
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue
            };
            pnlGridHeader.Controls.Add(lblGridTitle);
            pnlGridHeader.Controls.Add(lblTotalCount);
            pnlGridCard.Controls.Add(pnlGridHeader);

            dgvUsers = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvUsers);
            dgvUsers.CellClick += DgvUsers_CellClick;
            pnlGridCard.Controls.Add(dgvUsers);
            dgvUsers.BringToFront();

            mainLayout.Controls.Add(pnlGridCard, 1, 0);

            Controls.Add(mainLayout);
        }

        public void LoadUsers()
        {
            if (!AuthService.IsAdmin)
            {
                MessageBox.Show("Access Restricted: Only Administrators can view or manage user accounts.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Enabled = false;
                return;
            }

            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster(force: true);
                DataTable dt = _userDA.GetAllUsers();
                dgvUsers.DataSource = dt;
                lblTotalCount.Text = $"Total: {dt.Rows.Count} users";

                if (dgvUsers.Columns.Contains("Password") && dgvUsers.Columns["Password"] != null)
                {
                    dgvUsers.Columns["Password"]!.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvUsers.Rows.Count)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                txtUserId.Text = row.Cells["UserID"].Value?.ToString() ?? "";
                txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
                txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                txtPassword.Clear(); // Leave empty unless updating password

                string r = row.Cells["Role"].Value?.ToString() ?? "Receptionist";
                cmbRole.SelectedItem = cmbRole.Items.Contains(r) ? r : "Receptionist";

                chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
            }
        }

        private void SaveUser(bool isNew)
        {
            if (!AuthService.IsAdmin)
            {
                MessageBox.Show("Access Denied: Only Admin users can create or modify accounts.", "Security Policy", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (!ValidationHelper.IsNotEmpty(txtUsername.Text, "Username", out string err))
            {
                MessageBox.Show(err, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (!ValidationHelper.IsNotEmpty(txtFullName.Text, "Full Name", out err))
            {
                MessageBox.Show(err, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (isNew && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please provide a password for the new account.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            var user = new User
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cmbRole.SelectedItem?.ToString() ?? "Receptionist",
                IsActive = chkIsActive.Checked
            };

            try
            {
                if (isNew)
                {
                    if (_userDA.AddUser(user))
                    {
                        MessageBox.Show($"User account '{user.Username}' ({user.Role}) created successfully!", 
                            "Account Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    if (!int.TryParse(txtUserId.Text, out int uid))
                    {
                        MessageBox.Show("Please select a user account to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    user.UserID = uid;
                    bool updatePass = !string.IsNullOrWhiteSpace(txtPassword.Text);
                    _userDA.UpdateUser(user, updatePassword: updatePass);
                    MessageBox.Show($"User #{user.UserID} updated successfully!", "Update Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ClearForm();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"User operation failed: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteUser()
        {
            if (!AuthService.IsAdmin)
            {
                MessageBox.Show("Only Admin users can delete accounts.", "Security Policy", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (!int.TryParse(txtUserId.Text, out int uid))
            {
                MessageBox.Show("Please select a user account to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AuthService.CurrentUser?.UserID == uid)
            {
                MessageBox.Show("You cannot delete your own currently logged-in account!", "Operation Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to permanently delete user '{txtUsername.Text}'?", 
                "Confirm Account Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _userDA.DeleteUser(uid);
                    MessageBox.Show("User account removed.", "Account Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Delete failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearForm()
        {
            txtUserId.Text = "(Auto Generated)";
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            cmbRole.SelectedIndex = 2;
            chkIsActive.Checked = true;
        }
    }
}
