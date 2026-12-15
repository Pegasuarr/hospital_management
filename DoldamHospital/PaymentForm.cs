using System.Globalization;
using System.Windows.Forms;

namespace DoldamHospital;

public partial class PaymentForm : Form, IPageForm
{
    private int? _editingId;

    public PaymentForm()
    {
        InitializeComponent();
        _cboMethod.SelectedIndex = 0;
        _txtAmount.MaxLength = 12;
        UI.EnforceDecimalOnly(_txtAmount);
        UI.WireEnterKey(_txtSearch, () => LoadPayments(_txtSearch.Text.Trim()));
    }

    public void LoadData()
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

            LoadPayments(_txtSearch.Text.Trim());
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load payment data.", ex);
        }
    }

    private void LoadPayments(string filter = "")
    {
        try
        {
            _grid.DataSource = Db.Query(
                @"SELECT pay.id AS ""ID"",
                         pay.patient_id AS ""patient_id"",
                         p.name AS ""Patient"",
                         pay.amount AS ""Amount"",
                         pay.method AS ""Method"",
                         pay.paid_at AS ""Paid At""
                  FROM payments pay
                  JOIN patients p ON pay.patient_id = p.id
                  WHERE (@q = '' OR p.name ILIKE @like OR pay.method ILIKE @like)
                  ORDER BY pay.id DESC",
                ("q", filter),
                ("like", $"%{filter}%"));

            if (_grid.Columns["patient_id"] is not null)
            {
                _grid.Columns["patient_id"].Visible = false;
            }
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load payments.", ex);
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

    private void CboPatient_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdatePatientBalance();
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
            if (_editingId.HasValue)
            {
                Db.Exec(
                    "UPDATE payments SET patient_id = @pid, amount = @amt, method = @method WHERE id = @id",
                    ("pid", patient.Id),
                    ("amt", amount),
                    ("method", method),
                    ("id", _editingId.Value));

                UI.ShowInfo("Payment updated successfully.");
            }
            else
            {
                Db.Exec(
                    "INSERT INTO payments (patient_id, amount, method) VALUES (@pid, @amt, @method)",
                    ("pid", patient.Id),
                    ("amt", amount),
                    ("method", method));

                UI.ShowInfo("Payment recorded successfully.");
            }

            ClearForm();
            LoadData();
            UpdatePatientBalance();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to save payment.", ex);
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
            UI.ShowWarning("Please select a payment record to delete.");
            return;
        }

        var patientName = _grid.CurrentRow?.Cells["Patient"].Value?.ToString() ?? "this patient";
        if (!UI.Confirm($"Delete payment #{id.Value} for '{patientName}'?"))
            return;

        try
        {
            Db.Exec("DELETE FROM payments WHERE id = @id", ("id", id.Value));
            UI.ShowInfo("Payment deleted successfully.");
            ClearForm();
            LoadData();
            UpdatePatientBalance();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to delete payment.", ex);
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

        var method = _grid.CurrentRow.Cells["Method"].Value?.ToString() ?? "Cash";
        var idx = _cboMethod.Items.IndexOf(method);
        _cboMethod.SelectedIndex = idx >= 0 ? idx : 0;

        _txtAmount.Text = Convert.ToDecimal(_grid.CurrentRow.Cells["Amount"].Value)
            .ToString("0.00", CultureInfo.InvariantCulture);
        _btnSave.Text = "Update Payment";
    }

    private void OnSearchClick(object? sender, EventArgs e)
    {
        LoadPayments(_txtSearch.Text.Trim());
    }

    private void OnResetSearchClick(object? sender, EventArgs e)
    {
        _txtSearch.Clear();
        LoadPayments();
    }

    private void ClearForm()
    {
        _editingId = null;
        _btnSave.Text = "Save Payment";
        _txtAmount.Clear();
        _cboMethod.SelectedIndex = 0;
        _txtAmount.Focus();
    }
}
