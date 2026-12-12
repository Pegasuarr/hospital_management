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
    }

    public void LoadData()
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
                  ORDER BY room_no");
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
        if (!decimal.TryParse(_txtPrice.Text.Trim(), out var price) || price < 0)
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
