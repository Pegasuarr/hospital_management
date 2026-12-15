using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace DoldamHospital;

public partial class BillForm : Form, IPageForm
{
    private int? _editingId;

    public BillForm()
    {
        InitializeComponent();
        _txtAmount.MaxLength = 12;
        UI.EnforceDecimalOnly(_txtAmount);
        UI.WireEnterKey(_txtSearch, () => LoadBills(_txtSearch.Text.Trim()));
    }

    public void LoadData()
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

            LoadBills(_txtSearch.Text.Trim());
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load billing data.", ex);
        }
    }

    private void LoadBills(string filter = "")
    {
        try
        {
            _grid.DataSource = Db.Query(
                @"SELECT b.id AS ""ID"",
                         b.patient_id AS ""patient_id"",
                         p.name AS ""Patient"",
                         b.days AS ""Days"",
                         b.amount AS ""Amount"",
                         b.created_at AS ""Created At""
                  FROM bills b
                  JOIN patients p ON b.patient_id = p.id
                  WHERE (@q = '' OR p.name ILIKE @like)
                  ORDER BY b.id DESC",
                ("q", filter),
                ("like", $"%{filter}%"));

            if (_grid.Columns["patient_id"] is not null)
            {
                _grid.Columns["patient_id"].Visible = false;
            }
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load bills.", ex);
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

    private void CboPatient_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RecalculateAmount();
    }

    private void NumDays_ValueChanged(object? sender, EventArgs e)
    {
        RecalculateAmount();
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        if (_cboPatient.SelectedItem is not ComboItem patient)
        {
            UI.ShowWarning("Please select a patient.");
            return;
        }
        if (!UI.TryParseDecimal(_txtAmount.Text, out var amount))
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
            if (_editingId.HasValue)
            {
                Db.Exec(
                    "UPDATE bills SET patient_id = @pid, days = @days, amount = @amt WHERE id = @id",
                    ("pid", patient.Id),
                    ("days", (int)_numDays.Value),
                    ("amt", amount),
                    ("id", _editingId.Value));

                UI.ShowInfo("Bill updated successfully.");
            }
            else
            {
                Db.Exec(
                    "INSERT INTO bills (patient_id, days, amount) VALUES (@pid, @days, @amt)",
                    ("pid", patient.Id),
                    ("days", (int)_numDays.Value),
                    ("amt", amount));

                UI.ShowInfo("Bill saved successfully.");
            }

            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to save bill.", ex);
        }
    }

    private void OnClearClick(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private void OnDeleteClick(object? sender, EventArgs e)
    {
        var id = _editingId ?? (_grid.CurrentRow is not null ? Convert.ToInt32(_grid.CurrentRow.Cells["ID"].Value) : (int?)null);
        if (!id.HasValue)
        {
            UI.ShowWarning("Please select a bill record to delete.");
            return;
        }

        var patientName = _grid.CurrentRow?.Cells["Patient"].Value?.ToString() ?? "this patient";
        if (!UI.Confirm($"Delete bill #{id.Value} for '{patientName}'?"))
            return;

        try
        {
            Db.Exec("DELETE FROM bills WHERE id = @id", ("id", id.Value));
            UI.ShowInfo("Bill deleted successfully.");
            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to delete bill.", ex);
        }
    }

    private void OnGridCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _grid.CurrentRow is null) return;

        _editingId = Convert.ToInt32(_grid.CurrentRow.Cells["ID"].Value);
        var patientId = Convert.ToInt32(_grid.CurrentRow.Cells["patient_id"].Value);
        for (int i = 0; i < _cboPatient.Items.Count; i++)
        {
            if (_cboPatient.Items[i] is ComboItem item && item.Id == patientId)
            {
                _cboPatient.SelectedIndex = i;
                break;
            }
        }

        var days = Convert.ToDecimal(_grid.CurrentRow.Cells["Days"].Value);
        _numDays.Value = Math.Clamp(days, _numDays.Minimum, _numDays.Maximum);
        _txtAmount.Text = Convert.ToDecimal(_grid.CurrentRow.Cells["Amount"].Value)
            .ToString("0.00", CultureInfo.InvariantCulture);
        _btnSave.Text = "Update Bill";
    }

    private void OnSearchClick(object? sender, EventArgs e)
    {
        LoadBills(_txtSearch.Text.Trim());
    }

    private void OnResetSearchClick(object? sender, EventArgs e)
    {
        _txtSearch.Clear();
        LoadBills();
    }

    private void ClearForm()
    {
        _editingId = null;
        _btnSave.Text = "Save Bill";
        _numDays.Value = 1;
        if (_cboPatient.Items.Count > 0) _cboPatient.SelectedIndex = 0;
        RecalculateAmount();
    }
}
