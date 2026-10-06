using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class Other_ItemMaster : SForm
    {
        VibrantLib.Classes.OtherItemMst aparam = new VibrantLib.Classes.OtherItemMst();
        string controlid = null;
        Int64 oldValue;
        public Other_ItemMaster()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            txtCode.TextAlign = HorizontalAlignment.Left;
            txtName.TextAlign = HorizontalAlignment.Left;
            try
            {
                san_form1.start();
                LoadGrid();
            }
            catch (Exception ex) { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();
            txtCode.Enabled = true;
            controlid = null;
            txtCode.Focus();
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtCode.Text == "")
            {
                errorProvider1.SetError(txtCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtName.Text == "")
            {
                errorProvider1.SetError(txtCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (cbWeightmentType.SelectedIndex<0)
            {
                errorProvider1.SetError(cbWeightmentType, "Cannot Be Blank");
                isvalidate = false;
            }
            //if (txtVibCode.Text == "")
            //{
            //    errorProvider1.SetError(txtVibCode, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            //if (txtVibName.Text == "")
            //{
            //    errorProvider1.SetError(txtVibCode, "Cannot Be Blank");
            //    isvalidate = false;
            //}

            return isvalidate;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {                   
                    if (controlid == null)
                    {
                        if (aparam.InsertUser(txtCode.Text, txtName.Text,CbIsSugar.Checked?"1":"0",cbWeightmentType.SelectedIndex==0?"1":"2","0"))
                        {
                            MessageBox.Show("Added Successfully");
                            Reset();
                            LoadGrid();
                            txtCode.Focus();
                            controlid = null;
                        }
                    }
                    else
                    {

                        if (aparam.UpdateControl(txtCode.Text, txtName.Text, CbIsSugar.Checked ? "1" : "0", cbWeightmentType.SelectedIndex == 0 ? "1" : "2", txtVibCode.Text))
                        {
                            MessageBox.Show("Update Successfully");
                            txtCode.Enabled = true;
                            Reset();
                            txtCode.Focus();
                            LoadGrid();
                        }

                    }
                }

            }
            catch (Exception ex) { }
        }
        void LoadGrid()
        {
            try
            {
                gv_dispaly.DataSource = aparam.Getdata().Tables[0];
            }
            catch (Exception ex) { }
        }
        private void Reset()
        {
            txtCode.Text = "";
            txtName.Text = "";
            cbWeightmentType.SelectedIndex = -1;
            txtVibCode.Text = "";
            txtVibName.Text = "";
            txtName.Text = "";
            CbIsSugar.Checked = false;
        }
        private void LoadData(string controlid)
        {
            try
            {
                DataRow dr = aparam.getDataRow(controlid);
                if (dr != null)
                {
                    txtCode.Text = dr["IT_CODE"].ToString();
                    txtCode.Enabled = false;
                    txtName.Text = dr["IT_DESC"].ToString().Trim();
                    CbIsSugar.Checked = dr["IT_SUGAR_FLAG"].ToString() == "1" ? true : false;
                    //txtVibCode.Text = dr["IT_VIBCD"].ToString();
                    cbWeightmentType.SelectedIndex= dr["IT_INOUT"].ToString() == "1" ? 0 : 1;
                }
            }
            catch (Exception ex) { }
        }
        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    controlid = row.Cells["IT_CODE"].Value.ToString();
                    LoadData(controlid);
                }
            }
            catch (Exception ex) { }
        }

        private void txtconid_Leave(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim().Length > 0)
            {
                string str;
                str = aparam.Getconrolid(txtCode.Text);
                if (str.Length>0)
                {
                    if (MessageBox.Show("User Code Already Exists") == DialogResult.OK)
                    {
                        txtCode.Text = "";
                    }
                    txtCode.Focus();
                }

            }
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtVibCode_TextChanged(object sender, EventArgs e)
        {
            txtVibName.Text = "";
            if (txtVibCode.Text.Trim().Length > 0)
            {
                txtVibName.Text = aparam.GetVibName(txtVibCode.Text.Trim());
            }
        }

        private void txtVibCode_DoubleClick(object sender, EventArgs e)
        {
            txtVibCodeHelp();
        }

        private void txtVibCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtVibCodeHelp();
            }
        }

        void txtVibCodeHelp()
        {
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT IT_CODE, IT_NAME FROM VIB_OTH_VIB_CODE ORDER BY IT_CODE", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtVibCode, 1);
            hvr.ShowDialog();
        }

        private void txtVibCode_Leave(object sender, EventArgs e)
        {
            if (txtVibName.Text.Trim() == "" && txtVibCode.Text.Trim() != "")
            {
                MessageBox.Show("Code Not Valid");
                txtVibCode.Text = "";
                txtVibCode.Focus();
            }
        }
    }
}
