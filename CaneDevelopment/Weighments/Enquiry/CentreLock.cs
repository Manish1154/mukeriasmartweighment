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
        //ClActionMenu AMenu = new ClActionMenu();
        ParamControl pobj = new ParamControl();
        public static int ISModify = 0;
        public static int ISDelete = 0;
        string OldLockTT = "0";
        string OldLockTD = "0";
        string TKn = "";
        string ChallanNo = "";
        bool foundInTToken = false;
        bool foundInTruckdat = false;
        string lastToken = "";

        public CentreLock()
        {
            InitializeComponent();
           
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

      

        void Reset()
        {
            foreach (TextBox t in GetAllTextBoxes(this))
            {
                t.Text = "";
            }
            TKn = ""; ChallanNo = ""; lastToken = "";
            OldLockTT = "0"; OldLockTD = "0";
            checkBox1.Checked = false;
            foundInTToken = false;
            foundInTruckdat = false;          
            txtChallanNo.Focus();
        }

        private void txtChallanNo_Leave(object sender, EventArgs e)
        {
            string tok = txtChallanNo.Text.Trim();
            if (tok.Length == 0) return;

            lastToken = tok;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                int dummy;
                if (!int.TryParse(tok, out dummy))
                {
                    MessageBox.Show("Challan No must be numeric.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Reset();
                    return;
                }

                DataTable dtTT = obj.CentreCategCheckTToken(tok);
                DataTable dtTD = obj.CentreCategCheckTruckdat(tok);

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
                TKn = tok;             
                checkBox1.Enabled = true;
               
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;               
            }
        }

        void DisplayFromTToken(DataTable dt)
        {
            DataRow r = dt.Rows[0];
            txtChallanNo.Text = r["TT_CHLN"].ToString();
            txtTokenDate.Text = r["TT_Date"].ToString();
            txtTokenTime.Text = r["TT_Time"].ToString();
            txtTruckNo.Text = r["tt_truck"].ToString();
            txtCentreCode.Text = r["tt_cnt"].ToString();
            txtCentreName.Text = r["c_name"].ToString();
            txtNill.Text = r["TT_NILL"].ToString();
            txtArrDate.Text = r["tt_A_CDT"].ToString();
            txtArrTime.Text = r["tt_A_CNT"].ToString();
            txtDepDate.Text = r["TT_D_CDT"].ToString();
            txtDepTime.Text = r["TT_D_CNT"].ToString();
            txtCentreBal.Text = r["TT_99BAL"].ToString();          
            txtTransCode.Text = r["tt_tp_cd"].ToString();
            txtTransName.Text = r["TP_Name"].ToString();
            txtCentreClerkCode.Text = r["tt_cclerk"].ToString();
            txtCentreClerkName.Text = r["CL_NAME"].ToString();      
            txtCardNo.Text = r["tt_card_NO"].ToString();
            txtGrosswt.Text = "";
            txtGatess.Text = "";

            OldLockTT = NormLock(r["tt_tag"]);
            checkBox1.Checked = (OldLockTT == "1");
        }

        void DisplayFromTruckdat(DataTable dt, bool showAll)
        {
            DataRow r = dt.Rows[0];           
            txtChallanNo.Text = r["T_CHALLAN"].ToString();
            txtTruckNo.Text = r["T_TRUCK"].ToString();
            txtNill.Text = r["T_NILL"].ToString();
            txtCentreBal.Text = r["T_99BAL"].ToString();
            txtTransCode.Text = r["T_TP_CD"].ToString();
            txtTransName.Text = r["TP_Name"].ToString();
            txtCentreClerkCode.Text = r["T_CCLERK"].ToString();           
            txtCardNo.Text = r["T_CARD_NO"].ToString();
            txtCentreCode.Text = r["C_CODE"].ToString();
            txtCentreName.Text = r["C_NAME"].ToString();
            txtTokenDate.Text= r["TokenDate"].ToString();
            txtTokenTime.Text = r["TokenTime"].ToString();
            txtArrDate.Text = r["T_A_CNDT"].ToString();
            txtArrTime.Text = r["T_A_CNT"].ToString();
            txtDepDate.Text = r["T_D_CNDT"].ToString();
            txtDepTime.Text = r["T_D_CNT"].ToString();
            OldLockTD = r["T_TAG"].ToString();
            checkBox1.Checked = (OldLockTD == "1");
            txtGrosswt.Text = r["T_GROSS"].ToString();
            txtGatess.Text = r["T_GETPASS"].ToString();            
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (TKn == "" || (!foundInTToken && !foundInTruckdat))
                {
                    MessageBox.Show("Data Not Found", "Message");
                    return;
                }

                string newLock = checkBox1.Checked ? "1" : "0";
                bool lockTT = foundInTToken && OldLockTT != newLock;
                bool lockTD = foundInTruckdat && OldLockTD != newLock;
                if (!lockTT && !lockTD)
                {
                    MessageBox.Show("Nothing For Update", "Information");
                    return;
                }
                var confirmResult = MessageBox.Show("Do you want to Upadte data??", "Confirm Update!!", MessageBoxButtons.YesNo);
                if (confirmResult != DialogResult.Yes) return;

                List<string> updated = new List<string>();
                if (lockTT && obj.CentreCategUpdateTTokenLock(TKn, newLock))
                {
                    pobj.InsertVibLog(TKn, ChallanNo, "T_TOKEN", "TT_TAG", OldLockTT, newLock);
                    updated.Add("t_token");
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

        private void CentreLock_Load(object sender, EventArgs e)
        {
            san_form1.start();
           // DisableControl();
        }

        private void txtChallanNo_TextChanged(object sender, EventArgs e)
        {
            foreach (TextBox t in GetAllTextBoxes(this))
            {
                if(t.Name!= "txtChallanNo")                t.Text = "";
            }           
        }

        private void txtChallanNo_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}
