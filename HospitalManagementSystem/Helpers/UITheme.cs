using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HospitalManagementSystem.Helpers
{
    public static class UITheme
    {
        // Brand & Theme Palette
        public static readonly Color NavyDark = Color.FromArgb(15, 23, 42);       // #0F172A - Sidebar
        public static readonly Color NavyMedium = Color.FromArgb(30, 41, 59);     // #1E293B - Sidebar active
        public static readonly Color NavyHover = Color.FromArgb(51, 65, 85);      // #334155 - Sidebar hover
        public static readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);    // #2563EB - Accent / Primary
        public static readonly Color PrimaryBlueHover = Color.FromArgb(29, 78, 216); // #1D4ED8
        public static readonly Color LightBlueBg = Color.FromArgb(239, 246, 255); // #EFF6FF
        public static readonly Color Background = Color.FromArgb(248, 250, 252);  // #F8FAFC - Main content bg
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(226, 232, 240); // #E2E8F0
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color TextWhite = Color.White;
        
        // Status Colors
        public static readonly Color SuccessGreen = Color.FromArgb(16, 185, 129); // #10B981
        public static readonly Color SuccessBg = Color.FromArgb(236, 253, 245);
        public static readonly Color WarningAmber = Color.FromArgb(245, 158, 11); // #F59E0B
        public static readonly Color WarningBg = Color.FromArgb(254, 243, 199);
        public static readonly Color DangerRed = Color.FromArgb(239, 68, 68);     // #EF4444
        public static readonly Color DangerBg = Color.FromArgb(254, 242, 242);
        public static readonly Color PurpleAccent = Color.FromArgb(139, 92, 246); // #8B5CF6

        // Typography
        public static readonly Font HeaderFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font SubheaderFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font BodyBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);

        /// <summary>
        /// Applies modern styling to a DataGridView.
        /// </summary>
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(241, 245, 249);
            
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 8, 10, 8);
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgv.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);

            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 36;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// Creates a primary action button (Blue gradient or solid with hover).
        /// </summary>
        public static Button CreatePrimaryButton(string text, int width = 120, int height = 36)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                BackColor = PrimaryBlue,
                ForeColor = Color.White,
                Font = BodyBold,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = PrimaryBlueHover;
            btn.MouseLeave += (s, e) => btn.BackColor = PrimaryBlue;
            return btn;
        }

        /// <summary>
        /// Creates a secondary action button (Outline or Soft gray).
        /// </summary>
        public static Button CreateSecondaryButton(string text, int width = 100, int height = 36)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = TextDark,
                Font = BodyBold,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderColor = BorderColor;
            btn.FlatAppearance.BorderSize = 1;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(241, 245, 249);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.White;
            return btn;
        }

        /// <summary>
        /// Creates a danger button (Red for Delete / Cancel).
        /// </summary>
        public static Button CreateDangerButton(string text, int width = 100, int height = 36)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                BackColor = DangerRed,
                ForeColor = Color.White,
                Font = BodyBold,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(220, 38, 38);
            btn.MouseLeave += (s, e) => btn.BackColor = DangerRed;
            return btn;
        }

        /// <summary>
        /// Creates a success button (Green for Completed / Approved).
        /// </summary>
        public static Button CreateSuccessButton(string text, int width = 100, int height = 36)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                BackColor = SuccessGreen,
                ForeColor = Color.White,
                Font = BodyBold,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(5, 150, 105);
            btn.MouseLeave += (s, e) => btn.BackColor = SuccessGreen;
            return btn;
        }

        /// <summary>
        /// Creates a white card panel with a subtle border.
        /// </summary>
        public static Panel CreateCardPanel()
        {
            var panel = new Panel
            {
                BackColor = CardBg,
                Padding = new Padding(16)
            };
            panel.Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderColor, 1))
                {
                    var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };
            return panel;
        }

        /// <summary>
        /// Draws a smooth rounded rectangle path.
        /// </summary>
        public static GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}

