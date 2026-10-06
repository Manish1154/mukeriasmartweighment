using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Master
{
    public partial class ModeGroupMaster : SForm
    {
        ModeMasterCla Mod = new ModeMasterCla();
        private string ModegroupCode;
        public string YTOKEN = "";
        public string LINEFROM = "";
        public string LINETO = "";
        public string MAXVEHICLE = "";
        public string LASTYTOKEN = "";
        public string JUMPNEXT = "";
        public string JUMPBACK = "";
        public string TOKENNO = "";
        public string GROSSNO = "";
        public string MILLPURNO = "";
        public string LASTTOKEN = "";
        public string JUMPNEXTTOKEN = "";
        public string JUMPBACKTOKEN = "";
        string FLAG = "";

        public ModeGroupMaster()
        {
            InitializeComponent();
        }

        public ModeGroupMaster(string a)
        {
            // TODO: Complete member initialization
            InitializeComponent();
            this.ModegroupCode = a;
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtModegroupCode.Text == "")
            {
                errorProvider1.SetError(txtModegroupCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtModegroupName.Text == "")
            {
                errorProvider1.SetError(txtModegroupName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtyardtoken.Text == "")
            {
                errorProvider1.SetError(txtyardtoken, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtlinefrom.Text == "")
            {
                errorProvider1.SetError(txtlinefrom, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtlineto.Text == "")
            {
                errorProvider1.SetError(txtlineto, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtmaxvehicel.Text == "")
            {
                errorProvider1.SetError(txtmaxvehicel, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtlastyard.Text == "")
            {
                errorProvider1.SetError(txtlastyard, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtjumpnext.Text == "")
            {
                errorProvider1.SetError(txtjumpnext, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtjumpback.Text == "")
            {
                errorProvider1.SetError(txtjumpback, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txttokenno.Text == "")
            {
                errorProvider1.SetError(txttokenno, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtgrossno.Text == "")
            {
                errorProvider1.SetError(txtgrossno, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtmillpurno.Text == "")
            {
                errorProvider1.SetError(txtmillpurno, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtlasttoken.Text == "")
            {
                errorProvider1.SetError(txtlasttoken, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtjumpnexttoken.Text == "")
            {
                errorProvider1.SetError(txtjumpnexttoken, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtjumpbacktoken.Text == "")
            {
                errorProvider1.SetError(txtjumpbacktoken, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void ModeMaster_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                txtjumpback.TextAlign = HorizontalAlignment.Right;
                userActions1.HideSaveButton(userActions1.WillShowSaveButton(), button1);
                Mod.TableName = "Mode";
                DataRow dr = null;
                if (ModegroupCode != null)
                {
                    //txtModeCode.Enabled = false;  
                    //dr = Mod.selectModeSupplyById(MoCode);  
                    //    txtModeCode.Text = dr["md_code"].ToString().Trim();  
                    //    txtModeName.Text = dr["md_name"].ToString().Trim();  
                    //    txtHinName.Text = dr["md_hname"].ToString().Trim();  
                    //    txtDiscri.Text = dr["md_Discription"].ToString().Trim();                    
                    //    txtStdWeight.Text = dr["md_qty"].ToString().Trim();
                    //    txtCartPurchy.Text = dr["md_no_pu"].ToString().Trim();
                    //    txtMinSupWeight.Text = dr["md_minqty"].ToString().Trim();
                    //    txtOldMinGrosswt.Text = dr["md_min_Gr"].ToString();
                    //    txtMaxGrossWeight.Text = dr["md_maxqty"].ToString().Trim();
                    //    txtMinTareWt.Text = dr["md_min_tr"].ToString();

                }
            }
            catch (Exception ex) { }
        }

        private void txtMinSupWeight_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void ModeOfSupply_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void txtModeCode_TextChanged(object sender, EventArgs e)
        {
            if (txtModegroupCode.Text == "")
            {
                Reset();
            }
        }

        public void Reset()
        {
            txtModegroupCode.Text = "";
            txtModegroupName.Text = "";
            txtyardtoken.Text = "";
            txtlinefrom.Text = "";
            txtlineto.Text = "";
            txtmaxvehicel.Text = "";
            txtlastyard.Text = "";
            txtjumpnext.Text = "";
            txtjumpback.Text = "";
            txttokenno.Text = "";
            txtgrossno.Text = "";
            txtmillpurno.Text = "";
            txtlasttoken.Text = "";
            txtjumpnexttoken.Text = "";
            txtjumpbacktoken.Text = "";
            txtModegroupCode.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (MessageBox.Show("Do You Want Update ?", "Update Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bool data = Mod.UpdateModeGroup(txtModegroupCode.Text.Trim(), txtModegroupName.Text.Trim(), txtyardtoken.Text.Trim(), txtlinefrom.Text.Trim(), txtlineto.Text.Trim(), txtmaxvehicel.Text.Trim(), txtlastyard.Text.Trim(), txtjumpnext.Text.Trim(), txtjumpback.Text.Trim(), txttokenno.Text.Trim(), txtgrossno.Text.Trim(), txtmillpurno.Text.Trim(), txtlasttoken.Text.Trim(), txtjumpnexttoken.Text.Trim(), txtjumpbacktoken.Text.Trim());
                    if (data == true)
                    {
                        if (YTOKEN != txtyardtoken.Text.Trim())
                        {
                            FLAG = "ModeGyardtoken";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, YTOKEN.Trim(), txtyardtoken.Text.Trim());
                        }
                        if (LINEFROM != txtlinefrom.Text)
                        {
                            FLAG = "ModeGlinefrom";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, LINEFROM.Trim(), txtlinefrom.Text.Trim());
                        }
                        if (LINETO.Trim() != txtlineto.Text.Trim())
                        {
                            FLAG = "ModeGlineto";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, LINETO.Trim(), txtlineto.Text.Trim());
                        }
                        if (MAXVEHICLE.Trim() != txtmaxvehicel.Text.Trim())
                        {
                            FLAG = "ModeGmaxvehicle";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, MAXVEHICLE.Trim(), txtmaxvehicel.Text.Trim());
                        }
                        if (LASTYTOKEN.Trim() != txtlastyard.Text.Trim())
                        {
                            FLAG = "ModeGlasttoken";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, LASTYTOKEN.Trim(), txtlastyard.Text.Trim());
                        }
                        if (JUMPNEXT.Trim() != txtjumpnext.Text.Trim())
                        {
                            FLAG = "ModeGjumpnext";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, JUMPNEXT.Trim(), txtjumpnext.Text.Trim());
                        }
                        if (JUMPBACK.Trim() != txtjumpback.Text.Trim())
                        {
                            FLAG = "ModeGroupjumbback";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, JUMPBACK.Trim(), txtjumpback.Text.Trim());
                        }
                        if (TOKENNO.Trim() != txttokenno.Text.Trim())
                        {
                            FLAG = "ModeGrouptokenno";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, TOKENNO.Trim(), txttokenno.Text.Trim());
                        }
                        if (GROSSNO.Trim() != txtgrossno.Text.Trim())
                        {
                            FLAG = "ModeGroupgrossno";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, GROSSNO.Trim(), txtgrossno.Text.Trim());
                        }
                        if (MILLPURNO.Trim() != txtmillpurno.Text.Trim())
                        {
                            FLAG = "ModeGroupmillpurno";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, MILLPURNO.Trim(), txtmillpurno.Text.Trim());
                        }
                        if (TOKENNO.Trim() != txttokenno.Text.Trim())
                        {
                            FLAG = "ModeGrouptokenno";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, TOKENNO.Trim(), txttokenno.Text.Trim());
                        }
                        if (JUMPNEXTTOKEN.Trim() != txtjumpnexttoken.Text.Trim())
                        {
                            FLAG = "ModeGroupjumpnexttoken";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, JUMPNEXTTOKEN.Trim(), txtjumpnexttoken.Text.Trim());
                        }
                        if (JUMPBACKTOKEN.Trim() != txtjumpbacktoken.Text.Trim())
                        {
                            FLAG = "ModeGroupjumbbacktoken";
                            bool ins = Mod.InsertVibLog(txtModegroupCode.Text, "0", "modegroup", FLAG, JUMPBACKTOKEN.Trim(), txtjumpbacktoken.Text.Trim());
                        }
                        MessageBox.Show("Updated Successfully");
                        Reset();
                    }
                    else
                    {
                        MessageBox.Show("Not Updated");
                    }
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        void CenterCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("Select Md_Code,Md_Name from VIB_MODES", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtModegroupCode, 1);
            hvr.ShowDialog();
        }

        private void txtModeCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                CenterCodeHelp();
            }
        }

        private void txtModeCode_Leave(object sender, EventArgs e)
        {
            txtModegroupName.Text = "";
            if (txtModegroupCode.Text.Trim().Length > 0)
            {
                DataRow Set = Mod.getModeGroupName(txtModegroupCode.Text.Trim());
                if (Set != null && Set.Table.Rows.Count > 0)
                {
                    txtModegroupCode.Text = Set["MODECODE"].ToString();
                    txtModegroupName.Text = Set["MODENAME"].ToString();
                    txtyardtoken.Text = Set["YTOKEN"].ToString();
                    YTOKEN = Set["YTOKEN"].ToString();
                    txtlinefrom.Text = Set["LINEFROM"].ToString();
                    LINEFROM = Set["LINEFROM"].ToString();
                    txtlineto.Text = Set["LINETO"].ToString();
                    LINETO = Set["LINETO"].ToString();
                    txtmaxvehicel.Text = Set["MAXVEHICLE"].ToString();
                    MAXVEHICLE = Set["MAXVEHICLE"].ToString();
                    txtlastyard.Text = Set["LASTYTOKEN"].ToString();
                    LASTYTOKEN = Set["LASTYTOKEN"].ToString();
                    txtjumpnext.Text = Set["JUMPNEXT"].ToString();
                    JUMPNEXT = Set["JUMPNEXT"].ToString();
                    txtjumpback.Text = Set["JUMPBACK"].ToString();
                    JUMPBACK = Set["JUMPBACK"].ToString();


                    txttokenno.Text = Set["TOKEN_NO"].ToString();
                    TOKENNO = Set["TOKEN_NO"].ToString();
                    txtgrossno.Text = Set["GROSS_NO"].ToString();
                    GROSSNO = Set["GROSS_NO"].ToString();
                    txtmillpurno.Text = Set["MILLPUR_NO"].ToString();
                    MILLPURNO = Set["MILLPUR_NO"].ToString();
                    txtlasttoken.Text = Set["LASTTOKEN"].ToString();
                    LASTYTOKEN = Set["LASTTOKEN"].ToString();
                    txtjumpnexttoken.Text = Set["JUMPNEXT_TOKEN"].ToString();
                    JUMPNEXTTOKEN = Set["JUMPNEXT_TOKEN"].ToString();
                    txtjumpbacktoken.Text = Set["JUMPBACK_TOKEN"].ToString();
                    JUMPBACKTOKEN = Set["JUMPBACK_TOKEN"].ToString();
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                    Reset();
                }
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }




    }
}
