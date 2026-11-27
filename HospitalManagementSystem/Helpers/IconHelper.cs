using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace HospitalManagementSystem.Helpers
{
    public static class IconHelper
    {
        public static Bitmap CreateHospitalLogo(int size = 48)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                // Shield background
                using (var brush = new LinearGradientBrush(new Point(0, 0), new Point(size, size),
                    Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216)))
                {
                    var rect = new Rectangle(2, 2, size - 4, size - 4);
                    using (var path = UITheme.GetRoundedRectangle(rect, size / 4))
                    {
                        g.FillPath(brush, path);
                    }
                }

                // White Medical Cross
                using (var brush = new SolidBrush(Color.White))
                {
                    int w = size / 5;
                    int h = (int)(size * 0.6);
                    int offsetH = (size - h) / 2;
                    int offsetW = (size - w) / 2;

                    // Vertical bar
                    g.FillRectangle(brush, offsetW, offsetH, w, h);
                    // Horizontal bar
                    g.FillRectangle(brush, offsetH, offsetW, h, w);
                }
            }
            return bmp;
        }

        public static Bitmap CreateHospitalBuildingGraphic(int width, int height)
        {
            var bmp = new Bitmap(width, height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Deep modern background gradient
                using (var brush = new LinearGradientBrush(new Point(0, 0), new Point(0, height),
                    Color.FromArgb(15, 23, 42), Color.FromArgb(30, 58, 138)))
                {
                    g.FillRectangle(brush, 0, 0, width, height);
                }

                // Ground plane
                using (var groundBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
                {
                    g.FillRectangle(groundBrush, 0, height - 35, width, 35);
                }

                // Architectural Hospital Center Building
                int bWidth = (int)(width * 0.55);
                int bHeight = (int)(height * 0.65);
                int bX = (width - bWidth) / 2;
                int bY = height - 35 - bHeight;

                // Center main tower
                using (var buildingBrush = new SolidBrush(Color.FromArgb(241, 245, 249)))
                {
                    g.FillRectangle(buildingBrush, bX, bY, bWidth, bHeight);
                }

                // Left wing
                int wingW = (int)(width * 0.22);
                int wingH = (int)(bHeight * 0.75);
                using (var wingBrush = new SolidBrush(Color.FromArgb(203, 213, 225)))
                {
                    g.FillRectangle(wingBrush, bX - wingW + 15, height - 35 - wingH, wingW, wingH);
                    g.FillRectangle(wingBrush, bX + bWidth - 15, height - 35 - wingH, wingW, wingH);
                }

                // Windows in rows
                using (var winBrush = new SolidBrush(Color.FromArgb(59, 130, 246)))
                {
                    int winW = 14;
                    int winH = 16;
                    int spacingX = 24;
                    int spacingY = 28;

                    for (int y = bY + 45; y < height - 60; y += spacingY)
                    {
                        for (int x = bX + 20; x < bX + bWidth - 20; x += spacingX)
                        {
                            g.FillRectangle(winBrush, x, y, winW, winH);
                        }
                    }
                }

                // Big Red/White Medical Cross on Front Facade
                int crossSize = 36;
                int crossX = bX + (bWidth - crossSize) / 2;
                int crossY = bY + 10;
                using (var redBrush = new SolidBrush(Color.FromArgb(239, 68, 68)))
                {
                    int barW = 10;
                    int barH = crossSize;
                    g.FillRectangle(redBrush, crossX + (crossSize - barW) / 2, crossY, barW, barH);
                    g.FillRectangle(redBrush, crossX, crossY + (crossSize - barW) / 2, barH, barW);
                }

                // Modern Entrance Glass Doors
                using (var doorBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
                {
                    int doorW = 40;
                    int doorH = 30;
                    int doorX = bX + (bWidth - doorW) / 2;
                    int doorY = height - 35 - doorH;
                    g.FillRectangle(doorBrush, doorX, doorY, doorW, doorH);

                    using (var glassBrush = new SolidBrush(Color.FromArgb(147, 197, 253)))
                    {
                        g.FillRectangle(glassBrush, doorX + 4, doorY + 4, (doorW / 2) - 6, doorH - 4);
                        g.FillRectangle(glassBrush, doorX + (doorW / 2) + 2, doorY + 4, (doorW / 2) - 6, doorH - 4);
                    }
                }

                // Ambulance bay awning
                using (var awningBrush = new SolidBrush(Color.FromArgb(37, 99, 235)))
                {
                    g.FillRectangle(awningBrush, bX + (bWidth - 60) / 2, height - 65, 60, 6);
                }
            }
            return bmp;
        }

        public static Bitmap CreateNavIcon(string type, Color color, int size = 20)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(color, 2f))
                using (var brush = new SolidBrush(color))
                {
                    switch (type.ToLowerInvariant())
                    {
                        case "dashboard":
                            // 4 squares
                            int half = (size - 6) / 2;
                            g.FillRectangle(brush, 2, 2, half, half);
                            g.FillRectangle(brush, size - 2 - half, 2, half, half);
                            g.FillRectangle(brush, 2, size - 2 - half, half, half);
                            g.FillRectangle(brush, size - 2 - half, size - 2 - half, half, half);
                            break;

                        case "patients":
                            // Person profile
                            g.FillEllipse(brush, size / 2 - 4, 2, 8, 8);
                            g.FillPie(brush, size / 2 - 8, 9, 16, 12, 0, -180);
                            break;

                        case "doctors":
                            // Stethoscope / Cross
                            g.FillEllipse(brush, size / 2 - 3, 2, 6, 6);
                            g.DrawArc(pen, 3, 7, size - 6, size - 9, 0, 180);
                            g.DrawLine(pen, size / 2, size - 4, size / 2, size - 1);
                            break;

                        case "appointments":
                            // Calendar
                            g.DrawRectangle(pen, 2, 4, size - 4, size - 6);
                            g.DrawLine(pen, 2, 8, size - 2, 8);
                            g.DrawLine(pen, 5, 2, 5, 5);
                            g.DrawLine(pen, size - 6, 2, size - 6, 5);
                            break;

                        case "records":
                            // Clipboard / document
                            g.DrawRectangle(pen, 3, 3, size - 6, size - 5);
                            g.DrawLine(pen, 6, 8, size - 6, 8);
                            g.DrawLine(pen, 6, 11, size - 6, 11);
                            g.DrawLine(pen, 6, 14, size - 10, 14);
                            break;

                        case "users":
                            // Shield / User key
                            g.DrawEllipse(pen, 3, 3, size - 6, size - 6);
                            g.FillEllipse(brush, size / 2 - 2, size / 2 - 2, 4, 4);
                            break;

                        case "reports":
                            // Bar chart
                            g.FillRectangle(brush, 3, size - 8, 3, 6);
                            g.FillRectangle(brush, 8, size - 13, 3, 11);
                            g.FillRectangle(brush, 13, size - 17, 3, 15);
                            break;

                        case "settings":
                            // Gear
                            g.DrawEllipse(pen, 4, 4, size - 8, size - 8);
                            g.DrawLine(pen, size / 2, 1, size / 2, size - 1);
                            g.DrawLine(pen, 1, size / 2, size - 1, size / 2);
                            break;

                        case "logout":
                            // Exit door
                            g.DrawRectangle(pen, 2, 2, 10, size - 4);
                            g.DrawLine(pen, 9, size / 2, size - 2, size / 2);
                            g.DrawLine(pen, size - 5, size / 2 - 3, size - 2, size / 2);
                            g.DrawLine(pen, size - 5, size / 2 + 3, size - 2, size / 2);
                            break;

                        default:
                            g.FillEllipse(brush, 4, 4, size - 8, size - 8);
                            break;
                    }
                }
            }
            return bmp;
        }
    }
}

