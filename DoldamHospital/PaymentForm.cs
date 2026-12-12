using System.Globalization;
using System.Windows.Forms;

namespace DoldamHospital;

public partial class PaymentForm : Form, IPageForm
{
    public PaymentForm()
    {
        InitializeComponent();
        _cboMethod.SelectedIndex = 0;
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
