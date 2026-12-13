#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DoldamHospital;

partial class HomeForm
{
    private IContainer? components = null;

    private Panel _topBar = null!;
    private Label _lblTitle = null!;
    private Button _btnRefresh = null!;
    private FlowLayoutPanel _cardsPanel = null!;

    private Panel _cardPatients = null!;
    private Panel _stripPatients = null!;
    private Label _lblPatientsTitle = null!;
    private Label _lblPatients = null!;

    private Panel _cardDoctors = null!;
    private Panel _stripDoctors = null!;
    private Label _lblDoctorsTitle = null!;
    private Label _lblDoctors = null!;

    private Panel _cardFreeRooms = null!;
    private Panel _stripFreeRooms = null!;
    private Label _lblFreeRoomsTitle = null!;
    private Label _lblFreeRooms = null!;

    private Panel _cardTotalBilled = null!;
    private Panel _stripTotalBilled = null!;
    private Label _lblTotalBilledTitle = null!;
    private Label _lblTotalBilled = null!;

    private Panel _cardTotalPaid = null!;
    private Panel _stripTotalPaid = null!;
    private Label _lblTotalPaidTitle = null!;
    private Label _lblTotalPaid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        _topBar = new Panel();
        _lblTitle = new Label();
        _btnRefresh = new Button();
        _cardsPanel = new FlowLayoutPanel();

        _cardPatients = new Panel();
        _stripPatients = new Panel();
        _lblPatientsTitle = new Label();
        _lblPatients = new Label();

        _cardDoctors = new Panel();
        _stripDoctors = new Panel();
        _lblDoctorsTitle = new Label();
        _lblDoctors = new Label();

        _cardFreeRooms = new Panel();
        _stripFreeRooms = new Panel();
        _lblFreeRoomsTitle = new Label();
        _lblFreeRooms = new Label();

        _cardTotalBilled = new Panel();
        _stripTotalBilled = new Panel();
        _lblTotalBilledTitle = new Label();
        _lblTotalBilled = new Label();

        _cardTotalPaid = new Panel();
        _stripTotalPaid = new Panel();
        _lblTotalPaidTitle = new Label();
        _lblTotalPaid = new Label();

        _topBar.SuspendLayout();
        _cardsPanel.SuspendLayout();
        _cardPatients.SuspendLayout();
        _cardDoctors.SuspendLayout();
        _cardFreeRooms.SuspendLayout();
        _cardTotalBilled.SuspendLayout();
        _cardTotalPaid.SuspendLayout();
        SuspendLayout();

        // _topBar
        _topBar.Dock = DockStyle.Top;
        _topBar.Height = 48;
        _topBar.Controls.Add(_lblTitle);
        _topBar.Controls.Add(_btnRefresh);

        // _lblTitle
        _lblTitle.AutoSize = true;
        _lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(0, 96, 48);
        _lblTitle.Location = new Point(0, 6);
        _lblTitle.Margin = new Padding(0, 0, 0, 12);
        _lblTitle.Text = "Dashboard Overview";

        // _btnRefresh
        _btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnRefresh.BackColor = Color.White;
        _btnRefresh.Cursor = Cursors.Hand;
        _btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnRefresh.FlatAppearance.BorderSize = 1;
        _btnRefresh.FlatStyle = FlatStyle.Flat;
        _btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnRefresh.ForeColor = Color.FromArgb(30, 41, 59);
        _btnRefresh.Location = new Point(776, 4);
        _btnRefresh.Size = new Size(100, 34);
        _btnRefresh.Text = "Refresh";
        _btnRefresh.Click += BtnRefresh_Click;

        // _cardsPanel
        _cardsPanel.Dock = DockStyle.Top;
        _cardsPanel.Height = 270;
        _cardsPanel.Padding = new Padding(0, 12, 0, 0);
        _cardsPanel.WrapContents = true;
        _cardsPanel.Controls.Add(_cardPatients);
        _cardsPanel.Controls.Add(_cardDoctors);
        _cardsPanel.Controls.Add(_cardFreeRooms);
        _cardsPanel.Controls.Add(_cardTotalBilled);
        _cardsPanel.Controls.Add(_cardTotalPaid);

        // _cardPatients
        _cardPatients.BackColor = Color.White;
        _cardPatients.Margin = new Padding(0, 0, 16, 16);
        _cardPatients.Padding = new Padding(16, 12, 16, 12);
        _cardPatients.Size = new Size(210, 115);
        _cardPatients.Controls.Add(_lblPatients);
        _cardPatients.Controls.Add(_lblPatientsTitle);
        _cardPatients.Controls.Add(_stripPatients);

        _stripPatients.BackColor = Color.FromArgb(0, 128, 64);
        _stripPatients.Dock = DockStyle.Top;
        _stripPatients.Height = 4;

        _lblPatientsTitle.Dock = DockStyle.Top;
        _lblPatientsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblPatientsTitle.ForeColor = Color.FromArgb(100, 116, 139);
        _lblPatientsTitle.Height = 28;
        _lblPatientsTitle.Text = "Total Patients";
        _lblPatientsTitle.TextAlign = ContentAlignment.BottomLeft;

        _lblPatients.Dock = DockStyle.Fill;
        _lblPatients.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        _lblPatients.ForeColor = Color.FromArgb(30, 41, 59);
        _lblPatients.Text = "0";
        _lblPatients.TextAlign = ContentAlignment.MiddleLeft;

        // _cardDoctors
        _cardDoctors.BackColor = Color.White;
        _cardDoctors.Margin = new Padding(0, 0, 16, 16);
        _cardDoctors.Padding = new Padding(16, 12, 16, 12);
        _cardDoctors.Size = new Size(210, 115);
        _cardDoctors.Controls.Add(_lblDoctors);
        _cardDoctors.Controls.Add(_lblDoctorsTitle);
        _cardDoctors.Controls.Add(_stripDoctors);

        _stripDoctors.BackColor = Color.FromArgb(2, 132, 199);
        _stripDoctors.Dock = DockStyle.Top;
        _stripDoctors.Height = 4;

        _lblDoctorsTitle.Dock = DockStyle.Top;
        _lblDoctorsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblDoctorsTitle.ForeColor = Color.FromArgb(100, 116, 139);
        _lblDoctorsTitle.Height = 28;
        _lblDoctorsTitle.Text = "Total Doctors";
        _lblDoctorsTitle.TextAlign = ContentAlignment.BottomLeft;

        _lblDoctors.Dock = DockStyle.Fill;
        _lblDoctors.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        _lblDoctors.ForeColor = Color.FromArgb(30, 41, 59);
        _lblDoctors.Text = "0";
        _lblDoctors.TextAlign = ContentAlignment.MiddleLeft;

        // _cardFreeRooms
        _cardFreeRooms.BackColor = Color.White;
        _cardFreeRooms.Margin = new Padding(0, 0, 16, 16);
        _cardFreeRooms.Padding = new Padding(16, 12, 16, 12);
        _cardFreeRooms.Size = new Size(210, 115);
        _cardFreeRooms.Controls.Add(_lblFreeRooms);
        _cardFreeRooms.Controls.Add(_lblFreeRoomsTitle);
        _cardFreeRooms.Controls.Add(_stripFreeRooms);

        _stripFreeRooms.BackColor = Color.FromArgb(13, 148, 136);
        _stripFreeRooms.Dock = DockStyle.Top;
        _stripFreeRooms.Height = 4;

        _lblFreeRoomsTitle.Dock = DockStyle.Top;
        _lblFreeRoomsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblFreeRoomsTitle.ForeColor = Color.FromArgb(100, 116, 139);
        _lblFreeRoomsTitle.Height = 28;
        _lblFreeRoomsTitle.Text = "Free Rooms";
        _lblFreeRoomsTitle.TextAlign = ContentAlignment.BottomLeft;

        _lblFreeRooms.Dock = DockStyle.Fill;
        _lblFreeRooms.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        _lblFreeRooms.ForeColor = Color.FromArgb(30, 41, 59);
        _lblFreeRooms.Text = "0";
        _lblFreeRooms.TextAlign = ContentAlignment.MiddleLeft;

        // _cardTotalBilled
        _cardTotalBilled.BackColor = Color.White;
        _cardTotalBilled.Margin = new Padding(0, 0, 16, 16);
        _cardTotalBilled.Padding = new Padding(16, 12, 16, 12);
        _cardTotalBilled.Size = new Size(210, 115);
        _cardTotalBilled.Controls.Add(_lblTotalBilled);
        _cardTotalBilled.Controls.Add(_lblTotalBilledTitle);
        _cardTotalBilled.Controls.Add(_stripTotalBilled);

        _stripTotalBilled.BackColor = Color.FromArgb(217, 119, 6);
        _stripTotalBilled.Dock = DockStyle.Top;
        _stripTotalBilled.Height = 4;

        _lblTotalBilledTitle.Dock = DockStyle.Top;
        _lblTotalBilledTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblTotalBilledTitle.ForeColor = Color.FromArgb(100, 116, 139);
        _lblTotalBilledTitle.Height = 28;
        _lblTotalBilledTitle.Text = "Total Billed";
        _lblTotalBilledTitle.TextAlign = ContentAlignment.BottomLeft;

        _lblTotalBilled.Dock = DockStyle.Fill;
        _lblTotalBilled.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        _lblTotalBilled.ForeColor = Color.FromArgb(30, 41, 59);
        _lblTotalBilled.Text = "0";
        _lblTotalBilled.TextAlign = ContentAlignment.MiddleLeft;

        // _cardTotalPaid
        _cardTotalPaid.BackColor = Color.White;
        _cardTotalPaid.Margin = new Padding(0, 0, 16, 16);
        _cardTotalPaid.Padding = new Padding(16, 12, 16, 12);
        _cardTotalPaid.Size = new Size(210, 115);
        _cardTotalPaid.Controls.Add(_lblTotalPaid);
        _cardTotalPaid.Controls.Add(_lblTotalPaidTitle);
        _cardTotalPaid.Controls.Add(_stripTotalPaid);

        _stripTotalPaid.BackColor = Color.FromArgb(22, 163, 74);
        _stripTotalPaid.Dock = DockStyle.Top;
        _stripTotalPaid.Height = 4;

        _lblTotalPaidTitle.Dock = DockStyle.Top;
        _lblTotalPaidTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblTotalPaidTitle.ForeColor = Color.FromArgb(100, 116, 139);
        _lblTotalPaidTitle.Height = 28;
        _lblTotalPaidTitle.Text = "Total Paid";
        _lblTotalPaidTitle.TextAlign = ContentAlignment.BottomLeft;

        _lblTotalPaid.Dock = DockStyle.Fill;
        _lblTotalPaid.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        _lblTotalPaid.ForeColor = Color.FromArgb(30, 41, 59);
        _lblTotalPaid.Text = "0";
        _lblTotalPaid.TextAlign = ContentAlignment.MiddleLeft;

        // HomeForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 246);
        ClientSize = new Size(880, 600);
        Controls.Add(_cardsPanel);
        Controls.Add(_topBar);
        FormBorderStyle = FormBorderStyle.None;
        Name = "HomeForm";
        Text = "Dashboard Overview";

        _topBar.ResumeLayout(false);
        _topBar.PerformLayout();
        _cardsPanel.ResumeLayout(false);
        _cardPatients.ResumeLayout(false);
        _cardDoctors.ResumeLayout(false);
        _cardFreeRooms.ResumeLayout(false);
        _cardTotalBilled.ResumeLayout(false);
        _cardTotalPaid.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
