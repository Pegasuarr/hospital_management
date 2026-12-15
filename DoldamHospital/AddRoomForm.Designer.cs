#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DoldamHospital;

partial class AddRoomForm
{
    private IContainer? components = null;

    private Label _lblTitle = null!;
    private GroupBox _formBox = null!;
    private Label _lblNo = null!;
    private TextBox _txtRoomNo = null!;
    private Label _lblType = null!;
    private ComboBox _cboType = null!;
    private Label _lblPrice = null!;
    private TextBox _txtPrice = null!;
    private Button _btnSave = null!;
    private Button _btnClear = null!;
    private Button _btnDelete = null!;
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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        _lblTitle = new Label();
        _formBox = new GroupBox();
        _lblNo = new Label();
        _txtRoomNo = new TextBox();
        _lblType = new Label();
        _cboType = new ComboBox();
        _lblPrice = new Label();
        _txtPrice = new TextBox();
        _btnSave = new Button();
        _btnClear = new Button();
        _btnDelete = new Button();
        _gridPanel = new Panel();
        _searchBar = new FlowLayoutPanel();
        _lblSearch = new Label();
        _txtSearch = new TextBox();
        _btnSearch = new Button();
        _btnReset = new Button();
        _grid = new DataGridView();
        _formBox.SuspendLayout();
        _gridPanel.SuspendLayout();
        _searchBar.SuspendLayout();
        ((ISupportInitialize)_grid).BeginInit();
        SuspendLayout();
        // 
        // _lblTitle
        // 
        _lblTitle.AutoSize = true;
        _lblTitle.Dock = DockStyle.Top;
        _lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(0, 96, 48);
        _lblTitle.Location = new Point(0, 0);
        _lblTitle.Margin = new Padding(0, 0, 0, 12);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Size = new Size(150, 25);
        _lblTitle.TabIndex = 2;
        _lblTitle.Text = "Manage Rooms";
        // 
        // _formBox
        // 
        _formBox.BackColor = Color.White;
        _formBox.Controls.Add(_lblNo);
        _formBox.Controls.Add(_txtRoomNo);
        _formBox.Controls.Add(_lblType);
        _formBox.Controls.Add(_cboType);
        _formBox.Controls.Add(_lblPrice);
        _formBox.Controls.Add(_txtPrice);
        _formBox.Controls.Add(_btnSave);
        _formBox.Controls.Add(_btnClear);
        _formBox.Controls.Add(_btnDelete);
        _formBox.Dock = DockStyle.Top;
        _formBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _formBox.ForeColor = Color.FromArgb(0, 96, 48);
        _formBox.Location = new Point(0, 25);
        _formBox.Name = "_formBox";
        _formBox.Padding = new Padding(14);
        _formBox.Size = new Size(880, 110);
        _formBox.TabIndex = 1;
        _formBox.TabStop = false;
        _formBox.Text = "Add New Room";
        // 
        // _lblNo
        // 
        _lblNo.AutoSize = true;
        _lblNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblNo.ForeColor = Color.FromArgb(30, 41, 59);
        _lblNo.Location = new Point(16, 32);
        _lblNo.Name = "_lblNo";
        _lblNo.Size = new Size(77, 19);
        _lblNo.TabIndex = 0;
        _lblNo.Text = "Room No:";
        // 
        // _txtRoomNo
        // 
        _txtRoomNo.BackColor = Color.White;
        _txtRoomNo.BorderStyle = BorderStyle.FixedSingle;
        _txtRoomNo.Font = new Font("Segoe UI", 10F);
        _txtRoomNo.ForeColor = Color.FromArgb(30, 41, 59);
        _txtRoomNo.Location = new Point(16, 58);
        _txtRoomNo.Name = "_txtRoomNo";
        _txtRoomNo.Size = new Size(160, 25);
        _txtRoomNo.TabIndex = 1;
        // 
        // _lblType
        // 
        _lblType.AutoSize = true;
        _lblType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblType.ForeColor = Color.FromArgb(30, 41, 59);
        _lblType.Location = new Point(196, 32);
        _lblType.Name = "_lblType";
        _lblType.Size = new Size(89, 19);
        _lblType.TabIndex = 2;
        _lblType.Text = "Room Type:";
        // 
        // _cboType
        // 
        _cboType.BackColor = Color.White;
        _cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboType.Font = new Font("Segoe UI", 10F);
        _cboType.ForeColor = Color.FromArgb(30, 41, 59);
        _cboType.FormattingEnabled = true;
        _cboType.Items.AddRange(new object[] { "General", "Semi-Private", "Private", "ICU", "Deluxe" });
        _cboType.Location = new Point(196, 58);
        _cboType.Name = "_cboType";
        _cboType.Size = new Size(180, 25);
        _cboType.TabIndex = 3;
        // 
        // _lblPrice
        // 
        _lblPrice.AutoSize = true;
        _lblPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblPrice.ForeColor = Color.FromArgb(30, 41, 59);
        _lblPrice.Location = new Point(396, 32);
        _lblPrice.Name = "_lblPrice";
        _lblPrice.Size = new Size(87, 19);
        _lblPrice.TabIndex = 4;
        _lblPrice.Text = "Price / Day:";
        // 
        // _txtPrice
        // 
        _txtPrice.BackColor = Color.White;
        _txtPrice.BorderStyle = BorderStyle.FixedSingle;
        _txtPrice.Font = new Font("Segoe UI", 10F);
        _txtPrice.ForeColor = Color.FromArgb(30, 41, 59);
        _txtPrice.Location = new Point(396, 58);
        _txtPrice.Name = "_txtPrice";
        _txtPrice.Size = new Size(150, 25);
        _txtPrice.TabIndex = 5;
        // 
        // _btnSave
        // 
        _btnSave.BackColor = Color.FromArgb(0, 128, 64);
        _btnSave.Cursor = Cursors.Hand;
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnSave.ForeColor = Color.White;
        _btnSave.Location = new Point(568, 53);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(130, 34);
        _btnSave.TabIndex = 6;
        _btnSave.Text = "Add Room";
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += OnSaveClick;
        // 
        // _btnClear
        // 
        _btnClear.BackColor = Color.White;
        _btnClear.Cursor = Cursors.Hand;
        _btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnClear.FlatStyle = FlatStyle.Flat;
        _btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnClear.ForeColor = Color.FromArgb(30, 41, 59);
        _btnClear.Location = new Point(708, 53);
        _btnClear.Name = "_btnClear";
        _btnClear.Size = new Size(95, 34);
        _btnClear.TabIndex = 7;
        _btnClear.Text = "Clear";
        _btnClear.UseVisualStyleBackColor = false;
        _btnClear.Click += OnClearClick;
        // 
        // _btnDelete
        // 
        _btnDelete.BackColor = Color.FromArgb(220, 38, 38);
        _btnDelete.Cursor = Cursors.Hand;
        _btnDelete.FlatAppearance.BorderSize = 0;
        _btnDelete.FlatStyle = FlatStyle.Flat;
        _btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnDelete.ForeColor = Color.White;
        _btnDelete.Location = new Point(813, 53);
        _btnDelete.Name = "_btnDelete";
        _btnDelete.Size = new Size(105, 34);
        _btnDelete.TabIndex = 8;
        _btnDelete.Text = "Delete";
        _btnDelete.UseVisualStyleBackColor = false;
        _btnDelete.Click += OnDeleteClick;
        // 
        // _gridPanel
        // 
        _gridPanel.Controls.Add(_grid);
        _gridPanel.Controls.Add(_searchBar);
        _gridPanel.Dock = DockStyle.Fill;
        _gridPanel.Location = new Point(0, 135);
        _gridPanel.Name = "_gridPanel";
        _gridPanel.Padding = new Padding(0, 12, 0, 0);
        _gridPanel.Size = new Size(880, 465);
        _gridPanel.TabIndex = 0;
        // 
        // _searchBar
        // 
        _searchBar.Controls.Add(_lblSearch);
        _searchBar.Controls.Add(_txtSearch);
        _searchBar.Controls.Add(_btnSearch);
        _searchBar.Controls.Add(_btnReset);
        _searchBar.Dock = DockStyle.Top;
        _searchBar.Height = 44;
        _searchBar.Name = "_searchBar";
        _searchBar.Padding = new Padding(0, 2, 0, 4);
        // 
        // _lblSearch
        // 
        _lblSearch.AutoSize = true;
        _lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblSearch.ForeColor = Color.FromArgb(30, 41, 59);
        _lblSearch.Margin = new Padding(0, 6, 8, 4);
        _lblSearch.Name = "_lblSearch";
        _lblSearch.Text = "Search (Room No / Type / Status):";
        // 
        // _txtSearch
        // 
        _txtSearch.BackColor = Color.White;
        _txtSearch.BorderStyle = BorderStyle.FixedSingle;
        _txtSearch.Font = new Font("Segoe UI", 10F);
        _txtSearch.ForeColor = Color.FromArgb(30, 41, 59);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.Size = new Size(220, 25);
        // 
        // _btnSearch
        // 
        _btnSearch.BackColor = Color.FromArgb(0, 128, 64);
        _btnSearch.Cursor = Cursors.Hand;
        _btnSearch.FlatAppearance.BorderSize = 0;
        _btnSearch.FlatStyle = FlatStyle.Flat;
        _btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnSearch.ForeColor = Color.White;
        _btnSearch.Name = "_btnSearch";
        _btnSearch.Size = new Size(95, 30);
        _btnSearch.Text = "Search";
        _btnSearch.UseVisualStyleBackColor = false;
        _btnSearch.Click += OnSearchClick;
        // 
        // _btnReset
        // 
        _btnReset.BackColor = Color.White;
        _btnReset.Cursor = Cursors.Hand;
        _btnReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnReset.FlatStyle = FlatStyle.Flat;
        _btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnReset.ForeColor = Color.FromArgb(30, 41, 59);
        _btnReset.Name = "_btnReset";
        _btnReset.Size = new Size(85, 30);
        _btnReset.Text = "Reset";
        _btnReset.UseVisualStyleBackColor = false;
        _btnReset.Click += OnResetSearchClick;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(230, 244, 236);
        _grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(0, 128, 64);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.Padding = new Padding(6, 4, 6, 4);
        _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _grid.ColumnHeadersHeight = 36;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = SystemColors.Window;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
        dataGridViewCellStyle3.Padding = new Padding(4, 2, 4, 2);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(183, 228, 204);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 41, 59);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        _grid.DefaultCellStyle = dataGridViewCellStyle3;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.Font = new Font("Segoe UI", 10F);
        _grid.Location = new Point(0, 12);
        _grid.MultiSelect = false;
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowTemplate.Height = 32;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(880, 453);
        _grid.TabIndex = 0;
        _grid.CellClick += OnGridCellClick;
        // 
        // AddRoomForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 246);
        ClientSize = new Size(880, 600);
        Controls.Add(_gridPanel);
        Controls.Add(_formBox);
        Controls.Add(_lblTitle);
        FormBorderStyle = FormBorderStyle.None;
        Name = "AddRoomForm";
        Text = "Manage Rooms";
        _formBox.ResumeLayout(false);
        _formBox.PerformLayout();
        _gridPanel.ResumeLayout(false);
        _searchBar.ResumeLayout(false);
        _searchBar.PerformLayout();
        ((ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
