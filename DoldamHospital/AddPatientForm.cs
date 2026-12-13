using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace DoldamHospital;

public partial class AddPatientForm : Form, IPageForm
{
    private int? _editingPatientId;
    private int? _editingOldRoomId;

    public AddPatientForm()
    {
        InitializeComponent();
        UI.EnforceDigitsOnly(_txtMobile);
    }

    public void LoadData()
    {
        LoadCombos();
        LoadReports(_txtSearch.Text.Trim());
        LoadDeleteGrid();
    }

    private void LoadCombos(int? includeRoomId = null)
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
            var rooms = includeRoomId.HasValue
                ? Db.Query(
                    @"SELECT id, room_no, room_type, price
                      FROM rooms
                      WHERE is_available = TRUE OR id = @inc_id
                      ORDER BY room_no",
                    ("inc_id", includeRoomId.Value))
                : Db.Query(
                    @"SELECT id, room_no, room_type, price
                      FROM rooms
                      WHERE is_available = TRUE
                      ORDER BY room_no");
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

    private void LoadSelectedPatientForEdit()
    {
        if (_gridReports.CurrentRow is null)
        {
            UI.ShowWarning("Please select a patient row to edit.");
            return;
        }

        try
        {
            var patientId = Convert.ToInt32(_gridReports.CurrentRow.Cells["ID"].Value);
            var dt = Db.Query("SELECT * FROM patients WHERE id = @id", ("id", patientId));
            if (dt.Rows.Count == 0) return;

            var row = dt.Rows[0];
            _editingPatientId = patientId;
            _editingOldRoomId = row["room_id"] is DBNull ? null : Convert.ToInt32(row["room_id"]);

            LoadCombos(_editingOldRoomId);

            _txtName.Text = row["name"]?.ToString() ?? string.Empty;
            var gender = row["gender"]?.ToString() ?? "Male";
            _rbMale.Checked = string.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase);
            _rbFemale.Checked = !_rbMale.Checked;
            _txtAge.Text = row["age"]?.ToString() ?? string.Empty;
            _txtMobile.Text = row["mobile"]?.ToString() ?? string.Empty;
            _txtDisease.Text = row["disease"]?.ToString() ?? string.Empty;

            if (row["doctor_id"] is not DBNull)
            {
                var docId = Convert.ToInt32(row["doctor_id"]);
                for (int i = 0; i < _cboDoctor.Items.Count; i++)
                {
                    if (_cboDoctor.Items[i] is ComboItem c && c.Id == docId)
                    {
                        _cboDoctor.SelectedIndex = i;
                        break;
                    }
                }
            }

            if (_editingOldRoomId.HasValue)
            {
                for (int i = 0; i < _cboRoom.Items.Count; i++)
                {
                    if (_cboRoom.Items[i] is ComboItem c && c.Id == _editingOldRoomId.Value)
                    {
                        _cboRoom.SelectedIndex = i;
                        break;
                    }
                }
            }

            _txtEstBill.Text = Convert.ToDecimal(row["est_bill"]).ToString("0.00", CultureInfo.InvariantCulture);
            _btnAdmit.Text = "Update Patient";
            _tabs.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load patient for editing.", ex);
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

    private void CboRoom_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cboRoom.SelectedItem is ComboItem item)
        {
            _txtEstBill.Text = item.Extra.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }

    private void OnAdmitClick(object? sender, EventArgs e)
    {
        var name = _txtName.Text.Trim();
        var gender = _rbMale.Checked ? "Male" : "Female";
        var mobile = _txtMobile.Text.Trim();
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
        if (!UI.IsValidMobile(mobile))
        {
            UI.ShowWarning("Please enter a valid mobile number (digits only, at least 7 digits).");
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
            if (_editingPatientId.HasValue)
            {
                Db.ExecTransaction((conn, tx) =>
                {
                    Db.Exec(conn, tx,
                        @"UPDATE patients
                          SET name = @name,
                              gender = @gender,
                              age = @age,
                              mobile = @mobile,
                              disease = @disease,
                              doctor_id = @doctor_id,
                              room_id = @room_id,
                              est_bill = @est_bill
                          WHERE id = @id",
                        ("id", _editingPatientId.Value),
                        ("name", name),
                        ("gender", gender),
                        ("age", age),
                        ("mobile", mobile),
                        ("disease", disease),
                        ("doctor_id", doctor.Id),
                        ("room_id", room.Id),
                        ("est_bill", estBill));

                    if (_editingOldRoomId != room.Id)
                    {
                        if (_editingOldRoomId.HasValue)
                        {
                            Db.Exec(conn, tx,
                                "UPDATE rooms SET is_available = TRUE WHERE id = @old_room",
                                ("old_room", _editingOldRoomId.Value));
                        }
                        Db.Exec(conn, tx,
                            "UPDATE rooms SET is_available = FALSE WHERE id = @room_id",
                            ("room_id", room.Id));
                    }
                });

                UI.ShowInfo($"Patient '{name}' updated successfully.");
            }
            else
            {
                Db.ExecTransaction((conn, tx) =>
                {
                    Db.Exec(conn, tx,
                        @"INSERT INTO patients
                          (name, gender, age, mobile, disease, doctor_id, room_id, est_bill)
                          VALUES
                          (@name, @gender, @age, @mobile, @disease, @doctor_id, @room_id, @est_bill)",
                        ("name", name),
                        ("gender", gender),
                        ("age", age),
                        ("mobile", mobile),
                        ("disease", disease),
                        ("doctor_id", doctor.Id),
                        ("room_id", room.Id),
                        ("est_bill", estBill));

                    Db.Exec(conn, tx,
                        "UPDATE rooms SET is_available = FALSE WHERE id = @room_id",
                        ("room_id", room.Id));
                });

                UI.ShowInfo($"Patient '{name}' admitted and room marked occupied.");
            }

            ClearPatientForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to save patient.", ex);
        }
    }

    private void OnClearPatientClick(object? sender, EventArgs e)
    {
        ClearPatientForm();
    }

    private void BtnSearch_Click(object? sender, EventArgs e)
    {
        LoadReports(_txtSearch.Text.Trim());
    }

    private void BtnReset_Click(object? sender, EventArgs e)
    {
        _txtSearch.Clear();
        LoadReports();
    }

    private void BtnEditPatient_Click(object? sender, EventArgs e)
    {
        LoadSelectedPatientForEdit();
    }

    private void GridReports_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        LoadSelectedPatientForEdit();
    }

    private void Tabs_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_tabs.SelectedIndex == 1) LoadReports(_txtSearch.Text.Trim());
        else if (_tabs.SelectedIndex == 2) LoadDeleteGrid();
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

                // Reset ID sequences so deleted trailing/empty IDs are reused on next insert
                Db.ResetIdSequence(conn, tx, "patients");
                Db.ResetIdSequence(conn, tx, "bills");
                Db.ResetIdSequence(conn, tx, "payments");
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
        _editingPatientId = null;
        _editingOldRoomId = null;
        _btnAdmit.Text = "Admit Patient";
        _txtName.Clear();
        _rbMale.Checked = true;
        _txtAge.Clear();
        _txtMobile.Clear();
        _txtDisease.Clear();
        LoadCombos();
        _txtName.Focus();
    }
}
