using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace WeightB
{
    public sealed class frmPayments : Form
    {
        private readonly DataGridView paymentGrid;
        private readonly ToolStripStatusLabel statusLabel;
        private readonly TextBox gatePassTextBox;
        private readonly TextBox challanTextBox;
        private readonly TextBox userTextBox;

        public frmPayments()
        {
            Text = "Payments";
            StartPosition = FormStartPosition.Manual;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(850, 500);

            FlowLayoutPanel toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(8, 4, 8, 4),
                WrapContents = true
            };
            gatePassTextBox = CreateFilter(toolbar, "Gate pass", 110);
            challanTextBox = CreateFilter(toolbar, "Challan no", 140);
            userTextBox = CreateFilter(toolbar, "User", 140);
            userTextBox.MaxLength = 30;

            Button searchButton = new Button { Text = "Search", AutoSize = true };
            searchButton.Click += delegate { LoadPayments(); };
            toolbar.Controls.Add(searchButton);

            Button clearButton = new Button { Text = "Clear", AutoSize = true };
            clearButton.Click += delegate
            {
                gatePassTextBox.Clear();
                challanTextBox.Clear();
                userTextBox.Clear();
                LoadPayments();
            };
            toolbar.Controls.Add(clearButton);

            paymentGrid = new DataGridView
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

            StatusStrip status = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            status.Items.Add(statusLabel);

            Controls.Add(paymentGrid);
            Controls.Add(status);
            Controls.Add(toolbar);
            Load += delegate { LoadPayments(); };
        }

        private void LoadPayments()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Constr.consec))
                using (SqlCommand command = new SqlCommand())
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Connection = connection;
                    string query =
                        "SELECT PaymentId AS [Payment ID], T_GETPASS AS [Gate Pass], T_CHALLAN AS [Challan No], " +
                        "NetWeight AS [Net Weight], T_RATE AS [Rate], PaymentAmount AS [Payment Amount], " +
                        "PaymentDate AS [Payment Date], PaymentMode AS [Mode], PaymentReference AS [Reference], " +
                        "CreatedBy AS [Created By], CreatedAt AS [Created At] " +
                        "FROM dbo.TruckPayment WHERE 1 = 1";

                    decimal gatePass;
                    if (gatePassTextBox.Text.Trim().Length > 0)
                    {
                        if (!TryReadNumber(gatePassTextBox, "Gate pass", 8, out gatePass))
                        {
                            return;
                        }

                        query += " AND T_GETPASS = @GatePass";
                        AddDecimalParameter(command, "@GatePass", gatePass, 8, 0);
                    }

                    decimal challanNo;
                    if (challanTextBox.Text.Trim().Length > 0)
                    {
                        if (!TryReadNumber(challanTextBox, "Challan number", 13, out challanNo))
                        {
                            return;
                        }

                        query += " AND T_CHALLAN = @ChallanNo";
                        AddDecimalParameter(command, "@ChallanNo", challanNo, 13, 0);
                    }

                    if (userTextBox.Text.Trim().Length > 0)
                    {
                        query += " AND CreatedBy LIKE @CreatedBy";
                        command.Parameters.Add("@CreatedBy", SqlDbType.VarChar, 30).Value =
                            "%" + userTextBox.Text.Trim() + "%";
                    }

                    command.CommandText = query + " ORDER BY PaymentId DESC";
                    DataTable payments = new DataTable();
                    adapter.Fill(payments);
                    paymentGrid.DataSource = payments;
                    paymentGrid.Columns["Rate"].DefaultCellStyle.Format = "N2";
                    paymentGrid.Columns["Payment Amount"].DefaultCellStyle.Format = "N2";
                    statusLabel.Text = payments.Rows.Count + " payment(s)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load payments. Make sure the TruckPayment table script has been applied.\r\n\r\n" + ex.Message,
                    "Payments",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static TextBox CreateFilter(FlowLayoutPanel parent, string label, int width)
        {
            FlowLayoutPanel group = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Margin = new Padding(4)
            };
            group.Controls.Add(new Label { Text = label, AutoSize = true });
            TextBox textBox = new TextBox { Width = width };
            group.Controls.Add(textBox);
            parent.Controls.Add(group);
            return textBox;
        }

        private bool TryReadNumber(TextBox textBox, string description, int digits, out decimal value)
        {
            if (!decimal.TryParse(textBox.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out value) ||
                value < 0 ||
                value > (digits == 8 ? 99999999m : 9999999999999m))
            {
                MessageBox.Show(
                    description + " must be a whole number with at most " + digits + " digits.",
                    "Payments",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textBox.Focus();
                return false;
            }

            return true;
        }

        private static void AddDecimalParameter(SqlCommand command, string name, decimal value, byte precision, byte scale)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
        }
    }
}
