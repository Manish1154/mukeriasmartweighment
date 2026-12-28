using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighment
{
    public partial class ModifyPurchaseTare : SForm
    {
        private decimal purchaseNo;
        private string indentNo;
        private decimal gross;
        private decimal tare;
        private decimal joona;
        private decimal amount;
        private decimal smpAmount;
        private int state;
        private int categoryCode;
        private int tokenJoonaFlag;
        private int centreJoonaFlag;
        private string categoryName;
        private bool loaded;
        private string lastLookup;

        public ModifyPurchaseTare()
        {
            InitializeComponent();
        }

        private void txtPurchaseNo_TextChanged(object sender, EventArgs e)
        {
            loaded = false;
            lastLookup = null;
            ClearData();
        }

        private void txtPurchaseNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                LoadRecord();
            }
        }

        private void txtPurchaseNo_Leave(object sender, EventArgs e)
        {
            LoadRecord();
        }

        private void txtTare_TextChanged(object sender, EventArgs e)
        {
            if (loaded)
            {
                Recalculate();
            }
        }

        private void LoadRecord()
        {
            string value = txtPurchaseNo.Text.Trim();
            if (value.Length == 0 || lastLookup == value)
            {
                return;
            }

            decimal number;
            if (!decimal.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out number) ||
                number < 1m || number > 999999999m)
            {
                lblStatus.Text = "Enter a valid Purchase Tare No.";
                MessageBox.Show(this, lblStatus.Text, "Invalid Purchase Tare No",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            loaded = false;
            ClearData();
            try
            {
                string query =
                    "SELECT M.M_NUMBER, M.M_IND_NO, M.M_CATEG, M.M_GROSS, M.M_TARE, " +
                    "M.M_JOONA, M.M_AMOUNT, M.M_SMP_AMT, ISNULL(G.G_STATE, 0) AS G_STATE, " +
                    "ISNULL(GR.GR_JOONA, 0) AS TOKEN_JOONA, ISNULL(C.C_JOONA, 0) AS CENTRE_JOONA, " +
                    "ISNULL(VG.NAME, '') AS CATEG_NAME " +
                    "FROM dbo.MILL_PUR AS M " +
                    "LEFT JOIN dbo.VIB_GROWER AS G ON G.G_VILL = M.M_VILL AND G.G_CODE = M.M_GROW " +
                    "LEFT JOIN dbo.VARGROUP AS VG ON VG.CODE = M.M_CATEG " +
                    "LEFT JOIN dbo.GROSS AS GR ON GR.GR_NO = M.M_GROS_NO " +
                    "LEFT JOIN dbo.VIB_CENTRE AS C ON C.C_CODE = GR.GR_INDCN " +
                    "WHERE M.M_NUMBER = '" + number.ToString("0", CultureInfo.InvariantCulture) + "'";

                DataRow row = OracleDb.get_DataRow(query, Constr.constr);
                lastLookup = value;
                if (row == null)
                {
                    lblStatus.Text = "Purchase Tare No " + value + " was not found.";
                    MessageBox.Show(this, lblStatus.Text, "Record Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                purchaseNo = Convert.ToDecimal(row["M_NUMBER"]);
                indentNo = row["M_IND_NO"].ToString().Trim();
                categoryCode = Convert.ToInt32(row["M_CATEG"]);
                gross = Convert.ToDecimal(row["M_GROSS"]);
                tare = Convert.ToDecimal(row["M_TARE"]);
                joona = Convert.ToDecimal(row["M_JOONA"]);
                amount = Convert.ToDecimal(row["M_AMOUNT"]);
                smpAmount = Convert.ToDecimal(row["M_SMP_AMT"]);
                state = Convert.ToInt32(row["G_STATE"]);
                tokenJoonaFlag = Convert.ToInt32(row["TOKEN_JOONA"]);
                centreJoonaFlag = Convert.ToInt32(row["CENTRE_JOONA"]);
                categoryName = row["CATEG_NAME"].ToString().Trim();

                txtGross.Text = FormatWeight(gross);
                txtTare.Text = FormatWeight(tare);
                txtJoona.Text = FormatWeight(joona);
                txtNetWeight.Text = FormatWeight(CalculateNetWeight(gross, tare, joona));
                txtAmount.Text = FormatWeight(amount);
                txtSmpAmount.Text = FormatWeight(smpAmount);
                loaded = true;
                Recalculate();
            }
            catch (Exception ex)
            {
                lastLookup = null;
                lblStatus.Text = "Could not load the purchase tare record.";
                MessageBox.Show(this, lblStatus.Text + Environment.NewLine + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearData()
        {
            txtGross.Clear();
            txtTare.Clear();
            txtJoona.Clear();
            txtNetWeight.Clear();
            txtAmount.Clear();
            txtSmpAmount.Clear();
            lblStatus.Text = string.Empty;
            lblChanges.Text = string.Empty;
        }

        private void Recalculate()
        {
            decimal newTare;
            if (!decimal.TryParse(txtTare.Text.Trim(), NumberStyles.Number,
                    CultureInfo.CurrentCulture, out newTare) ||
                newTare <= 0m || newTare >= gross)
            {
                txtJoona.Clear();
                txtNetWeight.Clear();
                txtAmount.Clear();
                txtSmpAmount.Clear();
                lblChanges.Text = "Tare weight must be greater than zero and less than gross weight.";
                return;
            }

            decimal newJoona = CalculateJoona(gross, newTare);
            decimal netWeight = CalculateNetWeight(gross, newTare, newJoona);
            decimal totalRate;
            decimal smpRate;
            GetRates(out totalRate, out smpRate);
            decimal newAmount = decimal.Round(netWeight * totalRate, 3, MidpointRounding.AwayFromZero);
            decimal newSmpAmount = decimal.Round(netWeight * smpRate, 3, MidpointRounding.AwayFromZero);

            txtJoona.Text = FormatWeight(newJoona);
            txtNetWeight.Text = FormatWeight(netWeight);
            txtAmount.Text = FormatWeight(newAmount);
            txtSmpAmount.Text = FormatWeight(newSmpAmount);
            lblChanges.Text = BuildChanges(newTare, newJoona, newAmount, newSmpAmount);
            lblStatus.Text = "Review recalculated values, then save the tare change.";
        }

        private decimal CalculateJoona(decimal grossWeight, decimal tareWeight)
        {
            //if (tokenJoonaFlag != 1 && centreJoonaFlag != 1)
            //{
            //    return 0m;
            //}

            decimal weightInKilograms = (grossWeight - tareWeight) * 100m;
            decimal roundedQuintals = decimal.Floor((weightInKilograms + 50m) / 100m);
            return Math.Round((roundedQuintals * GWControl.JOONA_PERCENT) / 100m, 2);
        }

        private static decimal CalculateNetWeight(decimal grossWeight, decimal tareWeight, decimal joonaWeight)
        {
            return decimal.Truncate((grossWeight - tareWeight - joonaWeight) * 100m) / 100m;
        }

        private void GetRates(out decimal totalRate, out decimal smpRate)
        {
            totalRate = 0m;
            smpRate = 0m;
            if (categoryCode == 0 || string.Equals(categoryName, "BURNT", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            bool up = state == 0;
            if (string.Equals(categoryName, "EARLY", StringComparison.OrdinalIgnoreCase))
            {
                totalRate = Convert.ToDecimal(up ? GWControl.UP_TOT_EARLY_RATE : GWControl.BIHAR_TOT_EARLY_RATE);
                smpRate = Convert.ToDecimal(up ? GWControl.UP_SMP_EARLY_RATE : GWControl.BIHAR_SMP_EARLY_RATE);
            }
            else if (string.Equals(categoryName, "GENERAL", StringComparison.OrdinalIgnoreCase))
            {
                totalRate = Convert.ToDecimal(up ? GWControl.UP_TOT_GENERAL_RATE : GWControl.BIHAR_TOT_GENERAL_RATE);
                smpRate = Convert.ToDecimal(up ? GWControl.UP_SMP_GENERAL_RATE : GWControl.BIHAR_SMP_GENERAL_RATE);
            }
            else if (string.Equals(categoryName, "REJECTED", StringComparison.OrdinalIgnoreCase))
            {
                totalRate = Convert.ToDecimal(up ? GWControl.UP_TOT_REJECTED_RATE : GWControl.BIHAR_TOT_REJECTED_RATE);
                smpRate = Convert.ToDecimal(up ? GWControl.UP_SMP_REJECTED_RATE : GWControl.BIHAR_SMP_REJECTED_RATE);
            }
        }

        private string BuildChanges(decimal newTare, decimal newJoona, decimal newAmount, decimal newSmpAmount)
        {
            string changes = string.Empty;
            AppendChange(ref changes, "M_TARE", tare, newTare);
            AppendChange(ref changes, "M_JOONA", joona, newJoona);
            AppendChange(ref changes, "M_AMOUNT", amount, newAmount);
            AppendChange(ref changes, "M_SMP_AMT", smpAmount, newSmpAmount);
            return changes.Length == 0 ? "No values have changed." : "Fields to be updated: " + changes;
        }

        private static void AppendChange(ref string changes, string field, decimal oldValue, decimal newValue)
        {
            if (oldValue == newValue)
            {
                return;
            }
            if (changes.Length > 0)
            {
                changes += " | ";
            }
            changes += field + ": " + FormatWeight(oldValue) + " -> " + FormatWeight(newValue);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal newTare;
            if (!loaded || !decimal.TryParse(txtTare.Text.Trim(), NumberStyles.Number,
                    CultureInfo.CurrentCulture, out newTare) ||
                newTare <= 0m || newTare >= gross ||
                newTare > 999999999.99m || decimal.Round(newTare, 2) != newTare)
            {
                MessageBox.Show(this, "Load a Purchase Tare No and enter a valid tare weight with up to 2 decimal places.",
                    "Invalid Tare Weight", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal newJoona = CalculateJoona(gross, newTare);
            decimal netWeight = CalculateNetWeight(gross, newTare, newJoona);
            decimal totalRate;
            decimal smpRate;
            GetRates(out totalRate, out smpRate);
            decimal newAmount = decimal.Round(netWeight * totalRate, 3, MidpointRounding.AwayFromZero);
            decimal newSmpAmount = decimal.Round(netWeight * smpRate, 3, MidpointRounding.AwayFromZero);
            if (newTare == tare && newJoona == joona && newAmount == amount && newSmpAmount == smpAmount)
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

            string no = purchaseNo.ToString("0", CultureInfo.InvariantCulture);
            try
            {
                ParamControl auditLog = new ParamControl();
                if (!InsertLog(auditLog, no, "M_TARE", tare, newTare) ||
                    !InsertLog(auditLog, no, "M_JOONA", joona, newJoona) ||
                    !InsertLog(auditLog, no, "M_AMOUNT", amount, newAmount) ||
                    !InsertLog(auditLog, no, "M_SMP_AMT", smpAmount, newSmpAmount))
                {
                    lblStatus.Text = "Could not write all changed values to the audit log.";
                    MessageBox.Show(this, lblStatus.Text + " The tare record was not updated.",
                        "Audit Log Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string update = "UPDATE dbo.MILL_PUR SET M_TARE = '" + FormatInvariant(newTare) +
                    "', M_JOONA = '" + FormatInvariant(newJoona) +
                    "', M_AMOUNT = '" + FormatInvariant(newAmount) +
                    "', M_SMP_AMT = '" + FormatInvariant(newSmpAmount) +
                    "', ISWEB = CASE WHEN ISWEB = 1 THEN 0 ELSE ISWEB END" +
                    " WHERE M_NUMBER = '" + no +
                    "' AND M_TARE = '" + FormatInvariant(tare) +
                    "' AND M_JOONA = '" + FormatInvariant(joona) +
                    "' AND M_AMOUNT = '" + FormatInvariant(amount) +
                    "' AND M_SMP_AMT = '" + FormatInvariant(smpAmount) + "'";
                if (OracleDb.ExecuteNonQuery(update, Constr.constr) != 1)
                {
                    loaded = false;
                    lastLookup = null;
                    lblStatus.Text = "The purchase tare record changed. Reload it before saving.";
                    MessageBox.Show(this, lblStatus.Text, "Record Changed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                tare = newTare;
                joona = newJoona;
                amount = newAmount;
                smpAmount = newSmpAmount;
                txtJoona.Text = FormatWeight(joona);
                txtNetWeight.Text = FormatWeight(netWeight);
                txtAmount.Text = FormatWeight(amount);
                txtSmpAmount.Text = FormatWeight(smpAmount);
                lblChanges.Text = BuildChanges(tare, joona, amount, smpAmount);
                lblStatus.Text = "Purchase tare updated and changes logged successfully.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "The purchase tare was not saved.";
                MessageBox.Show(this, lblStatus.Text + Environment.NewLine + ex.Message,
                    "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool InsertLog(ParamControl auditLog, string number, string field, decimal oldValue, decimal newValue)
        {
            if (oldValue == newValue)
            {
                return true;
            }
            return auditLog.InsertVibLog(number, indentNo, "VIB_MILL_PUR", field,
                FormatInvariant(oldValue), FormatInvariant(newValue));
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
