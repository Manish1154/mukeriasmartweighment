using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments.Enquiry
{
    public partial class CentreLock : SForm
    {
        IssuedQueryData obj = new IssuedQueryData();
        ClActionMenu AMenu = new ClActionMenu();
        ParamControl pobj = new ParamControl();

        ToolStripMenuItem menuitem;
        public static int ISModify = 0;
        public static int ISDelete = 0;

        // old category of each table
        string OldCategTT = "";   // t_token
        string OldCategTD = "";   // vib_truckdat
        string OldLockTT = "0";   // t_token  (tt_tag)
        string OldLockTD = "0";   // vib_truckdat (t_tag)
        string TKn = "";          // loaded token
        string ChallanNo = "";    // for log

        bool foundInTToken = false;
        bool foundInTruckdat = false;

        bool isLoading = false;   // prevents re-entry of Leave
        string lastToken = "";    // last processed token

        public CentreLock()
        {
            InitializeComponent();
        }

        private void CentreVarietychange_Load(object sender, EventArgs e)
        {
            if (menuitem != null)
            {
                string MenuItem = menuitem.Name;
                AMenu.getUserAction(MenuItem, Constr.currentuser, out ISModify, out ISDelete);
                if (ISModify != 1 && Constr.currentuser.ToLower().Trim() != "su")
                {
                    btnUpdate.Enabled = false;
                }
            }
            san_form1.start();
            DisableControl();
        }

        private string NormLock(object v)
        {
            return (v != null && v.ToString().Trim() == "1") ? "1" : "0";
        }

        private List<TextBox> GetAllTextBoxes(Control parent)
        {
            List<TextBox> list = new List<TextBox>();
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox) list.Add((TextBox)c);
                if (c.HasChildren) list.AddRange(GetAllTextBoxes(c));
            }
            return list;
        }

        private void DisableControl()
        {
            foreach (TextBox t in GetAllTextBoxes(this))
            {
                t.Enabled = false;
            }
            txtTokenNo.Enabled = true;
            checkBox1.Enabled = false;
        }

        void Reset()
        {
            foreach (TextBox t in GetAllTextBoxes(this))
            {
                t.Text = "";
            }
            TKn = ""; ChallanNo = ""; lastToken = "";
            OldCategTT = ""; OldCategTD = "";
            OldLockTT = "0"; OldLockTD = "0";
            checkBox1.Checked = false;
            foundInTToken = false;
            foundInTruckdat = false;
            DisableControl();
            txtTokenNo.Focus();
        }

        // ------------------------------------------------------------------
        //  Token No Leave -> check both tables
        // ------------------------------------------------------------------
        private void txtTokenNo_Leave(object sender, EventArgs e)
        {
            string tok = txtTokenNo.Text.Trim();
            if (tok.Length == 0) return;
            if (isLoading) return;          // already running
            if (tok == lastToken) return;   // same token, skip

            isLoading = true;
            lastToken = tok;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                int dummy;
                if (!int.TryParse(tok, out dummy))
                {
                    MessageBox.Show("Token No must be numeric.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Reset();
                    return;
                }

                DataTable dtTT = obj.CentreCategCheckTToken(tok);       // t_token : token no only
                DataTable dtTD = obj.CentreCategCheckTruckdat(tok);     // vib_truckdat : token + T_TARE=0

                foundInTToken = dtTT != null && dtTT.Rows.Count > 0;
                foundInTruckdat = dtTD != null && dtTD.Rows.Count > 0;

                if (!foundInTToken && !foundInTruckdat)
                {
                    MessageBox.Show("No matching record found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Reset();
                    return;
                }

                List<string> foundTables = new List<string>();
                if (foundInTToken) foundTables.Add("t_token");
                if (foundInTruckdat) foundTables.Add("vib_truckdat");

                MessageBox.Show("Data found in: " + string.Join(", ", foundTables),
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Category 0 not allowed
                if (foundInTToken && dtTT.Columns.Contains("TT_CATEG")
                    && dtTT.Rows[0]["TT_CATEG"].ToString().Trim() == "0")
                {
                    MessageBox.Show("Category 0 is not allowed.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Reset();
                    return;
                }
                if (foundInTruckdat && dtTD.Columns.Contains("T_CATEG")
                    && dtTD.Rows[0]["T_CATEG"].ToString().Trim() == "0")
                {
                    MessageBox.Show("Category 0 is not allowed.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Reset();
                    return;
                }

                // disable all, then show data
                DisableControl();

                if (foundInTToken)
                {
                    DataTable dt = obj.CentreCategTTokenData(tok);
                    if (dt != null && dt.Rows.Count > 0) DisplayFromTToken(dt);
                }
                if (foundInTruckdat)
                {
                    DataTable dt = obj.CentreCategTruckdatData(tok);
                    if (dt != null && dt.Rows.Count > 0) DisplayFromTruckdat(dt, !foundInTToken);
                }

                // warn if categories differ
                if (foundInTToken && foundInTruckdat && (OldCategTT != OldCategTD || OldLockTT != OldLockTD))
                {
                    MessageBox.Show("Values differ in both tables.\n\nt_token : Category " + OldCategTT + ", Lock " + OldLockTT +
                                    "\nvib_truckdat : Category " + OldCategTD + ", Lock " + OldLockTD +
                                    "\n\nBoth will be updated.",
                                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                TKn = tok;
                txtCateg.Enabled = true;     // category editable
                checkBox1.Enabled = true;    // lock editable
                txtCateg.Focus();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                isLoading = false;
            }
        }

        void DisplayFromTToken(DataTable dt)
        {
            DataRow r = dt.Rows[0];
            txtTokenNo.Text = r["tt_no"].ToString();
            txtTokenDate.Text = r["TT_Date"].ToString();
            txtTokenTime.Text = r["TT_Time"].ToString();
            txtTruckNo.Text = r["tt_truck"].ToString();
            txtCentreCode.Text = r["tt_cnt"].ToString();
            txtCentreName.Text = r["c_name"].ToString();
            txtChallan.Text = r["TT_CHLN"].ToString();
            txtNill.Text = r["TT_NILL"].ToString();
            txtArrDate.Text = r["tt_A_CDT"].ToString();
            txtArrTime.Text = r["tt_A_CNT"].ToString();
            txtDepDate.Text = r["TT_D_CDT"].ToString();
            txtDepTime.Text = r["TT_D_CNT"].ToString();
            txtCentreBal.Text = r["TT_99BAL"].ToString();
            txtTokenClerk.Text = r["TT_Oper"].ToString();
            txtTransCode.Text = r["tt_tp_cd"].ToString();
            txtTransName.Text = r["TP_Name"].ToString();
            txtCentreClerkCode.Text = r["tt_cclerk"].ToString();
            txtCentreClerkName.Text = r["CL_NAME"].ToString();
            txtChallanQty.Text = r["TT_C_Wt"].ToString();
            txtCardNo.Text = r["tt_card_NO"].ToString();
            txtCateg.Text = r["tt_CaTEG"].ToString();

            ChallanNo = txtChallan.Text.Trim();
            OldCategTT = txtCateg.Text.Trim();

            OldLockTT = NormLock(r["tt_tag"]);
            checkBox1.Checked = (OldLockTT == "1");
        }

        // showAll = true -> no t_token record, show truckdat data
        void DisplayFromTruckdat(DataTable dt, bool showAll)
        {
            DataRow r = dt.Rows[0];
            OldCategTD = r["T_CATEG"].ToString().Trim();
            OldLockTD = NormLock(r["T_TAG"]);

            if (!showAll) return;   // t_token data already shown

            txtTokenNo.Text = r["T_TOKEN"].ToString();
            txtTruckNo.Text = r["T_TRUCK"].ToString();
            txtChallan.Text = r["T_CHALLAN"].ToString();
            txtNill.Text = r["T_NILL"].ToString();
            txtCentreBal.Text = r["T_99BAL"].ToString();
            txtTransCode.Text = r["T_TP_CD"].ToString();
            txtTransName.Text = r["TP_Name"].ToString();
            txtCentreClerkCode.Text = r["T_CCLERK"].ToString();
            txtChallanQty.Text = r["T_C_WT"].ToString();
            txtCardNo.Text = r["T_CARD_NO"].ToString();
            txtCateg.Text = OldCategTD;
            checkBox1.Checked = (OldLockTD == "1");

            ChallanNo = txtChallan.Text.Trim();
        }

        // ------------------------------------------------------------------
        //  Update
        // ------------------------------------------------------------------
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (TKn == "" || (!foundInTToken && !foundInTruckdat))
                {
                    MessageBox.Show("Data Not Found", "Message");
                    return;
                }

                string newCateg = txtCateg.Text.Trim();
                string newLock = checkBox1.Checked ? "1" : "0";

                int newVal;
                if (!int.TryParse(newCateg, out newVal))
                {
                    MessageBox.Show("Category must be numeric.", "Invalid");
                    return;
                }
                if (newVal == 0)
                {
                    MessageBox.Show("Category 0 is not allowed.", "Not Allowed");
                    return;
                }

                bool categTT = foundInTToken && OldCategTT != newCateg;
                bool categTD = foundInTruckdat && OldCategTD != newCateg;
                bool lockTT = foundInTToken && OldLockTT != newLock;
                bool lockTD = foundInTruckdat && OldLockTD != newLock;

                if (!categTT && !categTD && !lockTT && !lockTD)
                {
                    MessageBox.Show("Nothing For Update", "Information");
                    return;
                }

                // no category downgrade
                int oldVal;
                if (categTT && int.TryParse(OldCategTT, out oldVal) && newVal < oldVal)
                {
                    MessageBox.Show("Category cannot be downgraded.", "Not Allowed");
                    return;
                }
                if (categTD && int.TryParse(OldCategTD, out oldVal) && newVal < oldVal)
                {
                    MessageBox.Show("Category cannot be downgraded.", "Not Allowed");
                    return;
                }

                var confirmResult = MessageBox.Show("Do you want to Upadte data??", "Confirm Update!!", MessageBoxButtons.YesNo);
                if (confirmResult != DialogResult.Yes) return;

                List<string> updated = new List<string>();

                // ---- t_token ----
                if (categTT && obj.CentreCategUpdateTToken(TKn, newCateg))
                {
                    pobj.InsertVibLog(TKn, ChallanNo, "T_TOKEN", "TT_CATEG", OldCategTT, newCateg);
                    updated.Add("t_token (category)");
                }
                if (lockTT && obj.CentreCategUpdateTTokenLock(TKn, newLock))
                {
                    pobj.InsertVibLog(TKn, ChallanNo, "T_TOKEN", "TT_TAG", OldLockTT, newLock);
                    updated.Add("t_token (lock)");
                }

                // ---- vib_truckdat ----
                if (categTD && obj.CentreCategUpdateTruckdat(TKn, newCateg))
                {
                    pobj.InsertVibLog(TKn, ChallanNo, "VIB_TRUCKDAT", "T_CATEG", OldCategTD, newCateg);
                    updated.Add("vib_truckdat (category)");
                }
                if (lockTD && obj.CentreCategUpdateTruckdatLock(TKn, newLock))
                {
                    pobj.InsertVibLog(TKn, ChallanNo, "VIB_TRUCKDAT", "T_TAG", OldLockTD, newLock);
                    updated.Add("vib_truckdat");
                }

                if (updated.Count > 0)
                {
                    MessageBox.Show("Updated Successfully in: " + string.Join(", ", updated), "Information");
                    Reset();
                }
                else
                {
                    MessageBox.Show("Update failed.", "Message");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
