using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Enquiry
{
    public partial class ControlRoomView : SForm
    {
        string MainType = "";
        string TranData = "";
        public ControlRoomView(string Type, string Challan_ind)
        {
            MainType = Type;
            TranData = Challan_ind;
            InitializeComponent();
            if (Type == "PurchaseGross" || Type == "PurchaseTare")
            {
                tabControl2.SelectedIndex = 0;
                txtIndNo_Leave(Challan_ind);
            }
            else
            {
                tabControl2.SelectedIndex = 1;
                txtChaNo_Leave(Challan_ind);
            }
            LoadMarking();
        }

        private void LoadMarking()
        {
            string CRR_Type = MainType;
            string CRR_Tran = TranData;
            string query = "select * from CONTROL_ROOM_REMARK where CRR_Type='" + CRR_Type + "' and CRR_Tran='" + CRR_Tran + "'";
            DataRow dr = VibrantLib.Classes.oracle.OracleDb.get_DataRow(query, Constr.constr);
            if (dr != null)
            {
                txtRemark.Text = dr["CRR_Remark"].ToString();
                if (dr["CRR_RES_Type"].ToString().Trim() == "0")
                {
                    cbResultType.SelectedIndex = 0;
                }
                else
                {
                    cbResultType.SelectedIndex = 1;
                }
            }
            else
            {
                cbResultType.SelectedIndex = 0;
            }
        }

        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        //public static int CurVal = 0;
        //public static int TotalRecord = 0;
        //public static int CurValR = 0;
        //public static int TotalRecordR = 0;
        //public static int ISModify = 0;
        //public static int ISDelete = 0;
        //public static decimal GWeight = 0;
        //public static decimal badcane = 0;      

        private async void LoadImagesAsync(string ImageName, PictureBox pb)
        {
            await System.Threading.Tasks.Task.Run(() =>
            {
                LoadImageSafe(ImageName, pb);
            });
        }

        private void LoadImageSafe(string imgName, PictureBox pb)
        {
            if (string.IsNullOrWhiteSpace(imgName) || imgName.Length <= 5)
                return;
            try
            {
                using (var stream = cmd.CopyServerToLocal(GWControl.FTPIP, imgName))
                {
                    Image img = Image.FromStream(stream);

                    // Move image assignment to UI thread
                    pb.Invoke(new Action(() =>
                    {
                        pb.Image = img;
                        pb.SizeMode = PictureBoxSizeMode.StretchImage;
                    }));
                }
            }
            catch (Exception ex)
            {
                // Log error if needed
                Console.WriteLine(ex.Message);
            }
        }


        private void WeighmentsEnquiry_Load(object sender, EventArgs e)
        {
            san_form1.start();
        }
        DataWork dw = new DataWork();
        private void txtIndNo_Leave(string Indno)
        {
            bool isChecked = cbImage.Checked;
            new sql_san.DoBlank(this);
            lblGTGT.Text = "";
            lblWt.Text = "";
            lblCardNo.Text = "Card No. :";
            pictureBGross.Image = null;
            pictureFGross.Image = null;
            pictureFTare.Image = null;
            pictureBTare.Image = null;
            cbImage.Checked = isChecked;
            DataTable dt = null;
            #region  data in mill pur
            string Query = "";
            Query = "Select count(M_IND_NO) from VIB_MILL_PUR where M_IND_NO=" + Indno;
            if (int.Parse(OracleDb.get_String(Query, Constr.constr)) > 0)
            {
                try
                {

                    Query = @" select M_NUMBER,    M_VILL,  V_NAME,M_GROW, G_NAME,
                                    G_FATHER,  M_SOC,   M_CENTRE,  c_name ,M_DATE,     M_MODE,  MD_NAME,
                                    M_CATEG, VARGROUP.NAME AS CATEGNAME, M_VAR,  VR_NAME, M_IND_NO,    M_IND_DT,
                                    M_IND_CN,   M_GROSS,   M_TARE,    M_JOONA,  M_AMOUNT,   M_SMP_AMT,  M_PREMIUM, 
                                    M_O_GROSS,  M_O_TARE,  M_O_JOONA,  M_O_AMOUNT, M_O_SMPAMT,  M_BRIDG,  M_SHIFT,
                                    M_BAD_CANE,  M_TOK_NO,    M_TOK_OPR,   M_TOK_DT,  M_TOK_TM,    M_GROS_NO,
                                    M_GROS_OPR,    M_GROS_DT,   M_GROS_TM,  M_TARE_OPR,  M_TARE_DT,  M_TARE_TM,  
                                    M_TROLLEY,M_NAME,M_W_CLERK,  M_STAMP,    M_QUALITY, M_DRIVER,  M_RP,  M_REPRINT, 
                                    M_CARD_NO, M_GROSS_CATEG,  M_GROSS_BAD_CANE,    M_TOKEN_JOONA,   M_T_DATE_TIME,  M_GR_DATE_TIME,  M_TR_DATE_TIME, 
                                    M_T_WB_NO,  M_GR_WB_NO,  M_TR_WB_NO,   M_TR_MAKE,   M_VAR_C_CODE,  M_KACHA_NO,  M_FACT_VEH_NO,   M_FIMG,  
                                    M_BIMG,M_GR_FIMG,M_GR_BIMG, M_TK_FIMG,M_TK_BIMG,
                                    CropCondition.NAME AS CONDITIONNAME,
                                    Cane_type.CANE_TYPE_NAME AS RPNAME
,to_char(M_T_DATE_TIME, 'dd-mm-yyyy HH24:MI')TOKTM
,to_char(M_GR_DATE_TIME, 'dd-mm-yyyy HH24:MI')GRTM
,to_char(M_TR_DATE_TIME, 'dd-mm-yyyy HH24:MI')TRTM,
(m_gross-m_tare-m_joona)M_finalwt,vr_name
from VIB_Mill_pur
                                    LEFT OUTER JOIN VIB_VILLAGE ON V_CODE = M_VILL
                                    LEFT OUTER JOIN VIB_GROWER ON G_VILL = m_VILL AND G_CODE = m_GROW
                                    LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE = m_MODE
                                    LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE = m_CATEG
                                    LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE = m_VAR
                                    LEFT OUTER JOIN CropCondition ON CropCondition.CODE = m_QUALITY
                                    LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE = m_VAR_C_CODE
                                    LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD = m_RP
                                    LEFT OUTER JOIN VIB_Centre ON c_code = m_centre
                                    where M_ind_no= " + Indno;


                    dt = OracleDb.get_Table(Query, Constr.constr);
                    if (dt.Rows.Count > 0)
                    {
                        txtIndent.Text = dt.Rows[0]["M_IND_NO"].ToString();
                        txtVillCode.Text = dt.Rows[0]["M_VILL"].ToString();
                        txtVillName.Text = dt.Rows[0]["v_name"].ToString();
                        txtGrowerCode.Text = dt.Rows[0]["M_GROW"].ToString();
                        txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
                        txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
                        txtModeOfSupp.Text = dt.Rows[0]["M_MODE"].ToString();
                        txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                        txtct.Text = dt.Rows[0]["M_CATEG"].ToString();//vr_name
                        txtVarietyCode.Text = dt.Rows[0]["M_VAR"].ToString();
                        txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                        CmbCaneCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                        txtBillNo.Text = dt.Rows[0]["M_CARD_NO"].ToString();
                        txtHologramNo.Text = dt.Rows[0]["M_KACHA_NO"].ToString();
                        txtTrollyNo.Text = dt.Rows[0]["M_TROLLEY"].ToString();
                        txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                        txtShift.Text = dt.Rows[0]["M_SHIFT"].ToString();
                        txtCenterCode.Text = dt.Rows[0]["M_CENTRE"].ToString();
                        txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                        txtCounterNo.Text = dt.Rows[0]["M_BRIDG"].ToString();
                        CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                        txtPlantID.Text = dt.Rows[0]["M_RP"].ToString();
                        txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();

                        txtPTokenTime.Text = "TokTime: " + dt.Rows[0]["TOKTM"].ToString();
                        txtPGrossTime.Text = "GrossTm: " + dt.Rows[0]["GRTM"].ToString();
                        txtPTareTime.Text = "TareTime: " + dt.Rows[0]["TRTM"].ToString();

                        dtpDate.Value = DateTime.Parse(dt.Rows[0]["M_DATE"].ToString());
                        txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                        panel9.Visible = true;
                        lblWt.Text = dt.Rows[0]["M_TARE"].ToString();
                        lblWt.ForeColor = Color.Red;
                        txtGGrossWt.Visible = true;
                        txtGGrossWt.Text = dt.Rows[0]["M_GROSS"].ToString();
                        txtJoonaWt.Visible = true;
                        txtJoonaWt.Text = dt.Rows[0]["M_JOONA"].ToString();
                        txtNetWt.Visible = true;//M_finalwt
                        txtNetWt.Text = dt.Rows[0]["M_finalwt"].ToString();
                        txtGrossSlipNo.Visible = true;
                        txtGrossSlipNo.Text = dt.Rows[0]["M_GROS_NO"].ToString();
                        txtMillPurNo.Visible = true;
                        txtMillPurNo.Text = dt.Rows[0]["M_NUMBER"].ToString();
                        dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["M_date"].ToString());
                        dtpD.Value = Convert.ToDateTime(dt.Rows[0]["M_IND_DT"].ToString());
                        lblGrWt.Visible = true;
                        lblJoonaWt.Visible = true;
                        lblNetWt.Visible = true;
                        lblGrossSlip.Visible = true;
                        lblMillPurNo.Visible = true;
                        if (cbImage.Checked)
                        {
                            try
                            {

                                LoadImagesAsync(dt.Rows[0]["M_FIMG"].ToString().Trim(), pictureFTare);
                                LoadImagesAsync(dt.Rows[0]["M_BIMG"].ToString().Trim(), pictureBTare);
                                LoadImagesAsync(dt.Rows[0]["M_GR_FIMG"].ToString().Trim(), pictureFGross);
                                LoadImagesAsync(dt.Rows[0]["M_GR_BIMG"].ToString().Trim(), pictureBGross);
                                //if (dt.Rows[0]["M_FIMG"].ToString().Trim().Length > 5)
                                //{
                                //    pictureFTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_FIMG"].ToString()));
                                //    pictureFTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                //}
                                //if (dt.Rows[0]["M_BIMG"].ToString().Trim().Length > 5)
                                //{
                                //    pictureBTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_BIMG"].ToString()));
                                //    pictureBTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                //}

                                //if (dt.Rows[0]["M_GR_FIMG"].ToString().Trim().Length > 5)
                                //{
                                //    pictureFGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_GR_FIMG"].ToString()));
                                //    pictureFGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                //}
                                //if (dt.Rows[0]["M_GR_BIMG"].ToString().Trim().Length > 5)
                                //{
                                //    pictureBGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["M_GR_BIMG"].ToString()));
                                //    pictureBGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                //}
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                        //information_panel1.head_text = "Tare Weight";
                        //lblGTGT.Text = "Tare";
                    }
                }
                catch (Exception ex)
                {

                }

            }
            #endregion

            #region for gross data
            else if (int.Parse(OracleDb.get_String("Select count(gr_indno) from VIB_GROSS where gr_indno=" + Indno, Constr.constr)) > 0)
            {
                string GQuery = @"SELECT
GR_NO,
GR_VILL,
V_NAME,
GR_GROWR,
G_NAME,
G_FATHER,
GR_INDNO,
GR_CATEG,
VARGROUP.NAME AS CATEGNAME,
GR_VAR,
VR_NAME,
GR_MODE,
MD_NAME,
MD_GROUP,
GR_DATE,
GR_TIME,
GR_SHIFT,
GR_OPR, 
GR_BRIDG,            
GR_QUALITY,
CropCondition.NAME AS CONDITIONNAME,
GR_DRIVER, 
GR_TROLLEY,         
GR_CARD_NO,
GR_RP,
Cane_type.CANE_TYPE_NAME AS RPNAME,
GR_JOONA,
GR_WB_NO,
GR_TR_NO,   
GR_TR_MAKE,
GR_VAR_C_CODE,
CL_NAME,
GR_KACHA_NO,
GR_FACT_VEH_NO,
GR_FIMG,
GR_BIMG,
GR_DATE_TIME
,1 AS MinSUPWt
, nvl(MD_WEIGHT, 0) AS StSUPWT
  , nvl(MD_MIN_TARE, 0) AS md_min_tr
    , nvl(MD_MAX_TARE_LIMIT, 0) AS md_max_tr
      , Gr_Token
      , GR_QTY
      , to_char(GR_DATE_TIME, 'dd-mm-yyyy HH24:MI')GROSSTM
,to_char(GR_T_DATE_TIME, 'dd-mm-yyyy HH24:MI')TOKTM
,GR_DATE_TIME
,nvl(G_STATE, 0)G_STATE
,NVL(C_JOONA, 0)C_JOONA
,G_SOC_CD
,GR_CN_CD
,C_NAME
,GR_INDDT
,GR_TK_FIMG
,GR_TK_BIMG
FROM   VIB_GROSS
LEFT OUTER JOIN VIB_VILLAGE ON V_CODE = GR_VILL
LEFT OUTER JOIN VIB_GROWER ON G_VILL = GR_VILL AND G_CODE = VIB_GROSS.GR_GROWR
LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE = VIB_GROSS.GR_MODE
LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE = GR_CATEG
LEFT OUTER JOIN VIB_VARIETY ON VIB_VARIETY.VR_CODE = GR_VAR
LEFT OUTER JOIN CropCondition ON CropCondition.CODE = GR_QUALITY
LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE = GR_VAR_C_CODE
LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD = VIB_GROSS.GR_RP
LEFT OUTER JOIN VIB_CENTRE ON VIB_CENTRE.C_CODE = GR_CN_CD
where gr_indno=" + Indno;
                dt = OracleDb.get_Table(GQuery, Constr.constr);
                if (dt.Rows.Count > 0)
                {
                    txtIndent.Text = dt.Rows[0]["gr_indno"].ToString();
                    txtVillCode.Text = dt.Rows[0]["GR_VILL"].ToString();
                    txtVillName.Text = dt.Rows[0]["V_NAME"].ToString();
                    txtGrowerCode.Text = dt.Rows[0]["GR_GROWR"].ToString();
                    txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
                    txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
                    txtModeOfSupp.Text = dt.Rows[0]["GR_MODE"].ToString();
                    txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                    txtct.Text = dt.Rows[0]["GR_CATEG"].ToString();//vr_name
                    txtVarietyCode.Text = dt.Rows[0]["GR_VAR"].ToString();
                    txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                    CmbCaneCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                    txtBillNo.Text = dt.Rows[0]["GR_CARD_NO"].ToString();
                    txtHologramNo.Text = dt.Rows[0]["gr_KACHA_NO"].ToString();
                    txtTrollyNo.Text = dt.Rows[0]["gr_TROLLEY"].ToString();
                    txtTokenNo.Text = dt.Rows[0]["gr_TOKen"].ToString();
                    txtShift.Text = dt.Rows[0]["gr_SHIFT"].ToString();
                    txtPTokenTime.Text = "TokTime: " + dt.Rows[0]["TOKTM"].ToString();
                    txtPGrossTime.Text = "GrossTm: " + dt.Rows[0]["GROSSTM"].ToString();
                    txtPTareTime.Text = "";
                    txtCenterCode.Text = dt.Rows[0]["GR_CN_CD"].ToString();
                    txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                    txtCounterNo.Text = dt.Rows[0]["gr_BRIDG"].ToString();
                    CmbCaneQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                    txtPlantID.Text = dt.Rows[0]["gr_RP"].ToString();
                    txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                    txtTokenNo.Text = dt.Rows[0]["gr_token"].ToString();
                    dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["GR_DATE"].ToString());
                    dtpD.Value = Convert.ToDateTime(dt.Rows[0]["GR_INDDT"].ToString());
                    panel9.Visible = true;
                    lblWt.Text = dt.Rows[0]["gr_qty"].ToString();
                    txtGGrossWt.Visible = false;
                    txtJoonaWt.Visible = false;
                    txtNetWt.Visible = false;
                    txtGrossSlipNo.Visible = false;
                    txtMillPurNo.Visible = false;
                    lblGrWt.Visible = false;
                    lblJoonaWt.Visible = false;
                    lblNetWt.Visible = false;
                    lblGrossSlip.Visible = false;
                    lblMillPurNo.Visible = false;
                    if (cbImage.Checked)
                    {
                        try
                        {


                            LoadImagesAsync(dt.Rows[0]["GR_FIMG"].ToString().Trim(), pictureFGross);
                            LoadImagesAsync(dt.Rows[0]["GR_BIMG"].ToString().Trim(), pictureBGross);

                            //if (dt.Rows[0]["GR_FIMG"].ToString().Trim().Length > 5)
                            //{
                            //    pictureFGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_FIMG"].ToString()));
                            //    pictureFGross.SizeMode = PictureBoxSizeMode.StretchImage;
                            //}
                            //if (dt.Rows[0]["GR_BIMG"].ToString().Trim().Length > 5)
                            //{
                            //    pictureBGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["GR_BIMG"].ToString()));
                            //    pictureBGross.SizeMode = PictureBoxSizeMode.StretchImage;
                            //}

                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    //information_panel1.head_text = "Gross Weight";
                    //lblGTGT.Text = "Gross";
                }
            }
            #endregion
        }



        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            new sql_san.DoBlank(this);
            lblGTGT.Text = "";
            lblWt.Text = "";

            pictureBGross.Image = null;
            pictureFGross.Image = null;
            pictureFTare.Image = null;
            pictureBTare.Image = null;
            lblCWt.Text = "";
            //TotalRecord = 0;
            //CurVal = 0;
            SImg();
            //TotalRecordR = 0;
            //CurValR = 0;
            SImgR();

        }
        private void tabControl2_Click(object sender, EventArgs e)
        {

        }
        private void txtChaNo_Leave(string Challan)
        {

            bool isChecked = cbImage.Checked;
            new sql_san.DoBlank(this);
            lblGTGT.Text = "";
            lblCWt.Text = "";

            pictureBGross.Image = null;
            pictureFGross.Image = null;
            pictureFTare.Image = null;
            pictureBTare.Image = null;

            cbImage.Checked = isChecked;
            if (1 == 1)
            {
                DataTable dt = null;
                #region  data in tare
                string Query = "";
                Query = "Select count(*) from VIB_TRUCKDAT where t_challan=" + Challan + " and nvl(t_tare,0)>0";
                if (int.Parse(OracleDb.get_String(Query, Constr.constr)) > 0)
                {
                    try
                    {
                        Query = @"select T_GETPASS, T_TRUCK,      T_G_DATE,  T_CHALLAN,   T_CATEG,   T_A_CNDT,   T_A_CNT,   T_D_CNDT,  T_D_CNT,  
T_GROSS,  T_TP_CD,   T_LD_CD,  T_NILL,    T_99BAL,     T_CENTRE,  C_NAME,     T_CCLERK,      T_MODE,   T_TOKEN, 
T_DRIVER,   T_PLOTNILL,  T_TOKEN_JOONA,  
T_GR_DATE_TIME,       T_FACT_VEH_NO,   T_KACHA_NO,
MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME,l.LD_NAME AS LNAME
,nvl(MD_WEIGHT, 0) AS StSUPWT
, nvl(MD_MIN_TARE, 0) AS md_min_tr
, nvl(MD_MAX_TARE_LIMIT, 0) AS md_max_tr,
to_char(T_GR_DATE_TIME, 'dd-mm-yyyy HH24:MI')GROSSTM
,to_char(T_TT_DATE_TIME, 'dd-mm-yyyy HH24:MI')TokenTM
,T_GR_FIMG ,  T_GR_BIMG,C_JOONA,VIB_TRUCKS.TR_TARE AS STTARE,T_SHIFT,T_GR_WB_NO,T_G_DATE,T_CENTRE,T_CARD_NO,T_TK_FIMG,T_TK_BIMG,T_FIMG,T_BIMG,
T_TARE,T_JOONA,ROUND((T_GROSS-T_TARE-T_JOONA),2)NET,
to_char(T_TR_DATE_TIME, 'dd-mm-yyyy HH24:MI')TARETM
from VIB_TRUCKDAT
left outer join VIB_TRANS t on t.tp_code = T_TP_CD
left outer join VIB_LOADER l on l.LD_code = T_LD_CD
left outer join VIB_TRUCKS on T_TRUCK = TR_NO
left outer join VIB_MODES on T_MODE = MD_CODE
left outer join VIB_CENTRE_CLERK on cl_code = T_CCLERK
left outer join VIB_Centre on c_code = T_CENTRE where T_CHALLAN = " + Challan;
                        dt = OracleDb.get_Table(Query, Constr.constr);
                        if (dt.Rows.Count > 0)
                        {
                            txtCShift.Text = dt.Rows[0]["T_SHIFT"].ToString();
                            txtCCounter.Text = dt.Rows[0]["T_GR_WB_NO"].ToString();
                            dtpCDate.Value = Convert.ToDateTime(dt.Rows[0]["T_G_DATE"].ToString());
                            txtTruckNo.Text = dt.Rows[0]["T_TRUCK"].ToString();
                            txtCCode.Text = dt.Rows[0]["T_CENTRE"].ToString();
                            txtCName.Text = dt.Rows[0]["c_name"].ToString();
                            txtTransCode.Text = dt.Rows[0]["T_TP_CD"].ToString();
                            txtTransName.Text = dt.Rows[0]["TNAME"].ToString();
                            txtLoaderCode.Text = dt.Rows[0]["T_LD_CD"].ToString();
                            txtLoaderName.Text = dt.Rows[0]["LNAME"].ToString();
                            txtCModeCode.Text = dt.Rows[0]["MD_CODE"].ToString();
                            txtCmodeName.Text = dt.Rows[0]["MD_NAME"].ToString();
                            txtDriverName.Text = dt.Rows[0]["T_DRIVER"].ToString();
                            txtCenterClerk.Text = dt.Rows[0]["T_CCLERK"].ToString();
                            txtClerkName.Text = dt.Rows[0]["cl_name"].ToString();
                            dtpDispatchDate.Value = Convert.ToDateTime(dt.Rows[0]["T_D_CNDT"].ToString());
                            txtDepTime.Text = dt.Rows[0]["T_D_CNT"].ToString();
                            dtpArrivalDate.Value = Convert.ToDateTime(dt.Rows[0]["T_A_CNDT"].ToString());
                            txtArrivalTime.Text = dt.Rows[0]["T_A_CNT"].ToString();
                            cbNillTrip.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_NILL"].ToString());
                            cbPlotNill.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_PLOTNILL"].ToString());
                            txtManualTokenNo.Text = dt.Rows[0]["T_KACHA_NO"].ToString();
                            txtCtoken.Text = dt.Rows[0]["T_TOKEN"].ToString();
                            txtBindingFlag.Text = dt.Rows[0]["T_TOKEN_JOONA"].ToString();
                            txtCenterBalance.Text = dt.Rows[0]["T_99BAL"].ToString();
                            txtTokenTime.Text = dt.Rows[0]["TokenTM"].ToString();
                            txtCardNo.Text = dt.Rows[0]["T_CARD_NO"].ToString();
                            label47.Visible = true; txtGrossTime.Visible = true;
                            txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
                            label26.Visible = true; txtGrossWT.Visible = true;
                            txtGrossWT.Text = dt.Rows[0]["T_GROSS"].ToString();
                            label44.Visible = true; txtTareWt.Visible = true;
                            txtTareWt.Text = dt.Rows[0]["T_TARE"].ToString();
                            label42.Visible = true; txtJoona.Visible = true;
                            txtJoona.Text = dt.Rows[0]["T_JOONA"].ToString();
                            label43.Visible = true; txtNetWeight.Visible = true;
                            txtNetWeight.Text = dt.Rows[0]["NET"].ToString();
                            label49.Visible = true; txtGatePassNO.Visible = true;
                            txtGatePassNO.Text = dt.Rows[0]["T_GETPASS"].ToString();
                            label31.Visible = true; txtTareTime.Visible = true;
                            txtTareTime.Text = dt.Rows[0]["TARETM"].ToString();
                            lblCWt.Text = dt.Rows[0]["T_TARE"].ToString();
                            lblCWt.ForeColor = Color.Red;
                            if (cbImage.Checked)
                            {
                                try
                                {

                                    LoadImagesAsync(dt.Rows[0]["T_FIMG"].ToString().Trim(), pictureFTare);
                                    LoadImagesAsync(dt.Rows[0]["T_BIMG"].ToString().Trim(), pictureBTare);
                                    LoadImagesAsync(dt.Rows[0]["T_GR_FIMG"].ToString().Trim(), pictureFGross);
                                    LoadImagesAsync(dt.Rows[0]["T_GR_BIMG"].ToString().Trim(), pictureBGross);

                                    //if (dt.Rows[0]["T_FIMG"].ToString().Trim().Length > 5)
                                    //{
                                    //    pictureFTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_FIMG"].ToString()));
                                    //    pictureFTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                    //}
                                    //if (dt.Rows[0]["T_BIMG"].ToString().Trim().Length > 5)
                                    //{
                                    //    pictureBTare.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_BIMG"].ToString()));
                                    //    pictureBTare.SizeMode = PictureBoxSizeMode.StretchImage;
                                    //}

                                    //if (dt.Rows[0]["T_GR_FIMG"].ToString().Trim().Length > 5)
                                    //{
                                    //    pictureFGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_GR_FIMG"].ToString()));
                                    //    pictureFGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                    //}
                                    //if (dt.Rows[0]["T_GR_BIMG"].ToString().Trim().Length > 5)
                                    //{
                                    //    pictureBGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_GR_BIMG"].ToString()));
                                    //    pictureBGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                    //}

                                }
                                catch (Exception ex)
                                {

                                }
                            }
                            //information_panel2.Visible = true;
                            //information_panel2.head_text = "Tare Weight";

                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
                #endregion

                #region for gross data
                else if (int.Parse(OracleDb.get_String("Select count(*) from VIB_TRUCKDAT where t_challan=" + Challan + " and nvl(t_tare,0)=0", Constr.constr)) > 0)
                {
                    string GQuery = @"select T_GETPASS, T_TRUCK,      T_G_DATE,  T_CHALLAN,   T_CATEG,   T_A_CNDT,   T_A_CNT,   T_D_CNDT,  T_D_CNT,  
T_GROSS,  T_TP_CD,   T_LD_CD,  T_NILL,    T_99BAL,     T_CENTRE,  C_NAME,     T_CCLERK,      T_MODE,   T_TOKEN, 
T_DRIVER,   T_PLOTNILL,  T_TOKEN_JOONA,  
T_GR_DATE_TIME,       T_FACT_VEH_NO,   T_KACHA_NO,
MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME,l.LD_NAME AS LNAME
,nvl(MD_WEIGHT, 0) AS StSUPWT
, nvl(MD_MIN_TARE, 0) AS md_min_tr
, nvl(MD_MAX_TARE_LIMIT, 0) AS md_max_tr,
to_char(T_GR_DATE_TIME, 'dd-mm-yyyy HH24:MI')GROSSTM
,to_char(T_TT_DATE_TIME, 'dd-mm-yyyy HH24:MI')TokenTM
,T_GR_FIMG ,  T_GR_BIMG,C_JOONA,VIB_TRUCKS.TR_TARE AS STTARE,T_SHIFT,T_GR_WB_NO,T_G_DATE,T_CENTRE,T_CARD_NO,T_TK_FIMG,T_TK_BIMG
from VIB_TRUCKDAT
left outer join VIB_TRANS t on t.tp_code = T_TP_CD
left outer join VIB_LOADER l on l.LD_code = T_LD_CD
left outer join VIB_TRUCKS on T_TRUCK = TR_NO
left outer join VIB_MODES on T_MODE = MD_CODE
left outer join VIB_CENTRE_CLERK on cl_code = T_CCLERK
left outer join VIB_Centre on c_code = T_CENTRE where T_CHALLAN=" + Challan;
                    dt = OracleDb.get_Table(GQuery, Constr.constr);
                    if (dt.Rows.Count > 0)
                    {
                        txtCShift.Text = dt.Rows[0]["T_SHIFT"].ToString();
                        txtCCounter.Text = dt.Rows[0]["T_GR_WB_NO"].ToString();
                        dtpCDate.Value = Convert.ToDateTime(dt.Rows[0]["T_G_DATE"].ToString());
                        txtTruckNo.Text = dt.Rows[0]["T_TRUCK"].ToString();
                        txtCCode.Text = dt.Rows[0]["T_CENTRE"].ToString();
                        txtCName.Text = dt.Rows[0]["c_name"].ToString();
                        txtTransCode.Text = dt.Rows[0]["T_TP_CD"].ToString();
                        txtTransName.Text = dt.Rows[0]["TNAME"].ToString();
                        txtLoaderCode.Text = dt.Rows[0]["T_LD_CD"].ToString();
                        txtLoaderName.Text = dt.Rows[0]["LNAME"].ToString();
                        txtCModeCode.Text = dt.Rows[0]["MD_CODE"].ToString();
                        txtCmodeName.Text = dt.Rows[0]["MD_NAME"].ToString();
                        txtDriverName.Text = dt.Rows[0]["T_DRIVER"].ToString();
                        txtCenterClerk.Text = dt.Rows[0]["T_CCLERK"].ToString();
                        txtClerkName.Text = dt.Rows[0]["cl_name"].ToString();
                        dtpDispatchDate.Value = Convert.ToDateTime(dt.Rows[0]["T_D_CNDT"].ToString());
                        txtDepTime.Text = dt.Rows[0]["T_D_CNT"].ToString();
                        dtpArrivalDate.Value = Convert.ToDateTime(dt.Rows[0]["T_A_CNDT"].ToString());
                        txtArrivalTime.Text = dt.Rows[0]["T_A_CNT"].ToString();
                        cbNillTrip.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_NILL"].ToString());
                        cbPlotNill.SelectedIndex = Convert.ToInt16(dt.Rows[0]["T_PLOTNILL"].ToString());
                        txtManualTokenNo.Text = dt.Rows[0]["T_KACHA_NO"].ToString();
                        txtCtoken.Text = dt.Rows[0]["T_TOKEN"].ToString();
                        txtBindingFlag.Text = dt.Rows[0]["T_TOKEN_JOONA"].ToString();
                        txtCenterBalance.Text = dt.Rows[0]["T_99BAL"].ToString();
                        txtTokenTime.Text = dt.Rows[0]["TokenTM"].ToString();
                        txtCardNo.Text = dt.Rows[0]["T_CARD_NO"].ToString();
                        label47.Visible = true; txtGrossTime.Visible = true;
                        txtGrossTime.Text = dt.Rows[0]["GROSSTM"].ToString();
                        label26.Visible = true; txtGrossWT.Visible = true;
                        txtGrossWT.Text = dt.Rows[0]["T_GROSS"].ToString();
                        label44.Visible = false; txtTareWt.Visible = false;
                        label42.Visible = false; txtJoona.Visible = false;
                        label43.Visible = false; txtNetWeight.Visible = false;
                        label49.Visible = true; txtGatePassNO.Visible = true;
                        txtGatePassNO.Text = dt.Rows[0]["T_GETPASS"].ToString();
                        label31.Visible = false; txtTareTime.Visible = false;
                        lblCWt.Text = dt.Rows[0]["T_GROSS"].ToString();
                        lblCWt.ForeColor = Color.Red;
                        if (cbImage.Checked)
                        {
                            try
                            {

                                LoadImagesAsync(dt.Rows[0]["T_GR_FIMG"].ToString().Trim(), pictureFGross);
                                LoadImagesAsync(dt.Rows[0]["T_GR_BIMG"].ToString().Trim(), pictureBGross);

                                //if (dt.Rows[0]["T_GR_FIMG"].ToString().Trim().Length > 5)
                                //{
                                //    pictureFGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_GR_FIMG"].ToString()));
                                //    pictureFGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                //}
                                //if (dt.Rows[0]["T_GR_BIMG"].ToString().Trim().Length > 5)
                                //{
                                //    pictureBGross.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, dt.Rows[0]["T_GR_BIMG"].ToString()));
                                //    pictureBGross.SizeMode = PictureBoxSizeMode.StretchImage;
                                //}

                            }
                            catch (Exception ex)
                            {

                            }
                        }
                        //information_panel2.Visible = true;
                        //information_panel2.head_text = "Gross Weight";

                    }
                }
                #endregion



            }
        }


        public void SImg()
        {


        }
        public void SImgR()
        {


        }








        private void pictureBToken_DoubleClick(object sender, EventArgs e)
        {
            PictureBox p = (PictureBox)sender;
            if (p.Image != null)
            {
                ShowImage(p);
            }
        }
        void ShowImage(PictureBox pbP)
        {
            using (Form form = new Form())
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.Size = pbP.Image.Size;
                PictureBox pb = new PictureBox();
                pb.Dock = DockStyle.Fill;
                pb.Image = pbP.Image;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                form.Controls.Add(pb);
                form.ShowDialog();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string rem = txtRemark.Text.Trim();
            if (cbResultType.SelectedIndex == 1)
            {
                if (rem.Length == 0)
                {
                    MessageBox.Show("Please Enter Remark");
                    return;
                }
            }
            else
            {
                if (rem.Length == 0)
                {
                    rem = " ";
                }
            }
            if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                string CRR_Type = MainType;
                string CRR_Tran = TranData;
                string query = "select count(*) from CONTROL_ROOM_REMARK where CRR_Type='" + CRR_Type + "' and CRR_Tran='" + CRR_Tran + "'";
                string Data = VibrantLib.Classes.oracle.OracleDb.get_String(query, Constr.constr);
                if (Data == "0")
                {
                    query = "INSERT INTO CONTROL_ROOM_REMARK(CRR_Type,CRR_Tran,CRR_RES_Type,CRR_Remark,CRR_USER,CRR_DT) VALUES('" + CRR_Type + "','" + CRR_Tran + "','" + cbResultType.SelectedIndex + "','" + rem + "','" + Constr.currentuser + "',sysdate)";
                    int count = Convert.ToInt32(VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
                    if (count > 0)
                    {
                        if (CRR_Type == "PurchaseGross")
                        {
                            GWControl.InsertAbnormal("1", TranData, "0", txtModeOfSupp.Text, "0", "0", "2", "53", "0", "0", rem);
                        }
                        else if (CRR_Type == "ReceiptGross")
                        {
                            GWControl.InsertAbnormal("2", TranData, "0", "9", "0", "0", "2", "54", "0", "0", rem);
                        }
                        MessageBox.Show("Done!");
                    }
                }
                else
                {
                    MessageBox.Show("ALREADY UPDATED!");
                }
            }
        }
    }
}
