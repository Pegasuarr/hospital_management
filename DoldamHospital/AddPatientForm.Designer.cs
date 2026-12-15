#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DoldamHospital;

partial class AddPatientForm
{
    private IContainer? components = null;

    private Label _lblTitle = null!;
    private TabControl _tabs = null!;

    // Tab 1: ADD Patient Detail
    private TabPage _tabAdd = null!;
    private TableLayoutPanel _split = null!;
    private GroupBox _grpPatient = null!;
    private Label _lblName = null!;
    private TextBox _txtName = null!;
    private Label _lblGender = null!;
    private FlowLayoutPanel _genderPanel = null!;
    private RadioButton _rbMale = null!;
    private RadioButton _rbFemale = null!;
    private GroupBox _grpAgeMobile = null!;
    private Label _lblAge = null!;
    private TextBox _txtAge = null!;
    private Label _lblMobile = null!;
    private TextBox _txtMobile = null!;

    private GroupBox _grpAdmit = null!;
    private Label _lblDisease = null!;
    private TextBox _txtDisease = null!;
    private Label _lblDoctor = null!;
    private ComboBox _cboDoctor = null!;
    private Label _lblRoom = null!;
    private ComboBox _cboRoom = null!;
    private Label _lblEstBill = null!;
    private TextBox _txtEstBill = null!;

    private FlowLayoutPanel _actionBar = null!;
    private Button _btnAdmit = null!;
    private Button _btnClear = null!;

    // Tab 2: Patient Reports
    private TabPage _tabReports = null!;
    private FlowLayoutPanel _searchBar = null!;
    private Label _lblSearch = null!;
    private TextBox _txtSearch = null!;
    private Button _btnSearch = null!;
    private Button _btnReset = null!;
    private Button _btnEditPatient = null!;
    private Panel _reportsGridWrap = null!;
    private DataGridView _gridReports = null!;

    // Tab 3: Delete Record
    private TabPage _tabDelete = null!;
    private FlowLayoutPanel _delBar = null!;
    private TextBox _txtDelSearch = null!;
    private Button _btnDelSearch = null!;
    private Button _btnDelReset = null!;
    private Button _btnDelete = null!;
    private Label _lblDelHint = null!;
    private Panel _delGridWrap = null!;
    private DataGridView _gridDelete = null!;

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
        var reportHeaderStyle = new DataGridViewCellStyle();
        var reportAltRowStyle = new DataGridViewCellStyle();
        var reportDefaultRowStyle = new DataGridViewCellStyle();
        var deleteHeaderStyle = new DataGridViewCellStyle();
        var deleteAltRowStyle = new DataGridViewCellStyle();
        var deleteDefaultRowStyle = new DataGridViewCellStyle();

        _lblTitle = new Label();
        _tabs = new TabControl();

        _tabAdd = new TabPage();
        _split = new TableLayoutPanel();
        _grpPatient = new GroupBox();
        _lblName = new Label();
        _txtName = new TextBox();
        _lblGender = new Label();
        _genderPanel = new FlowLayoutPanel();
        _rbMale = new RadioButton();
        _rbFemale = new RadioButton();
        _grpAgeMobile = new GroupBox();
        _lblAge = new Label();
        _txtAge = new TextBox();
        _lblMobile = new Label();
        _txtMobile = new TextBox();

        _grpAdmit = new GroupBox();
        _lblDisease = new Label();
        _txtDisease = new TextBox();
        _lblDoctor = new Label();
        _cboDoctor = new ComboBox();
        _lblRoom = new Label();
        _cboRoom = new ComboBox();
        _lblEstBill = new Label();
        _txtEstBill = new TextBox();

        _actionBar = new FlowLayoutPanel();
        _btnAdmit = new Button();
        _btnClear = new Button();

        _tabReports = new TabPage();
        _searchBar = new FlowLayoutPanel();
        _lblSearch = new Label();
        _txtSearch = new TextBox();
        _btnSearch = new Button();
        _btnReset = new Button();
        _btnEditPatient = new Button();
        _reportsGridWrap = new Panel();
        _gridReports = new DataGridView();

        _tabDelete = new TabPage();
        _delBar = new FlowLayoutPanel();
        _txtDelSearch = new TextBox();
        _btnDelSearch = new Button();
        _btnDelReset = new Button();
        _btnDelete = new Button();
        _lblDelHint = new Label();
        _delGridWrap = new Panel();
        _gridDelete = new DataGridView();

        _tabs.SuspendLayout();
        _tabAdd.SuspendLayout();
        _split.SuspendLayout();
        _grpPatient.SuspendLayout();
        _genderPanel.SuspendLayout();
        _grpAgeMobile.SuspendLayout();
        _grpAdmit.SuspendLayout();
        _actionBar.SuspendLayout();
        _tabReports.SuspendLayout();
        _searchBar.SuspendLayout();
        _reportsGridWrap.SuspendLayout();
        ((ISupportInitialize)_gridReports).BeginInit();
        _tabDelete.SuspendLayout();
        _delBar.SuspendLayout();
        _delGridWrap.SuspendLayout();
        ((ISupportInitialize)_gridDelete).BeginInit();
        SuspendLayout();

        // _lblTitle
        _lblTitle.AutoSize = true;
        _lblTitle.Dock = DockStyle.Top;
        _lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(0, 96, 48);
        _lblTitle.Margin = new Padding(0, 0, 0, 12);
        _lblTitle.Text = "Patient Management";

        // _tabs
        _tabs.Dock = DockStyle.Fill;
        _tabs.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _tabs.Controls.Add(_tabAdd);
        _tabs.Controls.Add(_tabReports);
        _tabs.Controls.Add(_tabDelete);
        _tabs.SelectedIndexChanged += Tabs_SelectedIndexChanged;

        // _tabAdd
        _tabAdd.BackColor = Color.FromArgb(244, 247, 246);
        _tabAdd.Padding = new Padding(12);
        _tabAdd.Text = "ADD Patient Detail";
        _tabAdd.Controls.Add(_actionBar);
        _tabAdd.Controls.Add(_split);

        // _split
        _split.ColumnCount = 2;
        _split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _split.Dock = DockStyle.Top;
        _split.Height = 250;
        _split.RowCount = 1;
        _split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _split.Controls.Add(_grpPatient, 0, 0);
        _split.Controls.Add(_grpAdmit, 1, 0);

        // _grpPatient
        _grpPatient.BackColor = Color.White;
        _grpPatient.Dock = DockStyle.Fill;
        _grpPatient.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _grpPatient.ForeColor = Color.FromArgb(0, 96, 48);
        _grpPatient.Margin = new Padding(0, 0, 10, 0);
        _grpPatient.Padding = new Padding(14);
        _grpPatient.Text = "ADD Patient Form";
        _grpPatient.Controls.Add(_lblName);
        _grpPatient.Controls.Add(_txtName);
        _grpPatient.Controls.Add(_lblGender);
        _grpPatient.Controls.Add(_genderPanel);
        _grpPatient.Controls.Add(_grpAgeMobile);

        _lblName.AutoSize = true;
        _lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblName.ForeColor = Color.FromArgb(30, 41, 59);
        _lblName.Location = new Point(16, 29);
        _lblName.Text = "Full Name:";

        _txtName.BackColor = Color.White;
        _txtName.BorderStyle = BorderStyle.FixedSingle;
        _txtName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _txtName.ForeColor = Color.FromArgb(30, 41, 59);
        _txtName.Location = new Point(132, 26);
        _txtName.Width = 260;

        _lblGender.AutoSize = true;
        _lblGender.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblGender.ForeColor = Color.FromArgb(30, 41, 59);
        _lblGender.Location = new Point(16, 67);
        _lblGender.Text = "Gender:";

        _genderPanel.Location = new Point(132, 64);
        _genderPanel.Margin = new Padding(0);
        _genderPanel.Size = new Size(200, 28);
        _genderPanel.WrapContents = false;
        _genderPanel.Controls.Add(_rbMale);
        _genderPanel.Controls.Add(_rbFemale);

        _rbMale.AutoSize = true;
        _rbMale.Checked = true;
        _rbMale.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _rbMale.ForeColor = Color.FromArgb(30, 41, 59);
        _rbMale.Text = "Male";

        _rbFemale.AutoSize = true;
        _rbFemale.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _rbFemale.ForeColor = Color.FromArgb(30, 41, 59);
        _rbFemale.Text = "Female";

        _grpAgeMobile.BackColor = Color.White;
        _grpAgeMobile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _grpAgeMobile.ForeColor = Color.FromArgb(0, 96, 48);
        _grpAgeMobile.Location = new Point(16, 102);
        _grpAgeMobile.Padding = new Padding(14);
        _grpAgeMobile.Size = new Size(400, 104);
        _grpAgeMobile.Text = "Age & Mobile Phone";
        _grpAgeMobile.Controls.Add(_txtAge);
        _grpAgeMobile.Controls.Add(_txtMobile);
        _grpAgeMobile.Controls.Add(_lblAge);
        _grpAgeMobile.Controls.Add(_lblMobile);

        _lblAge.AutoSize = true;
        _lblAge.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblAge.ForeColor = Color.FromArgb(30, 41, 59);
        _lblAge.Location = new Point(14, 28);
        _lblAge.Text = "Age:";

        _txtAge.BackColor = Color.White;
        _txtAge.BorderStyle = BorderStyle.FixedSingle;
        _txtAge.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _txtAge.ForeColor = Color.FromArgb(30, 41, 59);
        _txtAge.Location = new Point(136, 25);
        _txtAge.Width = 90;

        _lblMobile.AutoSize = true;
        _lblMobile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblMobile.ForeColor = Color.FromArgb(30, 41, 59);
        _lblMobile.Location = new Point(14, 64);
        _lblMobile.Text = "Mobile Phone:";

        _txtMobile.BackColor = Color.White;
        _txtMobile.BorderStyle = BorderStyle.FixedSingle;
        _txtMobile.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _txtMobile.ForeColor = Color.FromArgb(30, 41, 59);
        _txtMobile.Location = new Point(136, 61);
        _txtMobile.Width = 160;

        // _grpAdmit
        _grpAdmit.BackColor = Color.White;
        _grpAdmit.Dock = DockStyle.Fill;
        _grpAdmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _grpAdmit.ForeColor = Color.FromArgb(0, 96, 48);
        _grpAdmit.Margin = new Padding(10, 0, 0, 0);
        _grpAdmit.Padding = new Padding(14);
        _grpAdmit.Text = "Patient Admit Detail";
        _grpAdmit.Controls.Add(_lblDisease);
        _grpAdmit.Controls.Add(_txtDisease);
        _grpAdmit.Controls.Add(_lblDoctor);
        _grpAdmit.Controls.Add(_cboDoctor);
        _grpAdmit.Controls.Add(_lblRoom);
        _grpAdmit.Controls.Add(_cboRoom);
        _grpAdmit.Controls.Add(_lblEstBill);
        _grpAdmit.Controls.Add(_txtEstBill);

        _lblDisease.AutoSize = true;
        _lblDisease.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblDisease.ForeColor = Color.FromArgb(30, 41, 59);
        _lblDisease.Location = new Point(16, 29);
        _lblDisease.Text = "Disease:";

        _txtDisease.BackColor = Color.White;
        _txtDisease.BorderStyle = BorderStyle.FixedSingle;
        _txtDisease.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _txtDisease.ForeColor = Color.FromArgb(30, 41, 59);
        _txtDisease.Location = new Point(132, 26);
        _txtDisease.Width = 240;

        _lblDoctor.AutoSize = true;
        _lblDoctor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblDoctor.ForeColor = Color.FromArgb(30, 41, 59);
        _lblDoctor.Location = new Point(16, 69);
        _lblDoctor.Text = "Doctor:";

        _cboDoctor.BackColor = Color.White;
        _cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboDoctor.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _cboDoctor.ForeColor = Color.FromArgb(30, 41, 59);
        _cboDoctor.FormattingEnabled = true;
        _cboDoctor.Location = new Point(132, 66);
        _cboDoctor.Width = 240;

        _lblRoom.AutoSize = true;
        _lblRoom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblRoom.ForeColor = Color.FromArgb(30, 41, 59);
        _lblRoom.Location = new Point(16, 109);
        _lblRoom.Text = "Room (Avail):";

        _cboRoom.BackColor = Color.White;
        _cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboRoom.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _cboRoom.ForeColor = Color.FromArgb(30, 41, 59);
        _cboRoom.FormattingEnabled = true;
        _cboRoom.Location = new Point(132, 106);
        _cboRoom.Width = 240;
        _cboRoom.SelectedIndexChanged += CboRoom_SelectedIndexChanged;

        _lblEstBill.AutoSize = true;
        _lblEstBill.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblEstBill.ForeColor = Color.FromArgb(30, 41, 59);
        _lblEstBill.Location = new Point(16, 149);
        _lblEstBill.Text = "Est. Bill:";

        _txtEstBill.BackColor = Color.White;
        _txtEstBill.BorderStyle = BorderStyle.FixedSingle;
        _txtEstBill.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _txtEstBill.ForeColor = Color.FromArgb(30, 41, 59);
        _txtEstBill.Location = new Point(132, 146);
        _txtEstBill.Width = 160;

        // _actionBar
        _actionBar.Dock = DockStyle.Top;
        _actionBar.Height = 54;
        _actionBar.Padding = new Padding(0, 12, 0, 0);
        _actionBar.Controls.Add(_btnAdmit);
        _actionBar.Controls.Add(_btnClear);

        _btnAdmit.BackColor = Color.FromArgb(0, 128, 64);
        _btnAdmit.Cursor = Cursors.Hand;
        _btnAdmit.FlatAppearance.BorderSize = 0;
        _btnAdmit.FlatStyle = FlatStyle.Flat;
        _btnAdmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnAdmit.ForeColor = Color.White;
        _btnAdmit.Size = new Size(150, 38);
        _btnAdmit.Text = "Admit Patient";
        _btnAdmit.Click += OnAdmitClick;

        _btnClear.BackColor = Color.White;
        _btnClear.Cursor = Cursors.Hand;
        _btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnClear.FlatAppearance.BorderSize = 1;
        _btnClear.FlatStyle = FlatStyle.Flat;
        _btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnClear.ForeColor = Color.FromArgb(30, 41, 59);
        _btnClear.Size = new Size(120, 38);
        _btnClear.Text = "Clear Form";
        _btnClear.Click += OnClearPatientClick;

        // _tabReports
        _tabReports.BackColor = Color.FromArgb(244, 247, 246);
        _tabReports.Padding = new Padding(12);
        _tabReports.Text = "Patient Reports";
        _tabReports.Controls.Add(_reportsGridWrap);
        _tabReports.Controls.Add(_searchBar);

        _searchBar.Dock = DockStyle.Top;
        _searchBar.Height = 48;
        _searchBar.Padding = new Padding(0, 4, 0, 4);
        _searchBar.Controls.Add(_lblSearch);
        _searchBar.Controls.Add(_txtSearch);
        _searchBar.Controls.Add(_btnSearch);
        _searchBar.Controls.Add(_btnReset);
        _searchBar.Controls.Add(_btnEditPatient);

        _lblSearch.AutoSize = true;
        _lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblSearch.ForeColor = Color.FromArgb(30, 41, 59);
        _lblSearch.Margin = new Padding(0, 6, 8, 4);
        _lblSearch.Text = "Search:";

        _txtSearch.BackColor = Color.White;
        _txtSearch.BorderStyle = BorderStyle.FixedSingle;
        _txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _txtSearch.ForeColor = Color.FromArgb(30, 41, 59);
        _txtSearch.Width = 240;

        _btnSearch.BackColor = Color.FromArgb(0, 128, 64);
        _btnSearch.Cursor = Cursors.Hand;
        _btnSearch.FlatAppearance.BorderSize = 0;
        _btnSearch.FlatStyle = FlatStyle.Flat;
        _btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnSearch.ForeColor = Color.White;
        _btnSearch.Size = new Size(100, 32);
        _btnSearch.Text = "Search";
        _btnSearch.Click += BtnSearch_Click;

        _btnReset.BackColor = Color.White;
        _btnReset.Cursor = Cursors.Hand;
        _btnReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnReset.FlatAppearance.BorderSize = 1;
        _btnReset.FlatStyle = FlatStyle.Flat;
        _btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnReset.ForeColor = Color.FromArgb(30, 41, 59);
        _btnReset.Size = new Size(90, 32);
        _btnReset.Text = "Reset";
        _btnReset.Click += BtnReset_Click;

        _btnEditPatient.BackColor = Color.FromArgb(0, 96, 48);
        _btnEditPatient.Cursor = Cursors.Hand;
        _btnEditPatient.FlatAppearance.BorderSize = 0;
        _btnEditPatient.FlatStyle = FlatStyle.Flat;
        _btnEditPatient.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnEditPatient.ForeColor = Color.White;
        _btnEditPatient.Size = new Size(130, 32);
        _btnEditPatient.Text = "Edit Selected";
        _btnEditPatient.Click += BtnEditPatient_Click;

        _reportsGridWrap.Dock = DockStyle.Fill;
        _reportsGridWrap.Padding = new Padding(0, 8, 0, 0);
        _reportsGridWrap.Controls.Add(_gridReports);

        _gridReports.AllowUserToAddRows = false;
        _gridReports.AllowUserToDeleteRows = false;
        _gridReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridReports.BackgroundColor = Color.White;
        _gridReports.BorderStyle = BorderStyle.FixedSingle;
        _gridReports.ColumnHeadersHeight = 36;
        _gridReports.Dock = DockStyle.Fill;
        _gridReports.EnableHeadersVisualStyles = false;
        _gridReports.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _gridReports.MultiSelect = false;
        _gridReports.ReadOnly = true;
        _gridReports.RowHeadersVisible = false;
        _gridReports.RowTemplate.Height = 32;
        _gridReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        reportHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        reportHeaderStyle.BackColor = Color.FromArgb(0, 128, 64);
        reportHeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        reportHeaderStyle.ForeColor = Color.White;
        reportHeaderStyle.Padding = new Padding(6, 4, 6, 4);
        _gridReports.ColumnHeadersDefaultCellStyle = reportHeaderStyle;

        reportAltRowStyle.BackColor = Color.FromArgb(230, 244, 236);
        _gridReports.AlternatingRowsDefaultCellStyle = reportAltRowStyle;

        reportDefaultRowStyle.ForeColor = Color.FromArgb(30, 41, 59);
        reportDefaultRowStyle.Padding = new Padding(4, 2, 4, 2);
        reportDefaultRowStyle.SelectionBackColor = Color.FromArgb(183, 228, 204);
        reportDefaultRowStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
        _gridReports.DefaultCellStyle = reportDefaultRowStyle;
        _gridReports.CellDoubleClick += GridReports_CellDoubleClick;

        // _tabDelete
        _tabDelete.BackColor = Color.FromArgb(244, 247, 246);
        _tabDelete.Padding = new Padding(12);
        _tabDelete.Text = "Delete Record";
        _tabDelete.Controls.Add(_delGridWrap);
        _tabDelete.Controls.Add(_delBar);

        _delBar.Dock = DockStyle.Top;
        _delBar.Height = 50;
        _delBar.Padding = new Padding(0, 4, 0, 4);
        _delBar.Controls.Add(_txtDelSearch);
        _delBar.Controls.Add(_btnDelSearch);
        _delBar.Controls.Add(_btnDelReset);
        _delBar.Controls.Add(_btnDelete);
        _delBar.Controls.Add(_lblDelHint);

        _txtDelSearch.BackColor = Color.White;
        _txtDelSearch.BorderStyle = BorderStyle.FixedSingle;
        _txtDelSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _txtDelSearch.ForeColor = Color.FromArgb(30, 41, 59);
        _txtDelSearch.PlaceholderText = "Search patient name or mobile...";
        _txtDelSearch.Width = 220;

        _btnDelSearch.BackColor = Color.FromArgb(0, 128, 64);
        _btnDelSearch.Cursor = Cursors.Hand;
        _btnDelSearch.FlatAppearance.BorderSize = 0;
        _btnDelSearch.FlatStyle = FlatStyle.Flat;
        _btnDelSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnDelSearch.ForeColor = Color.White;
        _btnDelSearch.Size = new Size(90, 34);
        _btnDelSearch.Text = "Search";
        _btnDelSearch.Click += BtnDelSearch_Click;

        _btnDelReset.BackColor = Color.White;
        _btnDelReset.Cursor = Cursors.Hand;
        _btnDelReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnDelReset.FlatAppearance.BorderSize = 1;
        _btnDelReset.FlatStyle = FlatStyle.Flat;
        _btnDelReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnDelReset.ForeColor = Color.FromArgb(30, 41, 59);
        _btnDelReset.Size = new Size(80, 34);
        _btnDelReset.Text = "Reset";
        _btnDelReset.Click += BtnDelReset_Click;

        _btnDelete.BackColor = Color.FromArgb(220, 38, 38);
        _btnDelete.Cursor = Cursors.Hand;
        _btnDelete.FlatAppearance.BorderSize = 0;
        _btnDelete.FlatStyle = FlatStyle.Flat;
        _btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnDelete.ForeColor = Color.White;
        _btnDelete.Size = new Size(150, 34);
        _btnDelete.Text = "Delete Selected";
        _btnDelete.Click += OnDeleteClick;

        _lblDelHint.AutoSize = true;
        _lblDelHint.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _lblDelHint.ForeColor = Color.FromArgb(30, 41, 59);
        _lblDelHint.Margin = new Padding(0, 6, 8, 4);
        _lblDelHint.Text = "Select a patient row below and click Delete to remove the record and free their room.";

        _delGridWrap.Dock = DockStyle.Fill;
        _delGridWrap.Padding = new Padding(0, 8, 0, 0);
        _delGridWrap.Controls.Add(_gridDelete);

        _gridDelete.AllowUserToAddRows = false;
        _gridDelete.AllowUserToDeleteRows = false;
        _gridDelete.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridDelete.BackgroundColor = Color.White;
        _gridDelete.BorderStyle = BorderStyle.FixedSingle;
        _gridDelete.ColumnHeadersHeight = 36;
        _gridDelete.Dock = DockStyle.Fill;
        _gridDelete.EnableHeadersVisualStyles = false;
        _gridDelete.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _gridDelete.MultiSelect = false;
        _gridDelete.ReadOnly = true;
        _gridDelete.RowHeadersVisible = false;
        _gridDelete.RowTemplate.Height = 32;
        _gridDelete.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        deleteHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        deleteHeaderStyle.BackColor = Color.FromArgb(0, 128, 64);
        deleteHeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        deleteHeaderStyle.ForeColor = Color.White;
        deleteHeaderStyle.Padding = new Padding(6, 4, 6, 4);
        _gridDelete.ColumnHeadersDefaultCellStyle = deleteHeaderStyle;

        deleteAltRowStyle.BackColor = Color.FromArgb(230, 244, 236);
        _gridDelete.AlternatingRowsDefaultCellStyle = deleteAltRowStyle;

        deleteDefaultRowStyle.ForeColor = Color.FromArgb(30, 41, 59);
        deleteDefaultRowStyle.Padding = new Padding(4, 2, 4, 2);
        deleteDefaultRowStyle.SelectionBackColor = Color.FromArgb(183, 228, 204);
        deleteDefaultRowStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
        _gridDelete.DefaultCellStyle = deleteDefaultRowStyle;

        // AddPatientForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 246);
        ClientSize = new Size(920, 620);
        Controls.Add(_tabs);
        Controls.Add(_lblTitle);
        FormBorderStyle = FormBorderStyle.None;
        Name = "AddPatientForm";
        Text = "Patient Management";

        _tabs.ResumeLayout(false);
        _tabAdd.ResumeLayout(false);
        _split.ResumeLayout(false);
        _grpPatient.ResumeLayout(false);
        _grpPatient.PerformLayout();
        _genderPanel.ResumeLayout(false);
        _genderPanel.PerformLayout();
        _grpAgeMobile.ResumeLayout(false);
        _grpAgeMobile.PerformLayout();
        _grpAdmit.ResumeLayout(false);
        _grpAdmit.PerformLayout();
        _actionBar.ResumeLayout(false);
        _tabReports.ResumeLayout(false);
        _searchBar.ResumeLayout(false);
        _searchBar.PerformLayout();
        _reportsGridWrap.ResumeLayout(false);
        ((ISupportInitialize)_gridReports).EndInit();
        _tabDelete.ResumeLayout(false);
        _delBar.ResumeLayout(false);
        _delBar.PerformLayout();
        _delGridWrap.ResumeLayout(false);
        ((ISupportInitialize)_gridDelete).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
