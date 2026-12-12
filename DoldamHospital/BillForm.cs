using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace DoldamHospital;

public partial class BillForm : Form, IPageForm
{
    public BillForm()
    {
        InitializeComponent();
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
