using System.Drawing;
using System.Windows.Forms;

namespace DoldamHospital;

public sealed class MainForm : Form
{
    private readonly Panel _sidebar;
    private readonly Panel _contentHost;
    private readonly List<Button> _navButtons = [];
    private Button? _activeButton;

    private readonly HomeForm _homePage = new();
    private readonly AddRoomForm _addRoomPage = new();
    private readonly AddDoctorForm _addDoctorPage = new();
    private readonly AddPatientForm _addPatientPage = new();
    private readonly BillForm _billPage = new();
    private readonly PaymentForm _paymentPage = new();
    private readonly AdminReportsForm _adminReportsPage = new();

    public MainForm(string loggedInUser)
    {
        Text = "Doldam Hospital Management System";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1120, 720);
        BackColor = UI.ContentBg;

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 62,
            BackColor = UI.Primary,
            Padding = new Padding(20, 0, 20, 0)
        };

        var lblHeader = new Label
        {
            Text = "DOLDAM Hospital Management System",
            Font = UI.FontHeader,
            ForeColor = Color.White,
            Dock = DockStyle.Left,
            AutoSize = false,
            Width = 520,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var lblUser = new Label
        {
            Text = $"Signed in as: {loggedInUser}",
            Font = UI.FontBold,
            ForeColor = UI.PrimaryLight,
            Dock = DockStyle.Right,
            AutoSize = false,
            Width = 280,
            TextAlign = ContentAlignment.MiddleRight
        };

        header.Controls.Add(lblUser);
        header.Controls.Add(lblHeader);

        _sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 225,
            BackColor = UI.SidebarBg,
            Padding = new Padding(0, 14, 0, 14)
        };

        _contentHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UI.ContentBg,
            Padding = new Padding(20)
        };

        BuildSidebar();

        Controls.Add(_contentHost);
        Controls.Add(_sidebar);
        Controls.Add(header);

        ShowPage(_homePage, _navButtons[0]);
    }

    private void BuildSidebar()
    {
        var items = new (string Label, Action OnClick, bool IsDanger)[]
        {
            ("HOME", () => ShowPage(_homePage), false),
            ("ADD Room", () => ShowPage(_addRoomPage), false),
            ("ADD Doctor", () => ShowPage(_addDoctorPage), false),
            ("ADD Patient", () => ShowPage(_addPatientPage), false),
            ("Bill", () => ShowPage(_billPage), false),
            ("Payment", () => ShowPage(_paymentPage), false),
            ("Report", () => ShowPage(_adminReportsPage), false),
            ("Log Out", HandleLogout, false),
            ("EXIT", HandleExit, true)
        };

        // Dock=Top adds in reverse visual order unless we reverse or add to a FlowLayoutPanel
        var stack = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UI.SidebarBg
        };

        foreach (var (label, onClick, isDanger) in items)
        {
            var btn = new Button
            {
                Text = "   " + label,
                Width = 225,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                BackColor = UI.SidebarBg,
                ForeColor = isDanger ? ColorTranslator.FromHtml("#FCA5A5") : Color.White,
                Font = UI.FontBold,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 0, 2)
            };
            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter += (_, _) =>
            {
                if (btn != _activeButton)
                    btn.BackColor = UI.SidebarHover;
            };
            btn.MouseLeave += (_, _) =>
            {
                if (btn != _activeButton)
                    btn.BackColor = UI.SidebarBg;
            };
            btn.Click += (_, _) =>
            {
                if (!isDanger && label != "Log Out")
                {
                    SetActiveButton(btn);
                }
                onClick();
            };

            _navButtons.Add(btn);
            stack.Controls.Add(btn);
        }

        _sidebar.Controls.Add(stack);
    }

    private void SetActiveButton(Button btn)
    {
        if (_activeButton is not null)
        {
            _activeButton.BackColor = UI.SidebarBg;
        }
        _activeButton = btn;
        _activeButton.BackColor = UI.Primary;
    }

    private void ShowPage<T>(T page, Button? navBtn = null) where T : Form, IPageForm
    {
        if (navBtn is not null)
        {
            SetActiveButton(navBtn);
        }

        _contentHost.Controls.Clear();
        page.TopLevel = false;
        page.FormBorderStyle = FormBorderStyle.None;
        page.Dock = DockStyle.Fill;
        _contentHost.Controls.Add(page);
        page.Show();
        page.LoadData();
    }

    private void HandleLogout()
    {
        if (UI.Confirm("Are you sure you want to log out?"))
        {
            DialogResult = DialogResult.Retry;
            Close();
        }
    }

    private void InitializeComponent()
    {

    }

    private void HandleExit()
    {
        if (UI.Confirm("Exit Doldam Hospital Management System?"))
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
