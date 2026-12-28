using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighment
{
    public partial class ModifyPurchaseGross : SForm
    {
        private decimal loadedGrossNo;
        private decimal loadedQty;
        private bool hasLoadedRecord;
        private string lastLookup;

        public ModifyPurchaseGross()
        {
            InitializeComponent();
        }

        private void txtGrossNo_TextChanged(object sender, EventArgs e)
        {
            hasLoadedRecord = false;
            lastLookup = null;
            txtGrossWt.Clear();
            lblStatus.Text = string.Empty;
        }

        private void txtGrossNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                LoadRecord();
            }
        }

        private void txtGrossNo_Leave(object sender, EventArgs e)
        {
            LoadRecord();
        }

        private void LoadRecord()
        {
            string value = txtGrossNo.Text.Trim();
            if (value.Length == 0 || lastLookup == value)
            {
                return;
            }

            decimal grossNo;
            if (!decimal.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out grossNo) ||
                grossNo < 1m || grossNo > 99999999m)
            {
                lblStatus.Text = "Enter a valid Gross Slip No.";
                MessageBox.Show(this, lblStatus.Text, "Invalid Gross Slip No",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            hasLoadedRecord = false;
            txtGrossWt.Clear();
            try
            {
                DataRow row = OracleDb.get_DataRow(
                    "SELECT GR_NO, GR_QTY FROM dbo.GROSS WHERE GR_NO = '" +
                    grossNo.ToString("0", CultureInfo.InvariantCulture) + "'",
                    Constr.constr);
                lastLookup = value;
                if (row == null)
                {
                    lblStatus.Text = "Gross Slip No " + value + " was not found.";
                    MessageBox.Show(this, lblStatus.Text, "Record Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                loadedGrossNo = Convert.ToDecimal(row["GR_NO"]);
                loadedQty = Convert.ToDecimal(row["GR_QTY"]);
                txtGrossWt.Text = FormatWeight(loadedQty);
                hasLoadedRecord = true;
                lblStatus.Text = "Gross record loaded.";
            }
            catch (Exception ex)
            {
                lastLookup = null;
                lblStatus.Text = "Could not load the gross record.";
                MessageBox.Show(this, lblStatus.Text + Environment.NewLine + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal newQty;
            if (!hasLoadedRecord || !decimal.TryParse(txtGrossWt.Text.Trim(), NumberStyles.Number,
                    CultureInfo.CurrentCulture, out newQty) ||
                newQty <= 0m || newQty > 999999999.99m || decimal.Round(newQty, 2) != newQty)
            {
                MessageBox.Show(this, "Load a Gross Slip No and enter a valid gross weight with up to 2 decimal places.",
                    "Invalid Gross Weight", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newQty == loadedQty)
            {
                lblStatus.Text = "No values have changed.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Constr.currentuser))
            {
                MessageBox.Show(this, "The current user could not be identified.",
                    "User Not Available", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string grossNoText = loadedGrossNo.ToString("0", CultureInfo.InvariantCulture);
            bool recordUpdated = false;
            try
            {
                string update = "UPDATE dbo.GROSS SET GR_QTY = '" + FormatInvariant(newQty) +
                    "' WHERE GR_NO = '" + grossNoText + "' AND GR_QTY = '" +
                    FormatInvariant(loadedQty) + "'";
                if (OracleDb.ExecuteNonQuery(update, Constr.constr) != 1)
                {
                    hasLoadedRecord = false;
                    lastLookup = null;
                    lblStatus.Text = "The gross record changed. Reload it before saving.";
                    MessageBox.Show(this, lblStatus.Text, "Record Changed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                recordUpdated = true;

                ParamControl auditLog = new ParamControl();
                if (!auditLog.InsertVibLog(grossNoText, "0", "VIB_GROSS", "GR_QTY",
                        FormatInvariant(loadedQty), FormatInvariant(newQty)))
                {
                    lblStatus.Text = "Gross weight was updated, but its audit log could not be written.";
                    MessageBox.Show(this, lblStatus.Text, "Audit Log Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    loadedQty = newQty;
                    txtGrossWt.Text = FormatWeight(newQty);
                    return;
                }

                loadedQty = newQty;
                txtGrossWt.Text = FormatWeight(newQty);
                lblStatus.Text = "Gross weight updated and logged successfully.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = recordUpdated
                    ? "The gross weight was updated, but its audit log could not be written."
                    : "The gross weight was not saved.";
                MessageBox.Show(this, lblStatus.Text + Environment.NewLine + ex.Message,
                    recordUpdated ? "Audit Log Failed" : "Update Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatWeight(decimal value)
        {
            return value.ToString("0.00", CultureInfo.CurrentCulture);
        }

        private static string FormatInvariant(decimal value)
        {
            return value.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }
}
