using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace WeightB
{
    internal static class PdfTableExporter
    {
        private const int RowsPerPage = 48;
        private const float PageWidth = 842;
        private const float PageHeight = 595;
        private const float LeftMargin = 24;
        private const float TopY = 565;
        private const float RowHeight = 10;
        private static readonly float[] ColumnWidths = { 45, 65, 48, 120, 52, 55, 55, 55, 55, 50, 55, 70, 65 };
        private static readonly Encoding AnsiEncoding = Encoding.GetEncoding(1252);

        public static void Export(DataGridView grid, string fileName, string title)
        {
            List<DataGridViewColumn> columns = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Visible && !(column is DataGridViewButtonColumn))
                {
                    columns.Add(column);
                }
            }
            EnsureColumnIncluded(grid, columns, "Net Weight");
            EnsureColumnIncluded(grid, columns, "Payment Amount");
            EnsureColumnIncluded(grid, columns, "Payment Date");
            columns.Sort(delegate(DataGridViewColumn first, DataGridViewColumn second)
            {
                return first.DisplayIndex.CompareTo(second.DisplayIndex);
            });

            List<DataGridViewRow> rows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (!row.IsNewRow)
                {
                    rows.Add(row);
                }
            }

            List<string> pages = new List<string>();
            int pageCount = Math.Max(1, (rows.Count + RowsPerPage - 1) / RowsPerPage);
            for (int pageIndex = 0; pageIndex < pageCount; pageIndex++)
            {
                StringBuilder content = new StringBuilder();
                AppendText(content, LeftMargin, TopY, title + " - " + DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture), 12, true);
                AppendText(content, LeftMargin, TopY - 18, "Records: " + rows.Count.ToString(CultureInfo.InvariantCulture), 8, false);

                float x = LeftMargin;
                float headerY = TopY - 38;
                for (int columnIndex = 0; columnIndex < columns.Count; columnIndex++)
                {
                    float width = GetColumnWidth(columnIndex, columns.Count);
                    AppendText(content, x, headerY, Fit(columns[columnIndex].HeaderText, width, 7), 7, true);
                    x += width;
                }
                AppendLine(content, LeftMargin, headerY - 3, LeftMargin + GetTableWidth(columns.Count), headerY - 3);

                int firstRow = pageIndex * RowsPerPage;
                int lastRow = Math.Min(firstRow + RowsPerPage, rows.Count);
                float y = headerY - 15;
                for (int rowIndex = firstRow; rowIndex < lastRow; rowIndex++)
                {
                    x = LeftMargin;
                    DataGridViewRow row = rows[rowIndex];
                    for (int columnIndex = 0; columnIndex < columns.Count; columnIndex++)
                    {
                        float width = GetColumnWidth(columnIndex, columns.Count);
                        object rawValue = row.Cells[columns[columnIndex].Index].Value;
                        string value = FormatValue(rawValue, columns[columnIndex].DefaultCellStyle.Format);
                        AppendText(content, x, y, Fit(value, width, 6.5f), 6.5f, false);
                        x += width;
                    }
                    y -= RowHeight;
                }

                AppendText(content, PageWidth - 90, 18, "Page " + (pageIndex + 1) + " of " + pageCount, 8, false);
                pages.Add(content.ToString());
            }

            File.WriteAllBytes(fileName, BuildPdf(pages));
        }

        private static byte[] BuildPdf(IList<string> pageContents)
        {
            int objectCount = 4 + pageContents.Count * 2;
            byte[][] objects = new byte[objectCount + 1][];
            StringBuilder kids = new StringBuilder();
            for (int pageIndex = 0; pageIndex < pageContents.Count; pageIndex++)
            {
                int pageObject = 5 + pageIndex * 2;
                int contentObject = pageObject + 1;
                kids.Append(pageObject).Append(" 0 R ");

                byte[] stream = Encoding.ASCII.GetBytes(pageContents[pageIndex]);
                string page = "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 " +
                    PageWidth.ToString(CultureInfo.InvariantCulture) + " " +
                    PageHeight.ToString(CultureInfo.InvariantCulture) +
                    "] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents " +
                    contentObject + " 0 R >>";
                objects[pageObject] = Encoding.ASCII.GetBytes(page);
                objects[contentObject] = Combine(
                    Encoding.ASCII.GetBytes("<< /Length " + stream.Length.ToString(CultureInfo.InvariantCulture) + " >>\nstream\n"),
                    stream,
                    Encoding.ASCII.GetBytes("\nendstream"));
            }

            objects[1] = Encoding.ASCII.GetBytes("<< /Type /Catalog /Pages 2 0 R >>");
            objects[2] = Encoding.ASCII.GetBytes("<< /Type /Pages /Kids [" + kids + "] /Count " + pageContents.Count + " >>");
            objects[3] = Encoding.ASCII.GetBytes("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");
            objects[4] = Encoding.ASCII.GetBytes("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>");

            using (MemoryStream output = new MemoryStream())
            {
                WriteAscii(output, "%PDF-1.4\n");
                long[] offsets = new long[objectCount + 1];
                for (int objectNumber = 1; objectNumber <= objectCount; objectNumber++)
                {
                    offsets[objectNumber] = output.Position;
                    WriteAscii(output, objectNumber + " 0 obj\n");
                    output.Write(objects[objectNumber], 0, objects[objectNumber].Length);
                    WriteAscii(output, "\nendobj\n");
                }

                long xrefOffset = output.Position;
                WriteAscii(output, "xref\n0 " + (objectCount + 1) + "\n");
                WriteAscii(output, "0000000000 65535 f \n");
                for (int objectNumber = 1; objectNumber <= objectCount; objectNumber++)
                {
                    WriteAscii(output, offsets[objectNumber].ToString("0000000000", CultureInfo.InvariantCulture) + " 00000 n \n");
                }
                WriteAscii(output, "trailer\n<< /Size " + (objectCount + 1) + " /Root 1 0 R >>\nstartxref\n");
                WriteAscii(output, xrefOffset.ToString(CultureInfo.InvariantCulture) + "\n%%EOF");
                return output.ToArray();
            }
        }

        private static string FormatValue(object value, string format)
        {
            if (value == null || value == DBNull.Value)
            {
                return "";
            }

            if (value is DateTime)
            {
                return ((DateTime)value).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }

            if (value is decimal || value is double || value is float)
            {
                if (!string.IsNullOrEmpty(format))
                {
                    return Convert.ToDecimal(value).ToString(format, CultureInfo.InvariantCulture);
                }
                return Convert.ToDecimal(value).ToString("0.##", CultureInfo.InvariantCulture);
            }

            return Convert.ToString(value, CultureInfo.CurrentCulture);
        }

        private static void EnsureColumnIncluded(
            DataGridView grid,
            IList<DataGridViewColumn> columns,
            string columnName)
        {
            DataGridViewColumn column = grid.Columns[columnName];
            if (column != null && !columns.Contains(column))
            {
                columns.Add(column);
            }
        }

        private static string Fit(string value, float width, float fontSize)
        {
            int maxCharacters = Math.Max(1, (int)(width / (fontSize * 0.55f)));
            if (value.Length <= maxCharacters)
            {
                return value;
            }
            return value.Substring(0, Math.Max(1, maxCharacters - 1)) + "~";
        }

        private static float GetColumnWidth(int index, int count)
        {
            if (count == ColumnWidths.Length)
            {
                return ColumnWidths[index];
            }
            return (PageWidth - LeftMargin * 2) / count;
        }

        private static float GetTableWidth(int count)
        {
            if (count == ColumnWidths.Length)
            {
                float total = 0;
                foreach (float width in ColumnWidths)
                {
                    total += width;
                }
                return total;
            }
            return PageWidth - LeftMargin * 2;
        }

        private static void AppendText(StringBuilder content, float x, float y, string text, float size, bool bold)
        {
            byte[] encoded = AnsiEncoding.GetBytes(text);
            StringBuilder hex = new StringBuilder(encoded.Length * 2);
            foreach (byte value in encoded)
            {
                hex.Append(value.ToString("X2", CultureInfo.InvariantCulture));
            }
            content.Append("BT /F").Append(bold ? "2" : "1").Append(' ')
                .Append(size.ToString(CultureInfo.InvariantCulture))
                .Append(" Tf 1 0 0 1 ")
                .Append(x.ToString("0.##", CultureInfo.InvariantCulture)).Append(' ')
                .Append(y.ToString("0.##", CultureInfo.InvariantCulture))
                .Append(" Tm <").Append(hex).Append("> Tj ET\n");
        }

        private static void AppendLine(StringBuilder content, float x1, float y1, float x2, float y2)
        {
            content.Append("0.5 w ").Append(x1.ToString("0.##", CultureInfo.InvariantCulture)).Append(' ')
                .Append(y1.ToString("0.##", CultureInfo.InvariantCulture)).Append(" m ")
                .Append(x2.ToString("0.##", CultureInfo.InvariantCulture)).Append(' ')
                .Append(y2.ToString("0.##", CultureInfo.InvariantCulture)).Append(" l S\n");
        }

        private static byte[] Combine(byte[] first, byte[] second, byte[] third)
        {
            byte[] result = new byte[first.Length + second.Length + third.Length];
            Buffer.BlockCopy(first, 0, result, 0, first.Length);
            Buffer.BlockCopy(second, 0, result, first.Length, second.Length);
            Buffer.BlockCopy(third, 0, result, first.Length + second.Length, third.Length);
            return result;
        }

        private static void WriteAscii(Stream stream, string value)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(value);
            stream.Write(bytes, 0, bytes.Length);
        }
    }
}
