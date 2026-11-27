using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace HospitalManagementSystem.Services
{
    public static class ExportService
    {
        public static bool ExportToCsv(DataGridView dgv, string defaultFileName)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Export Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv|Excel Compatible (*.txt)|*.txt";
                sfd.FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmm}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var sb = new StringBuilder();

                        // Header row
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            if (dgv.Columns[i].Visible)
                            {
                                sb.Append(EscapeCsv(dgv.Columns[i].HeaderText));
                                if (i < dgv.Columns.Count - 1) sb.Append(",");
                            }
                        }
                        sb.AppendLine();

                        // Data rows
                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                for (int i = 0; i < dgv.Columns.Count; i++)
                                {
                                    if (dgv.Columns[i].Visible)
                                    {
                                        string cellVal = row.Cells[i].Value?.ToString() ?? "";
                                        sb.Append(EscapeCsv(cellVal));
                                        if (i < dgv.Columns.Count - 1) sb.Append(",");
                                    }
                                }
                                sb.AppendLine();
                            }
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                        MessageBox.Show($"Report exported successfully!\n\nFile saved to: {sfd.FileName}", 
                            "Export Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Export failed: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            return false;
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        public static void PrintFormattedDocument(string title, string content)
        {
            try
            {
                PrintDocument pd = new PrintDocument();
                pd.DocumentName = title;
                int currentLineIndex = 0;
                string[] lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

                pd.PrintPage += (sender, e) =>
                {
                    if (e.Graphics == null) return;

                    Font headerFont = new Font("Segoe UI", 14, FontStyle.Bold);
                    Font subFont = new Font("Segoe UI", 9, FontStyle.Italic);
                    Font bodyFont = new Font("Consolas", 10, FontStyle.Regular);

                    float y = e.MarginBounds.Top;
                    float left = e.MarginBounds.Left;

                    // Header
                    e.Graphics.DrawString(title, headerFont, Brushes.Black, left, y);
                    y += 30;
                    e.Graphics.DrawString($"Printed: {DateTime.Now:yyyy-MM-dd hh:mm tt}", subFont, Brushes.Gray, left, y);
                    y += 20;
                    e.Graphics.DrawLine(Pens.Black, left, y, e.MarginBounds.Right, y);
                    y += 20;

                    // Lines
                    while (currentLineIndex < lines.Length)
                    {
                        string line = lines[currentLineIndex];
                        e.Graphics.DrawString(line, bodyFont, Brushes.Black, left, y);
                        y += 18;
                        currentLineIndex++;

                        if (y + 25 > e.MarginBounds.Bottom)
                        {
                            e.HasMorePages = true;
                            return;
                        }
                    }

                    e.HasMorePages = false;
                };

                using (PrintPreviewDialog ppd = new PrintPreviewDialog())
                {
                    ppd.Document = pd;
                    ppd.Width = 850;
                    ppd.Height = 700;
                    ppd.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Printing error: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

