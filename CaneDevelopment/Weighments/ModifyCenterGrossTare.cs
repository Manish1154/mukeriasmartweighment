using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighment
{
    public partial class ModifyCenterGrossTare : SForm
    {
        private int getPass;
        private string challan;
        private decimal gross;
        private decimal tare;
        private decimal joona;
        private int tokenJoonaFlag;
        private int centreJoonaFlag;
        private string transporterCode;
        private string loaderCode;
        private bool tareCompleted;
        private bool joonaCalculationAllowed;
        private bool loaded;
        private bool loading;
        private string lastLookup;

        public ModifyCenterGrossTare()
        {
            InitializeComponent();
        }

        private void txtGetPass_TextChanged(object sender, EventArgs e)
        {
            loaded = false;
            lastLookup = null;
            ClearData();
        }

        private void txtGetPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                LoadRecord();
            }
        }

        private void txtGetPass_Leave(object sender, EventArgs e)
        {
            LoadRecord();
        }

        private void LoadRecord()
        {
            string value = txtGetPass.Text.Trim();
            if (value.Length == 0 || lastLookup == value)
            {
                return;
            }

            int number;
            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out number) ||
                number < 1 || number > 99999999)
            {
                lblStatus.Text = "Enter a valid Get Pass No.";
                MessageBox.Show(this, lblStatus.Text, "Invalid Get Pass No",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            loaded = false;
            ClearData();
            try
            {
                string query =
                    "SELECT T.T_GETPASS, T.T_CHALLAN, T.T_GROSS, T.T_TARE, T.T_JOONA, " +
                    "T.T_TP_CD, T.T_LD_CD, T.T_TOKEN_JOONA, ISNULL(C.C_JOONA, 0) AS C_JOONA, " +
                    "T.T_DATE, T.T_G_DATE, T.T_TT_DATE_TIME, T.T_TOKEN " +
                    "FROM dbo.TRUCKDAT AS T " +
                    "LEFT JOIN dbo.VIB_CENTRE AS C ON C.C_CODE = T.T_CENTRE " +
                    "WHERE T.T_GETPASS = '" + number.ToString(CultureInfo.InvariantCulture) + "'";

                DataRow row = OracleDb.get_DataRow(query, Constr.constr);
                lastLookup = value;
                if (row == null)
                {
                    lblStatus.Text = "Get Pass No " + value + " was not found.";
                    MessageBox.Show(this, lblStatus.Text, "Record Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                getPass = Convert.ToInt32(row["T_GETPASS"]);
                challan = row["T_CHALLAN"].ToString();
                gross = Convert.ToDecimal(row["T_GROSS"]);
                tare = Convert.ToDecimal(row["T_TARE"]);
                joona = Convert.ToDecimal(row["T_JOONA"]);
                tokenJoonaFlag = Convert.ToInt32(row["T_TOKEN_JOONA"]);
                centreJoonaFlag = Convert.ToInt32(row["C_JOONA"]);
                transporterCode = row["T_TP_CD"].ToString().Trim();
                loaderCode = row["T_LD_CD"].ToString().Trim();
                tareCompleted = IsTareCompleted(row["T_DATE"], tare);
                joonaCalculationAllowed = IsJoonaCalculationAllowed(row["T_DATE"], tare);

                DataTable transporters = OracleDb.get_Table(
                    "SELECT CAST(tp_code AS varchar(10)) AS tp_code, tp_name " +
                    "FROM VIB_TRANS ORDER BY tp_code",
                    Constr.constr);
                DataTable loaders = OracleDb.get_Table(
                    "SELECT CAST(LD_CODE AS varchar(10)) tp_code, LD_NAME AS tp_name " +
                    "FROM VIB_LOADER ORDER BY LD_CODE",
                    Constr.constr);
                AddCurrentCodeIfMissing(transporters, "tp_code", "tp_name", transporterCode);
                AddCurrentCodeIfMissing(loaders, "tp_code", "tp_name", loaderCode);

                loading = true;
                txtGross.Text = FormatWeight(gross);
                txtTare.Text = FormatWeight(tare);
                txtTareDate.Text = FormatDate(row["T_DATE"], true);
                txtGrossDate.Text = FormatDate(row["T_G_DATE"], true);
                txtTokenDate.Text = FormatDate(row["T_TT_DATE_TIME"], false);
                txtToken.Text = row["T_TOKEN"].ToString();
                BindCodeList(cmbTransporter, transporters, transporterCode);
                BindCodeList(cmbLoader, loaders, loaderCode);
                txtTare.Enabled = tareCompleted;
                lblTareNote.Text = tareCompleted
                    ? string.Empty
                    : "Tare has not been completed. Tare weight cannot be changed.";
                loading = false;
                loaded = true;
                UpdateCalculatedDisplay();
                ShowChanges();
                lblStatus.Text = "Truck weighment record loaded.";
            }
            catch (Exception ex)
            {
                loading = false;
                lastLookup = null;
                lblStatus.Text = "Could not load the truck weighment record.";
                MessageBox.Show(this, lblStatus.Text + Environment.NewLine + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearData()
        {
            loading = true;
            txtGross.Clear();
            txtTare.Clear();
            txtJoona.Clear();
            txtNetWeight.Clear();
            txtTareDate.Clear();
            txtGrossDate.Clear();
            txtTokenDate.Clear();
            txtToken.Clear();
            cmbTransporter.DataSource = null;
            cmbLoader.DataSource = null;
            txtTare.Enabled = false;
            lblTareNote.Text = string.Empty;
            lblChanges.Text = string.Empty;
            lblStatus.Text = string.Empty;
            loading = false;
        }

        private static bool IsTareCompleted(object dateValue, decimal tareValue)
        {
            bool missing = dateValue == null || dateValue == DBNull.Value;
            if (!missing)
            {
                missing = Convert.ToDateTime(dateValue).Date == new DateTime(1900, 1, 1);
            }
            return !(missing && tareValue == 0m);
        }

        private static bool IsJoonaCalculationAllowed(object dateValue, decimal tareValue)
        {
            if (dateValue == null || dateValue == DBNull.Value || tareValue == 0m)
            {
                return false;
            }

            return Convert.ToDateTime(dateValue).Date != new DateTime(1900, 1, 1);
        }

        private static string FormatDate(object value, bool dateOnly)
        {
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }
            DateTime date = Convert.ToDateTime(value);
            if (date.Date == new DateTime(1900, 1, 1))
            {
                return string.Empty;
            }
            return dateOnly
                ? date.ToString("dd-MM-yyyy", CultureInfo.CurrentCulture)
                : date.ToString("dd-MM-yyyy HH:mm", CultureInfo.CurrentCulture);
        }

        private static void AddCurrentCodeIfMissing(DataTable table, string codeColumn, string nameColumn, string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return;
            }
            foreach (DataRow row in table.Rows)
            {
                if (string.Equals(row[codeColumn].ToString().Trim(), code, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
            DataRow current = table.NewRow();
            current[codeColumn] = code;
            current[nameColumn] = code + " (current)";
            table.Rows.Add(current);
        }

        private static void BindCodeList(ComboBox comboBox, DataTable table, string code)
        {
            comboBox.DataSource = null;
            comboBox.DisplayMember = "tp_name";
            comboBox.ValueMember = "tp_code";
            comboBox.DataSource = table;
            comboBox.SelectedIndex = -1;
            for (int i = 0; i < table.Rows.Count; i++)
            {
                if (string.Equals(table.Rows[i]["tp_code"].ToString().Trim(), code,
                    StringComparison.OrdinalIgnoreCase))
                {
                    comboBox.SelectedIndex = i;
                    break;
                }
            }
        }

        private void txtGross_TextChanged(object sender, EventArgs e)
        {
            ShowChanges();
        }

        private void txtTare_TextChanged(object sender, EventArgs e)
        {
            ShowChanges();
        }

        private void cmbTransporter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowChanges();
        }

        private void cmbLoader_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowChanges();
        }

        private string SelectedCode(ComboBox comboBox)
        {
            return comboBox.SelectedValue == null ? string.Empty : comboBox.SelectedValue.ToString().Trim();
        }

        private void ShowChanges()
        {
            if (!loaded || loading)
            {
                return;
            }
            UpdateCalculatedDisplay();
            decimal newGross;
            decimal newTare;
            bool validGross = decimal.TryParse(txtGross.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out newGross);
            bool validTare = decimal.TryParse(txtTare.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out newTare);
            string changes = string.Empty;
            if (validGross)
            {
                AppendChange(ref changes, "T_GROSS", gross, newGross);
            }
            if (validTare)
            {
                AppendChange(ref changes, "T_TARE", tare, newTare);
            }
            if (joonaCalculationAllowed && validGross && validTare && newTare > 0m && newGross > newTare)
            {
                AppendChange(ref changes, "T_JOONA", joona, CalculateJoona(newGross, newTare));
            }
            AppendCodeChange(ref changes, "T_TP_CD", transporterCode, SelectedCode(cmbTransporter));
            AppendCodeChange(ref changes, "T_LD_CD", loaderCode, SelectedCode(cmbLoader));
            lblChanges.Text = changes.Length == 0 ? "No values have changed." : "Fields to be updated: " + changes;
        }

        private void UpdateCalculatedDisplay()
        {
            decimal newGross;
            decimal newTare;
            if (!decimal.TryParse(txtGross.Text.Trim(), NumberStyles.Number,
                    CultureInfo.CurrentCulture, out newGross) ||
                !decimal.TryParse(txtTare.Text.Trim(), NumberStyles.Number,
                    CultureInfo.CurrentCulture, out newTare) ||
                newTare <= 0m || newGross <= newTare ||
                !joonaCalculationAllowed)
            {
                txtJoona.Clear();
                txtNetWeight.Clear();
                return;
            }
            decimal newJoona = CalculateJoona(newGross, newTare);
            txtJoona.Text = FormatWeight(newJoona);
            txtNetWeight.Text = FormatWeight(CalculateNetWeight(newGross, newTare, newJoona));
        }

        private decimal CalculateJoona(decimal grossWeight, decimal tareWeight)
        {
            //if (tokenJoonaFlag != 1 && centreJoonaFlag != 1)
            //{
            //    return 0m;
            //}
            decimal weightInKilograms = (grossWeight - tareWeight) * 100m;
            decimal adjustedWeight = weightInKilograms + 50m;
            decimal roundedQuintals = (adjustedWeight - adjustedWeight % 100m) / 100m;
            return Math.Round((roundedQuintals * GWControl.JOONA_PERCENT) / 100m, 2);
        }

        private static decimal CalculateNetWeight(decimal grossWeight, decimal tareWeight, decimal joonaWeight)
        {
            return decimal.Truncate((grossWeight - tareWeight - joonaWeight) * 100m) / 100m;
        }

        private static void AppendChange(ref string changes, string field, decimal oldValue, decimal newValue)
        {
            if (oldValue == newValue)
            {
                return;
            }
            AddChange(ref changes, field, FormatWeight(oldValue), FormatWeight(newValue));
        }

        private static void AppendCodeChange(ref string changes, string field, string oldValue, string newValue)
        {
            if (!string.Equals(oldValue, newValue, StringComparison.OrdinalIgnoreCase))
            {
                AddChange(ref changes, field, oldValue, newValue);
            }
        }

        private static void AddChange(ref string changes, string field, string oldValue, string newValue)
        {
            if (changes.Length > 0)
            {
                changes += " | ";
            }
            changes += field + ": " + oldValue + " -> " + newValue;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int inputGetPass;
            if (!loaded || !int.TryParse(txtGetPass.Text.Trim(), NumberStyles.None,
                    CultureInfo.InvariantCulture, out inputGetPass) || inputGetPass != getPass)
            {
                MessageBox.Show(this, "Load a valid Get Pass No before saving.",
                    "Get Pass Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal newGross;
            decimal newTare;
            if (!decimal.TryParse(txtGross.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out newGross) ||
                newGross <= 0m || newGross > 999999999.99m || decimal.Round(newGross, 2) != newGross)
            {
                MessageBox.Show(this, "Enter a valid gross weight with up to 2 decimal places.",
                    "Invalid Gross Weight", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGross.Focus();
                return;
            }
            if (!decimal.TryParse(txtTare.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out newTare) ||
                newTare < 0m || newTare > 999999999.99m || decimal.Round(newTare, 2) != newTare ||
                newTare >= newGross)
            {
                MessageBox.Show(this, "Enter a tare weight less than gross, with up to 2 decimal places.",
                    "Invalid Tare Weight", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTare.Focus();
                return;
            }
            if (!tareCompleted && newTare != tare)
            {
                MessageBox.Show(this, "Tare cannot be changed because tare weighing is not complete.",
                    "Tare Not Completed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newTransporter = SelectedCode(cmbTransporter);
            string newLoader = SelectedCode(cmbLoader);
            if (newTransporter.Length == 0 || newLoader.Length == 0)
            {
                MessageBox.Show(this, "Select both a transporter and a loader.",
                    "Required Codes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool updateJoona = joonaCalculationAllowed && newTare > 0m;
            decimal newJoona = updateJoona ? CalculateJoona(newGross, newTare) : joona;
            if (newGross == gross && newTare == tare && (!updateJoona || newJoona == joona) &&
                string.Equals(newTransporter, transporterCode, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(newLoader, loaderCode, StringComparison.OrdinalIgnoreCase))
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

            string getPassText = getPass.ToString(CultureInfo.InvariantCulture);
            try
            {
                ParamControl audit = new ParamControl();
                if (!InsertFieldLog(audit, getPassText, "T_GROSS", gross, newGross) ||
                    !InsertFieldLog(audit, getPassText, "T_TARE", tare, newTare) ||
                    (updateJoona && !InsertFieldLog(audit, getPassText, "T_JOONA", joona, newJoona)) ||
                    !InsertCodeLog(audit, getPassText, "T_TP_CD", transporterCode, newTransporter) ||
                    !InsertCodeLog(audit, getPassText, "T_LD_CD", loaderCode, newLoader))
                {
                    lblStatus.Text = "Could not write all changed values to the audit log.";
                    MessageBox.Show(this, lblStatus.Text + " The truck weighment was not updated.",
                        "Audit Log Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string update =
                    "UPDATE dbo.TRUCKDAT SET T_GROSS = '" + FormatInvariant(newGross) +
                    "', T_TARE = '" + FormatInvariant(newTare) +
                    "'";
                if (updateJoona)
                {
                    update += ", T_JOONA = '" + FormatInvariant(newJoona) + "'";
                }
                update += ", T_TP_CD = '" + Escape(newTransporter) +
                    "', T_LD_CD = '" + Escape(newLoader) +
                    "', ISWEB = CASE WHEN ISWEB = 1 THEN 0 ELSE ISWEB END" +
                    " WHERE T_GETPASS = '" + getPassText +
                    "' AND T_GROSS = '" + FormatInvariant(gross) +
                    "' AND T_TARE = '" + FormatInvariant(tare) +
                    "' AND T_TP_CD = '" + Escape(transporterCode) +
                    "' AND T_LD_CD = '" + Escape(loaderCode) + "'";
                if (updateJoona)
                {
                    update += " AND T_JOONA = '" + FormatInvariant(joona) + "'";
                }
                if (newTare != tare)
                {
                    update += " AND NOT ((T_DATE IS NULL OR T_DATE = '19000101') AND T_TARE = 0)";
                }
                if (OracleDb.ExecuteNonQuery(update, Constr.constr) != 1)
                {
                    loaded = false;
                    lastLookup = null;
                    lblStatus.Text = "The truck weighment changed or failed tare validation. Reload it before saving.";
                    MessageBox.Show(this, lblStatus.Text, "Record Changed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                gross = newGross;
                tare = newTare;
                joona = newJoona;
                transporterCode = newTransporter;
                loaderCode = newLoader;
                lblChanges.Text = "No values have changed.";
                lblStatus.Text = "Truck weighment updated and changes logged successfully.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "The truck weighment was not saved.";
                MessageBox.Show(this, lblStatus.Text + Environment.NewLine + ex.Message,
                    "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool InsertFieldLog(ParamControl audit, string code1, string field, decimal oldValue, decimal newValue)
        {
            if (oldValue == newValue)
            {
                return true;
            }
            return audit.InsertVibLog(code1, "0", "VIB_TRUCKDAT", field,
                FormatInvariant(oldValue), FormatInvariant(newValue));
        }

        private bool InsertCodeLog(ParamControl audit, string code1, string field, string oldValue, string newValue)
        {
            if (string.Equals(oldValue, newValue, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            return audit.InsertVibLog(code1, "0", "VIB_TRUCKDAT", field, oldValue, newValue);
        }

        private static string Escape(string value)
        {
            return value.Replace("'", "''");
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
