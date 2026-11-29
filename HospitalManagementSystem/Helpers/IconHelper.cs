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

                // Flat clinical teal-blue shield background (no gradient)
                using (var brush = new SolidBrush(UITheme.PrimaryBlue))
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
                    int w = Math.Max(4, size / 5);
                    int h = (int)(size * 0.58);
                    int offsetH = (size - h) / 2;
                    int offsetW = (size - w) / 2;

                    g.FillRectangle(brush, offsetW, offsetH, w, h);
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
                g.Clear(UITheme.NavyDark);

                // Ground plane
                using (var groundBrush = new SolidBrush(Color.FromArgb(15, 32, 56)))
                {
                    g.FillRectangle(groundBrush, 0, height - 35, width, 35);
                }

                int bWidth = (int)(width * 0.55);
                int bHeight = (int)(height * 0.65);
                int bX = (width - bWidth) / 2;
                int bY = height - 35 - bHeight;

                // Center main tower
                using (var buildingBrush = new SolidBrush(Color.FromArgb(241, 245, 249)))
                {
                    g.FillRectangle(buildingBrush, bX, bY, bWidth, bHeight);
                }

                // Left & right wings
                int wingW = (int)(width * 0.22);
                int wingH = (int)(bHeight * 0.75);
                using (var wingBrush = new SolidBrush(Color.FromArgb(203, 213, 225)))
                {
                    g.FillRectangle(wingBrush, bX - wingW + 15, height - 35 - wingH, wingW, wingH);
                    g.FillRectangle(wingBrush, bX + bWidth - 15, height - 35 - wingH, wingW, wingH);
                }

                // Windows in rows
                using (var winBrush = new SolidBrush(UITheme.AccentBlue))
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

                // Medical Cross on Front Facade
                int crossSize = 36;
                int crossX = bX + (bWidth - crossSize) / 2;
                int crossY = bY + 10;
                using (var redBrush = new SolidBrush(UITheme.DangerRed))
                {
                    int barW = 10;
                    int barH = crossSize;
                    g.FillRectangle(redBrush, crossX + (crossSize - barW) / 2, crossY, barW, barH);
                    g.FillRectangle(redBrush, crossX, crossY + (crossSize - barW) / 2, barH, barW);
                }

                // Entrance Glass Doors
                using (var doorBrush = new SolidBrush(UITheme.NavyMedium))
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
                using (var awningBrush = new SolidBrush(UITheme.PrimaryBlue))
                {
                    g.FillRectangle(awningBrush, bX + (bWidth - 60) / 2, height - 65, 60, 6);
                }
            }
            return bmp;
        }

        public static Bitmap CreateKpiBadge(string iconType, Color accentColor, int size = 42)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Color bgTint = Color.FromArgb(24, accentColor.R, accentColor.G, accentColor.B);
                using (var bgBrush = new SolidBrush(bgTint))
                using (var path = UITheme.GetRoundedRectangle(new Rectangle(0, 0, size - 1, size - 1), 10))
                {
                    g.FillPath(bgBrush, path);
                }

                int iconSize = 20;
                using (var icon = CreateNavIcon(iconType, accentColor, iconSize))
                {
                    int pad = (size - iconSize) / 2;
                    g.DrawImage(icon, pad, pad, iconSize, iconSize);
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
                float stroke = Math.Max(1.5f, size / 10f);
                using (var pen = new Pen(color, stroke) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                using (var brush = new SolidBrush(color))
                {
                    switch (type.ToLowerInvariant())
                    {
                        case "dashboard":
                            int half = (size - 6) / 2;
                            g.FillRectangle(brush, 2, 2, half, half);
                            g.FillRectangle(brush, size - 2 - half, 2, half, half);
                            g.FillRectangle(brush, 2, size - 2 - half, half, half);
                            g.FillRectangle(brush, size - 2 - half, size - 2 - half, half, half);
                            break;

                        case "patients":
                            g.FillEllipse(brush, size / 2f - size * 0.2f, 2, size * 0.4f, size * 0.4f);
                            g.FillPie(brush, size / 2f - size * 0.38f, size * 0.46f, size * 0.76f, size * 0.6f, 0, -180);
                            break;

                        case "doctors":
                            g.DrawEllipse(pen, size / 2f - 3, 2, 6, 6);
                            g.DrawArc(pen, 3, 7, size - 6, size - 9, 0, 180);
                            g.DrawLine(pen, size / 2, size - 4, size / 2, size - 2);
                            break;

                        case "appointments":
                            g.DrawRectangle(pen, 2, 4, size - 5, size - 6);
                            g.DrawLine(pen, 2, 8, size - 3, 8);
                            g.DrawLine(pen, 5, 2, 5, 5);
                            g.DrawLine(pen, size - 6, 2, size - 6, 5);
                            break;

                        case "records":
                            g.DrawRectangle(pen, 3, 2, size - 6, size - 4);
                            g.DrawLine(pen, 6, (int)(size * 0.38), size - 6, (int)(size * 0.38));
                            g.DrawLine(pen, 6, (int)(size * 0.56), size - 6, (int)(size * 0.56));
                            g.DrawLine(pen, 6, (int)(size * 0.74), size - 9, (int)(size * 0.74));
                            break;

                        case "users":
                            g.DrawEllipse(pen, 3, 3, size - 6, size - 6);
                            g.FillEllipse(brush, size / 2f - 2.5f, size / 2f - 2.5f, 5, 5);
                            break;

                        case "reports":
                            int bw = Math.Max(2, size / 6);
                            g.FillRectangle(brush, 3, size - (int)(size * 0.4), bw, (int)(size * 0.3));
                            g.FillRectangle(brush, size / 2 - bw / 2, size - (int)(size * 0.65), bw, (int)(size * 0.55));
                            g.FillRectangle(brush, size - 3 - bw, size - (int)(size * 0.85), bw, (int)(size * 0.75));
                            break;

                        case "settings":
                            g.DrawEllipse(pen, 4, 4, size - 8, size - 8);
                            g.DrawLine(pen, size / 2, 1, size / 2, size - 2);
                            g.DrawLine(pen, 1, size / 2, size - 2, size / 2);
                            break;

                        case "logout":
                            g.DrawRectangle(pen, 2, 2, size / 2, size - 4);
                            g.DrawLine(pen, size / 2 - 1, size / 2, size - 2, size / 2);
                            g.DrawLine(pen, size - 5, size / 2 - 3, size - 2, size / 2);
                            g.DrawLine(pen, size - 5, size / 2 + 3, size - 2, size / 2);
                            break;

                        case "refresh":
                        case "sync":
                            g.DrawArc(pen, 3, 3, size - 6, size - 6, 30, 270);
                            g.DrawLine(pen, size - 5, 4, size - 3, 8);
                            g.DrawLine(pen, size - 5, 4, size - 9, 5);
                            break;

                        case "print":
                            g.DrawRectangle(pen, 4, 2, size - 8, 5);
                            g.DrawRectangle(pen, 2, 7, size - 5, size - 11);
                            g.DrawLine(pen, 5, size - 4, size - 6, size - 4);
                            break;

                        case "export":
                            g.DrawLine(pen, size / 2, 2, size / 2, size - 6);
                            g.DrawLine(pen, size / 2 - 3, size - 9, size / 2, size - 6);
                            g.DrawLine(pen, size / 2 + 3, size - 9, size / 2, size - 6);
                            g.DrawLine(pen, 3, size - 3, size - 4, size - 3);
                            break;

                        case "clock":
                            g.DrawEllipse(pen, 2, 2, size - 5, size - 5);
                            g.DrawLine(pen, size / 2, size / 2, size / 2, 5);
                            g.DrawLine(pen, size / 2, size / 2, size - 6, size / 2);
                            break;

                        case "location":
                            g.DrawEllipse(pen, size / 2f - 4, 2, 8, 8);
                            g.DrawLine(pen, size / 2f - 3.5f, 8, size / 2f, size - 2);
                            g.DrawLine(pen, size / 2f + 3.5f, 8, size / 2f, size - 2);
                            g.FillEllipse(brush, size / 2f - 1.5f, 4.5f, 3, 3);
                            break;

                        case "plus":
                            g.DrawLine(pen, size / 2, 3, size / 2, size - 4);
                            g.DrawLine(pen, 3, size / 2, size - 4, size / 2);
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
