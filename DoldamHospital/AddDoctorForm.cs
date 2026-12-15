using System.Windows.Forms;

namespace DoldamHospital;

public partial class AddDoctorForm : Form, IPageForm
{
    private int? _editingId;

    public AddDoctorForm()
    {
        InitializeComponent();
        _txtName.MaxLength = 100;
        _txtSpecialty.MaxLength = 100;
        _txtMobile.MaxLength = 15;
        UI.EnforceDigitsOnly(_txtMobile);
        UI.WireEnterKey(_txtSearch, () => LoadDoctors(_txtSearch.Text.Trim()));
    }

    public void LoadData()
    {
        LoadDoctors(_txtSearch.Text.Trim());
    }

    private void LoadDoctors(string filter = "")
    {
        try
        {
            _grid.DataSource = Db.Query(
                @"SELECT id AS ""ID"",
                         name AS ""Name"",
                         specialty AS ""Specialty"",
                         mobile AS ""Mobile""
                  FROM doctors
                  WHERE (@q = ''
                         OR name ILIKE @like
                         OR specialty ILIKE @like
                         OR mobile ILIKE @like)
                  ORDER BY id DESC",
                ("q", filter),
                ("like", $"%{filter}%"));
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

        if (!UI.IsValidPersonName(name))
        {
            UI.ShowWarning("Please enter a valid doctor name (at least 2 characters, containing letters).");
            _txtName.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(specialty) || specialty.Length < 2)
        {
            UI.ShowWarning("Specialty is required (at least 2 characters).");
            _txtSpecialty.Focus();
            return;
        }
        if (!UI.IsValidMobile(mobile))
        {
            UI.ShowWarning("Please enter a valid mobile number (digits only, 7 to 15 digits).");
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

    private void OnDeleteClick(object? sender, EventArgs e)
    {
        var id = _editingId ?? (_grid.CurrentRow is not null ? Convert.ToInt32(_grid.CurrentRow.Cells["ID"].Value) : (int?)null);
        if (!id.HasValue)
        {
            UI.ShowWarning("Please select a doctor to delete.");
            return;
        }

        try
        {
            var assignedCount = Convert.ToInt64(Db.Scalar(
                "SELECT COUNT(*) FROM patients WHERE doctor_id = @id",
                ("id", id.Value)) ?? 0);

            var doctorName = _grid.CurrentRow?.Cells["Name"].Value?.ToString() ?? _txtName.Text.Trim();
            var prompt = assignedCount > 0
                ? $"Delete doctor '{doctorName}'?\n{assignedCount} assigned patient(s) will be set to Unassigned."
                : $"Delete doctor '{doctorName}'?";

            if (!UI.Confirm(prompt))
                return;

            Db.Exec("DELETE FROM doctors WHERE id = @id", ("id", id.Value));
            UI.ShowInfo($"Doctor '{doctorName}' deleted successfully.");
            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to delete doctor.", ex);
        }
    }

    private void OnSearchClick(object? sender, EventArgs e)
    {
        LoadDoctors(_txtSearch.Text.Trim());
    }

    private void OnResetSearchClick(object? sender, EventArgs e)
    {
        _txtSearch.Clear();
        LoadDoctors();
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
