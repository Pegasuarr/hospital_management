using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Views
{
    public class HospitalChartControl : Control
    {
        private List<ChartDataPoint> _data = new List<ChartDataPoint>();
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string ChartTitle { get; set; } = "Monthly Appointments Overview";

        public HospitalChartControl()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        public void SetData(List<ChartDataPoint> data, string title)
        {
            _data = data ?? new List<ChartDataPoint>();
            ChartTitle = title;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Border
            using (var borderPen = new Pen(UITheme.BorderColor, 1))
            {
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }

            // Title
            using (var titleFont = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(UITheme.TextDark))
            {
                g.DrawString(ChartTitle, titleFont, titleBrush, 16, 14);
            }

            if (_data.Count == 0)
            {
                using (var brush = new SolidBrush(UITheme.TextMuted))
                {
                    g.DrawString("No data available to display.", UITheme.BodyFont, brush, 16, 50);
                }
                return;
            }

            int topPadding = 50;
            int bottomPadding = 35;
            int leftPadding = 45;
            int rightPadding = 20;

            int plotWidth = Width - leftPadding - rightPadding;
            int plotHeight = Height - topPadding - bottomPadding;
            if (plotWidth <= 10 || plotHeight <= 10) return;

            // Max value
            int maxVal = 10;
            foreach (var dp in _data)
            {
                if (dp.Value > maxVal) maxVal = dp.Value;
            }
            maxVal = (int)(Math.Ceiling(maxVal / 10.0) * 10);
            if (maxVal == 0) maxVal = 10;

            // Horizontal Grid Lines
            using (var gridPen = new Pen(Color.FromArgb(241, 245, 249), 1))
            using (var textBrush = new SolidBrush(UITheme.TextMuted))
            {
                gridPen.DashStyle = DashStyle.Dash;
                int steps = 4;
                for (int i = 0; i <= steps; i++)
                {
                    int val = (maxVal / steps) * i;
                    int y = topPadding + plotHeight - (int)((float)val / maxVal * plotHeight);

                    g.DrawLine(gridPen, leftPadding, y, Width - rightPadding, y);
                    g.DrawString(val.ToString(), UITheme.SmallFont, textBrush, 8, y - 8);
                }
            }

            // Draw Bars
            int count = _data.Count;
            int slotWidth = plotWidth / count;
            int barWidth = Math.Max(12, Math.Min(40, slotWidth - 16));

            for (int i = 0; i < count; i++)
            {
                var dp = _data[i];
                int x = leftPadding + (i * slotWidth) + ((slotWidth - barWidth) / 2);
                int barHeight = (int)((float)dp.Value / maxVal * plotHeight);
                int y = topPadding + plotHeight - barHeight;

                // Bar Gradient
                var barRect = new Rectangle(x, y, barWidth, barHeight);
                if (barHeight > 4)
                {
                    using (var brush = new LinearGradientBrush(
                        new Point(x, y), new Point(x, y + barHeight),
                        Color.FromArgb(59, 130, 246), Color.FromArgb(37, 99, 235)))
                    {
                        using (var path = UITheme.GetRoundedRectangle(barRect, 4))
                        {
                            g.FillPath(brush, path);
                        }
                    }
                }
                else
                {
                    using (var brush = new SolidBrush(UITheme.PrimaryBlue))
                    {
                        g.FillRectangle(brush, barRect);
                    }
                }

                // Value above bar
                using (var brush = new SolidBrush(UITheme.PrimaryBlue))
                {
                    string valStr = dp.Value.ToString();
                    var size = g.MeasureString(valStr, UITheme.SmallFont);
                    g.DrawString(valStr, UITheme.SmallFont, brush, x + (barWidth - size.Width) / 2, y - 16);
                }

                // X-Axis Label
                using (var brush = new SolidBrush(UITheme.TextDark))
                {
                    var size = g.MeasureString(dp.Label, UITheme.SmallFont);
                    g.DrawString(dp.Label, UITheme.SmallFont, brush, x + (barWidth - size.Width) / 2, topPadding + plotHeight + 8);
                }
            }
        }
    }
}
