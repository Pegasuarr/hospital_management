using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace DoldamHospital;

public abstract class BasePage : UserControl
{
    protected BasePage()
    {
        BackColor = UI.ContentBg;
    }

    public abstract void LoadData();
}

// ============================================================================
// 1. HOME PAGE
// ============================================================================
public sealed class HomePage : BasePage
{
    private readonly Label _lblPatients;
    private readonly Label _lblDoctors;
    private readonly Label _lblFreeRooms;
    private readonly Label _lblTotalBilled;
    private readonly Label _lblTotalPaid;

    public HomePage()
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 48 };
        var title = UI.MakeTitle("Dashboard Overview");
        title.Location = new Point(0, 6);

        var btnRefresh = UI.MakeSecondaryButton("Refresh", 100, 34);
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(topBar.Width - 104, 4);
        btnRefresh.Click += (_, _) => LoadData();

        topBar.Controls.Add(title);
        topBar.Controls.Add(btnRefresh);

        var cards = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 270,
            WrapContents = true,
            Padding = new Padding(0, 12, 0, 0)
        };

        cards.Controls.Add(UI.MakeKpiCard("Total Patients", out _lblPatients, UI.Primary));
        cards.Controls.Add(UI.MakeKpiCard("Total Doctors", out _lblDoctors, ColorTranslator.FromHtml("#0284C7")));
        cards.Controls.Add(UI.MakeKpiCard("Free Rooms", out _lblFreeRooms, ColorTranslator.FromHtml("#0D9488")));
        cards.Controls.Add(UI.MakeKpiCard("Total Billed", out _lblTotalBilled, ColorTranslator.FromHtml("#D97706")));
        cards.Controls.Add(UI.MakeKpiCard("Total Paid", out _lblTotalPaid, ColorTranslator.FromHtml("#16A34A")));

        var infoBox = UI.MakeGroupBox("Welcome to Doldam Hospital Management System");
        infoBox.Dock = DockStyle.Top;
        infoBox.Height = 120;

        var lblInfo = new Label
        {
            Text = "Use the left navigation bar to manage Rooms, Doctors, Patient Admissions, Billing, Payments, and Admin Reports.\n" +
                   "All dashboard counters above update live from PostgreSQL.",
            Font = UI.FontRegular,
            ForeColor = UI.TextMuted,
            Dock = DockStyle.Fill,
            Padding = new Padding(4, 8, 4, 4)
        };
        infoBox.Controls.Add(lblInfo);

        Controls.Add(infoBox);
        Controls.Add(cards);
        Controls.Add(topBar);
    }

    public override void LoadData()
    {
        try
        {
            var patients = Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM patients") ?? 0);
            var doctors = Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM doctors") ?? 0);
            var freeRooms = Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM rooms WHERE is_available = TRUE") ?? 0);
            var totalBilled = Convert.ToDecimal(Db.Scalar("SELECT COALESCE(SUM(amount), 0) FROM bills") ?? 0m);
            var totalPaid = Convert.ToDecimal(Db.Scalar("SELECT COALESCE(SUM(amount), 0) FROM payments") ?? 0m);

            _lblPatients.Text = patients.ToString("N0");
            _lblDoctors.Text = doctors.ToString("N0");
            _lblFreeRooms.Text = freeRooms.ToString("N0");
            _lblTotalBilled.Text = totalBilled.ToString("C2", CultureInfo.CurrentCulture);
            _lblTotalPaid.Text = totalPaid.ToString("C2", CultureInfo.CurrentCulture);
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load dashboard counts.", ex);
        }
    }
}

// ============================================================================
// 2. ADD ROOM PAGE
// ============================================================================
public sealed class AddRoomPage : BasePage
{
    private readonly TextBox _txtRoomNo;
    private readonly ComboBox _cboType;
    private readonly TextBox _txtPrice;
    private readonly DataGridView _grid;

    public AddRoomPage()
    {
        var title = UI.MakeTitle("Manage Rooms");
        title.Dock = DockStyle.Top;

        var formBox = UI.MakeGroupBox("Add New Room");
        formBox.Dock = DockStyle.Top;
        formBox.Height = 110;

        var lblNo = UI.MakeLabel("Room No:", true);
        lblNo.Location = new Point(16, 32);
        _txtRoomNo = UI.MakeTextBox(160);
        _txtRoomNo.Location = new Point(16, 58);

        var lblType = UI.MakeLabel("Room Type:", true);
        lblType.Location = new Point(196, 32);
        _cboType = UI.MakeComboBox(180);
        _cboType.Location = new Point(196, 58);
        _cboType.Items.AddRange(["General", "Semi-Private", "Private", "ICU", "Deluxe"]);
        _cboType.SelectedIndex = 0;

        var lblPrice = UI.MakeLabel("Price / Day:", true);
        lblPrice.Location = new Point(396, 32);
        _txtPrice = UI.MakeTextBox(150);
        _txtPrice.Location = new Point(396, 58);

        var btnSave = UI.MakeButton("Add Room", UI.Primary, 120, 34);
        btnSave.Location = new Point(568, 53);
        btnSave.Click += OnSaveClick;

        var btnClear = UI.MakeSecondaryButton("Clear", 95, 34);
        btnClear.Location = new Point(698, 53);
        btnClear.Click += (_, _) => ClearForm();

        formBox.Controls.AddRange([lblNo, _txtRoomNo, lblType, _cboType, lblPrice, _txtPrice, btnSave, btnClear]);

        var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
        _grid = UI.MakeGrid();
        gridPanel.Controls.Add(_grid);

        Controls.Add(gridPanel);
        Controls.Add(formBox);
        Controls.Add(title);
    }

    public override void LoadData()
    {
        try
        {
            _grid.DataSource = Db.Query(
                @"SELECT id AS ""ID"",
                         room_no AS ""Room No"",
                         room_type AS ""Type"",
                         price AS ""Price / Day"",
                         CASE WHEN is_available THEN 'Available' ELSE 'Occupied' END AS ""Status""
                  FROM rooms
                  ORDER BY room_no");
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load rooms.", ex);
        }
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        var roomNo = _txtRoomNo.Text.Trim();
        var roomType = _cboType.SelectedItem?.ToString() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(roomNo))
        {
            UI.ShowWarning("Room No is required.");
            _txtRoomNo.Focus();
            return;
        }
        if (!decimal.TryParse(_txtPrice.Text.Trim(), out var price) || price < 0)
        {
            UI.ShowWarning("Please enter a valid non-negative Price / Day.");
            _txtPrice.Focus();
            return;
        }

        try
        {
            Db.Exec(
                "INSERT INTO rooms (room_no, room_type, price, is_available) VALUES (@no, @type, @price, TRUE)",
                ("no", roomNo),
                ("type", roomType),
                ("price", price));

            UI.ShowInfo($"Room '{roomNo}' added successfully.");
            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Could not add room (Room No may already exist).", ex);
        }
    }

    private void ClearForm()
    {
        _txtRoomNo.Clear();
        _cboType.SelectedIndex = 0;
        _txtPrice.Clear();
        _txtRoomNo.Focus();
    }
}

// ============================================================================
// 3. ADD DOCTOR PAGE
// ============================================================================
public sealed class AddDoctorPage : BasePage
{
    private readonly TextBox _txtName;
    private readonly TextBox _txtSpecialty;
    private readonly TextBox _txtMobile;
    private readonly DataGridView _grid;

    public AddDoctorPage()
    {
        var title = UI.MakeTitle("Manage Doctors");
        title.Dock = DockStyle.Top;

        var formBox = UI.MakeGroupBox("Add New Doctor");
        formBox.Dock = DockStyle.Top;
        formBox.Height = 110;

        var lblName = UI.MakeLabel("Doctor Name:", true);
        lblName.Location = new Point(16, 32);
        _txtName = UI.MakeTextBox(210);
        _txtName.Location = new Point(16, 58);

        var lblSpec = UI.MakeLabel("Specialty:", true);
        lblSpec.Location = new Point(242, 32);
        _txtSpecialty = UI.MakeTextBox(200);
        _txtSpecialty.Location = new Point(242, 58);

        var lblMobile = UI.MakeLabel("Mobile:", true);
        lblMobile.Location = new Point(458, 32);
        _txtMobile = UI.MakeTextBox(160);
        _txtMobile.Location = new Point(458, 58);

        var btnSave = UI.MakeButton("Add Doctor", UI.Primary, 120, 34);
        btnSave.Location = new Point(636, 53);
        btnSave.Click += OnSaveClick;

        var btnClear = UI.MakeSecondaryButton("Clear", 95, 34);
        btnClear.Location = new Point(766, 53);
        btnClear.Click += (_, _) => ClearForm();

        formBox.Controls.AddRange([lblName, _txtName, lblSpec, _txtSpecialty, lblMobile, _txtMobile, btnSave, btnClear]);

        var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
        _grid = UI.MakeGrid();
        gridPanel.Controls.Add(_grid);

        Controls.Add(gridPanel);
        Controls.Add(formBox);
        Controls.Add(title);
    }

    public override void LoadData()
    {
        try
        {
            _grid.DataSource = Db.Query(
                @"SELECT id AS ""ID"",
                         name AS ""Name"",
                         specialty AS ""Specialty"",
                         mobile AS ""Mobile""
                  FROM doctors
                  ORDER BY id DESC");
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load doctors.", ex);
        }
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        var name = _txtName.Text.Trim();
        var specialty = _txtSpecialty.Text.Trim();
        var mobile = _txtMobile.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            UI.ShowWarning("Doctor name is required.");
            _txtName.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(specialty))
        {
            UI.ShowWarning("Specialty is required.");
            _txtSpecialty.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(mobile) || mobile.Length < 7)
        {
            UI.ShowWarning("Please enter a valid mobile number.");
            _txtMobile.Focus();
            return;
        }

        try
        {
            Db.Exec(
                "INSERT INTO doctors (name, specialty, mobile) VALUES (@name, @spec, @mobile)",
                ("name", name),
                ("spec", specialty),
                ("mobile", mobile));

            UI.ShowInfo($"Doctor '{name}' added successfully.");
            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to add doctor.", ex);
        }
    }

    private void ClearForm()
    {
        _txtName.Clear();
        _txtSpecialty.Clear();
        _txtMobile.Clear();
        _txtName.Focus();
    }
}

// ============================================================================
// 4. ADD PATIENT PAGE (3-TAB)
// ============================================================================
public sealed class AddPatientPage : BasePage
{
    private readonly TabControl _tabs;

    // Tab 1: Left group (ADD Patient Form)
    private readonly TextBox _txtName;
    private readonly RadioButton _rbMale;
    private readonly RadioButton _rbFemale;
    private readonly TextBox _txtAge;
    private readonly TextBox _txtMobile;
    private readonly TextBox _txtAddress;
    private readonly TextBox _txtCity;
    private readonly TextBox _txtPincode;

    // Tab 1: Right group (Patient Admit Detail)
    private readonly TextBox _txtReferBy;
    private readonly TextBox _txtDisease;
    private readonly ComboBox _cboDoctor;
    private readonly ComboBox _cboRoom;
    private readonly TextBox _txtEstBill;

    // Tab 2: Patient Reports
    private readonly TextBox _txtSearch;
    private readonly DataGridView _gridReports;

    // Tab 3: Delete Record
    private readonly DataGridView _gridDelete;

    public AddPatientPage()
    {
        var title = UI.MakeTitle("Patient Management");
        title.Dock = DockStyle.Top;

        _tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = UI.FontBold
        };

        // --- TAB 1: ADD Patient Detail ---
        var tabAdd = new TabPage("ADD Patient Detail") { BackColor = UI.ContentBg, Padding = new Padding(12) };

        var split = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 370,
            ColumnCount = 2,
            RowCount = 1
        };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var grpPatient = UI.MakeGroupBox("ADD Patient Form");
        grpPatient.Dock = DockStyle.Fill;
        grpPatient.Margin = new Padding(0, 0, 10, 0);

        _txtName = UI.MakeTextBox(260);
        _rbMale = new RadioButton { Text = "Male", Font = UI.FontRegular, Checked = true, AutoSize = true };
        _rbFemale = new RadioButton { Text = "Female", Font = UI.FontRegular, AutoSize = true };
        _txtAge = UI.MakeTextBox(120);
        _txtMobile = UI.MakeTextBox(200);
        _txtAddress = UI.MakeTextBox(260);
        _txtCity = UI.MakeTextBox(200);
        _txtPincode = UI.MakeTextBox(140);

        var genderPanel = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0) };
        genderPanel.Controls.AddRange([_rbMale, _rbFemale]);

        AddFormRow(grpPatient, "Full Name:", _txtName, 26);
        AddFormRow(grpPatient, "Gender:", genderPanel, 66);
        AddFormRow(grpPatient, "Age:", _txtAge, 106);
        AddFormRow(grpPatient, "Mobile:", _txtMobile, 146);
        AddFormRow(grpPatient, "Address:", _txtAddress, 186);
        AddFormRow(grpPatient, "City:", _txtCity, 226);
        AddFormRow(grpPatient, "Pincode:", _txtPincode, 266);

        var grpAdmit = UI.MakeGroupBox("Patient Admit Detail");
        grpAdmit.Dock = DockStyle.Fill;
        grpAdmit.Margin = new Padding(10, 0, 0, 0);

        _txtReferBy = UI.MakeTextBox(240);
        _txtDisease = UI.MakeTextBox(240);
        _cboDoctor = UI.MakeComboBox(240);
        _cboRoom = UI.MakeComboBox(240);
        _txtEstBill = UI.MakeTextBox(160);

        _cboRoom.SelectedIndexChanged += (_, _) =>
        {
            if (_cboRoom.SelectedItem is ComboItem item)
            {
                _txtEstBill.Text = item.Extra.ToString("0.00", CultureInfo.InvariantCulture);
            }
        };

        AddFormRow(grpAdmit, "Refer By:", _txtReferBy, 26);
        AddFormRow(grpAdmit, "Disease:", _txtDisease, 66);
        AddFormRow(grpAdmit, "Doctor:", _cboDoctor, 106);
        AddFormRow(grpAdmit, "Room (Avail):", _cboRoom, 146);
        AddFormRow(grpAdmit, "Est. Bill:", _txtEstBill, 186);

        split.Controls.Add(grpPatient, 0, 0);
        split.Controls.Add(grpAdmit, 1, 0);

        var actionBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 54,
            Padding = new Padding(0, 12, 0, 0)
        };
        var btnAdmit = UI.MakeButton("Admit Patient", UI.Primary, 150, 38);
        btnAdmit.Click += OnAdmitClick;

        var btnClear = UI.MakeSecondaryButton("Clear Form", 120, 38);
        btnClear.Click += (_, _) => ClearPatientForm();

        actionBar.Controls.AddRange([btnAdmit, btnClear]);

        tabAdd.Controls.Add(actionBar);
        tabAdd.Controls.Add(split);

        // --- TAB 2: Patient Reports ---
        var tabReports = new TabPage("Patient Reports") { BackColor = UI.ContentBg, Padding = new Padding(12) };

        var searchBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(0, 4, 0, 4)
        };
        var lblSearch = UI.MakeLabel("Search (Name / Mobile):", true);
        _txtSearch = UI.MakeTextBox(240);
        var btnSearch = UI.MakeButton("Search", UI.Primary, 100, 32);
        btnSearch.Click += (_, _) => LoadReports(_txtSearch.Text.Trim());
        var btnReset = UI.MakeSecondaryButton("Reset", 90, 32);
        btnReset.Click += (_, _) =>
        {
            _txtSearch.Clear();
            LoadReports();
        };

        searchBar.Controls.AddRange([lblSearch, _txtSearch, btnSearch, btnReset]);

        _gridReports = UI.MakeGrid();
        var reportsGridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        reportsGridWrap.Controls.Add(_gridReports);

        tabReports.Controls.Add(reportsGridWrap);
        tabReports.Controls.Add(searchBar);

        // --- TAB 3: Delete Record ---
        var tabDelete = new TabPage("Delete Record") { BackColor = UI.ContentBg, Padding = new Padding(12) };

        var delBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            Padding = new Padding(0, 4, 0, 4)
        };
        var lblDelHint = UI.MakeLabel("Select a patient row below and click Delete to remove the record and free their room.", false);
        var btnDelete = UI.MakeDangerButton("Delete Selected", 150, 34);
        btnDelete.Click += OnDeleteClick;
        delBar.Controls.AddRange([btnDelete, lblDelHint]);

        _gridDelete = UI.MakeGrid();
        var delGridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        delGridWrap.Controls.Add(_gridDelete);

        tabDelete.Controls.Add(delGridWrap);
        tabDelete.Controls.Add(delBar);

        _tabs.TabPages.AddRange([tabAdd, tabReports, tabDelete]);
        _tabs.SelectedIndexChanged += (_, _) =>
        {
            if (_tabs.SelectedIndex == 1) LoadReports(_txtSearch.Text.Trim());
            else if (_tabs.SelectedIndex == 2) LoadDeleteGrid();
        };

        Controls.Add(_tabs);
        Controls.Add(title);
    }

    private static void AddFormRow(GroupBox group, string labelText, Control input, int top)
    {
        var lbl = UI.MakeLabel(labelText, true);
        lbl.Location = new Point(16, top + 3);
        input.Location = new Point(132, top);
        group.Controls.Add(lbl);
        group.Controls.Add(input);
    }

    public override void LoadData()
    {
        LoadCombos();
        LoadReports(_txtSearch.Text.Trim());
        LoadDeleteGrid();
    }

    private void LoadCombos()
    {
        try
        {
            _cboDoctor.Items.Clear();
            var docs = Db.Query("SELECT id, name, specialty FROM doctors ORDER BY name");
            foreach (DataRow row in docs.Rows)
            {
                _cboDoctor.Items.Add(new ComboItem(
                    Convert.ToInt32(row["id"]),
                    $"{row["name"]} ({row["specialty"]})"));
            }
            if (_cboDoctor.Items.Count > 0) _cboDoctor.SelectedIndex = 0;

            _cboRoom.Items.Clear();
            var rooms = Db.Query("SELECT id, room_no, room_type, price FROM rooms WHERE is_available = TRUE ORDER BY room_no");
            foreach (DataRow row in rooms.Rows)
            {
                var price = Convert.ToDecimal(row["price"]);
                _cboRoom.Items.Add(new ComboItem(
                    Convert.ToInt32(row["id"]),
                    $"{row["room_no"]} - {row["room_type"]} ({price:0.00}/day)",
                    price));
            }
            if (_cboRoom.Items.Count > 0)
            {
                _cboRoom.SelectedIndex = 0;
            }
            else
            {
                _txtEstBill.Clear();
            }
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load doctors or available rooms.", ex);
        }
    }

    private void LoadReports(string filter = "")
    {
        try
        {
            var sql = @"SELECT p.id AS ""ID"",
                               p.name AS ""Name"",
                               p.gender AS ""Gender"",
                               p.age AS ""Age"",
                               p.mobile AS ""Mobile"",
                               p.disease AS ""Disease"",
                               COALESCE(d.name, 'Unassigned') AS ""Doctor"",
                               COALESCE(r.room_no, 'None') AS ""Room"",
                               p.est_bill AS ""Est. Bill"",
                               p.admitted_at AS ""Admitted At""
                        FROM patients p
                        LEFT JOIN doctors d ON p.doctor_id = d.id
                        LEFT JOIN rooms r ON p.room_id = r.id
                        WHERE (@q = '' OR p.name ILIKE @like OR p.mobile ILIKE @like)
                        ORDER BY p.id DESC";

            _gridReports.DataSource = Db.Query(sql, ("q", filter), ("like", $"%{filter}%"));
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load patient reports.", ex);
        }
    }

    private void LoadDeleteGrid()
    {
        try
        {
            _gridDelete.DataSource = Db.Query(
                @"SELECT p.id AS ""ID"",
                         p.name AS ""Name"",
                         p.mobile AS ""Mobile"",
                         p.disease AS ""Disease"",
                         p.room_id AS ""room_id"",
                         COALESCE(r.room_no, 'None') AS ""Room"",
                         p.admitted_at AS ""Admitted At""
                  FROM patients p
                  LEFT JOIN rooms r ON p.room_id = r.id
                  ORDER BY p.id DESC");

            if (_gridDelete.Columns["room_id"] is not null)
            {
                _gridDelete.Columns["room_id"].Visible = false;
            }
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load patient list for deletion.", ex);
        }
    }

    private void OnAdmitClick(object? sender, EventArgs e)
    {
        var name = _txtName.Text.Trim();
        var gender = _rbMale.Checked ? "Male" : "Female";
        var mobile = _txtMobile.Text.Trim();
        var address = _txtAddress.Text.Trim();
        var city = _txtCity.Text.Trim();
        var pincode = _txtPincode.Text.Trim();
        var referBy = _txtReferBy.Text.Trim();
        var disease = _txtDisease.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            UI.ShowWarning("Patient name is required.");
            _txtName.Focus();
            return;
        }
        if (!int.TryParse(_txtAge.Text.Trim(), out var age) || age < 0 || age > 150)
        {
            UI.ShowWarning("Please enter a valid age (0 - 150).");
            _txtAge.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(mobile) || mobile.Length < 7)
        {
            UI.ShowWarning("Please enter a valid mobile number.");
            _txtMobile.Focus();
            return;
        }
        if (_cboDoctor.SelectedItem is not ComboItem doctor)
        {
            UI.ShowWarning("Please add/select a doctor first.");
            return;
        }
        if (_cboRoom.SelectedItem is not ComboItem room)
        {
            UI.ShowWarning("No available room selected. Please add or free a room first.");
            return;
        }
        if (!decimal.TryParse(_txtEstBill.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var estBill) &&
            !decimal.TryParse(_txtEstBill.Text.Trim(), out estBill))
        {
            UI.ShowWarning("Please enter a valid Estimated Bill.");
            _txtEstBill.Focus();
            return;
        }
        if (estBill < 0)
        {
            UI.ShowWarning("Estimated Bill cannot be negative.");
            _txtEstBill.Focus();
            return;
        }

        try
        {
            Db.ExecTransaction((conn, tx) =>
            {
                Db.Exec(conn, tx,
                    @"INSERT INTO patients
                      (name, gender, age, mobile, address, city, pincode, refer_by, disease, doctor_id, room_id, est_bill)
                      VALUES
                      (@name, @gender, @age, @mobile, @address, @city, @pincode, @refer_by, @disease, @doctor_id, @room_id, @est_bill)",
                    ("name", name),
                    ("gender", gender),
                    ("age", age),
                    ("mobile", mobile),
                    ("address", address),
                    ("city", city),
                    ("pincode", pincode),
                    ("refer_by", referBy),
                    ("disease", disease),
                    ("doctor_id", doctor.Id),
                    ("room_id", room.Id),
                    ("est_bill", estBill));

                Db.Exec(conn, tx,
                    "UPDATE rooms SET is_available = FALSE WHERE id = @room_id",
                    ("room_id", room.Id));
            });

            UI.ShowInfo($"Patient '{name}' admitted and room marked occupied.");
            ClearPatientForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to admit patient.", ex);
        }
    }

    private void OnDeleteClick(object? sender, EventArgs e)
    {
        if (_gridDelete.CurrentRow is null)
        {
            UI.ShowWarning("Please select a patient record to delete.");
            return;
        }

        var patientId = Convert.ToInt32(_gridDelete.CurrentRow.Cells["ID"].Value);
        var patientName = _gridDelete.CurrentRow.Cells["Name"].Value?.ToString() ?? "Unknown";
        var roomObj = _gridDelete.CurrentRow.Cells["room_id"].Value;
        int? roomId = roomObj is null || roomObj is DBNull ? null : Convert.ToInt32(roomObj);

        if (!UI.Confirm($"Delete patient '{patientName}'?\nThis will also delete their bills and payments, and free their room."))
        {
            return;
        }

        try
        {
            Db.ExecTransaction((conn, tx) =>
            {
                Db.Exec(conn, tx, "DELETE FROM patients WHERE id = @id", ("id", patientId));
                if (roomId.HasValue)
                {
                    Db.Exec(conn, tx, "UPDATE rooms SET is_available = TRUE WHERE id = @room_id", ("room_id", roomId.Value));
                }
            });

            UI.ShowInfo($"Patient '{patientName}' deleted and room freed.");
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to delete patient record.", ex);
        }
    }

    private void ClearPatientForm()
    {
        _txtName.Clear();
        _rbMale.Checked = true;
        _txtAge.Clear();
        _txtMobile.Clear();
        _txtAddress.Clear();
        _txtCity.Clear();
        _txtPincode.Clear();
        _txtReferBy.Clear();
        _txtDisease.Clear();
        _txtName.Focus();
    }
}

// ============================================================================
// 5. BILL PAGE
// ============================================================================
public sealed class BillPage : BasePage
{
    private readonly ComboBox _cboPatient;
    private readonly NumericUpDown _numDays;
    private readonly TextBox _txtAmount;
    private readonly DataGridView _grid;

    public BillPage()
    {
        var title = UI.MakeTitle("Patient Billing");
        title.Dock = DockStyle.Top;

        var formBox = UI.MakeGroupBox("Generate Bill");
        formBox.Dock = DockStyle.Top;
        formBox.Height = 112;

        var lblPatient = UI.MakeLabel("Patient:", true);
        lblPatient.Location = new Point(16, 32);
        _cboPatient = UI.MakeComboBox(280);
        _cboPatient.Location = new Point(16, 58);
        _cboPatient.SelectedIndexChanged += (_, _) => RecalculateAmount();

        var lblDays = UI.MakeLabel("Days:", true);
        lblDays.Location = new Point(316, 32);
        _numDays = new NumericUpDown
        {
            Location = new Point(316, 58),
            Width = 100,
            Minimum = 1,
            Maximum = 3650,
            Value = 1,
            Font = UI.FontRegular
        };
        _numDays.ValueChanged += (_, _) => RecalculateAmount();

        var lblAmount = UI.MakeLabel("Amount (Editable):", true);
        lblAmount.Location = new Point(436, 32);
        _txtAmount = UI.MakeTextBox(160);
        _txtAmount.Location = new Point(436, 58);

        var btnSave = UI.MakeButton("Save Bill", UI.Primary, 125, 34);
        btnSave.Location = new Point(618, 53);
        btnSave.Click += OnSaveClick;

        formBox.Controls.AddRange([lblPatient, _cboPatient, lblDays, _numDays, lblAmount, _txtAmount, btnSave]);

        var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
        _grid = UI.MakeGrid();
        gridPanel.Controls.Add(_grid);

        Controls.Add(gridPanel);
        Controls.Add(formBox);
        Controls.Add(title);
    }

    public override void LoadData()
    {
        try
        {
            _cboPatient.Items.Clear();
            var dt = Db.Query(
                @"SELECT p.id, p.name, COALESCE(r.room_no, 'None') AS room_no, COALESCE(r.price, 0) AS room_price
                  FROM patients p
                  LEFT JOIN rooms r ON p.room_id = r.id
                  ORDER BY p.name");

            foreach (DataRow row in dt.Rows)
            {
                var price = Convert.ToDecimal(row["room_price"]);
                _cboPatient.Items.Add(new ComboItem(
                    Convert.ToInt32(row["id"]),
                    $"{row["name"]} (Room: {row["room_no"]}, {price:0.00}/day)",
                    price));
            }
            if (_cboPatient.Items.Count > 0)
            {
                _cboPatient.SelectedIndex = 0;
            }
            else
            {
                _txtAmount.Clear();
            }

            _grid.DataSource = Db.Query(
                @"SELECT b.id AS ""ID"",
                         p.name AS ""Patient"",
                         b.days AS ""Days"",
                         b.amount AS ""Amount"",
                         b.created_at AS ""Created At""
                  FROM bills b
                  JOIN patients p ON b.patient_id = p.id
                  ORDER BY b.id DESC");
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load billing data.", ex);
        }
    }

    private void RecalculateAmount()
    {
        if (_cboPatient.SelectedItem is ComboItem patient)
        {
            var amount = patient.Extra * _numDays.Value;
            _txtAmount.Text = amount.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        if (_cboPatient.SelectedItem is not ComboItem patient)
        {
            UI.ShowWarning("Please select a patient.");
            return;
        }
        if (!decimal.TryParse(_txtAmount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) &&
            !decimal.TryParse(_txtAmount.Text.Trim(), out amount))
        {
            UI.ShowWarning("Please enter a valid bill amount.");
            _txtAmount.Focus();
            return;
        }
        if (amount < 0)
        {
            UI.ShowWarning("Bill amount cannot be negative.");
            _txtAmount.Focus();
            return;
        }

        try
        {
            Db.Exec(
                "INSERT INTO bills (patient_id, days, amount) VALUES (@pid, @days, @amt)",
                ("pid", patient.Id),
                ("days", (int)_numDays.Value),
                ("amt", amount));

            UI.ShowInfo("Bill saved successfully.");
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to save bill.", ex);
        }
    }
}

// ============================================================================
// 6. PAYMENT PAGE
// ============================================================================
public sealed class PaymentPage : BasePage
{
    private readonly ComboBox _cboPatient;
    private readonly ComboBox _cboMethod;
    private readonly TextBox _txtAmount;
    private readonly Label _lblBilled;
    private readonly Label _lblPaid;
    private readonly Label _lblBalance;
    private readonly DataGridView _grid;

    public PaymentPage()
    {
        var title = UI.MakeTitle("Patient Payments");
        title.Dock = DockStyle.Top;

        var formBox = UI.MakeGroupBox("Record Payment");
        formBox.Dock = DockStyle.Top;
        formBox.Height = 148;

        var lblPatient = UI.MakeLabel("Patient:", true);
        lblPatient.Location = new Point(16, 30);
        _cboPatient = UI.MakeComboBox(260);
        _cboPatient.Location = new Point(16, 56);
        _cboPatient.SelectedIndexChanged += (_, _) => UpdatePatientBalance();

        var lblMethod = UI.MakeLabel("Method:", true);
        lblMethod.Location = new Point(296, 30);
        _cboMethod = UI.MakeComboBox(160);
        _cboMethod.Location = new Point(296, 56);
        _cboMethod.Items.AddRange(["Cash", "Card", "UPI", "Insurance"]);
        _cboMethod.SelectedIndex = 0;

        var lblAmount = UI.MakeLabel("Amount:", true);
        lblAmount.Location = new Point(476, 30);
        _txtAmount = UI.MakeTextBox(150);
        _txtAmount.Location = new Point(476, 56);

        var btnSave = UI.MakeButton("Save Payment", UI.Primary, 140, 34);
        btnSave.Location = new Point(646, 51);
        btnSave.Click += OnSaveClick;

        _lblBilled = UI.MakeLabel("Billed: $0.00", true);
        _lblBilled.Location = new Point(16, 104);
        _lblBilled.ForeColor = UI.TextPrimary;

        _lblPaid = UI.MakeLabel("Paid: $0.00", true);
        _lblPaid.Location = new Point(210, 104);
        _lblPaid.ForeColor = UI.Primary;

        _lblBalance = UI.MakeLabel("Balance: $0.00", true);
        _lblBalance.Location = new Point(400, 104);
        _lblBalance.ForeColor = UI.Danger;

        formBox.Controls.AddRange([
            lblPatient, _cboPatient,
            lblMethod, _cboMethod,
            lblAmount, _txtAmount,
            btnSave,
            _lblBilled, _lblPaid, _lblBalance
        ]);

        var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
        _grid = UI.MakeGrid();
        gridPanel.Controls.Add(_grid);

        Controls.Add(gridPanel);
        Controls.Add(formBox);
        Controls.Add(title);
    }

    public override void LoadData()
    {
        try
        {
            var selectedId = (_cboPatient.SelectedItem as ComboItem)?.Id;

            _cboPatient.Items.Clear();
            var dt = Db.Query("SELECT id, name, mobile FROM patients ORDER BY name");
            int restoreIndex = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var row = dt.Rows[i];
                var id = Convert.ToInt32(row["id"]);
                if (selectedId == id) restoreIndex = i;
                _cboPatient.Items.Add(new ComboItem(id, $"{row["name"]} ({row["mobile"]})"));
            }

            if (_cboPatient.Items.Count > 0)
            {
                _cboPatient.SelectedIndex = restoreIndex;
            }
            else
            {
                _lblBilled.Text = "Billed: 0.00";
                _lblPaid.Text = "Paid: 0.00";
                _lblBalance.Text = "Balance: 0.00";
            }

            _grid.DataSource = Db.Query(
                @"SELECT pay.id AS ""ID"",
                         p.name AS ""Patient"",
                         pay.amount AS ""Amount"",
                         pay.method AS ""Method"",
                         pay.paid_at AS ""Paid At""
                  FROM payments pay
                  JOIN patients p ON pay.patient_id = p.id
                  ORDER BY pay.id DESC");
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load payment data.", ex);
        }
    }

    private void UpdatePatientBalance()
    {
        if (_cboPatient.SelectedItem is not ComboItem patient) return;

        try
        {
            var billed = Convert.ToDecimal(Db.Scalar(
                "SELECT COALESCE(SUM(amount), 0) FROM bills WHERE patient_id = @pid",
                ("pid", patient.Id)) ?? 0m);
            var paid = Convert.ToDecimal(Db.Scalar(
                "SELECT COALESCE(SUM(amount), 0) FROM payments WHERE patient_id = @pid",
                ("pid", patient.Id)) ?? 0m);
            var balance = billed - paid;

            _lblBilled.Text = $"Billed: {billed:C2}";
            _lblPaid.Text = $"Paid: {paid:C2}";
            _lblBalance.Text = $"Balance: {balance:C2}";
            _lblBalance.ForeColor = balance > 0 ? UI.Danger : UI.Primary;
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load patient balance.", ex);
        }
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        if (_cboPatient.SelectedItem is not ComboItem patient)
        {
            UI.ShowWarning("Please select a patient.");
            return;
        }
        if (!decimal.TryParse(_txtAmount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) &&
            !decimal.TryParse(_txtAmount.Text.Trim(), out amount))
        {
            UI.ShowWarning("Please enter a valid payment amount.");
            _txtAmount.Focus();
            return;
        }
        if (amount <= 0)
        {
            UI.ShowWarning("Payment amount must be greater than zero.");
            _txtAmount.Focus();
            return;
        }

        var method = _cboMethod.SelectedItem?.ToString() ?? "Cash";

        try
        {
            Db.Exec(
                "INSERT INTO payments (patient_id, amount, method) VALUES (@pid, @amt, @method)",
                ("pid", patient.Id),
                ("amt", amount),
                ("method", method));

            UI.ShowInfo("Payment recorded successfully.");
            _txtAmount.Clear();
            LoadData();
            UpdatePatientBalance();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to save payment.", ex);
        }
    }
}

// ============================================================================
// 7. ADMIN / REPORTS PAGE
// ============================================================================
public sealed class AdminReportsPage : BasePage
{
    private readonly DataGridView _grid;

    public AdminReportsPage()
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 46 };
        var title = UI.MakeTitle("Admin / Financial Reports");
        title.Location = new Point(0, 6);

        var btnRefresh = UI.MakeSecondaryButton("Refresh", 100, 34);
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(topBar.Width - 104, 4);
        btnRefresh.Click += (_, _) => LoadData();

        topBar.Controls.Add(title);
        topBar.Controls.Add(btnRefresh);

        var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        _grid = UI.MakeGrid();
        gridPanel.Controls.Add(_grid);

        Controls.Add(gridPanel);
        Controls.Add(topBar);
    }

    public override void LoadData()
    {
        try
        {
            _grid.DataSource = Db.Query(
                @"SELECT p.id AS ""ID"",
                         p.name AS ""Patient"",
                         COALESCE(d.name, 'Unassigned') AS ""Doctor"",
                         COALESCE(r.room_no, 'None') AS ""Room"",
                         COALESCE(b.total_billed, 0) AS ""Billed"",
                         COALESCE(pay.total_paid, 0) AS ""Paid"",
                         COALESCE(b.total_billed, 0) - COALESCE(pay.total_paid, 0) AS ""Balance""
                  FROM patients p
                  LEFT JOIN doctors d ON p.doctor_id = d.id
                  LEFT JOIN rooms r ON p.room_id = r.id
                  LEFT JOIN (
                      SELECT patient_id, SUM(amount) AS total_billed
                      FROM bills
                      GROUP BY patient_id
                  ) b ON p.id = b.patient_id
                  LEFT JOIN (
                      SELECT patient_id, SUM(amount) AS total_paid
                      FROM payments
                      GROUP BY patient_id
                  ) pay ON p.id = pay.patient_id
                  ORDER BY p.id DESC");
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load admin report.", ex);
        }
    }
}
