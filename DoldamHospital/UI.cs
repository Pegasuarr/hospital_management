using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace DoldamHospital;

public interface IPageForm
{
    void LoadData();
}

public sealed class ComboItem
{
    public int Id { get; }
    public string Text { get; }
    public decimal Extra { get; }

    public ComboItem(int id, string text, decimal extra = 0)
    {
        Id = id;
        Text = text;
        Extra = extra;
    }

    public override string ToString() => Text;
}

public static class UI
{
    public static readonly Color Primary = ColorTranslator.FromHtml("#008040");
    public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#006030");
    public static readonly Color PrimaryLight = ColorTranslator.FromHtml("#E6F4EC");
    public static readonly Color SidebarBg = ColorTranslator.FromHtml("#152232");
    public static readonly Color SidebarHover = ColorTranslator.FromHtml("#1F3248");
    public static readonly Color ContentBg = ColorTranslator.FromHtml("#F4F7F6");
    public static readonly Color CardBg = Color.White;
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#1E293B");
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#64748B");
    public static readonly Color Danger = ColorTranslator.FromHtml("#DC2626");
    public static readonly Color DangerDark = ColorTranslator.FromHtml("#B91C1C");
    public static readonly Color Border = ColorTranslator.FromHtml("#CBD5E1");

    public static readonly Font FontRegular = new("Segoe UI", 10F, FontStyle.Regular);
    public static readonly Font FontBold = new("Segoe UI", 10F, FontStyle.Bold);
    public static readonly Font FontHeader = new("Segoe UI", 15F, FontStyle.Bold);
    public static readonly Font FontTitle = new("Segoe UI", 14F, FontStyle.Bold);
    public static readonly Font FontKpiValue = new("Segoe UI", 22F, FontStyle.Bold);

    public static Label MakeTitle(string text) => new()
    {
        Text = text,
        Font = FontTitle,
        ForeColor = PrimaryDark,
        AutoSize = true,
        Margin = new Padding(0, 0, 0, 12)
    };

    public static Label MakeLabel(string text, bool bold = false) => new()
    {
        Text = text,
        Font = bold ? FontBold : FontRegular,
        ForeColor = TextPrimary,
        AutoSize = true,
        Margin = new Padding(0, 6, 8, 4)
    };

    public static TextBox MakeTextBox(int width = 220, bool readOnly = false, bool password = false) => new()
    {
        Width = width,
        Font = FontRegular,
        ReadOnly = readOnly,
        UseSystemPasswordChar = password,
        BackColor = readOnly ? ColorTranslator.FromHtml("#F1F5F9") : Color.White,
        ForeColor = TextPrimary,
        BorderStyle = BorderStyle.FixedSingle
    };

    public static ComboBox MakeComboBox(int width = 220) => new()
    {
        Width = width,
        Font = FontRegular,
        DropDownStyle = ComboBoxStyle.DropDownList,
        BackColor = Color.White,
        ForeColor = TextPrimary
    };

    public static Button MakeButton(string text, Color? backColor = null, int width = 130, int height = 36)
    {
        var bg = backColor ?? Primary;
        var btn = new Button
        {
            Text = text,
            Width = width,
            Height = height,
            FlatStyle = FlatStyle.Flat,
            BackColor = bg,
            ForeColor = Color.White,
            Font = FontBold,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    public static Button MakeSecondaryButton(string text, int width = 110, int height = 36)
    {
        var btn = new Button
        {
            Text = text,
            Width = width,
            Height = height,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = TextPrimary,
            Font = FontBold,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = Border;
        btn.FlatAppearance.BorderSize = 1;
        return btn;
    }

    public static Button MakeDangerButton(string text, int width = 140, int height = 36) =>
        MakeButton(text, Danger, width, height);

    public static GroupBox MakeGroupBox(string title) => new()
    {
        Text = title,
        Font = FontBold,
        ForeColor = PrimaryDark,
        BackColor = CardBg,
        Padding = new Padding(14)
    };

    public static DataGridView MakeGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            Font = FontRegular,
            RowTemplate = { Height = 32 }
        };

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Primary,
            ForeColor = Color.White,
            Font = FontBold,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(6, 4, 6, 4)
        };
        grid.ColumnHeadersHeight = 36;
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = PrimaryLight
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            ForeColor = TextPrimary,
            SelectionBackColor = ColorTranslator.FromHtml("#B7E4CC"),
            SelectionForeColor = TextPrimary,
            Padding = new Padding(4, 2, 4, 2)
        };

        return grid;
    }

    public static Panel MakeKpiCard(string title, out Label valueLabel, Color accentColor)
    {
        var card = new Panel
        {
            Width = 210,
            Height = 115,
            BackColor = CardBg,
            Margin = new Padding(0, 0, 16, 16),
            Padding = new Padding(16, 12, 16, 12)
        };

        var strip = new Panel
        {
            Dock = DockStyle.Top,
            Height = 4,
            BackColor = accentColor
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = FontBold,
            ForeColor = TextMuted,
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.BottomLeft
        };

        valueLabel = new Label
        {
            Text = "0",
            Font = FontKpiValue,
            ForeColor = TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(lblTitle);
        card.Controls.Add(strip);
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Border, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        return card;
    }

    public static void ShowError(string message, Exception? ex = null)
    {
        var full = ex is null ? message : $"{message}\n\n{ex.Message}";
        MessageBox.Show(full, "Doldam Hospital - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static void ShowWarning(string message) =>
        MessageBox.Show(message, "Doldam Hospital - Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void ShowInfo(string message) =>
        MessageBox.Show(message, "Doldam Hospital", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(string message) =>
        MessageBox.Show(message, "Doldam Hospital - Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;

    public static void EnforceDigitsOnly(TextBox box)
    {
        box.KeyPress += (_, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        };
    }

    public static void EnforceDecimalOnly(TextBox box)
    {
        box.KeyPress += (_, e) =>
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.' && !box.Text.Contains('.'))
                return;

            e.Handled = true;
        };
    }

    public static bool TryParseDecimal(string input, out decimal value)
    {
        var trimmed = input.Trim();
        return decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out value) ||
               decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out value);
    }

    public static bool IsValidMobile(string mobile) =>
        !string.IsNullOrWhiteSpace(mobile) &&
        mobile.Length >= 7 &&
        mobile.Length <= 15 &&
        mobile.All(char.IsDigit);

    public static bool IsValidPersonName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        var trimmed = name.Trim();
        return trimmed.Length >= 2 && trimmed.Any(char.IsLetter);
    }

    public static void WireEnterKey(TextBox box, Action onEnter)
    {
        box.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                onEnter();
            }
        };
    }
}
