using System.Windows.Forms;

namespace DoldamHospital;

public partial class AdminReportsForm : Form, IPageForm
{
    public AdminReportsForm()
    {
        InitializeComponent();
    }

    public void LoadData()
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

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        LoadData();
    }
}
