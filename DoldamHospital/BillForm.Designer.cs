#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DoldamHospital;

partial class BillForm
{
    private IContainer? components = null;

    private Label _lblTitle = null!;
    private GroupBox _formBox = null!;
    private Label _lblPatient = null!;
    private ComboBox _cboPatient = null!;
    private Label _lblDays = null!;
    private NumericUpDown _numDays = null!;
    private Label _lblAmount = null!;
    private TextBox _txtAmount = null!;
    private Button _btnSave = null!;
    private Panel _gridPanel = null!;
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
        _lblDays = new Label();
        _numDays = new NumericUpDown();
        _lblAmount = new Label();
        _txtAmount = new TextBox();
        _btnSave = new Button();
        _gridPanel = new Panel();
        _grid = new DataGridView();
        _formBox.SuspendLayout();
        ((ISupportInitialize)_numDays).BeginInit();
        _gridPanel.SuspendLayout();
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
        _lblTitle.Size = new Size(136, 25);
        _lblTitle.TabIndex = 2;
        _lblTitle.Text = "Patient Billing";
        // 
        // _formBox
        // 
        _formBox.BackColor = Color.White;
        _formBox.Controls.Add(_lblPatient);
        _formBox.Controls.Add(_cboPatient);
        _formBox.Controls.Add(_lblDays);
        _formBox.Controls.Add(_numDays);
        _formBox.Controls.Add(_lblAmount);
        _formBox.Controls.Add(_txtAmount);
        _formBox.Controls.Add(_btnSave);
        _formBox.Dock = DockStyle.Top;
        _formBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _formBox.ForeColor = Color.FromArgb(0, 96, 48);
        _formBox.Location = new Point(0, 25);
        _formBox.Name = "_formBox";
        _formBox.Padding = new Padding(14);
        _formBox.Size = new Size(880, 112);
        _formBox.TabIndex = 1;
        _formBox.TabStop = false;
        _formBox.Text = "Generate Bill";
        // 
        // _lblPatient
        // 
        _lblPatient.AutoSize = true;
        _lblPatient.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblPatient.ForeColor = Color.FromArgb(30, 41, 59);
        _lblPatient.Location = new Point(16, 32);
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
        _cboPatient.Location = new Point(16, 58);
        _cboPatient.Name = "_cboPatient";
        _cboPatient.Size = new Size(280, 25);
        _cboPatient.TabIndex = 1;
        _cboPatient.SelectedIndexChanged += CboPatient_SelectedIndexChanged;
        // 
        // _lblDays
        // 
        _lblDays.AutoSize = true;
        _lblDays.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblDays.ForeColor = Color.FromArgb(30, 41, 59);
        _lblDays.Location = new Point(316, 32);
        _lblDays.Name = "_lblDays";
        _lblDays.Size = new Size(45, 19);
        _lblDays.TabIndex = 2;
        _lblDays.Text = "Days:";
        // 
        // _numDays
        // 
        _numDays.Font = new Font("Segoe UI", 10F);
        _numDays.Location = new Point(316, 58);
        _numDays.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
        _numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numDays.Name = "_numDays";
        _numDays.Size = new Size(100, 25);
        _numDays.TabIndex = 3;
        _numDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
        _numDays.ValueChanged += NumDays_ValueChanged;
        // 
        // _lblAmount
        // 
        _lblAmount.AutoSize = true;
        _lblAmount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblAmount.ForeColor = Color.FromArgb(30, 41, 59);
        _lblAmount.Location = new Point(436, 32);
        _lblAmount.Name = "_lblAmount";
        _lblAmount.Size = new Size(134, 19);
        _lblAmount.TabIndex = 4;
        _lblAmount.Text = "Amount (Editable):";
        // 
        // _txtAmount
        // 
        _txtAmount.BackColor = Color.White;
        _txtAmount.BorderStyle = BorderStyle.FixedSingle;
        _txtAmount.Font = new Font("Segoe UI", 10F);
        _txtAmount.ForeColor = Color.FromArgb(30, 41, 59);
        _txtAmount.Location = new Point(436, 58);
        _txtAmount.Name = "_txtAmount";
        _txtAmount.Size = new Size(160, 25);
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
        _btnSave.Location = new Point(618, 53);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(125, 34);
        _btnSave.TabIndex = 6;
        _btnSave.Text = "Save Bill";
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += OnSaveClick;
        // 
        // _gridPanel
        // 
        _gridPanel.Controls.Add(_grid);
        _gridPanel.Dock = DockStyle.Fill;
        _gridPanel.Location = new Point(0, 137);
        _gridPanel.Name = "_gridPanel";
        _gridPanel.Padding = new Padding(0, 12, 0, 0);
        _gridPanel.Size = new Size(880, 463);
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
        _grid.Location = new Point(0, 12);
        _grid.MultiSelect = false;
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowTemplate.Height = 32;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(880, 451);
        _grid.TabIndex = 0;
        // 
        // BillForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 246);
        ClientSize = new Size(880, 600);
        Controls.Add(_gridPanel);
        Controls.Add(_formBox);
        Controls.Add(_lblTitle);
        FormBorderStyle = FormBorderStyle.None;
        Name = "BillForm";
        Text = "Patient Billing";
        _formBox.ResumeLayout(false);
        _formBox.PerformLayout();
        ((ISupportInitialize)_numDays).EndInit();
        _gridPanel.ResumeLayout(false);
        ((ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
