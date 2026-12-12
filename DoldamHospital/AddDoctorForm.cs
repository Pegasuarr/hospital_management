using System.Windows.Forms;

namespace DoldamHospital;

public partial class AddDoctorForm : Form, IPageForm
{
    private int? _editingId;

    public AddDoctorForm()
    {
        InitializeComponent();
        UI.EnforceDigitsOnly(_txtMobile);
    }

    public void LoadData()
    {
        try
        {
            _grid.DataSource = Db.Query(
                @"SELECT id AS ""ID"",
                         name AS ""Name"",
                         specialty AS ""Specialty"",
                         mobile AS ""Mobile""
                  FROM doctors
                  ORDER BY id DESC");
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load doctors.", ex);
        }
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        var name = _txtName.Text.Trim();
        var specialty = _txtSpecialty.Text.Trim();
        var mobile = _txtMobile.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            UI.ShowWarning("Doctor name is required.");
            _txtName.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(specialty))
        {
            UI.ShowWarning("Specialty is required.");
            _txtSpecialty.Focus();
            return;
        }
        if (!UI.IsValidMobile(mobile))
        {
            UI.ShowWarning("Please enter a valid mobile number (digits only, at least 7 digits).");
            _txtMobile.Focus();
            return;
        }

        try
        {
            if (_editingId.HasValue)
            {
                Db.Exec(
                    "UPDATE doctors SET name = @name, specialty = @spec, mobile = @mobile WHERE id = @id",
                    ("name", name),
                    ("spec", specialty),
                    ("mobile", mobile),
                    ("id", _editingId.Value));

                UI.ShowInfo($"Doctor '{name}' updated successfully.");
            }
            else
            {
                Db.Exec(
                    "INSERT INTO doctors (name, specialty, mobile) VALUES (@name, @spec, @mobile)",
                    ("name", name),
                    ("spec", specialty),
                    ("mobile", mobile));

                UI.ShowInfo($"Doctor '{name}' added successfully.");
            }

            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to save doctor.", ex);
        }
    }

    private void OnClearClick(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private void OnGridCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _grid.CurrentRow is null) return;

        _editingId = Convert.ToInt32(_grid.CurrentRow.Cells["ID"].Value);
        _txtName.Text = _grid.CurrentRow.Cells["Name"].Value?.ToString() ?? string.Empty;
        _txtSpecialty.Text = _grid.CurrentRow.Cells["Specialty"].Value?.ToString() ?? string.Empty;
        _txtMobile.Text = _grid.CurrentRow.Cells["Mobile"].Value?.ToString() ?? string.Empty;
        _btnSave.Text = "Update Doctor";
    }

    private void ClearForm()
    {
        _editingId = null;
        _btnSave.Text = "Add Doctor";
        _txtName.Clear();
        _txtSpecialty.Clear();
        _txtMobile.Clear();
        _txtName.Focus();
    }
}
