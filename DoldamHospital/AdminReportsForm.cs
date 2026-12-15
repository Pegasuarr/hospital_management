using System.Windows.Forms;

namespace DoldamHospital;

public partial class AdminReportsForm : Form, IPageForm
{
    public AdminReportsForm()
    {
        InitializeComponent();
        UI.WireEnterKey(_txtSearch, () => LoadReports(_txtSearch.Text.Trim()));
    }

    public void LoadData()
    {
        LoadReports(_txtSearch.Text.Trim());
    }

    private void LoadReports(string filter = "")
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
                  WHERE (@q = ''
                         OR p.name ILIKE @like
                         OR COALESCE(d.name, '') ILIKE @like
                         OR COALESCE(r.room_no, '') ILIKE @like)
                  ORDER BY p.id DESC",
                ("q", filter),
                ("like", $"%{filter}%"));
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load admin report.", ex);
        }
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

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        LoadData();
    }
}
