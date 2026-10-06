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
    public partial class PurchaseLock : SForm
    {
        VibrantLib.Classes.ActivitySmall Acti = new ActivitySmall();
        IssuedQueryData obj = new IssuedQueryData();
        ClActionMenu AMenu = new ClActionMenu();
        ParamControl pobj = new ParamControl();
        public static int CurVal = 0;
       



        string OldLock = "";

        string TN = ""; string INd = "";
        bool foundInTokenHHT = false;
        bool foundInVibToken = false;
        bool foundInVibGross = false;

        public PurchaseLock()
        {
            InitializeComponent();
        }

        private void PurchaseVarietychange_Load(object sender, EventArgs e)
        {
            san_form1.start();
            
        }

       

       

        void DisplayRecord(DataSet Ds)
        {
            txtIndentNo.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_INDNO_HHT"].ToString();
            txtpretokenNo.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_NO_HHT"].ToString();
            txtindatetime.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_TIME_HHT"].ToString();
            txtVillageCode.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_VILL_HHT"].ToString();
            txtVillageName.Text = Ds.Tables[0].Rows[CurVal - 1]["v_name"].ToString();
            txtGrowerCode.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_GROW_HHT"].ToString();
            txtGrowerName.Text = Ds.Tables[0].Rows[CurVal - 1]["g_name"].ToString();
            txtFatherName.Text = Ds.Tables[0].Rows[CurVal - 1]["g_father"].ToString();
            txtMobile.Text = Ds.Tables[0].Rows[CurVal - 1]["g_phonno"].ToString();
            INd = txtIndentNo.Text;
            txtIndentDate.Text = Ds.Tables[0].Rows[CurVal - 1]["Tk_InDDT"].ToString();
            txtVariety.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_VAR_HHT"].ToString();
            txtVarName.Text = Ds.Tables[0].Rows[CurVal - 1]["vr_name"].ToString();
            txtCateg.Text = Ds.Tables[0].Rows[CurVal - 1]["TK_CATEG_HHT"].ToString();          
            OldLock = Ds.Tables[0].Rows[CurVal - 1]["TK_RP_FLAG"].ToString();
            txtlockstatus.Checked = (OldLock == "1");          
            TN = txtpretokenNo.Text;

        }

        void DisplayRecordFromToken(DataSet Ds)
        {
            txtIndentNo.Text = Ds.Tables[0].Rows[0]["TK_INDNO"].ToString();

            txtindatetime.Text = Ds.Tables[0].Rows[0]["TK_TIME"].ToString();
            txtVillageCode.Text = Ds.Tables[0].Rows[0]["TK_VILL"].ToString();
            txtVillageName.Text = Ds.Tables[0].Rows[0]["v_name"].ToString();
            txtGrowerCode.Text = Ds.Tables[0].Rows[0]["TK_GROWER"].ToString();
            txtGrowerName.Text = Ds.Tables[0].Rows[0]["g_name"].ToString();
            txtFatherName.Text = Ds.Tables[0].Rows[0]["g_father"].ToString();
            txtMobile.Text = Ds.Tables[0].Rows[0]["g_phonno"].ToString();
            INd = txtIndentNo.Text;
            txtIndentDate.Text = Ds.Tables[0].Rows[0]["Tk_InDDT"].ToString();
            txtVariety.Text = Ds.Tables[0].Rows[0]["TK_VAR"].ToString();
            txtVarName.Text = Ds.Tables[0].Rows[0]["vr_name"].ToString();
            txtCateg.Text = Ds.Tables[0].Rows[0]["TK_CATEG"].ToString();
            txttokenNo.Text = Ds.Tables[0].Rows[0]["TK_NO"].ToString();
            OldLock = Ds.Tables[0].Rows[CurVal - 1]["TK_LFLAG"].ToString();
            txtlockstatus.Checked = (OldLock == "1");          
            TN = txttokenNo.Text;
        }

        void DisplayRecordFromGross(DataSet Ds)
        {
            txtIndentNo.Text = Ds.Tables[0].Rows[0]["GR_INDNO"].ToString();

            txtindatetime.Text = Ds.Tables[0].Rows[0]["GR_TIME"].ToString();
            txtVillageCode.Text = Ds.Tables[0].Rows[0]["GR_VILL"].ToString();
            txtVillageName.Text = Ds.Tables[0].Rows[0]["v_name"].ToString();
            txtGrowerCode.Text = Ds.Tables[0].Rows[0]["GR_GROWR"].ToString();
            txtGrowerName.Text = Ds.Tables[0].Rows[0]["g_name"].ToString();
            txtFatherName.Text = Ds.Tables[0].Rows[0]["g_father"].ToString();
            txtMobile.Text = Ds.Tables[0].Rows[0]["g_phonno"].ToString();
            INd = txtIndentNo.Text;
            txtIndentDate.Text = Ds.Tables[0].Rows[0]["Gr_InDDT"].ToString();
            txtVariety.Text = Ds.Tables[0].Rows[0]["GR_VAR"].ToString();
            txtVarName.Text = Ds.Tables[0].Rows[0]["vr_name"].ToString();
            txtCateg.Text = Ds.Tables[0].Rows[0]["GR_CATEG"].ToString();
            txtGrossNo.Text = Ds.Tables[0].Rows[0]["GR_NO"].ToString();
            txtgrossweight.Text = Ds.Tables[0].Rows[0]["GR_QTY"].ToString();
            OldLock = Ds.Tables[0].Rows[CurVal - 1]["GR_LFLAG"].ToString();
            txtlockstatus.Checked = (OldLock == "1");            
            TN = Ds.Tables[0].Rows[0]["GR_TOKEN"].ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void Reset()
        {
            txtindatetime.Text = "";
            txtVillageCode.Text = "";
            txtVillageName.Text = "";
            txtIndentDate.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtFatherName.Text = "";
            txtVariety.Text = "";
            txtIndentNo.Text = "";
            txtCateg.Text = "";
            txtMobile.Text = "";
            txtVarName.Text = "";
            txtGrossNo.Text = "";
            txtgrossweight.Text = "";
            txtpretokenNo.Text = "";
            txttokenNo.Text = "";
            txtlockstatus.Checked = false;
            OldLock = ""; TN = ""; INd = "";

            foundInTokenHHT = false;
            foundInVibToken = false;
            foundInVibGross = false;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (TN != "" && INd != "")
            {
                var confirmResult = MessageBox.Show("Do you want to Upadte data??", "Confirm Update!!", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    string TableName = "";                   
                    string LockCol = "";
                    if (foundInVibGross)
                    {
                        TableName = "vib_gross";
                    
                        LockCol = "GR_LFLAG";

                    }
                    else if (foundInVibToken)
                    {
                        TableName = "vib_token";
                    
                        LockCol = "TK_LFLAG";

                    }
                    else if (foundInTokenHHT)
                    {
                        TableName = "token_hht";
                      
                        LockCol = "TK_STATUS";

                    }
                    else
                    {
                        MessageBox.Show("Data Not Found", "Message");
                        return;
                    }


                   
                    string UpdateQuery = "";
                    string NewLock = "";
                    if (foundInTokenHHT)
                    {
                        NewLock = txtlockstatus.Checked ? "6" : "0";
                    }
                    else
                    {
                        NewLock = txtlockstatus.Checked ? "1" : "0";
                    }

                    string OldLockVal = (OldLock.Trim() == "1") ? "1" : "0";

                    if (LockCol != "" && OldLockVal != NewLock)
                    {
                        UpdateQuery += " " + LockCol + "='" + NewLock + "',";
                        pobj.InsertVibLog(TN.ToString(), INd, TableName, LockCol, OldLockVal, NewLock);
                    }
                   
                    if (UpdateQuery.Length == 0)
                    {
                        MessageBox.Show("Nothing For Update", "Information");
                        return;
                    }
                    UpdateQuery = UpdateQuery.Substring(0, UpdateQuery.Length - 1);

                    bool upd = false;

                    if (foundInVibGross)
                    {
                        upd = obj.PurchaseUpdateVibGross(TN, INd, UpdateQuery);
                    }
                    else if (foundInVibToken)
                    {
                        upd = obj.PurchaseUpdateToken(TN, INd, UpdateQuery);
                    }
                    else if (foundInTokenHHT)
                    {
                        upd = obj.PurchaseUpdateTokenHHT(TN, INd, UpdateQuery);
                    }

                    if (upd)
                    {
                        MessageBox.Show("Updated Successfully ", "Information");
                        Reset();
                    }
                }
            }
            else
            {
                MessageBox.Show("Data Not Found", "Message");
            }
        }

       

      

     

        

        private void txtIndentNo_Leave(object sender, EventArgs e)
        {
            CheckIndentAcrossTables();
        }


        private void CheckIndentAcrossTables()
        {
            if (txtIndentNo.Text.Trim().Length == 0)
                return;

            this.Cursor = Cursors.WaitCursor;
            try
            {
                string indNo = txtIndentNo.Text.Trim();

                DataTable dtTokenHht = obj.PurchaseCheckIndentInTokenHHT(indNo);
                DataTable dtVibToken = obj.PurchaseCheckIndentInVibToken(indNo);
                DataTable dtVibGross = obj.PurchaseCheckIndentInVibGross(indNo);

                foundInTokenHHT = dtTokenHht != null && dtTokenHht.Rows.Count > 0;
                foundInVibToken = dtVibToken != null && dtVibToken.Rows.Count > 0;
                foundInVibGross = dtVibGross != null && dtVibGross.Rows.Count > 0;

                if (!foundInTokenHHT && !foundInVibToken && !foundInVibGross)
                {
                    MessageBox.Show("No matching record found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Reset();
                    return;
                }

                List<string> foundTables = new List<string>();
                if (foundInTokenHHT) foundTables.Add("TOKEN_HHT");
                if (foundInVibToken) foundTables.Add("vib_token");
                if (foundInVibGross) foundTables.Add("VIB_GROSS");

                MessageBox.Show("Data found in: " + string.Join(", ", foundTables),
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (foundInTokenHHT && dtTokenHht.Columns.Contains("TK_CATEG_HHT")
                    && dtTokenHht.Rows[0]["TK_CATEG_HHT"].ToString().Trim() == "0")
                {
                    MessageBox.Show("Category 0 is not allowed.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (foundInVibToken && dtVibToken.Columns.Contains("TK_CATEG")
                    && dtVibToken.Rows[0]["TK_CATEG"].ToString().Trim() == "0")
                {
                    MessageBox.Show("Category 0 is not allowed.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (foundInVibGross && dtVibGross.Columns.Contains("GR_CATEG")
                    && dtVibGross.Rows[0]["GR_CATEG"].ToString().Trim() == "0")
                {
                    MessageBox.Show("Category 0 is not allowed.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                if (foundInTokenHHT)
                {
                    DataSet DS = obj.PurchaseIndent_Data(indNo);
                    if (DS != null && DS.Tables[0] != null && DS.Tables[0].Rows.Count > 0)
                    {                     
                        CurVal = 1;
                        DisplayRecord(DS);
                    }
        
                }
                if (foundInVibToken)
                {
                    DataSet DSTok = obj.PurchaseTokenData(indNo);
                    if (DSTok != null && DSTok.Tables[0] != null && DSTok.Tables[0].Rows.Count > 0)
                    {
                        DisplayRecordFromToken(DSTok);
                    }
              
                }

                if (foundInVibGross)
                {
                    DataSet DSGross = obj.PurchaseGrossData(indNo);
                    if (DSGross != null && DSGross.Tables[0] != null && DSGross.Tables[0].Rows.Count > 0)
                    {
                        DisplayRecordFromGross(DSGross);
                    }
                   
                }

                INd = indNo;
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
    }
}
