using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Helpers
{
    /// <summary>
    /// Centralized design tokens, typography, and component factories for Doldam Hospital.
    /// </summary>
    public static class UITheme
    {
        // --- Clinical Palette (No purple gradients; clean medical navy, slate, teal & blue) ---
        public static readonly Color NavyDark = Color.FromArgb(11, 25, 44);        // #0B192C - Deep clinical sidebar
        public static readonly Color NavyMedium = Color.FromArgb(22, 42, 69);      // #162A45 - Active nav item
        public static readonly Color NavyHover = Color.FromArgb(32, 56, 88);       // #203858 - Hover nav item
        public static readonly Color PrimaryBlue = Color.FromArgb(14, 116, 144);   // #0E7490 - Clinical Teal-Blue primary
        public static readonly Color PrimaryBlueHover = Color.FromArgb(12, 96, 120);
        public static readonly Color AccentBlue = Color.FromArgb(2, 132, 199);     // #0284C7 - Medical Sky Blue
        public static readonly Color ClinicalTeal = Color.FromArgb(13, 148, 136);  // #0D9488 - Trauma / Clinical accent
        public static readonly Color LightBlueBg = Color.FromArgb(240, 249, 255);  // #F0F9FF - Soft tint
        public static readonly Color Background = Color.FromArgb(244, 247, 250);   // #F4F7FA - Crisp clinical canvas
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(218, 226, 236);  // #DAE2EC
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);        // #0F172A
        public static readonly Color TextMuted = Color.FromArgb(90, 104, 122);     // #5A687A
        public static readonly Color TextWhite = Color.White;

        // --- Status Colors ---
        public static readonly Color SuccessGreen = Color.FromArgb(16, 185, 129);  // #10B981
        public static readonly Color SuccessBg = Color.FromArgb(236, 253, 245);
        public static readonly Color WarningAmber = Color.FromArgb(217, 119, 6);   // #D97706
        public static readonly Color WarningBg = Color.FromArgb(254, 243, 199);
        public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);      // #DC2626
        public static readonly Color DangerBg = Color.FromArgb(254, 242, 242);

        // --- Intentional Typography System ---
        private static readonly HashSet<string> InstalledFonts = new HashSet<string>(
            FontFamily.Families.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);

        private static string PickFont(params string[] candidates)
        {
            foreach (var name in candidates)
            {
                if (InstalledFonts.Contains(name))
                    return name;
            }
            return "Segoe UI";
        }

        private static readonly string DisplayFamily = PickFont("Bahnschrift", "Segoe UI Semibold", "Segoe UI");
        private static readonly string BodyFamily = PickFont("Segoe UI Variable Text", "Segoe UI");
        private static readonly string MonoFamily = PickFont("Cascadia Mono", "Consolas", "Courier New");

        public static readonly Font DisplayFont = new Font(DisplayFamily, 18F, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font(DisplayFamily, 15.5F, FontStyle.Bold);
        public static readonly Font KpiValueFont = new Font(DisplayFamily, 22F, FontStyle.Bold);
        public static readonly Font SubheaderFont = new Font(DisplayFamily, 12F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font(BodyFamily, 10.5F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font(BodyFamily, 9.5F, FontStyle.Regular);
        public static readonly Font BodyBold = new Font(BodyFamily, 9.5F, FontStyle.Bold);
        public static readonly Font SmallFont = new Font(BodyFamily, 8.5F, FontStyle.Regular);
        public static readonly Font CaptionFont = new Font(BodyFamily, 8F, FontStyle.Bold);
        public static readonly Font MonoFont = new Font(MonoFamily, 9F, FontStyle.Regular);

        /// <summary>
        /// Applies clean clinical styling to a DataGridView.
        /// </summary>
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = CardBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(238, 242, 246);

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = NavyDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = BodyBold;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 8, 12, 8);
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = CardBg;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Font = BodyFont;
            dgv.DefaultCellStyle.SelectionBackColor = LightBlueBg;
            dgv.DefaultCellStyle.SelectionForeColor = NavyDark;
            dgv.DefaultCellStyle.Padding = new Padding(12, 6, 12, 6);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = LightBlueBg;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = NavyDark;

            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 38;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// Creates a solid flat button with hover state and optional drawn vector icon.
        /// </summary>
        private static Button CreateButtonCore(string text, int width, int height, Color backColor, Color hoverColor, Color foreColor, Color? borderColor = null, string? iconType = null)
        {
            var btn = new Button
            {
                Text = string.IsNullOrEmpty(iconType) ? text : $"  {text}",
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = foreColor,
                Font = BodyBold,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            if (!string.IsNullOrEmpty(iconType))
            {
                btn.Image = IconHelper.CreateNavIcon(iconType, foreColor, 16);
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.TextImageRelation = TextImageRelation.ImageBeforeText;
                btn.Padding = new Padding(8, 0, 8, 0);
            }

            if (borderColor.HasValue)
            {
                btn.FlatAppearance.BorderColor = borderColor.Value;
                btn.FlatAppearance.BorderSize = 1;
            }
            else
            {
                btn.FlatAppearance.BorderSize = 0;
            }

            btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
            btn.MouseLeave += (s, e) => btn.BackColor = backColor;
            return btn;
        }

        public static Button CreatePrimaryButton(string text, int width = 120, int height = 36, string? iconType = null)
            => CreateButtonCore(text, width, height, PrimaryBlue, PrimaryBlueHover, Color.White, null, iconType);

        public static Button CreateSecondaryButton(string text, int width = 100, int height = 36, string? iconType = null)
            => CreateButtonCore(text, width, height, CardBg, Color.FromArgb(241, 245, 249), TextDark, BorderColor, iconType);

        public static Button CreateDangerButton(string text, int width = 100, int height = 36, string? iconType = null)
            => CreateButtonCore(text, width, height, DangerRed, Color.FromArgb(185, 28, 28), Color.White, null, iconType);

        public static Button CreateSuccessButton(string text, int width = 100, int height = 36, string? iconType = null)
            => CreateButtonCore(text, width, height, ClinicalTeal, Color.FromArgb(15, 118, 110), Color.White, null, iconType);

        /// <summary>
        /// Creates a flat white card panel with a crisp 1px border.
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
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
                }
            };
            return panel;
        }

        /// <summary>
        /// Creates a standardized module header bar with title, subtitle, and right-aligned action container.
        /// </summary>
        public static Panel CreateModuleHeader(string title, string subtitle, out FlowLayoutPanel actionsContainer)
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Background,
                Padding = new Padding(0, 0, 0, 8)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = HeaderFont,
                ForeColor = TextDark,
                Location = new Point(0, 2),
                AutoSize = true
            };
            header.Controls.Add(lblTitle);

            var lblSub = new Label
            {
                Text = subtitle,
                Font = SmallFont,
                ForeColor = TextMuted,
                Location = new Point(2, 32),
                AutoSize = true
            };
            header.Controls.Add(lblSub);

            actionsContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0)
            };
            header.Controls.Add(actionsContainer);

            return header;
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
