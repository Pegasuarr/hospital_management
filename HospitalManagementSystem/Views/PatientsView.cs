using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Views
{
    public class PatientsView : UserControl
    {
        private readonly PatientDataAccess _patientDA = new PatientDataAccess();
        private readonly DoctorDataAccess _doctorDA = new DoctorDataAccess();

        // Mode Navigation Buttons (Options 1 - 5)
        private Button btnTabRegister = null!;
        private Button btnTabAssign = null!;
        private Button btnTabRoom = null!;
        private Button btnTabBill = null!;
        private Button btnTabDischarge = null!;
        private Button _currentActiveTab = null!;

        // Container Panel for Option Controls
        private Panel pnlActionContent = null!;

        // 1. Register Controls
        private Panel pnlRegister = null!;
        private TextBox txtRegId = null!;
        private TextBox txtRegName = null!;
        private NumericUpDown numRegAge = null!;
        private TextBox txtRegDisease = null!;

        // 2. Assign Doctor Controls
        private Panel pnlAssign = null!;
        private TextBox txtAssignPatientId = null!;
        private ComboBox cmbAssignPatient = null!;
        private ComboBox cmbAssignSpec = null!;
        private PictureBox picAssignDoc = null!;
        private Label lblAssignDocName = null!;
        private Label lblAssignDocDetails = null!;

        // 3. Room Check-In Controls
        private Panel pnlRoom = null!;
        private TextBox txtRoomPatientId = null!;
        private ComboBox cmbRoomPatient = null!;
        private ComboBox cmbRoomNumber = null!;
        private Label lblRoomFeedback = null!;

        // 4. Bill Controls
        private Panel pnlBill = null!;
        private TextBox txtBillPatientId = null!;
        private ComboBox cmbBillPatient = null!;
        private Label lblBillBreakdown = null!;

        // 5. Discharge Controls
        private Panel pnlDischarge = null!;
        private TextBox txtDischargePatientId = null!;
        private ComboBox cmbDischargePatient = null!;
        private Label lblDischargeInfo = null!;

        // Live Console Log (matches Java output)
        private TextBox txtConsoleLog = null!;

        // Right Panel: Live Monitors & Grid (Option 6: Patient Information)
        private FlowLayoutPanel pnlRoomsVisual = null!;
        private Label lblHeartSpecStatus = null!;
        private Label lblLungSpecStatus = null!;
        private Label lblCancerSpecStatus = null!;
        private Label lblGeneralSpecStatus = null!;

        private TextBox txtSearch = null!;
        private ComboBox cmbStatusFilter = null!;
        private DataGridView dgvPatients = null!;
        private Label lblTotalCount = null!;

        // Caching
        private List<Patient> _activePatients = new List<Patient>();

        public PatientsView()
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
                Padding = new Padding(12)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430)); // Left action & console
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));  // Right monitors & grid

            // ========================================================
            // LEFT PANEL: 6-OPTION HOSPITAL WORKFLOW & TERMINAL LOG
            // ========================================================
            var pnlLeftCard = UITheme.CreateCardPanel();
            pnlLeftCard.Dock = DockStyle.Fill;
            pnlLeftCard.Margin = new Padding(0, 0, 10, 0);
            pnlLeftCard.Padding = new Padding(14);

            var lblTitle = new Label
            {
                Text = "Hospital Management Operations",
                Font = UITheme.SubheaderFont,
                ForeColor = UITheme.NavyDark,
                Dock = DockStyle.Top,
                Height = 24
            };
            pnlLeftCard.Controls.Add(lblTitle);

            var lblSubtitle = new Label
            {
                Text = "Options 1-5: Register • Assign Doctor • Check-In (101-110) • Bill • Discharge",
                Font = new Font("Segoe UI", 8.25F, FontStyle.Regular),
                ForeColor = UITheme.TextMuted,
                Dock = DockStyle.Top,
                Height = 20
            };
            pnlLeftCard.Controls.Add(lblSubtitle);

            // Tab Navigation Bar (1 - 5)
            var pnlTabs = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 44,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 4)
            };

            btnTabRegister = CreateTabButton("1. Register", 78);
            btnTabRegister.Click += (s, e) => SwitchTab(1);
            pnlTabs.Controls.Add(btnTabRegister);

            btnTabAssign = CreateTabButton("2. Doctor", 76);
            btnTabAssign.Click += (s, e) => SwitchTab(2);
            pnlTabs.Controls.Add(btnTabAssign);

            btnTabRoom = CreateTabButton("3. Room", 76);
            btnTabRoom.Click += (s, e) => SwitchTab(3);
            pnlTabs.Controls.Add(btnTabRoom);

            btnTabBill = CreateTabButton("4. Bill", 74);
            btnTabBill.Click += (s, e) => SwitchTab(4);
            pnlTabs.Controls.Add(btnTabBill);

            btnTabDischarge = CreateTabButton("5. Discharge", 90);
            btnTabDischarge.Click += (s, e) => SwitchTab(5);
            pnlTabs.Controls.Add(btnTabDischarge);

            pnlLeftCard.Controls.Add(pnlTabs);

            // Dynamic Action Content Panel
            pnlActionContent = new Panel
            {
                Dock = DockStyle.Top,
                Height = 310,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };
            pnlLeftCard.Controls.Add(pnlActionContent);

            // Build Individual Option Panels
            BuildRegisterPanel();
            BuildAssignDoctorPanel();
            BuildRoomCheckInPanel();
            BuildBillPanel();
            BuildDischargePanel();

            // Terminal / Console Output Box
            var lblConsoleHeader = new Label
            {
                Text = "===== Hospital System Console Log =====",
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Consolas", 8.5F, FontStyle.Bold),
                ForeColor = UITheme.PrimaryBlue,
                Padding = new Padding(0, 6, 0, 0)
            };
            pnlLeftCard.Controls.Add(lblConsoleHeader);

            txtConsoleLog = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(52, 211, 153),
                Font = new Font("Consolas", 9F, FontStyle.Regular),
                Text = "Hospital System Ready.\r\nSelect an option to perform hospital operations.\r\n"
            };
            pnlLeftCard.Controls.Add(txtConsoleLog);
            txtConsoleLog.BringToFront();

            mainLayout.Controls.Add(pnlLeftCard, 0, 0);

            // ========================================================
            // RIGHT PANEL: LIVE MONITORS & PATIENT INFORMATION (CASE 6)
            // ========================================================
            var pnlRightCard = UITheme.CreateCardPanel();
            pnlRightCard.Dock = DockStyle.Fill;
            pnlRightCard.Padding = new Padding(14);

            // 1. Top: Rooms 101 - 110 Status Board
            var pnlRoomMonitorBox = new Panel
            {
                Dock = DockStyle.Top,
                Height = 92,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8)
            };

            var lblRoomMonitorTitle = new Label
            {
                Text = "--- Current Inpatient Rooms Status (Rooms 101 - 110) ---",
                Font = UITheme.BodyBold,
                ForeColor = UITheme.NavyDark,
                Dock = DockStyle.Top,
                Height = 20
            };
            pnlRoomMonitorBox.Controls.Add(lblRoomMonitorTitle);

            pnlRoomsVisual = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = false,
                Padding = new Padding(2)
            };
            pnlRoomMonitorBox.Controls.Add(pnlRoomsVisual);
            pnlRightCard.Controls.Add(pnlRoomMonitorBox);

            // 2. Middle: Doctor Specialty Availability Status
            var pnlDoctorBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(0, 6, 0, 4)
            };

            var lblDocBarTitle = new Label
            {
                Text = "Specialists:",
                Location = new Point(0, 8),
                AutoSize = true,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.TextDark
            };
            pnlDoctorBar.Controls.Add(lblDocBarTitle);

            lblHeartSpecStatus = CreateSpecBadge("Heart", 75, pnlDoctorBar);
            lblLungSpecStatus = CreateSpecBadge("Lung", 175, pnlDoctorBar);
            lblCancerSpecStatus = CreateSpecBadge("Cancer", 270, pnlDoctorBar);
            lblGeneralSpecStatus = CreateSpecBadge("General", 370, pnlDoctorBar);

            var btnReloadRoster = new LinkLabel
            {
                Text = "🔄 Sync Doctors",
                Location = new Point(480, 8),
                AutoSize = true,
                Font = UITheme.SmallFont
            };
            btnReloadRoster.LinkClicked += (s, e) =>
            {
                DoctorDataAccess.CleanDummyDoctorsAndSyncRoster();
                RefreshMonitors();
                LogToConsole("Doctor roster synchronized with Doldam specialists.");
            };
            pnlDoctorBar.Controls.Add(btnReloadRoster);

            pnlRightCard.Controls.Add(pnlDoctorBar);

            // 3. Search & Filters Bar
            var pnlSearch = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(0, 6, 0, 6)
            };

            var lblSearch = new Label { Text = "Search:", Location = new Point(0, 10), AutoSize = true, Font = UITheme.BodyBold };
            txtSearch = new TextBox { Location = new Point(56, 8), Width = 170, Font = UITheme.BodyFont };
            txtSearch.TextChanged += (s, e) => PerformSearch();

            var lblStatus = new Label { Text = "Status:", Location = new Point(240, 10), AutoSize = true, Font = UITheme.BodyBold };
            cmbStatusFilter = new ComboBox
            {
                Location = new Point(292, 8),
                Width = 110,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Active", "Discharged" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => PerformSearch();

            lblTotalCount = new Label
            {
                Text = "Total Patient Count: 0",
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue
            };

            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblStatus);
            pnlSearch.Controls.Add(cmbStatusFilter);
            pnlSearch.Controls.Add(lblTotalCount);
            pnlRightCard.Controls.Add(pnlSearch);

            // 4. Case 6: Patient Information DataGridView
            dgvPatients = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleDataGridView(dgvPatients);
            dgvPatients.CellClick += DgvPatients_CellClick;
            pnlRightCard.Controls.Add(dgvPatients);
            dgvPatients.BringToFront();

            mainLayout.Controls.Add(pnlRightCard, 1, 0);
            Controls.Add(mainLayout);

            // Start in Tab 1 (Register)
            SwitchTab(1);
        }

        private Button CreateTabButton(string text, int width)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = UITheme.TextDark,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(2)
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            return btn;
        }

        private Label CreateSpecBadge(string name, int x, Panel parent)
        {
            var lbl = new Label
            {
                Text = $"{name}: Checking",
                Location = new Point(x, 6),
                AutoSize = true,
                Font = UITheme.SmallFont,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(4, 2, 4, 2),
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(lbl);
            return lbl;
        }

        // ========================================================
        // TAB 1: REGISTER PATIENT (CASE 1)
        // ========================================================
        private void BuildRegisterPanel()
        {
            pnlRegister = new Panel { Dock = DockStyle.Fill, Visible = false };

            var lblHeader = new Label
            {
                Text = "Option 1 -> : Register Patient",
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue,
                Location = new Point(8, 8),
                AutoSize = true
            };
            pnlRegister.Controls.Add(lblHeader);

            int y = 38;
            int labelX = 8;
            int inputX = 130;
            int inputW = 250;

            // Patient ID
            var lblId = new Label { Text = "Patient ID:", Location = new Point(labelX, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtRegId = new TextBox { Location = new Point(inputX, y), Width = inputW, Font = UITheme.BodyFont, PlaceholderText = "(Leave empty for auto, or type e.g. 1)" };
            pnlRegister.Controls.Add(lblId);
            pnlRegister.Controls.Add(txtRegId);
            y += 36;

            // Patient Name
            var lblName = new Label { Text = "Patient Name *:", Location = new Point(labelX, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtRegName = new TextBox { Location = new Point(inputX, y), Width = inputW, Font = UITheme.BodyFont };
            pnlRegister.Controls.Add(lblName);
            pnlRegister.Controls.Add(txtRegName);
            y += 36;

            // Age
            var lblAge = new Label { Text = "Patient Age *:", Location = new Point(labelX, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            numRegAge = new NumericUpDown { Location = new Point(inputX, y), Width = inputW, Minimum = 0, Maximum = 130, Value = 30, Font = UITheme.BodyFont };
            pnlRegister.Controls.Add(lblAge);
            pnlRegister.Controls.Add(numRegAge);
            y += 36;

            // Disease
            var lblDis = new Label { Text = "Patient Disease *:", Location = new Point(labelX, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            txtRegDisease = new TextBox { Location = new Point(inputX, y), Width = inputW, Font = UITheme.BodyFont };
            pnlRegister.Controls.Add(lblDis);
            pnlRegister.Controls.Add(txtRegDisease);
            y += 44;

            var btnSubmit = UITheme.CreatePrimaryButton("1 -> Register Patient", inputW, 36);
            btnSubmit.Location = new Point(inputX, y);
            btnSubmit.Click += (s, e) => ExecuteRegister();
            pnlRegister.Controls.Add(btnSubmit);

            var btnClear = UITheme.CreateSecondaryButton("Clear", 80, 36);
            btnClear.Location = new Point(inputX + inputW + 6, y);
            btnClear.Click += (s, e) => ClearRegisterInputs();
            pnlRegister.Controls.Add(btnClear);

            pnlActionContent.Controls.Add(pnlRegister);
        }

        // ========================================================
        // TAB 2: ASSIGN DOCTOR (CASE 2)
        // ========================================================
        private void BuildAssignDoctorPanel()
        {
            pnlAssign = new Panel { Dock = DockStyle.Fill, Visible = false };

            var lblHeader = new Label
            {
                Text = "Option 2 -> : Assign Doctor (Heart/Lung/Cancer/General)",
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue,
                Location = new Point(8, 8),
                AutoSize = true
            };
            pnlAssign.Controls.Add(lblHeader);

            int y = 36;
            var lblPat = new Label { Text = "Select Patient *:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbAssignPatient = new ComboBox
            {
                Location = new Point(130, y),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbAssignPatient.SelectedIndexChanged += (s, e) =>
            {
                if (cmbAssignPatient.SelectedItem is Patient p)
                    txtAssignPatientId.Text = p.PatientID.ToString();
            };
            pnlAssign.Controls.Add(lblPat);
            pnlAssign.Controls.Add(cmbAssignPatient);
            y += 32;

            var lblIdDirect = new Label { Text = "Or Enter ID:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.SmallFont, ForeColor = UITheme.TextMuted };
            txtAssignPatientId = new TextBox { Location = new Point(130, y), Width = 100, Font = UITheme.SmallFont };
            pnlAssign.Controls.Add(lblIdDirect);
            pnlAssign.Controls.Add(txtAssignPatientId);
            y += 32;

            // Specialization
            var lblSpec = new Label { Text = "Specialization *:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbAssignSpec = new ComboBox
            {
                Location = new Point(130, y),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbAssignSpec.Items.AddRange(new object[] { "Heart", "Lung", "Cancer", "General" });
            cmbAssignSpec.SelectedIndex = 0;
            cmbAssignSpec.SelectedIndexChanged += (s, e) => UpdateDoctorPreviewInAssignPanel();
            pnlAssign.Controls.Add(lblSpec);
            pnlAssign.Controls.Add(cmbAssignSpec);
            y += 38;

            // Doctor preview card
            var pnlPreview = new Panel
            {
                Location = new Point(8, y),
                Size = new Size(385, 78),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            picAssignDoc = new PictureBox
            {
                Location = new Point(6, 6),
                Size = new Size(54, 64),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlPreview.Controls.Add(picAssignDoc);

            lblAssignDocName = new Label
            {
                Text = "Specialist: Checking...",
                Location = new Point(68, 8),
                Size = new Size(305, 20),
                Font = UITheme.BodyBold,
                ForeColor = UITheme.NavyDark
            };
            pnlPreview.Controls.Add(lblAssignDocName);

            lblAssignDocDetails = new Label
            {
                Text = "Doldam Hospital Specialist",
                Location = new Point(68, 30),
                Size = new Size(305, 38),
                Font = UITheme.SmallFont,
                ForeColor = UITheme.TextMuted
            };
            pnlPreview.Controls.Add(lblAssignDocDetails);

            pnlAssign.Controls.Add(pnlPreview);
            y += 86;

            var btnSubmit = UITheme.CreatePrimaryButton("2 -> Assign Doctor to Patient", 250, 36);
            btnSubmit.Location = new Point(130, y);
            btnSubmit.Click += (s, e) => ExecuteAssignDoctor();
            pnlAssign.Controls.Add(btnSubmit);

            pnlActionContent.Controls.Add(pnlAssign);
        }

        // ========================================================
        // TAB 3: CHECK-IN PATIENT TO ROOM (CASE 3: 101 - 110)
        // ========================================================
        private void BuildRoomCheckInPanel()
        {
            pnlRoom = new Panel { Dock = DockStyle.Fill, Visible = false };

            var lblHeader = new Label
            {
                Text = "Option 3 -> : Check-In Patient to Room (Rooms 101-110)",
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue,
                Location = new Point(8, 8),
                AutoSize = true
            };
            pnlRoom.Controls.Add(lblHeader);

            int y = 38;
            var lblPat = new Label { Text = "Select Patient *:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbRoomPatient = new ComboBox
            {
                Location = new Point(130, y),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbRoomPatient.SelectedIndexChanged += (s, e) =>
            {
                if (cmbRoomPatient.SelectedItem is Patient p)
                    txtRoomPatientId.Text = p.PatientID.ToString();
            };
            pnlRoom.Controls.Add(lblPat);
            pnlRoom.Controls.Add(cmbRoomPatient);
            y += 34;

            var lblIdDirect = new Label { Text = "Or Enter ID:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.SmallFont, ForeColor = UITheme.TextMuted };
            txtRoomPatientId = new TextBox { Location = new Point(130, y), Width = 100, Font = UITheme.SmallFont };
            pnlRoom.Controls.Add(lblIdDirect);
            pnlRoom.Controls.Add(txtRoomPatientId);
            y += 34;

            // Room number
            var lblRoom = new Label { Text = "Room Number *:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbRoomNumber = new ComboBox
            {
                Location = new Point(130, y),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            for (int r = 101; r <= 110; r++) cmbRoomNumber.Items.Add(r.ToString());
            cmbRoomNumber.SelectedIndex = 0;
            pnlRoom.Controls.Add(lblRoom);
            pnlRoom.Controls.Add(cmbRoomNumber);
            y += 42;

            lblRoomFeedback = new Label
            {
                Text = "Tip: You can also click any room card on the top right to select it.",
                Location = new Point(8, y),
                Size = new Size(385, 36),
                Font = UITheme.SmallFont,
                ForeColor = UITheme.TextMuted
            };
            pnlRoom.Controls.Add(lblRoomFeedback);
            y += 46;

            var btnSubmit = UITheme.CreatePrimaryButton("3 -> Check-In Patient to Room", 250, 36);
            btnSubmit.Location = new Point(130, y);
            btnSubmit.Click += (s, e) => ExecuteCheckInRoom();
            pnlRoom.Controls.Add(btnSubmit);

            pnlActionContent.Controls.Add(pnlRoom);
        }

        // ========================================================
        // TAB 4: BILL FOR PATIENT (CASE 4: $175 ITEMIZATION)
        // ========================================================
        private void BuildBillPanel()
        {
            pnlBill = new Panel { Dock = DockStyle.Fill, Visible = false };

            var lblHeader = new Label
            {
                Text = "Option 4 -> : Bill for Patient ($175 Standard Itemization)",
                Font = UITheme.BodyBold,
                ForeColor = UITheme.PrimaryBlue,
                Location = new Point(8, 8),
                AutoSize = true
            };
            pnlBill.Controls.Add(lblHeader);

            int y = 38;
            var lblPat = new Label { Text = "Select Patient *:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbBillPatient = new ComboBox
            {
                Location = new Point(130, y),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbBillPatient.SelectedIndexChanged += (s, e) =>
            {
                if (cmbBillPatient.SelectedItem is Patient p)
                    txtBillPatientId.Text = p.PatientID.ToString();
            };
            pnlBill.Controls.Add(lblPat);
            pnlBill.Controls.Add(cmbBillPatient);
            y += 34;

            var lblIdDirect = new Label { Text = "Or Enter ID:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.SmallFont, ForeColor = UITheme.TextMuted };
            txtBillPatientId = new TextBox { Location = new Point(130, y), Width = 100, Font = UITheme.SmallFont };
            pnlBill.Controls.Add(lblIdDirect);
            pnlBill.Controls.Add(txtBillPatientId);
            y += 36;

            // Invoice Breakdown Card
            var pnlBreakdown = new Panel
            {
                Location = new Point(8, y),
                Size = new Size(385, 95),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            lblBillBreakdown = new Label
            {
                Text = "Standard Inpatient Billing Breakdown:\n" +
                       "• Room Cost:  $100.00\n" +
                       "• Medicine:    $50.00\n" +
                       "• Test:        $25.00\n" +
                       "---------------------------\n" +
                       "Total Invoice: $175.00",
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 8.5F, FontStyle.Bold),
                ForeColor = UITheme.NavyDark
            };
            pnlBreakdown.Controls.Add(lblBillBreakdown);
            pnlBill.Controls.Add(pnlBreakdown);
            y += 105;

            var btnSubmit = UITheme.CreateSuccessButton("4 -> Generate Patient Bill ($175)", 250, 36);
            btnSubmit.Location = new Point(130, y);
            btnSubmit.Click += (s, e) => ExecuteBillPatient();
            pnlBill.Controls.Add(btnSubmit);

            pnlActionContent.Controls.Add(pnlBill);
        }

        // ========================================================
        // TAB 5: DISCHARGE PATIENT (CASE 5: 3 STEPS)
        // ========================================================
        private void BuildDischargePanel()
        {
            pnlDischarge = new Panel { Dock = DockStyle.Fill, Visible = false };

            var lblHeader = new Label
            {
                Text = "Option 5 -> : Discharge Patient",
                Font = UITheme.BodyBold,
                ForeColor = UITheme.DangerRed,
                Location = new Point(8, 8),
                AutoSize = true
            };
            pnlDischarge.Controls.Add(lblHeader);

            int y = 38;
            var lblPat = new Label { Text = "Select Patient *:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.BodyBold };
            cmbDischargePatient = new ComboBox
            {
                Location = new Point(130, y),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.BodyFont
            };
            cmbDischargePatient.SelectedIndexChanged += (s, e) =>
            {
                if (cmbDischargePatient.SelectedItem is Patient p)
                {
                    txtDischargePatientId.Text = p.PatientID.ToString();
                    lblDischargeInfo.Text = $"Selected: #{p.PatientID} {p.FullName}\n" +
                                            $"Doctor: {p.DoctorDisplay}\n" +
                                            $"Room: {p.RoomDisplay}";
                }
            };
            pnlDischarge.Controls.Add(lblPat);
            pnlDischarge.Controls.Add(cmbDischargePatient);
            y += 34;

            var lblIdDirect = new Label { Text = "Or Enter ID:", Location = new Point(8, y + 3), AutoSize = true, Font = UITheme.SmallFont, ForeColor = UITheme.TextMuted };
            txtDischargePatientId = new TextBox { Location = new Point(130, y), Width = 100, Font = UITheme.SmallFont };
            pnlDischarge.Controls.Add(lblIdDirect);
            pnlDischarge.Controls.Add(txtDischargePatientId);
            y += 36;

            var pnlInfoCard = new Panel
            {
                Location = new Point(8, y),
                Size = new Size(385, 85),
                BackColor = Color.FromArgb(254, 242, 242),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8)
            };

            lblDischargeInfo = new Label
            {
                Text = "Discharge Process (3 automatic steps):\n" +
                       "1. Release assigned doctor -> Available\n" +
                       "2. Release assigned room (101-110) -> Available\n" +
                       "3. Mark patient status -> Discharged",
                Dock = DockStyle.Fill,
                Font = UITheme.SmallFont,
                ForeColor = UITheme.DangerRed
            };
            pnlInfoCard.Controls.Add(lblDischargeInfo);
            pnlDischarge.Controls.Add(pnlInfoCard);
            y += 95;

            var btnSubmit = UITheme.CreateDangerButton("5 -> Discharge Patient", 250, 36);
            btnSubmit.Location = new Point(130, y);
            btnSubmit.Click += (s, e) => ExecuteDischargePatient();
            pnlDischarge.Controls.Add(btnSubmit);

            pnlActionContent.Controls.Add(pnlDischarge);
        }

        // ========================================================
        // TAB SWITCHER
        // ========================================================
        private void SwitchTab(int tabIndex)
        {
            pnlRegister.Visible = (tabIndex == 1);
            pnlAssign.Visible = (tabIndex == 2);
            pnlRoom.Visible = (tabIndex == 3);
            pnlBill.Visible = (tabIndex == 4);
            pnlDischarge.Visible = (tabIndex == 5);

            ResetTabButtonStyles();

            switch (tabIndex)
            {
                case 1:
                    SetActiveTabButton(btnTabRegister);
                    txtRegName.Focus();
                    break;
                case 2:
                    SetActiveTabButton(btnTabAssign);
                    UpdateDoctorPreviewInAssignPanel();
                    break;
                case 3:
                    SetActiveTabButton(btnTabRoom);
                    break;
                case 4:
                    SetActiveTabButton(btnTabBill);
                    break;
                case 5:
                    SetActiveTabButton(btnTabDischarge);
                    break;
            }
        }

        private void ResetTabButtonStyles()
        {
            foreach (var btn in new[] { btnTabRegister, btnTabAssign, btnTabRoom, btnTabBill, btnTabDischarge })
            {
                btn.BackColor = Color.FromArgb(241, 245, 249);
                btn.ForeColor = UITheme.TextDark;
            }
        }

        private void SetActiveTabButton(Button btn)
        {
            _currentActiveTab = btn;
            btn.BackColor = UITheme.PrimaryBlue;
            btn.ForeColor = Color.White;
        }

        // ========================================================
        // LOGIC EXECUTION: CASE 1 (REGISTER PATIENT)
        // ========================================================
        private void ExecuteRegister()
        {
            int? customId = null;
            if (int.TryParse(txtRegId.Text.Trim(), out int parsedId) && parsedId > 0)
            {
                customId = parsedId;
            }

            string name = txtRegName.Text.Trim();
            int age = (int)numRegAge.Value;
            string disease = txtRegDisease.Text.Trim();

            if (_patientDA.RegisterPatient(customId, name, age, disease, out int finalId, out string error))
            {
                LogToConsole($"[Option 1] Patient registered successfully!");
                LogToConsole($"  -> Patient ID: {finalId}");
                LogToConsole($"  -> Name: {name}");
                LogToConsole($"  -> Age: {age}");
                LogToConsole($"  -> Disease: {disease}");

                MessageBox.Show($"Patient '{name}' registered successfully with Patient ID #{finalId}!",
                    "Patient Registered", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearRegisterInputs();
                LoadPatients();
            }
            else
            {
                LogToConsole($"[Option 1 ERROR] {error}");
                MessageBox.Show(error, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearRegisterInputs()
        {
            txtRegId.Clear();
            txtRegName.Clear();
            numRegAge.Value = 30;
            txtRegDisease.Clear();
            txtRegName.Focus();
        }

        // ========================================================
        // LOGIC EXECUTION: CASE 2 (ASSIGN DOCTOR)
        // ========================================================
        private void ExecuteAssignDoctor()
        {
            int pid = ResolveSelectedPatientId(txtAssignPatientId.Text, cmbAssignPatient);
            if (pid <= 0)
            {
                MessageBox.Show("Please enter or select a valid Patient ID.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string spec = cmbAssignSpec.SelectedItem?.ToString() ?? "General";

            if (_patientDA.AssignDoctor(pid, spec, out string docName, out _, out string message))
            {
                LogToConsole($"[Option 2] Patient exists in the system");
                LogToConsole($"  -> Dr. Specialization: {spec}");
                LogToConsole($"  -> {message} ({docName})");

                MessageBox.Show(message, "Doctor Assignment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPatients();
                RefreshMonitors();
            }
            else
            {
                LogToConsole($"[Option 2 ERROR] {message}");
                MessageBox.Show(message, "Doctor Assignment Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateDoctorPreviewInAssignPanel()
        {
            try
            {
                string spec = cmbAssignSpec.SelectedItem?.ToString() ?? "General";
                string queryDoc = DatabaseHelper.IsPostgreSql
                    ? "SELECT FullName, Specialization, RoomNumber, Season, PhotoPath FROM Doctors WHERE LOWER(Specialization) = @Spec AND IsAvailable = TRUE AND IsActive = TRUE ORDER BY DoctorID ASC LIMIT 1"
                    : "SELECT TOP 1 FullName, Specialization, RoomNumber, Season, PhotoPath FROM Doctors WHERE LOWER(Specialization) = @Spec AND IsAvailable = 1 AND IsActive = 1 ORDER BY DoctorID ASC";

                DataTable dt = DatabaseHelper.ExecuteQuery(
                    queryDoc,
                    new[] { new Microsoft.Data.SqlClient.SqlParameter("@Spec", spec.ToLowerInvariant()) });

                if (dt.Rows.Count > 0)
                {
                    string name = dt.Rows[0]["FullName"].ToString() ?? "";
                    string season = dt.Rows[0]["Season"].ToString() ?? "Seasons 1-3";
                    string room = dt.Rows[0]["RoomNumber"]?.ToString() ?? "Clinic";
                    string photo = dt.Rows[0]["PhotoPath"]?.ToString() ?? "";

                    lblAssignDocName.Text = $"Available: {name}";
                    lblAssignDocDetails.Text = $"{spec} Specialist • {season}\nOffice: {room}";

                    string? resolved = DoctorDataAccess.ResolvePhotoPath(photo);
                    if (!string.IsNullOrEmpty(resolved) && File.Exists(resolved))
                    {
                        using (var stream = new MemoryStream(File.ReadAllBytes(resolved)))
                        {
                            if (picAssignDoc.Image != null)
                            {
                                var old = picAssignDoc.Image;
                                picAssignDoc.Image = null;
                                old.Dispose();
                            }
                            picAssignDoc.Image = Image.FromStream(stream);
                        }
                    }
                    else
                    {
                        picAssignDoc.Image = null;
                    }
                }
                else
                {
                    lblAssignDocName.Text = $"No {spec} specialist available";
                    lblAssignDocDetails.Text = "All doctors of this specialty are currently assigned.";
                    picAssignDoc.Image = null;
                }
            }
            catch
            {
                picAssignDoc.Image = null;
            }
        }

        // ========================================================
        // LOGIC EXECUTION: CASE 3 (CHECK-IN ROOM 101 - 110)
        // ========================================================
        private void ExecuteCheckInRoom()
        {
            int pid = ResolveSelectedPatientId(txtRoomPatientId.Text, cmbRoomPatient);
            if (pid <= 0)
            {
                MessageBox.Show("Please enter or select a valid Patient ID.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(cmbRoomNumber.SelectedItem?.ToString(), out int rNum))
            {
                MessageBox.Show("Invalid room number! Please enter a room number between 101-110.", "Invalid Room", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_patientDA.CheckInRoom(pid, rNum, out string message))
            {
                LogToConsole($"[Option 3] Patient exists in the system");
                LogToConsole($"  -> {message}");

                MessageBox.Show(message, "Room Check-In", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPatients();
                RefreshMonitors();
            }
            else
            {
                LogToConsole($"[Option 3 ERROR] {message}");
                MessageBox.Show(message, "Room Check-In Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ========================================================
        // LOGIC EXECUTION: CASE 4 (BILL FOR PATIENT: $175)
        // ========================================================
        private void ExecuteBillPatient()
        {
            int pid = ResolveSelectedPatientId(txtBillPatientId.Text, cmbBillPatient);
            if (pid <= 0)
            {
                MessageBox.Show("Please enter or select a valid Patient ID.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_patientDA.CalculateBill(pid, out double totalBill, out string invoice, out string error))
            {
                LogToConsole($"[Option 4] {invoice.Replace("\n", "\r\n  -> ")}");

                MessageBox.Show(invoice, "Patient Bill", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPatients();
            }
            else
            {
                LogToConsole($"[Option 4 ERROR] {error}");
                MessageBox.Show(error, "Billing Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ========================================================
        // LOGIC EXECUTION: CASE 5 (DISCHARGE PATIENT)
        // ========================================================
        private void ExecuteDischargePatient()
        {
            int pid = ResolveSelectedPatientId(txtDischargePatientId.Text, cmbDischargePatient);
            if (pid <= 0)
            {
                MessageBox.Show("Please enter or select a valid Patient ID.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to discharge Patient #{pid}?\n\nThis will:\n1. Free the assigned doctor\n2. Free room 101-110\n3. Mark patient as Discharged",
                "Confirm Discharge", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            if (_patientDA.DischargePatient(pid, out List<string> steps, out string message))
            {
                LogToConsole($"[Option 5] Patient discharge completed:");
                foreach (string s in steps)
                {
                    LogToConsole($"  -> {s}");
                }

                MessageBox.Show(message, "Patient Discharged", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPatients();
                RefreshMonitors();
            }
            else
            {
                LogToConsole($"[Option 5 ERROR] {message}");
                MessageBox.Show(message, "Discharge Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int ResolveSelectedPatientId(string directIdText, ComboBox cmb)
        {
            if (int.TryParse(directIdText.Trim(), out int directId) && directId > 0)
            {
                return directId;
            }

            if (cmb.SelectedItem is Patient p)
            {
                return p.PatientID;
            }

            return 0;
        }

        // ========================================================
        // CASE 6: PATIENT INFORMATION GRID & MONITORS
        // ========================================================
        public void LoadPatients()
        {
            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster();
                PatientDataAccess.EnsureRoomsSeeded();

                // 1. Refresh active patients for dropdowns
                _activePatients = _patientDA.GetActivePatientsList();

                PopulatePatientDropdown(cmbAssignPatient);
                PopulatePatientDropdown(cmbRoomPatient);
                PopulatePatientDropdown(cmbBillPatient);
                PopulatePatientDropdown(cmbDischargePatient);

                // 2. Load Grid
                DataTable dt = _patientDA.GetAllPatientsInfo();
                dgvPatients.DataSource = dt;
                lblTotalCount.Text = $"Total Patient Count: {dt.Rows.Count}";

                RefreshMonitors();
            }
            catch (Exception ex)
            {
                LogToConsole($"Database Error: {ex.Message}");
            }
        }

        private void PopulatePatientDropdown(ComboBox cmb)
        {
            cmb.DataSource = null;
            cmb.DisplayMember = "DisplayText";
            cmb.ValueMember = "PatientID";
            cmb.DataSource = new List<Patient>(_activePatients);
        }

        private void RefreshMonitors()
        {
            try
            {
                // 1. Rooms 101 - 110 Live Badges
                pnlRoomsVisual.Controls.Clear();
                DataTable dtRooms = _patientDA.GetRoomStatuses();

                foreach (DataRow row in dtRooms.Rows)
                {
                    int rNum = Convert.ToInt32(row["RoomNumber"]);
                    string status = row["Status"].ToString() ?? "Available";
                    bool isAvail = (status == "Available");
                    string patientName = row["PatientName"]?.ToString() ?? "";

                    var pnlBadge = new Panel
                    {
                        Size = new Size(72, 48),
                        BackColor = isAvail ? Color.FromArgb(236, 253, 245) : Color.FromArgb(254, 242, 242),
                        BorderStyle = BorderStyle.FixedSingle,
                        Margin = new Padding(3),
                        Cursor = Cursors.Hand
                    };

                    var lblRoomNum = new Label
                    {
                        Text = $"Room {rNum}",
                        Location = new Point(2, 4),
                        Size = new Size(68, 16),
                        Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                        ForeColor = isAvail ? UITheme.SuccessGreen : UITheme.DangerRed,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    pnlBadge.Controls.Add(lblRoomNum);

                    var lblRoomSt = new Label
                    {
                        Text = isAvail ? "Available" : (patientName.Length > 8 ? patientName.Substring(0, 8) + ".." : patientName),
                        Location = new Point(2, 22),
                        Size = new Size(68, 20),
                        Font = new Font("Segoe UI", 7.25F, FontStyle.Regular),
                        ForeColor = isAvail ? Color.FromArgb(4, 120, 87) : Color.FromArgb(185, 28, 28),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    pnlBadge.Controls.Add(lblRoomSt);

                    // Clicking room automatically switches to Room Check-In
                    int capturedRoom = rNum;
                    pnlBadge.Click += (s, e) => SelectRoomFromMonitor(capturedRoom);
                    lblRoomNum.Click += (s, e) => SelectRoomFromMonitor(capturedRoom);
                    lblRoomSt.Click += (s, e) => SelectRoomFromMonitor(capturedRoom);

                    pnlRoomsVisual.Controls.Add(pnlBadge);
                }

                // 2. Doctor Specialty Availability
                var docAvail = _patientDA.GetDoctorSpecialtyAvailability();
                UpdateSpecBadge(lblHeartSpecStatus, "Heart", docAvail.GetValueOrDefault("heart"));
                UpdateSpecBadge(lblLungSpecStatus, "Lung", docAvail.GetValueOrDefault("lung"));
                UpdateSpecBadge(lblCancerSpecStatus, "Cancer", docAvail.GetValueOrDefault("cancer"));
                UpdateSpecBadge(lblGeneralSpecStatus, "General", docAvail.GetValueOrDefault("general"));
            }
            catch { }
        }

        private void UpdateSpecBadge(Label lbl, string name, bool isAvail)
        {
            lbl.Text = isAvail ? $"{name}: Available" : $"{name}: Busy";
            lbl.BackColor = isAvail ? Color.FromArgb(236, 253, 245) : Color.FromArgb(254, 242, 242);
            lbl.ForeColor = isAvail ? UITheme.SuccessGreen : UITheme.DangerRed;
        }

        private void SelectRoomFromMonitor(int roomNumber)
        {
            SwitchTab(3);
            string rStr = roomNumber.ToString();
            if (cmbRoomNumber.Items.Contains(rStr))
            {
                cmbRoomNumber.SelectedItem = rStr;
            }
            lblRoomFeedback.Text = $"Room {roomNumber} selected from monitor.";
        }

        private void PerformSearch()
        {
            try
            {
                string kw = txtSearch.Text.Trim();
                string status = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
                DataTable dt = _patientDA.SearchPatients(kw, status);
                dgvPatients.DataSource = dt;
                lblTotalCount.Text = $"Found: {dt.Rows.Count} patients";
            }
            catch (Exception ex)
            {
                LogToConsole($"Search error: {ex.Message}");
            }
        }

        private void DgvPatients_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvPatients.Rows.Count)
            {
                DataGridViewRow row = dgvPatients.Rows[e.RowIndex];
                string pid = row.Cells["PatientID"].Value?.ToString() ?? "";
                string name = row.Cells["FullName"].Value?.ToString() ?? "";
                string age = row.Cells["Age"].Value?.ToString() ?? "";
                string dis = row.Cells["Disease"].Value?.ToString() ?? "";
                string status = row.Cells["Status"].Value?.ToString() ?? "Active";

                // Auto-fill across current tab inputs
                txtAssignPatientId.Text = pid;
                txtRoomPatientId.Text = pid;
                txtBillPatientId.Text = pid;
                txtDischargePatientId.Text = pid;

                SelectPatientInCombo(cmbAssignPatient, pid);
                SelectPatientInCombo(cmbRoomPatient, pid);
                SelectPatientInCombo(cmbBillPatient, pid);
                SelectPatientInCombo(cmbDischargePatient, pid);

                LogToConsole($"[Selected Patient #{pid}] {name} (Age: {age}, {dis}) - Status: {status}");
            }
        }

        private void SelectPatientInCombo(ComboBox cmb, string pid)
        {
            if (int.TryParse(pid, out int id))
            {
                for (int i = 0; i < cmb.Items.Count; i++)
                {
                    if (cmb.Items[i] is Patient p && p.PatientID == id)
                    {
                        cmb.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void LogToConsole(string text)
        {
            txtConsoleLog.AppendText(text + "\r\n");
            txtConsoleLog.SelectionStart = txtConsoleLog.Text.Length;
            txtConsoleLog.ScrollToCaret();
        }
    }
}
