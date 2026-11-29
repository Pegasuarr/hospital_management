using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.Helpers
{
    public static class UITheme
    {
        public static readonly Color NavyDark = Color.FromArgb(15, 23, 42);
        public static readonly Color NavyHover = Color.FromArgb(30, 41, 59);
        public static readonly Color Primary = Color.FromArgb(14, 116, 144);
        public static readonly Color PrimaryHover = Color.FromArgb(12, 96, 120);
        public static readonly Color Teal = Color.FromArgb(13, 148, 136);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Background = Color.FromArgb(245, 247, 250);
        public static readonly Color CardBg = Color.White;
        public static readonly Color Border = Color.FromArgb(220, 226, 234);
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public static readonly Font TitleFont = new Font("Bahnschrift", 16F, FontStyle.Bold);
        public static readonly Font SubTitleFont = new Font("Bahnschrift", 12F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font BodyBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);

        public static Button CreateButton(string text, Color backColor, int width = 100, int height = 34)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = backColor == Color.White ? TextDark : Color.White,
                Font = BodyBold,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = backColor == Color.White ? 1 : 0;
            btn.FlatAppearance.BorderColor = Border;
            return btn;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = CardBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(240, 244, 248);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = NavyDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = BodyBold;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
            dgv.ColumnHeadersHeight = 36;
            dgv.DefaultCellStyle.Font = BodyFont;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dgv.DefaultCellStyle.SelectionForeColor = NavyDark;
            dgv.DefaultCellStyle.Padding = new Padding(10, 4, 10, 4);
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 34;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
