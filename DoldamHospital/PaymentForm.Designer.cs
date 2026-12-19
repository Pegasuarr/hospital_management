#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DoldamHospital;

partial class PaymentForm
{
    private IContainer? components = null;

    private Label _lblTitle = null!;
    private GroupBox _formBox = null!;
    private Label _lblPatient = null!;
    private ComboBox _cboPatient = null!;
    private Label _lblMethod = null!;
    private ComboBox _cboMethod = null!;
    private Label _lblAmount = null!;
    private TextBox _txtAmount = null!;
    private Button _btnSave = null!;
    private Button _btnClear = null!;
    private Button _btnDelete = null!;
    private Label _lblBilled = null!;
    private Label _lblPaid = null!;
    private Label _lblBalance = null!;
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
        _lblPatient = new Label();
        _cboPatient = new ComboBox();
        _lblMethod = new Label();
        _cboMethod = new ComboBox();
        _lblAmount = new Label();
        _txtAmount = new TextBox();
        _btnSave = new Button();
        _btnClear = new Button();
        _btnDelete = new Button();
        _lblBilled = new Label();
        _lblPaid = new Label();
        _lblBalance = new Label();
        _gridPanel = new Panel();
        _grid = new DataGridView();
        _searchBar = new FlowLayoutPanel();
        _lblSearch = new Label();
        _txtSearch = new TextBox();
        _btnSearch = new Button();
        _btnReset = new Button();
        _formBox.SuspendLayout();
        _gridPanel.SuspendLayout();
        ((ISupportInitialize)_grid).BeginInit();
        _searchBar.SuspendLayout();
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
        _lblTitle.Size = new Size(166, 25);
        _lblTitle.TabIndex = 2;
        _lblTitle.Text = "Patient Payments";
        // 
        // _formBox
        // 
        _formBox.BackColor = Color.White;
        _formBox.Controls.Add(_lblPatient);
        _formBox.Controls.Add(_cboPatient);
        _formBox.Controls.Add(_lblMethod);
        _formBox.Controls.Add(_cboMethod);
        _formBox.Controls.Add(_lblAmount);
        _formBox.Controls.Add(_txtAmount);
        _formBox.Controls.Add(_btnSave);
        _formBox.Controls.Add(_btnClear);
        _formBox.Controls.Add(_btnDelete);
        _formBox.Controls.Add(_lblBilled);
        _formBox.Controls.Add(_lblPaid);
        _formBox.Controls.Add(_lblBalance);
        _formBox.Dock = DockStyle.Top;
        _formBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _formBox.ForeColor = Color.FromArgb(0, 96, 48);
        _formBox.Location = new Point(0, 25);
        _formBox.Name = "_formBox";
        _formBox.Padding = new Padding(14);
        _formBox.Size = new Size(880, 148);
        _formBox.TabIndex = 1;
        _formBox.TabStop = false;
        _formBox.Text = "Record Payment";
        // 
        // _lblPatient
        // 
        _lblPatient.AutoSize = true;
        _lblPatient.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblPatient.ForeColor = Color.FromArgb(30, 41, 59);
        _lblPatient.Location = new Point(16, 30);
        _lblPatient.Name = "_lblPatient";
        _lblPatient.Size = new Size(60, 19);
        _lblPatient.TabIndex = 0;
        _lblPatient.Text = "Patient:";
        // 
        // _cboPatient
        // 
        _cboPatient.BackColor = Color.White;
        _cboPatient.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboPatient.Font = new Font("Segoe UI", 10F);
        _cboPatient.ForeColor = Color.FromArgb(30, 41, 59);
        _cboPatient.FormattingEnabled = true;
        _cboPatient.Location = new Point(16, 56);
        _cboPatient.Name = "_cboPatient";
        _cboPatient.Size = new Size(260, 25);
        _cboPatient.TabIndex = 1;
        _cboPatient.SelectedIndexChanged += CboPatient_SelectedIndexChanged;
        // 
        // _lblMethod
        // 
        _lblMethod.AutoSize = true;
        _lblMethod.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblMethod.ForeColor = Color.FromArgb(30, 41, 59);
        _lblMethod.Location = new Point(296, 30);
        _lblMethod.Name = "_lblMethod";
        _lblMethod.Size = new Size(65, 19);
        _lblMethod.TabIndex = 2;
        _lblMethod.Text = "Method:";
        // 
        // _cboMethod
        // 
        _cboMethod.BackColor = Color.White;
        _cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboMethod.Font = new Font("Segoe UI", 10F);
        _cboMethod.ForeColor = Color.FromArgb(30, 41, 59);
        _cboMethod.FormattingEnabled = true;
        _cboMethod.Items.AddRange(new object[] { "Cash", "Card", "UPI", "Insurance" });
        _cboMethod.Location = new Point(296, 56);
        _cboMethod.Name = "_cboMethod";
        _cboMethod.Size = new Size(160, 25);
        _cboMethod.TabIndex = 3;
        // 
        // _lblAmount
        // 
        _lblAmount.AutoSize = true;
        _lblAmount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblAmount.ForeColor = Color.FromArgb(30, 41, 59);
        _lblAmount.Location = new Point(476, 30);
        _lblAmount.Name = "_lblAmount";
        _lblAmount.Size = new Size(66, 19);
        _lblAmount.TabIndex = 4;
        _lblAmount.Text = "Amount:";
        // 
        // _txtAmount
        // 
        _txtAmount.BackColor = Color.White;
        _txtAmount.BorderStyle = BorderStyle.FixedSingle;
        _txtAmount.Font = new Font("Segoe UI", 10F);
        _txtAmount.ForeColor = Color.FromArgb(30, 41, 59);
        _txtAmount.Location = new Point(476, 56);
        _txtAmount.Name = "_txtAmount";
        _txtAmount.Size = new Size(150, 25);
        _txtAmount.TabIndex = 5;
        // 
        // _btnSave
        // 
        _btnSave.BackColor = Color.FromArgb(0, 128, 64);
        _btnSave.Cursor = Cursors.Hand;
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnSave.ForeColor = Color.White;
        _btnSave.Location = new Point(646, 51);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(140, 34);
        _btnSave.TabIndex = 6;
        _btnSave.Text = "Save Payment";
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
        _btnClear.Location = new Point(796, 51);
        _btnClear.Name = "_btnClear";
        _btnClear.Size = new Size(90, 34);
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
        _btnDelete.Location = new Point(896, 51);
        _btnDelete.Name = "_btnDelete";
        _btnDelete.Size = new Size(100, 34);
        _btnDelete.TabIndex = 8;
        _btnDelete.Text = "Delete";
        _btnDelete.UseVisualStyleBackColor = false;
        _btnDelete.Click += OnDeleteClick;
        // 
        // _lblBilled
        // 
        _lblBilled.AutoSize = true;
        _lblBilled.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblBilled.ForeColor = Color.FromArgb(30, 41, 59);
        _lblBilled.Location = new Point(16, 104);
        _lblBilled.Name = "_lblBilled";
        _lblBilled.Size = new Size(91, 19);
        _lblBilled.TabIndex = 7;
        _lblBilled.Text = "Billed: $0.00";
        // 
        // _lblPaid
        // 
        _lblPaid.AutoSize = true;
        _lblPaid.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblPaid.ForeColor = Color.FromArgb(0, 128, 64);
        _lblPaid.Location = new Point(210, 104);
        _lblPaid.Name = "_lblPaid";
        _lblPaid.Size = new Size(83, 19);
        _lblPaid.TabIndex = 8;
        _lblPaid.Text = "Paid: $0.00";
        // 
        // _lblBalance
        // 
        _lblBalance.AutoSize = true;
        _lblBalance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblBalance.ForeColor = Color.FromArgb(220, 38, 38);
        _lblBalance.Location = new Point(400, 104);
        _lblBalance.Name = "_lblBalance";
        _lblBalance.Size = new Size(105, 19);
        _lblBalance.TabIndex = 9;
        _lblBalance.Text = "Balance: $0.00";
        // 
        // _gridPanel
        // 
        _gridPanel.Controls.Add(_grid);
        _gridPanel.Controls.Add(_searchBar);
        _gridPanel.Dock = DockStyle.Fill;
        _gridPanel.Location = new Point(0, 173);
        _gridPanel.Name = "_gridPanel";
        _gridPanel.Padding = new Padding(0, 12, 0, 0);
        _gridPanel.Size = new Size(880, 427);
        _gridPanel.TabIndex = 0;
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
        _grid.Location = new Point(0, 56);
        _grid.MultiSelect = false;
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowTemplate.Height = 32;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(880, 371);
        _grid.TabIndex = 0;
        _grid.CellClick += OnGridCellClick;
        // 
        // _searchBar
        // 
        _searchBar.Controls.Add(_lblSearch);
        _searchBar.Controls.Add(_txtSearch);
        _searchBar.Controls.Add(_btnSearch);
        _searchBar.Controls.Add(_btnReset);
        _searchBar.Dock = DockStyle.Top;
        _searchBar.Location = new Point(0, 12);
        _searchBar.Name = "_searchBar";
        _searchBar.Padding = new Padding(0, 2, 0, 4);
        _searchBar.Size = new Size(880, 44);
        _searchBar.TabIndex = 1;
        // 
        // _lblSearch
        // 
        _lblSearch.AutoSize = true;
        _lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblSearch.ForeColor = Color.FromArgb(30, 41, 59);
        _lblSearch.Location = new Point(0, 8);
        _lblSearch.Margin = new Padding(0, 6, 8, 4);
        _lblSearch.Name = "_lblSearch";
        _lblSearch.Size = new Size(185, 19);
        _lblSearch.TabIndex = 0;
        _lblSearch.Text = "Search (Patient / Method):";
        // 
        // _txtSearch
        // 
        _txtSearch.BackColor = Color.White;
        _txtSearch.BorderStyle = BorderStyle.FixedSingle;
        _txtSearch.Font = new Font("Segoe UI", 10F);
        _txtSearch.ForeColor = Color.FromArgb(30, 41, 59);
        _txtSearch.Location = new Point(196, 5);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.Size = new Size(220, 25);
        _txtSearch.TabIndex = 1;
        // 
        // _btnSearch
        // 
        _btnSearch.BackColor = Color.FromArgb(0, 128, 64);
        _btnSearch.Cursor = Cursors.Hand;
        _btnSearch.FlatAppearance.BorderSize = 0;
        _btnSearch.FlatStyle = FlatStyle.Flat;
        _btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnSearch.ForeColor = Color.White;
        _btnSearch.Location = new Point(422, 5);
        _btnSearch.Name = "_btnSearch";
        _btnSearch.Size = new Size(95, 30);
        _btnSearch.TabIndex = 2;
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
        _btnReset.Location = new Point(523, 5);
        _btnReset.Name = "_btnReset";
        _btnReset.Size = new Size(85, 30);
        _btnReset.TabIndex = 3;
        _btnReset.Text = "Reset";
        _btnReset.UseVisualStyleBackColor = false;
        _btnReset.Click += OnResetSearchClick;
        // 
        // PaymentForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 246);
        ClientSize = new Size(880, 600);
        Controls.Add(_gridPanel);
        Controls.Add(_formBox);
        Controls.Add(_lblTitle);
        FormBorderStyle = FormBorderStyle.None;
        Name = "PaymentForm";
        Text = "Patient Payments";
        _formBox.ResumeLayout(false);
        _formBox.PerformLayout();
        _gridPanel.ResumeLayout(false);
        ((ISupportInitialize)_grid).EndInit();
        _searchBar.ResumeLayout(false);
        _searchBar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
