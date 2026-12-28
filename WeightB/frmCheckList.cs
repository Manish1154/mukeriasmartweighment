using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace WeightB
{
    public sealed class frmCheckList : Form
    {
        private readonly TextBox gatePassTextBox;
        private readonly TextBox challanTextBox;
        private readonly TextBox truckTextBox;
        private readonly ComboBox centreComboBox;
        private readonly DateTimePicker tokenFromPicker;
        private readonly DateTimePicker tokenToPicker;
        private readonly DateTimePicker grossFromPicker;
        private readonly DateTimePicker grossToPicker;
        private readonly DateTimePicker tareFromPicker;
        private readonly DateTimePicker tareToPicker;
        private readonly DataGridView resultGrid;
        private readonly ToolStripStatusLabel statusLabel;

        public frmCheckList()
        {
            Text = "Check List";
            StartPosition = FormStartPosition.Manual;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 650);

            FlowLayoutPanel filterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(8),
                WrapContents = true
            };

            gatePassTextBox = CreateTextFilter(filterPanel, "Gross slip / gate pass", 125);
            challanTextBox = CreateTextFilter(filterPanel, "Challan no", 145);
            truckTextBox = CreateTextFilter(filterPanel, "Truck no", 110);

            centreComboBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 210
            };
            AddFilter(filterPanel, "Center", centreComboBox);

            tokenFromPicker = CreateDatePicker();
            tokenToPicker = CreateDatePicker();
            AddDateRangeFilter(filterPanel, "Token date", tokenFromPicker, tokenToPicker);

            grossFromPicker = CreateDatePicker();
            grossToPicker = CreateDatePicker();
            AddDateRangeFilter(filterPanel, "Gross date", grossFromPicker, grossToPicker);

            tareFromPicker = CreateDatePicker();
            tareToPicker = CreateDatePicker();
            AddDateRangeFilter(filterPanel, "Tare date", tareFromPicker, tareToPicker);

            Button searchButton = new Button { Text = "Search", AutoSize = true };
            searchButton.Click += delegate { LoadReport(); };
            filterPanel.Controls.Add(searchButton);

            Button clearButton = new Button { Text = "Clear", AutoSize = true };
            clearButton.Click += delegate { ClearFilters(); };
            filterPanel.Controls.Add(clearButton);

            FlowLayoutPanel actionPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(8, 2, 8, 2),
                WrapContents = false
            };

            Button exportButton = new Button { Text = "Export PDF", AutoSize = true };
            exportButton.Click += delegate { ExportPdf(); };
            actionPanel.Controls.Add(exportButton);

            resultGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };
            DataGridViewButtonColumn paymentColumn = new DataGridViewButtonColumn
            {
                Name = "AddPayment",
                HeaderText = "Payment",
                Text = "Add Payment",
                UseColumnTextForButtonValue = false
            };
            resultGrid.Columns.Add(paymentColumn);
            resultGrid.CellContentClick += ResultGrid_CellContentClick;
            resultGrid.DataBindingComplete += ResultGrid_DataBindingComplete;

            StatusStrip status = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            status.Items.Add(statusLabel);

            Controls.Add(resultGrid);
            Controls.Add(status);
            Controls.Add(actionPanel);
            Controls.Add(filterPanel);

            Load += Form_Load;
        }

        private void Form_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCentres();
                LoadReport();
            }
            catch (Exception ex)
            {
                ShowError("Unable to load checklist data.", ex);
            }
        }

        private static TextBox CreateTextFilter(FlowLayoutPanel parent, string label, int width)
        {
            TextBox textBox = new TextBox { Width = width };
            AddFilter(parent, label, textBox);
            return textBox;
        }

        private static void AddFilter(FlowLayoutPanel parent, string label, Control input)
        {
            FlowLayoutPanel group = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Margin = new Padding(4)
            };
            group.Controls.Add(new Label { Text = label, AutoSize = true });
            group.Controls.Add(input);
            parent.Controls.Add(group);
        }

        private static DateTimePicker CreateDatePicker()
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                ShowCheckBox = true,
                Checked = false,
                Width = 112
            };
        }

        private static void AddDateRangeFilter(
            FlowLayoutPanel parent,
            string label,
            DateTimePicker fromPicker,
            DateTimePicker toPicker)
        {
            FlowLayoutPanel group = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Margin = new Padding(4)
            };
            group.Controls.Add(new Label { Text = label, AutoSize = true });

            FlowLayoutPanel dates = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                Margin = Padding.Empty
            };
            dates.Controls.Add(new Label { Text = "From", AutoSize = true, Padding = new Padding(0, 5, 0, 0) });
            dates.Controls.Add(fromPicker);
            dates.Controls.Add(new Label { Text = "To", AutoSize = true, Padding = new Padding(4, 5, 0, 0) });
            dates.Controls.Add(toPicker);
            group.Controls.Add(dates);
            parent.Controls.Add(group);
        }

        private void LoadCentres()
        {
            using (SqlConnection connection = new SqlConnection(Constr.consec))
            using (SqlCommand command = new SqlCommand(
                "SELECT C_CODE, C_NAME FROM dbo.CENTRE ORDER BY C_CODE",
                connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataTable centres = new DataTable();
                adapter.Fill(centres);

                DataRow allRow = centres.NewRow();
                allRow["C_CODE"] = DBNull.Value;
                allRow["C_NAME"] = "All centers";
                centres.Rows.InsertAt(allRow, 0);

                centres.Columns.Add("DisplayName", typeof(string), "IIF(ISNULL(C_CODE, 0) = 0, C_NAME, CONVERT(C_CODE, 'System.String') + ' - ' + C_NAME)");
                centreComboBox.DataSource = centres;
                centreComboBox.DisplayMember = "DisplayName";
                centreComboBox.ValueMember = "C_CODE";
                centreComboBox.SelectedIndex = 0;
            }
        }

        private void LoadReport()
        {
            try
            {
                decimal gatePass;
                decimal challanNo;
                if (!TryReadOptionalNumber(gatePassTextBox, "Gross slip / gate pass", out gatePass) ||
                    !TryReadOptionalNumber(challanTextBox, "Challan number", out challanNo))
                {
                    return;
                }

                string query =
                    "SELECT td.T_GETPASS AS [Gate Pass], " +
                    "td.T_CHALLAN AS [Challan No], " +
                    "td.T_TRUCK AS [Truck No], " +
                    "CONVERT(varchar(10), td.T_CENTRE) + ' - ' + ISNULL(c.C_NAME, '') AS [Center], " +
                    "CASE td.T_CATEG WHEN 10 THEN 'Early' WHEN 20 THEN 'General' WHEN 30 THEN 'Reject' ELSE CONVERT(varchar(10), td.T_CATEG) END AS [Category], " +
                    "td.T_GROSS AS [Gross Weight], td.T_G_DATE AS [Gross Date], " +
                    "td.T_TARE AS [Tare Weight], td.T_DATE AS [Tare Date], td.T_JOONA AS [Joona], " +
                    "p.PaymentId AS [Payment ID], p.NetWeight AS [Net Weight], " +
                    "p.PaymentAmount AS [Payment Amount], p.PaymentDate AS [Payment Date], " +
                    "td.T_TT_DATE_TIME AS [Token Date] " +
                    "FROM dbo.TRUCKDAT AS td " +
                    "LEFT JOIN dbo.CENTRE AS c ON c.C_CODE = td.T_CENTRE " +
                    "LEFT JOIN dbo.TruckPayment AS p ON p.T_GETPASS = td.T_GETPASS AND p.T_CHALLAN = td.T_CHALLAN " +
                    "WHERE 1 = 1";

                using (SqlConnection connection = new SqlConnection(Constr.consec))
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;

                    if (gatePassTextBox.Text.Trim().Length > 0)
                    {
                        query += " AND td.T_GETPASS = @GatePass";
                        AddDecimalParameter(command, "@GatePass", gatePass, 8, 0);
                    }

                    if (challanTextBox.Text.Trim().Length > 0)
                    {
                        query += " AND td.T_CHALLAN = @ChallanNo";
                        AddDecimalParameter(command, "@ChallanNo", challanNo, 13, 0);
                    }

                    if (truckTextBox.Text.Trim().Length > 0)
                    {
                        query += " AND td.T_TRUCK LIKE @TruckNo";
                        command.Parameters.Add("@TruckNo", SqlDbType.VarChar, 10).Value = "%" + truckTextBox.Text.Trim() + "%";
                    }

                    if (centreComboBox.SelectedValue != null && centreComboBox.SelectedValue != DBNull.Value)
                    {
                        query += " AND td.T_CENTRE = @CentreCode";
                        command.Parameters.Add("@CentreCode", SqlDbType.Decimal).Value = Convert.ToDecimal(centreComboBox.SelectedValue);
                        command.Parameters["@CentreCode"].Precision = 4;
                        command.Parameters["@CentreCode"].Scale = 0;
                    }

                    AddDateRangeFilter(command, ref query, "td.T_TT_DATE_TIME", "@TokenFrom", "@TokenTo", tokenFromPicker, tokenToPicker);
                    AddDateRangeFilter(command, ref query, "td.T_G_DATE", "@GrossFrom", "@GrossTo", grossFromPicker, grossToPicker);
                    AddDateRangeFilter(command, ref query, "td.T_DATE", "@TareFrom", "@TareTo", tareFromPicker, tareToPicker);

                    command.CommandText = query + " ORDER BY td.T_GETPASS DESC";

                    DataTable results = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(results);
                    }

                    resultGrid.DataSource = results;
                    statusLabel.Text = results.Rows.Count + " record(s)";
                }
            }
            catch (Exception ex)
            {
                ShowError("Unable to search truckdat.", ex);
            }
        }

        private static bool TryReadOptionalNumber(TextBox textBox, string fieldName, out decimal value)
        {
            value = 0;
            string text = textBox.Text.Trim();
            if (text.Length == 0)
            {
                return true;
            }

            if (decimal.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value))
            {
                return true;
            }

            MessageBox.Show(fieldName + " must contain digits only.", "Invalid filter", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            textBox.Focus();
            return false;
        }

        private static void AddDecimalParameter(SqlCommand command, string name, decimal value, byte precision, byte scale)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
        }

        private static void AddDateRangeFilter(
            SqlCommand command,
            ref string query,
            string column,
            string fromParameter,
            string toParameter,
            DateTimePicker fromPicker,
            DateTimePicker toPicker)
        {
            if (fromPicker.Checked && toPicker.Checked && fromPicker.Value.Date > toPicker.Value.Date)
            {
                throw new InvalidOperationException("A date range start cannot be after its end.");
            }

            if (fromPicker.Checked)
            {
                query += " AND " + column + " >= " + fromParameter;
                command.Parameters.Add(fromParameter, SqlDbType.DateTime).Value = fromPicker.Value.Date;
            }

            if (toPicker.Checked)
            {
                query += " AND " + column + " < " + toParameter;
                command.Parameters.Add(toParameter, SqlDbType.DateTime).Value = toPicker.Value.Date.AddDays(1);
            }
        }

        private void ResultGrid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            string[] columnOrder =
            {
                "Gate Pass", "Challan No", "Truck No", "Center", "Category",
                "Gross Weight", "Gross Date", "Tare Weight", "Tare Date", "Joona",
                "Net Weight", "Payment Amount", "Payment Date"
            };
            for (int i = 0; i < columnOrder.Length; i++)
            {
                if (resultGrid.Columns.Contains(columnOrder[i]))
                {
                    resultGrid.Columns[columnOrder[i]].DisplayIndex = i;
                }
            }

            if (resultGrid.Columns.Contains("Token Date"))
            {
                resultGrid.Columns["Token Date"].Visible = false;
            }

            if (resultGrid.Columns.Contains("Payment ID"))
            {
                resultGrid.Columns["Payment ID"].Visible = false;
            }

            if (resultGrid.Columns.Contains("AddPayment"))
            {
                resultGrid.Columns["AddPayment"].DisplayIndex = resultGrid.Columns.Count - 1;
            }

            foreach (DataGridViewRow row in resultGrid.Rows)
            {
                row.Cells["AddPayment"].Value =
                    row.Cells["Payment ID"].Value == DBNull.Value ? "Add Payment" : "Edit Payment";
            }

            if (resultGrid.Columns.Contains("Gate Pass"))
            {
                resultGrid.Columns["Gate Pass"].Width = 90;
            }

            if (resultGrid.Columns.Contains("Challan No"))
            {
                resultGrid.Columns["Challan No"].Width = 115;
            }

            if (resultGrid.Columns.Contains("Center"))
            {
                resultGrid.Columns["Center"].Width = 180;
            }

            if (resultGrid.Columns.Contains("Net Weight"))
            {
                resultGrid.Columns["Net Weight"].DefaultCellStyle.Format = "N2";
            }

            if (resultGrid.Columns.Contains("Payment Amount"))
            {
                resultGrid.Columns["Payment Amount"].DefaultCellStyle.Format = "N2";
            }

            if (resultGrid.Columns.Contains("Payment Date"))
            {
                resultGrid.Columns["Payment Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void ClearFilters()
        {
            gatePassTextBox.Clear();
            challanTextBox.Clear();
            truckTextBox.Clear();
            centreComboBox.SelectedIndex = 0;
            tokenFromPicker.Checked = false;
            tokenToPicker.Checked = false;
            grossFromPicker.Checked = false;
            grossToPicker.Checked = false;
            tareFromPicker.Checked = false;
            tareToPicker.Checked = false;
            LoadReport();
        }

        private void ResultGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                e.ColumnIndex >= 0 &&
                resultGrid.Columns[e.ColumnIndex].Name == "AddPayment")
            {
                AddPayment(e.RowIndex);
            }
        }

        private void AddPayment(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= resultGrid.Rows.Count)
            {
                return;
            }

            DataGridViewRow row = resultGrid.Rows[rowIndex];
            if (row.IsNewRow)
            {
                return;
            }

            decimal gatePass = Convert.ToDecimal(row.Cells["Gate Pass"].Value);
            decimal challanNo = Convert.ToDecimal(row.Cells["Challan No"].Value);
            bool isEdit = row.Cells["Payment ID"].Value != DBNull.Value;
            using (frmPaymentSave form = new frmPaymentSave(gatePass, challanNo, isEdit))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadReport();
                    statusLabel.Text = (isEdit ? "Payment updated for gate pass " : "Payment saved for gate pass ") +
                        gatePass.ToString(CultureInfo.InvariantCulture);
                }
            }
        }

        private void ExportPdf()
        {
            if (resultGrid.Rows.Count == 0)
            {
                MessageBox.Show("There are no rows to export.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "PDF files (*.pdf)|*.pdf";
                dialog.DefaultExt = "pdf";
                dialog.AddExtension = true;
                dialog.FileName = "Truck_Check_List_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".pdf";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    PdfTableExporter.Export(resultGrid, dialog.FileName, "Truck Check List");
                    MessageBox.Show("PDF exported successfully.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ShowError("Unable to export the PDF.", ex);
                }
            }
        }

        private static void ShowError(string message, Exception ex)
        {
            MessageBox.Show(message + "\r\n\r\n" + ex.Message, "Check List", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
