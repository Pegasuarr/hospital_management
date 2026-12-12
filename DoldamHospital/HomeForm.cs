using System.Globalization;
using System.Windows.Forms;

namespace DoldamHospital;

public partial class HomeForm : Form, IPageForm
{
    public HomeForm()
    {
        InitializeComponent();
        AttachCardBorders();
    }

    private void AttachCardBorders()
    {
        Panel[] cards = [_cardPatients, _cardDoctors, _cardFreeRooms, _cardTotalBilled, _cardTotalPaid];
        foreach (var card in cards)
        {
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(UI.Border, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
        }
    }

    public void LoadData()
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

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        LoadData();
    }
}
