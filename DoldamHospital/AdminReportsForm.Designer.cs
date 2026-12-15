#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DoldamHospital;

partial class AdminReportsForm
{
    private IContainer? components = null;

    private Panel _topBar = null!;
    private Label _lblTitle = null!;
    private Button _btnRefresh = null!;
    private Panel _gridPanel = null!;
    private FlowLayoutPanel _searchBar = null!;
    private Label _lblSearch = null!;
    private TextBox _txtSearch = null!;
    private Button _btnSearch = null!;
    private Button _btnReset = null!;
    private DataGridView _grid = null!;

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
        var headerStyle = new DataGridViewCellStyle();
        var altRowStyle = new DataGridViewCellStyle();
        var defaultRowStyle = new DataGridViewCellStyle();

        _topBar = new Panel();
        _lblTitle = new Label();
        _btnRefresh = new Button();
        _gridPanel = new Panel();
        _searchBar = new FlowLayoutPanel();
        _lblSearch = new Label();
        _txtSearch = new TextBox();
        _btnSearch = new Button();
        _btnReset = new Button();
        _grid = new DataGridView();

        _topBar.SuspendLayout();
        _gridPanel.SuspendLayout();
        _searchBar.SuspendLayout();
        ((ISupportInitialize)_grid).BeginInit();
        SuspendLayout();

        // _topBar
        _topBar.Dock = DockStyle.Top;
        _topBar.Height = 46;
        _topBar.Controls.Add(_lblTitle);
        _topBar.Controls.Add(_btnRefresh);

        // _lblTitle
        _lblTitle.AutoSize = true;
        _lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(0, 96, 48);
        _lblTitle.Location = new Point(0, 6);
        _lblTitle.Text = "Financial Reports";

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

        // _gridPanel
        _gridPanel.Dock = DockStyle.Fill;
        _gridPanel.Padding = new Padding(0, 8, 0, 0);
        _gridPanel.Controls.Add(_grid);
        _gridPanel.Controls.Add(_searchBar);

        // _searchBar
        _searchBar.Dock = DockStyle.Top;
        _searchBar.Height = 44;
        _searchBar.Padding = new Padding(0, 2, 0, 4);
        _searchBar.Controls.Add(_lblSearch);
        _searchBar.Controls.Add(_txtSearch);
        _searchBar.Controls.Add(_btnSearch);
        _searchBar.Controls.Add(_btnReset);

        _lblSearch.AutoSize = true;
        _lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblSearch.ForeColor = Color.FromArgb(30, 41, 59);
        _lblSearch.Margin = new Padding(0, 6, 8, 4);
        _lblSearch.Text = "Search (Patient / Doctor / Room):";

        _txtSearch.BackColor = Color.White;
        _txtSearch.BorderStyle = BorderStyle.FixedSingle;
        _txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _txtSearch.ForeColor = Color.FromArgb(30, 41, 59);
        _txtSearch.Width = 220;

        _btnSearch.BackColor = Color.FromArgb(0, 128, 64);
        _btnSearch.Cursor = Cursors.Hand;
        _btnSearch.FlatAppearance.BorderSize = 0;
        _btnSearch.FlatStyle = FlatStyle.Flat;
        _btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnSearch.ForeColor = Color.White;
        _btnSearch.Size = new Size(95, 30);
        _btnSearch.Text = "Search";
        _btnSearch.Click += BtnSearch_Click;

        _btnReset.BackColor = Color.White;
        _btnReset.Cursor = Cursors.Hand;
        _btnReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnReset.FlatAppearance.BorderSize = 1;
        _btnReset.FlatStyle = FlatStyle.Flat;
        _btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnReset.ForeColor = Color.FromArgb(30, 41, 59);
        _btnReset.Size = new Size(85, 30);
        _btnReset.Text = "Reset";
        _btnReset.Click += BtnReset_Click;

        // _grid
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.FixedSingle;
        _grid.ColumnHeadersHeight = 36;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _grid.MultiSelect = false;
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowTemplate.Height = 32;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = Color.FromArgb(0, 128, 64);
        headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        headerStyle.ForeColor = Color.White;
        headerStyle.Padding = new Padding(6, 4, 6, 4);
        _grid.ColumnHeadersDefaultCellStyle = headerStyle;

        altRowStyle.BackColor = Color.FromArgb(230, 244, 236);
        _grid.AlternatingRowsDefaultCellStyle = altRowStyle;

        defaultRowStyle.ForeColor = Color.FromArgb(30, 41, 59);
        defaultRowStyle.Padding = new Padding(4, 2, 4, 2);
        defaultRowStyle.SelectionBackColor = Color.FromArgb(183, 228, 204);
        defaultRowStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
        _grid.DefaultCellStyle = defaultRowStyle;

        // AdminReportsForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 246);
        ClientSize = new Size(880, 600);
        Controls.Add(_gridPanel);
        Controls.Add(_topBar);
        FormBorderStyle = FormBorderStyle.None;
        Name = "AdminReportsForm";
        Text = "Financial Reports";

        _topBar.ResumeLayout(false);
        _topBar.PerformLayout();
        _gridPanel.ResumeLayout(false);
        _searchBar.ResumeLayout(false);
        _searchBar.PerformLayout();
        ((ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }

    #endregion
}
