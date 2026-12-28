using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace WeightB
{
    public sealed class frmPaymentSave : Form
    {
        private readonly decimal gatePass;
        private readonly decimal challanNo;
        private readonly bool isEdit;
        private readonly Label gatePassValue;
        private readonly Label challanValue;
        private readonly Label grossValue;
        private readonly Label tareValue;
        private readonly Label joonaValue;
        private readonly Label netValue;
        private readonly TextBox rateTextBox;
        private readonly Label amountValue;
        private readonly DateTimePicker paymentDatePicker;
        private readonly TextBox referenceTextBox;
        private readonly ComboBox modeComboBox;
        private decimal gross;
        private decimal tare;
        private decimal joona;
        private decimal net;
        private decimal rate;
        private decimal amount;
        private bool hasRate;

        public frmPaymentSave(decimal gatePass, decimal challanNo, bool isEdit)
        {
            this.gatePass = gatePass;
            this.challanNo = challanNo;
            this.isEdit = isEdit;

            Text = isEdit ? "Edit Payment" : "Save Payment";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(470, 390);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 2,
                RowCount = 12,
                AutoSize = false
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            gatePassValue = AddValueRow(layout, 0, "Gross slip / gate pass");
            challanValue = AddValueRow(layout, 1, "Challan no");
            grossValue = AddValueRow(layout, 2, "Gross");
            tareValue = AddValueRow(layout, 3, "Tare");
            joonaValue = AddValueRow(layout, 4, "Joona");
            netValue = AddValueRow(layout, 5, "Net weight");
            rateTextBox = new TextBox { Dock = DockStyle.Fill };
            AddInputRow(layout, 6, "Rate", rateTextBox);
            rateTextBox.TextChanged += RateTextBox_TextChanged;
            amountValue = AddValueRow(layout, 7, "Payment amount");

            paymentDatePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Dock = DockStyle.Fill
            };
            AddInputRow(layout, 8, "Payment date", paymentDatePicker);

            referenceTextBox = new TextBox { MaxLength = 100, Dock = DockStyle.Fill };
            AddInputRow(layout, 9, "Reference", referenceTextBox);

            modeComboBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDown,
                MaxLength = 30,
                Dock = DockStyle.Fill
            };
            modeComboBox.Items.AddRange(new object[] { "Cash", "Cheque", "Bank Transfer", "UPI", "Other" });
            AddInputRow(layout, 10, "Mode", modeComboBox);

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Fill,
                WrapContents = false
            };
            Button saveButton = new Button { Text = isEdit ? "Update Payment" : "Save Payment", AutoSize = true };
            saveButton.Click += delegate { SavePayment(); };
            Button cancelButton = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(saveButton);
            buttons.Controls.Add(cancelButton);
            layout.Controls.Add(buttons, 0, 11);
            layout.SetColumnSpan(buttons, 2);

            Controls.Add(layout);
            AcceptButton = saveButton;
            CancelButton = cancelButton;
            Load += Form_Load;
        }

        private static Label AddValueRow(TableLayoutPanel layout, int row, string label)
        {
            Label value = new Label
            {
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Text = ""
            };
            AddInputRow(layout, row, label, value);
            return value;
        }

        private static void AddInputRow(TableLayoutPanel layout, int row, string label, Control input)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            layout.Controls.Add(new Label
            {
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Text = label + ":"
            }, 0, row);
            layout.Controls.Add(input, 1, row);
        }

        private void Form_Load(object sender, EventArgs e)
        {
            gatePassValue.Text = gatePass.ToString(CultureInfo.InvariantCulture);
            challanValue.Text = challanNo.ToString(CultureInfo.InvariantCulture);

            try
            {
                using (SqlConnection connection = new SqlConnection(Constr.consec))
                using (SqlCommand command = new SqlCommand(
                    "SELECT T_GETPASS, T_CHALLAN, T_GROSS, T_TARE, T_JOONA, T_RATE " +
                    "FROM dbo.TRUCKDAT WHERE T_GETPASS = @GatePass AND T_CHALLAN = @ChallanNo",
                    connection))
                {
                    AddDecimalParameter(command, "@GatePass", gatePass, 8, 0);
                    AddDecimalParameter(command, "@ChallanNo", challanNo, 13, 0);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("The selected truck transaction was not found.");
                        }

                        if (!isEdit && reader["T_RATE"] == DBNull.Value)
                        {
                            throw new InvalidOperationException("T_RATE has not been set for this transaction. Update the center rate before saving payment.");
                        }

                        gross = Convert.ToDecimal(reader["T_GROSS"]);
                        tare = Convert.ToDecimal(reader["T_TARE"]);
                        joona = Convert.ToDecimal(reader["T_JOONA"]);
                        if (reader["T_RATE"] != DBNull.Value)
                        {
                            rate = Convert.ToDecimal(reader["T_RATE"]);
                            hasRate = true;
                        }
                        net = gross - tare - joona;
                        amount = decimal.Round(net * rate, 2, MidpointRounding.AwayFromZero);
                    }
                }

                if (isEdit)
                {
                    LoadExistingPayment();
                }

                grossValue.Text = FormatAmount(gross);
                tareValue.Text = FormatAmount(tare);
                joonaValue.Text = FormatAmount(joona);
                netValue.Text = FormatAmount(net);
                rateTextBox.Text = rate.ToString("0.#####", CultureInfo.CurrentCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load payment details.\r\n\r\n" + ex.Message, "Save Payment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Abort;
                Close();
            }
        }

        private void LoadExistingPayment()
        {
            using (SqlConnection connection = new SqlConnection(Constr.consec))
            using (SqlCommand command = new SqlCommand(
                "SELECT NetWeight, T_RATE, PaymentAmount, PaymentDate, PaymentReference, PaymentMode " +
                "FROM dbo.TruckPayment WHERE T_GETPASS = @GatePass AND T_CHALLAN = @ChallanNo",
                connection))
            {
                AddDecimalParameter(command, "@GatePass", gatePass, 8, 0);
                AddDecimalParameter(command, "@ChallanNo", challanNo, 13, 0);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("The saved payment was not found. Refresh the checklist and try again.");
                    }

                    net = reader["NetWeight"] == DBNull.Value
                        ? gross - tare - joona
                        : Convert.ToDecimal(reader["NetWeight"]);
                    if (reader["T_RATE"] != DBNull.Value)
                    {
                        rate = Convert.ToDecimal(reader["T_RATE"]);
                        hasRate = true;
                    }
                    if (!hasRate)
                    {
                        throw new InvalidOperationException("No rate is available for this payment. Set T_RATE on the truck transaction before editing.");
                    }
                    amount = reader["PaymentAmount"] == DBNull.Value
                        ? decimal.Round(net * rate, 2, MidpointRounding.AwayFromZero)
                        : Convert.ToDecimal(reader["PaymentAmount"]);
                    paymentDatePicker.Value = Convert.ToDateTime(reader["PaymentDate"]);
                    referenceTextBox.Text = reader["PaymentReference"] == DBNull.Value
                        ? ""
                        : Convert.ToString(reader["PaymentReference"]);
                    modeComboBox.Text = Convert.ToString(reader["PaymentMode"]);
                }
            }
        }

        private void SavePayment()
        {
            if (!TryReadRate(out rate))
            {
                MessageBox.Show("Enter a valid rate with no more than 5 decimal places.", "Save Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rateTextBox.Focus();
                return;
            }

            amount = decimal.Round(net * rate, 2, MidpointRounding.AwayFromZero);

            string mode = modeComboBox.Text.Trim();
            string reference = referenceTextBox.Text.Trim();
            if (mode.Length == 0)
            {
                MessageBox.Show("Enter a payment mode.", "Save Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                modeComboBox.Focus();
                return;
            }

            if (mode.Length > 30)
            {
                MessageBox.Show("Payment mode cannot exceed 30 characters.", "Save Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                modeComboBox.Focus();
                return;
            }

            if (!isEdit && Constr.currentuser != null && Constr.currentuser.Length > 30)
            {
                MessageBox.Show("The current user name exceeds the payment table's 30-character limit.", "Save Payment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(Constr.consec))
                using (SqlCommand command = new SqlCommand(
                    isEdit
                        ? "UPDATE dbo.TruckPayment SET NetWeight = @NetWeight, T_RATE = @Rate, " +
                            "PaymentAmount = @PaymentAmount, PaymentDate = @PaymentDate, " +
                            "PaymentReference = @Reference, PaymentMode = @Mode " +
                            "WHERE T_GETPASS = @GatePass AND T_CHALLAN = @ChallanNo"
                        : "INSERT INTO dbo.TruckPayment " +
                            "(T_GETPASS, T_CHALLAN, NetWeight, T_RATE, PaymentAmount, PaymentDate, PaymentReference, PaymentMode, CreatedBy) " +
                            "VALUES (@GatePass, @ChallanNo, @NetWeight, @Rate, @PaymentAmount, @PaymentDate, @Reference, @Mode, @CreatedBy)",
                    connection))
                {
                    AddDecimalParameter(command, "@GatePass", gatePass, 8, 0);
                    AddDecimalParameter(command, "@ChallanNo", challanNo, 13, 0);
                    AddDecimalParameter(command, "@NetWeight", net, 12, 2);
                    AddDecimalParameter(command, "@Rate", rate, 9, 5);
                    AddDecimalParameter(command, "@PaymentAmount", amount, 18, 2);
                    command.Parameters.Add("@PaymentDate", SqlDbType.Date).Value = paymentDatePicker.Value.Date;
                    command.Parameters.Add("@Reference", SqlDbType.VarChar, 100).Value =
                        reference.Length == 0 ? (object)DBNull.Value : reference;
                    command.Parameters.Add("@Mode", SqlDbType.VarChar, 30).Value = mode;
                    if (!isEdit)
                    {
                        command.Parameters.Add("@CreatedBy", SqlDbType.VarChar, 30).Value = Constr.currentuser ?? "";
                    }

                    connection.Open();
                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException("The payment was not found and could not be updated.");
                    }
                }

                MessageBox.Show(isEdit ? "Payment updated." : "Payment saved.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("A payment has already been saved for this gate pass.", "Save Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Unable to save payment.\r\n\r\n" + ex.Message, "Save Payment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save payment.\r\n\r\n" + ex.Message, "Save Payment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AddDecimalParameter(SqlCommand command, string name, decimal value, byte precision, byte scale)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
        }

        private static string FormatAmount(decimal value)
        {
            return value.ToString("N2", CultureInfo.CurrentCulture);
        }

        private void RateTextBox_TextChanged(object sender, EventArgs e)
        {
            decimal enteredRate;
            if (!TryReadRate(out enteredRate))
            {
                amountValue.Text = "Enter a valid rate";
                return;
            }

            rate = enteredRate;
            amount = decimal.Round(net * rate, 2, MidpointRounding.AwayFromZero);
            amountValue.Text = FormatAmount(amount);
        }

        private bool TryReadRate(out decimal value)
        {
            return decimal.TryParse(
                    rateTextBox.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out value) &&
                value >= 0 &&
                value <= 9999.99999m &&
                decimal.Round(value, 5) == value;
        }
    }
}
