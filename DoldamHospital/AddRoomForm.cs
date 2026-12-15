using System.Globalization;
using System.Windows.Forms;

namespace DoldamHospital;

public partial class AddRoomForm : Form, IPageForm
{
    private int? _editingId;

    public AddRoomForm()
    {
        InitializeComponent();
        _cboType.SelectedIndex = 0;
        _txtRoomNo.MaxLength = 20;
        _txtPrice.MaxLength = 12;
        UI.EnforceDecimalOnly(_txtPrice);
        UI.WireEnterKey(_txtSearch, () => LoadRooms(_txtSearch.Text.Trim()));
    }

    public void LoadData()
    {
        LoadRooms(_txtSearch.Text.Trim());
    }

    private void LoadRooms(string filter = "")
    {
        try
        {
            _grid.DataSource = Db.Query(
                @"SELECT id AS ""ID"",
                         room_no AS ""Room No"",
                         room_type AS ""Type"",
                         price AS ""Price / Day"",
                         CASE WHEN is_available THEN 'Available' ELSE 'Occupied' END AS ""Status""
                  FROM rooms
                  WHERE (@q = ''
                         OR room_no ILIKE @like
                         OR room_type ILIKE @like
                         OR (CASE WHEN is_available THEN 'Available' ELSE 'Occupied' END) ILIKE @like)
                  ORDER BY room_no",
                ("q", filter),
                ("like", $"%{filter}%"));
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to load rooms.", ex);
        }
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        var roomNo = _txtRoomNo.Text.Trim();
        var roomType = _cboType.SelectedItem?.ToString() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(roomNo))
        {
            UI.ShowWarning("Room No is required.");
            _txtRoomNo.Focus();
            return;
        }
        if (roomNo.Length > 20)
        {
            UI.ShowWarning("Room No must be 20 characters or fewer.");
            _txtRoomNo.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(roomType))
        {
            UI.ShowWarning("Please select a Room Type.");
            _cboType.Focus();
            return;
        }
        if (!UI.TryParseDecimal(_txtPrice.Text, out var price) || price < 0)
        {
            UI.ShowWarning("Please enter a valid non-negative Price / Day.");
            _txtPrice.Focus();
            return;
        }

        try
        {
            if (_editingId.HasValue)
            {
                Db.Exec(
                    "UPDATE rooms SET room_no = @no, room_type = @type, price = @price WHERE id = @id",
                    ("no", roomNo),
                    ("type", roomType),
                    ("price", price),
                    ("id", _editingId.Value));

                UI.ShowInfo($"Room '{roomNo}' updated successfully.");
            }
            else
            {
                Db.Exec(
                    "INSERT INTO rooms (room_no, room_type, price, is_available) VALUES (@no, @type, @price, TRUE)",
                    ("no", roomNo),
                    ("type", roomType),
                    ("price", price));

                UI.ShowInfo($"Room '{roomNo}' added successfully.");
            }

            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Could not save room (Room No may already exist).", ex);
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
            UI.ShowWarning("Please select a room to delete.");
            return;
        }

        try
        {
            var assignedCount = Convert.ToInt64(Db.Scalar(
                "SELECT COUNT(*) FROM patients WHERE room_id = @id",
                ("id", id.Value)) ?? 0);

            if (assignedCount > 0)
            {
                UI.ShowWarning("Cannot delete an occupied room. Please discharge or reassign the patient first.");
                return;
            }

            var roomNo = _grid.CurrentRow?.Cells["Room No"].Value?.ToString() ?? _txtRoomNo.Text.Trim();
            if (!UI.Confirm($"Delete room '{roomNo}'?"))
                return;

            Db.Exec("DELETE FROM rooms WHERE id = @id", ("id", id.Value));
            UI.ShowInfo($"Room '{roomNo}' deleted successfully.");
            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            UI.ShowError("Failed to delete room.", ex);
        }
    }

    private void OnSearchClick(object? sender, EventArgs e)
    {
        LoadRooms(_txtSearch.Text.Trim());
    }

    private void OnResetSearchClick(object? sender, EventArgs e)
    {
        _txtSearch.Clear();
        LoadRooms();
    }

    private void OnGridCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _grid.CurrentRow is null) return;

        _editingId = Convert.ToInt32(_grid.CurrentRow.Cells["ID"].Value);
        _txtRoomNo.Text = _grid.CurrentRow.Cells["Room No"].Value?.ToString() ?? string.Empty;
        var type = _grid.CurrentRow.Cells["Type"].Value?.ToString() ?? "General";
        var idx = _cboType.Items.IndexOf(type);
        _cboType.SelectedIndex = idx >= 0 ? idx : 0;
        _txtPrice.Text = Convert.ToDecimal(_grid.CurrentRow.Cells["Price / Day"].Value)
            .ToString("0.00", CultureInfo.InvariantCulture);
        _btnSave.Text = "Update Room";
    }

    private void ClearForm()
    {
        _editingId = null;
        _btnSave.Text = "Add Room";
        _txtRoomNo.Clear();
        _cboType.SelectedIndex = 0;
        _txtPrice.Clear();
        _txtRoomNo.Focus();
    }
}
