using CaneDevelopment.Weighments;
using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighment
{
    public partial class OutYardToken : SForm
    {

        #region db
        /*
alter table MODEGROUP add
YTOKEN numeric(9) default(0) not null,
LINEFROM numeric(2) default(0) not null,
LINETO numeric(2) default(0) not null,
MAXVEHICLE numeric(2) default(0) not null,
LASTYTOKEN numeric(9) default(0) not null,
JUMPNEXT numeric(3) default(0) not null,
JUMPBACK numeric(3) default(0) not null
ALTER TABLE Society ADD SO_CHALLAN_FREE BIT DEFAULT(0) NOT NULL
ALTER TABLE CENTRE ADD C_CHALLAN_FREE BIT DEFAULT(0) NOT NULL
ALTER TABLE VARIETY ADD VR_CHALLAN_FREE BIT DEFAULT(0) NOT NULL 
ALTER TABLE VARIETY ADD VR_RUN_THROUGH BIT DEFAULT(0) NOT NULL
ALTER TABLE VILLAGE ADD V_CHALLAN_FREE BIT DEFAULT(0) NOT NULL 
ALTER TABLE GROWER ADD G_CHALLAN_FREE BIT DEFAULT(0) NOT NULL 
ALTER TABLE GROWER ADD G_RUN_THROUGH BIT DEFAULT(0) NOT NULL 
ALTER TABLE GROWER ADD G_PIN NUMERIC(6,0) DEFAULT(0) NOT NULL 
ALTER TABLE MODES ADD MD_CHALLAN_FREE BIT DEFAULT(0) NOT NULL 
ALTER TABLE CIRCLE ADD CR_CHALLAN_FREE BIT DEFAULT(0) NOT NULL 
ALTER TABLE SEASON ADD S_PURCHYNO NUMERIC(12,0) DEFAULT(0) NOT NULL
ALTER TABLE SEASON ADD S_RUN_THROUGH_YTOKEN NUMERIC(9) DEFAULT(0) NOT NULL

            alter VIEW [dbo].[VIB_VARIETY] AS  
select vr_code,vr_name, vr_Cane_Type AS vr_catg,cast(VR_CHALLAN_FREE as int) VR_CHALLAN_FREE,
cast(VR_RUN_THROUGH as int) VR_RUN_THROUGH
from VARIETY  


            alter VIEW [dbo].[VIB_VILLAGE] AS  
SELECT [v_code]  
      ,[v_name]  
      ,[v_hname]  
      ,[v_soc_cd]  
      ,[v_cnt_cd]  
      ,[v_rdfund]  
      ,[v_sup_code]  
      ,[v_soc_sup_code]  
      ,[v_sai_vill]  
      ,[v_flag]  
      ,[v_Town]  
      ,[v_block]  
      ,[v_circle]  
      ,[v_circle_Name]  
      ,[V_Zone]  
      ,[v_lock]  
      ,[V_Reserved]  
      ,[V_Allotted]  
      ,[v_block_Devlopment]  
      ,[v_Display_rcvdt]  
      ,[V_Kh_Update]  
      ,[V_Tehsil_Code]  
      ,[V_kh_Update_Date]  
      ,[v_yield]  
      ,[v_stdyld]  
      ,[oldcntcd]  
      ,[V_CIRCLE_CODE]  
      ,[oz_vill]  
      ,[V_Dmy]  
      ,[v_old_Code]  
      ,[v_factory]  
      ,[V_DH_Code]  
      ,[V_Web_Export]  
      ,[V_Web_Export_Dt]  
      ,[V_Superwiser]  
      ,[v_motivator]  
      ,[Cr_by]  
      ,[UP_by]  
      ,[Cr_Date]  
      ,[Up_Date]  
      ,[Date]  
      ,[Status]  
      ,[Unit]  
      ,[V_DivisionCode]  
      ,[V_DisitictCode]  
      ,[V_Unique]  
      ,[V_Description]  
      ,[v_phone]  
      ,[v_phone1]  
      ,[v_phone2]  
      ,[v_VillLastSrNo]  
      ,[isweb]  
      ,[WebUpdtId]  
      ,[v_survey_lock]  
      ,[V_TIME_FR]  
      ,[V_TIME_TO]  
      ,[V_SPECIAL]  
	  ,V_CHALLAN_FREE
  FROM [dbo].[Village]  


            alter VIEW [dbo].[VIB_grower] AS  
SELECT [g_vill]  
      ,[g_code]  
      ,[g_name]  
      ,[g_father]  
      ,[g_hname]  
      ,[g_hfathr]  
      ,[g_soc_cd]  
      ,[g_cnt_cd]  
      ,[g_alt_cn]  
      ,[g_mode]  
      ,[g_p_vill]  
      ,[g_p_grow]  
      ,[g_bquota]  
      ,[g_ab_sec]  
      ,[g_ab_loa]  
      ,[g_ab_coj]  
      ,[g_cur_sd]  
      ,[g_excess]  
      ,[g_short]  
      ,[g_ex_adj]  
      ,[g_sh_iss]  
      ,[g_ler_sr]  
      ,[g_lgn_sr]  
      ,[g_caldt]  
      ,[g_bankcd]  
      ,[g_yield]  
      ,[g_joint]  
      ,[g_sc_st]  
      ,[g_freedm_ftr]  
      ,[g_accnt]  
      ,[g_accnum]  
      ,[g_bad]  
      ,[g_gn_sd]  
      ,[g_lt_sd]  
      ,[g_recal]  
      ,[G_MEMBER]  
      ,[g_phone]  
      ,[g_phone1]  
      ,[g_phone2]  
      ,[g_MemberShipYr]  
      ,[g_ExService]  
      ,[g_AreaFlag]  
      ,[g_ProdRatFlag]  
      ,[g_ProdpltFlag]  
      ,[g_ManalCultivableArea]  
      ,[g_TotLoanPurchee]  
      ,[g_IssueLoanPur]  
      ,[g_file]  
      ,[g_page]  
      ,[g_t_bond]  
      ,[g_FinalArea]  
      ,[g_cul_area]  
      ,[g_TT]  
      ,[g_satta]  
      ,[g_lock]  
      ,[g_lockdt]  
      ,[g_IndentLock]  
      ,[g_IndentLockDate]  
      ,[g_WeighmentLock]  
      ,[g_WeighmentLockDate]  
      ,[g_PaymentLock]  
      ,[g_PaymentLockDate]  
      ,[g_Uni_Code]  
      ,[g_Desc]  
      ,[g_Cr_by]  
      ,[g_up_by]  
      ,[g_Cr_Date]  
      ,[g_up_Date]  
      ,[g_status]  
      ,[g_unit]  
      ,[g_Pur_Serial]  
      ,[g_circlecd]  
      ,[g_circle_inc]  
      ,[g_rr_ar]  
      ,[g_ra_ar]  
      ,[g_rp_ar]  
      ,[g_er]  
      ,[g_ea]  
      ,[g_ep]  
      ,[g_gr]  
      ,[g_ga]  
      ,[g_gp]  
      ,[g_rr]  
      ,[g_ra]  
      ,[g_rp]  
      ,[g_gp_fz]  
      ,[g_rr_fz]  
      ,[g_ra_fz]  
      ,[g_rp_fz]  
      ,[g_er_fz]  
      ,[g_ea_fz]  
      ,[g_ep_fz]  
      ,[g_gr_fz]  
      ,[g_ga_fz]  
      ,[g_OldGrow]  
      ,[pf_code]  
      ,[g_BQ2Yr]  
      ,[g_BQ3Yr]  
      ,[g_BQ5Yr]  
      ,[g_aadhar]  
      ,[isweb]  
      ,[g_old_code]  
      ,[unit]  
      ,[WebUpdtId]  
      ,[g_gen_inc_on]  
      ,[g_gen_inc]  
      ,[g_perdaypurchy]  
      ,[g_onfullbond]  
      ,[g_refno]  
      ,[g_old_cla]  
      ,[g_old_soc]  
      ,[G_STATE]  
      ,[G_FREE_SHIFT]  
      ,[G_WGH_LOCK]  
      ,[G_UNIQUE_CODE]  
      ,[G_BANKAC]  
      ,[G_TAREAO]  
      ,[G_ADHAR] AS [G_ADHAR_NO]  
      ,[G_TAREA]  
	  ,G_CHALLAN_FREE
	  ,[G_RUN_THROUGH]
	  ,[G_PIN]
  FROM [dbo].[Grower]


alter view [dbo].[VIB_MODES] as   
SELECT [MD_CODE]  
      ,[MD_NAME]  
      ,[MD_SYS_NM]  
      ,[MD_HNAME]  
      ,[MD_WEIGHT]  
      ,[MD_NO_PUR]  
      ,[MD_HADA]  
      ,[MD_MIN_WT]  
      ,[MD_GROUP]  
      ,[MD_MAX_TARE_LIMIT]  
      ,[MD_MAX_GROSS]  
      ,[MD_MIN_TARE]  
      ,[MD_MIN_GR]  
      ,[MD_MAX_GR]  
      ,[MD_MIN_TR]  
      ,[MD_MAX_TR]  
      ,[MD_MIN_NT]  
      ,[MD_MAX_NT]  
      ,[MD_HNAME_U]  
      ,[MD_UNAME]  
      ,[MD_CODE_IVR]  
      ,[MD_WEIGHT_BIH]  
   ,[MD_GROUP] as [MD_CODE_GRP]  
      ,[MD_CODE_AKS]  
      ,[MD_FREE_SHIFT]  
      ,[MD_MINTOKWEIGHT]  
      ,[MD_SEQ_FREE] 
	  ,MD_CHALLAN_FREE
  FROM [dbo].[MODES]

            alter VIEW [dbo].[vib_society] AS  
SELECT [SO_CODE]  
      ,[SO_LOCN]  
      ,[SO_NAME]  
      ,[SO_SYS_LOC]  
      ,[SO_HLOCN]  
      ,[SO_PAY_MD]  
      ,[SO_PAY_XT]  
      ,[SO_YIELD]  
      ,[SO_GEN_IN]  
      ,[SO_GEN_SC]  
      ,[SO_GUP_IN]  
      ,[SO_GUP_SC]  
      ,[SO_LIND1]  
      ,[SO_LIND2]  
      ,[SO_LIND3]  
      ,[SO_LIND9]  
      ,[SO_LMP_1]  
      ,[SO_LMP_2]  
      ,[SO_LMP_3]  
      ,[SO_G_DED]  
      ,[SO_P1_DED]  
      ,[SO_P2_DED]  
      ,[SO_P3_DED]  
      ,[SO_P4_DED]  
      ,[SO_WT_DED]  
      ,[SO_MIN_PER]  
      ,[SO_P_OPDT]  
      ,[SO_PSHEET]  
      ,[SO_RBOND]  
      ,[SO_RADD]  
      ,[SO_RBASIC]  
      ,[SO_REPFLAG]  
      ,[SO_TRUNCATE]  
      ,[so_SmpAc]  
      ,[so_AddPriceAc]  
      ,[so_SocCommAc]  
      ,[so_CouncilCommAc]  
      ,[SO_PASS]  
      ,[SO_SECPER]  
      ,[so_bnk_flag]  
      ,[so_lind_erl_c]  
      ,[so_lind_erl_t]  
      ,[so_lind_gen_c]  
      ,[so_lind_gen_t]  
      ,[so_zone_cd]  
      ,[so_system_no]  
      ,[so_gincd]  
      ,[so_adv_perc]  
      ,[so_payper]  
      ,[so_state]  
      ,[so_borderapp_flg]  
      ,[SO_ISActive]  
      ,[so_DisplayOrder]  
      ,[SO_HLOCN_U]  
      ,[so_BorderRate10]  
      ,[so_BorderRate20]  
      ,[so_BorderRate30]  
      ,[soc_HindiName]  
      ,[OKFORSIS]  
      ,[SO_UNIQUE_CODE]  
      ,[SO_Description]  
      ,[Cr_by]  
      ,[UP_by]  
      ,[Cr_date]  
      ,[UP_Date]  
      ,[isweb]  
      ,[unit]  
      ,[WebUpdtId]  
      ,[so_overwtajauto]  
	  ,SO_CHALLAN_FREE
  FROM [dbo].[Society]  

              
  alter VIEW [dbo].[VIB_CENTRE] AS  
  
SELECT [C_CODE]  
  
      ,[C_NAME]  
  
      ,[C_SYS_NM]  
  
      ,[C_HNAME]  
  
      ,[C_LD_CD]  
  
      ,[C_TP_CD]  
  
      ,[C_LD_RATE]  
  
      ,[C_TP_RATE]  
  
      ,[C_OPEN_DT]  
  
      ,[C_FREE_DT]  
  
      ,[C_STOP_DT]  
  
      ,[C_WMNT_CD]  
  
      ,[C_SUP_AVG]  
  
      ,[C_TRAVEL]  
  
      ,[C_TP_RATE1]  
  
      ,[C_IND_LOCK]  
  
      ,[C_LOCK_DT]  
  
      ,[C_DISTANCE]  
  
      ,[C_BLOCK]  
  
      ,[C_OVERWT_ADJ]  
  
      ,[C_LDMINWT]  
  
      ,[C_ZOAN]  
  
      ,[C_CDO]  
  
      ,[C_OFFER]  
  
      ,[C_TP_RATE2]  
  
      ,[C_TP_RATE3]  
  
      ,[C_STATE]  
  
      ,[C_RT_PR]  
  
      ,[C_SOC_CD]  
  
      ,[C_INACTIVE]  
  
      ,[C_B_INCH]  
  
      ,[C_T_INCH]  
  
      ,[C_RCPT_SNO]  
  
      ,[C_RCPT_ENO]  
  
      ,[C_PNS]  
  
      ,[C_PGATE]  
  
      ,[C_WMNT_TYPE]  
  
      ,[C_MAX_DAILY_REC]  
  
      ,[C_SOC_CODE]  
  
      ,[C_SOC_LOCN]  
  
      ,[C_LAST_PURCHY_NO]  
  
      ,[C_LAST_PURCHY_NO_C]  
  
      ,[C_LAST_PURCHY_NO_T]  
  
      ,[C_LAST_PURCHY_NO_ERL]  
  
      ,[C_LAST_PURCHY_NO_GEN]  
  
      ,[C_LAST_PURCHY_NO_REJ]  
  
      ,[C_LAST_CHALLAN]  
  
      ,1 [C_JOONA]  
  
      ,[C_WEB]  
  
      ,[C_UHNAME]  
  
      ,[C_HNAME_U]  
  
      ,[C_UNAME]  
  
      ,[C_LAT_1]  
  
      ,[C_LON_1]  
  
      ,[C_LAT_2]  
  
      ,[C_LON_2]  
  
      ,[C_LAT_3]  
  
      ,[C_LON_3]  
  
      ,[C_LAT_4]  
  
      ,[C_LON_4]  
  
      ,[C_FREE_FLAG]  
  
      ,[C_STOP]  
  
      ,[C_TP_RATE4]  
  
      ,[C_HHT_CHALLAN]  
  
      ,[C_ZOAN_N]  
  
      ,[C_TP_RATE5]  
  
      ,[C_TP_RATE6]  
  
      ,[C_OTH_DED]  
  
      ,[ISWEB]  
  
      ,[C_WMNT_GATE]  
  
      ,[C_SPL]  
  ,C_CHALLAN_FREE
  FROM [dbo].[CENTRE]  

             */
        #endregion

        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Grower gro = new VibrantLib.Classes.Grower();
        DigitizerType digitizer = new DigitizerType();
        VibrantLib.Classes.CropCondition CropCon = new CropCondition();
        VibrantLib.Classes.Center cent = new Center();
        VibrantLib.Classes.Varity vari = new Varity();
        VibrantLib.Classes.ModeOfSupply mod = new ModeOfSupply();
        VibrantLib.Classes.Cane cane = new Cane();
        VibrantLib.Classes.ActivitySmall Acti = new ActivitySmall();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        VibrantLib.Classes.Weighment.OutYardTokenCL objOutYard = new VibrantLib.Classes.Weighment.OutYardTokenCL();
        #endregion

        #region Variable creation
        bool soundplaying = false;
        string s = "";
        int CountSWt = 0; string PWt = "0";
        int MinTokenWeight = 0;
        int LastWeigtReadTime = 0;
        public static int CameraMode = 0;
        public static int ModeGroup = 0;
        string FImagName = " ", BImagName = " "; string InsKatta = ""; string SpkKatta = "";
        int KACHA_NO_UPDATE = 0;
        int timer1willstart = 1, Retry = 0;
        string CardNo = "";
        bool card = false;
        string groCode = ""; string Unicode = ""; string AltCen = ""; int FreePur = 0;
        int fromdb = 0;
        string istype = "";
        string Gname = "";
        public static bool ReadWeightflg = false;
        #endregion

        #region Main Code
        private void PurchaseTokenCaneWeighment_Load(object sender, EventArgs e)
        {
            if (GWControl.KANTA_COUNTERNO <= 0)
            {
                MessageBox.Show("COUNTER NO NOT SET");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }
            if (GWControl.KANTA_COUNTERNO <= 0)
            {
                MessageBox.Show("COUNTER NO NOT SET");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }

            san_form1.start();
            //setLastToken();
            txtGrowerPIN.Text = "5555";
            if (GWControl.VARIETY_CHECKER_IMPLEMENT == 0)
            {
                txtVarietyCheckerCode.Enabled = false;
            }
            if (GWControl.TRUCK_TROLLY_NO_IMPLEMENT == 0)
            {
                txtTrollyNo.Enabled = false;
            }
            if (GWControl.DRIVER_NAME_IMPLEMENT == 0)
            {
                txtDriverName.Enabled = false;
            }

            if (GWControl.FACTORY_CODE == 50)
            {
                txtVarietyCode.Enabled = false;
                txtVarietyCheckerCode.Enabled = false;
                CmbCaneQuality.Enabled = false;
                txtPlantID.Enabled = false;
                txtTrollyNo.Enabled = false;
            }

            string dIS_acti = "";
            DataTable dtacti = Acti.GetActivityTypeList();
            if (dtacti != null)
            {
                foreach (DataRow DRACTI in dtacti.Rows)
                {
                    dIS_acti += DRACTI["cane_type_cd"].ToString() + "-";
                    dIS_acti += DRACTI["At_Name"].ToString() + " ";

                }
            }
            lblPlantRatoon.Text = dIS_acti;
            DataSet dt = CropCon.getcropNames();
            CmbCaneQuality.DataSource = dt.Tables[0];
            CmbCaneQuality.DisplayMember = "cc_Name";
            CmbCaneQuality.ValueMember = "cc_code";
            CmbCaneQuality.SelectedIndex = 3;


            string Mess = "";
            if (GWControl.KANTA_COUNTERNO != 0)
            {
                txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                if (GWControl.KANTA_PTOKEN != 1)
                {
                    MessageBox.Show("Transaction Not Allowed ");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }

            }
            else
            {
                MessageBox.Show("Please Set Counter No. from Setting");
                panel2.Enabled = false;
            }

            panel3.Enabled = true;

            //   speaker.OnPlayComplete += speaker_OnPlayComplete;
            // speaker.OnPlayStarted += speaker_OnPlayStarted;                      
            if (GWControl.UGC_IMPLEMENT == 1)
            {
                //lblUnicode.Visible = true;
                //txtUnicode.Visible = true;

                txtGrowerCode.Enabled = false;
                txtGrowerCode.TabStop = false;
                lblGrowUnicode.Visible = true;
            }
            else
            {
                //lblUnicode.Visible = false;
                //txtUnicode.Visible = false;            
                lblGrowUnicode.Visible = false;
            }
            txtGrowerPIN.TextAlign = HorizontalAlignment.Left;
            BoldControlText();
            txtVillCode.Focus();
            this.ActiveControl = txtVillCode;
            //if(!txtVillCode.Focused)
            //SendKeys.Send("{Tab}");
        }

        void BoldControlText()
        {
            try
            {
                if (!groupBox2.Enabled)
                {
                    return;
                }
                foreach (Control item in groupBox2.Controls)
                {
                    if (item is TextBox)
                    {
                        TextBox tt = (TextBox)item;
                        if (tt.Enabled == false)
                        {
                            tt.Enabled = true;
                            tt.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
                            tt.ForeColor = Color.Black;
                            tt.BackColor = Color.White;
                            tt.ReadOnly = true;
                            tt.TabStop = false;
                            // tt.EnabledChanged += Tt_EnabledChanged;
                            // tt.Enabled = false;
                        }
                        else
                        {
                            if (tt.ReadOnly == false)
                            {
                                tt.ForeColor = Color.Black;
                                tt.BackColor = Color.LightYellow;
                                tt.TabStop = true;
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        bool CheckPin(string Vill, string grower, string pin)
        {
            return gro.CheckPIN(Vill, grower, pin);
        }



        private void btnProceed_Click(object sender, EventArgs e)
        {
        RetryInsert:
            if (validate())
            {
                try
                {
                    bool isPIN = CheckPin(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtGrowerPIN.Text.Trim());
                    if (!isPIN)
                    {
                        MessageBox.Show("GROWER PIN INVALID!");
                        return;
                    }

                    if (GWControl.FACTORY_CODE == 702)
                    {
                        if (!objOutYard.CheckYard(txtVillCode.Text.Trim(), GWControl.KANTA_COUNTERNO.ToString()))
                        {
                            MessageBox.Show("Invalid Yard For " + txtVillCode.Text.Trim() + " Village");                         
                            return;
                        }
                    }


                    bool FreeAReaIssue = objOutYard.CheckValidFreeArea(txtVillCode.Text.Trim(), txtVarietyCode.Text.Trim());
                    if (FreeAReaIssue)
                    {
                        MessageBox.Show("FREE AREA VARIETY NOT ALLOW");
                        return;
                    }
                    string MG = mod.GetModGroup(txtModeOfSupp.Text.Trim());
                    int.TryParse(MG, out ModeGroup);
                    if (ModeGroup < 1 || ModeGroup > 8)
                    {
                        MessageBox.Show("Mode Group Not Found");
                        return;
                    }
                    if (!Token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
                    {
                        MessageBox.Show("Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}");
                        return;
                    }
                    if (!gro.CheckLockWeighment(txtVillCode.Text.ToString(), txtGrowerCode.Text.ToString()))
                    {
                        MessageBox.Show("This Grower is Locked");
                        return;
                    }
                    ///Check Purchy

                    DateTime STARTDT = DateTime.Now;
                    DateTime ENDDT = DateTime.Now;
                    DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                    dtpDate.Value = CDate;
                    if (CDate.TimeOfDay >= GWControl.CheDateTime)
                    {
                        dtpDate.Value = CDate;
                        ENDDT = CDate;
                    }
                    else
                    {
                        CDate = CDate.AddDays(-1);
                        dtpDate.Value = CDate;
                        ENDDT = CDate;
                    }
                    STARTDT = ENDDT.AddDays(-GWControl.PURCHY_VALID_DAYS);
                    ENDDT = ENDDT.AddDays(GWControl.PURCHY_ADVANCE_DAYS);
                    //txtGrowerCode.Text.Trim(), txtVillCode.Text.Trim()
                    string Stdt = STARTDT.ToString("yyyy-MM-dd").Replace('/', '-');
                    string Eddt = ENDDT.ToString("yyyy-MM-dd").Replace('/', '-');
                    string PurchyData = objOutYard.CheckValidIssued(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarietyCode.Text.Trim(), txtModeOfSupp.Text.Trim(), Stdt, Eddt, txtIndentNo.Text.Trim());
                    if (PurchyData.Trim().Length == 0)
                    {
                        MessageBox.Show("Invalid Purchy");
                        return;
                    }
                    if (GWControl.CHECK_VARIETY_AT_YARD_TOKEN == 1)
                    {
                        if (!objOutYard.CheckVariety(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarietyCode.Text.Trim()))
                        {
                            MessageBox.Show("THIS VARIETY SURVEY NOT FOUND ");
                            return;

                        }
                    }
                    int ISRunThrough = 0;
                    if (CheckRunThrough(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarietyCode.Text.Trim()))
                    {
                        ISRunThrough = 1;
                    }
                    int LINE = 0, LINEPOS = 0;
                    if (ISRunThrough == 0)
                    {
                        DataRow drMdGroup = objOutYard.getModeGroup(ModeGroup);
                        int LINEFROM = Convert.ToInt32(drMdGroup["LINEFROM"].ToString());
                        int LINETO = Convert.ToInt32(drMdGroup["LINETO"].ToString());
                        int MAXVEHICLE = Convert.ToInt32(drMdGroup["MAXVEHICLE"].ToString());
                        if (LINEFROM <= 0)
                        {
                            MessageBox.Show("LINE FROM VALUE IS ZERO");
                            return;
                        }
                        if (LINETO <= 0)
                        {
                            MessageBox.Show("LINE TO VALUE IS ZERO");
                            return;
                        }
                        if (MAXVEHICLE <= 0)
                        {
                            MessageBox.Show("MAX VEHICLE VALUE IS ZERO");
                            return;
                        }

                        DataRow drHHTToken = objOutYard.getLastData(ModeGroup);
                        if (drHHTToken != null)
                        {
                            int _TEMPLINE = Convert.ToInt32(drHHTToken["TK_CUR_LINE_HHT"].ToString());
                            int _TEMPLINEPOS = Convert.ToInt32(drHHTToken["TK_CUR_POS_HHT"].ToString());
                            if (_TEMPLINEPOS == MAXVEHICLE)
                            {
                                _TEMPLINE = _TEMPLINE + 1;
                                _TEMPLINEPOS = 1;
                            }
                            else
                            {
                                _TEMPLINEPOS = _TEMPLINEPOS + 1;
                            }
                            if (_TEMPLINE > LINETO)
                            {
                                _TEMPLINE = LINEFROM;
                            }
                            if (_TEMPLINE <= 0)
                            {
                                _TEMPLINE = LINEFROM;
                            }
                            if (_TEMPLINEPOS <= 0)
                            {
                                _TEMPLINEPOS = 1;
                            }

                            LINE = _TEMPLINE;
                            LINEPOS = _TEMPLINEPOS;
                        }
                        else
                        {
                            LINE = LINEFROM;
                            LINEPOS = 1;
                        }
                    }
                    string _DriverName = txtDriverName.Text.ToString();
                    string _TrollyNo = txtTrollyNo.Text.ToString();
                    string _Plant = txtPlantID.Text.ToString();
                    string _VarietyCheckerCode = txtVarietyCheckerCode.Text.ToString();
                    string SHIFT_INCH_code = txtIncharge.Text.ToString();
                    string _ACTVarCode = txtACTVARCode.Text;
                    if (_ACTVarCode == "")
                    {
                        _ACTVarCode = txtVarietyCode.Text;
                    }
                    if (_DriverName.Trim() == "")
                    {
                        _DriverName = "0";
                    }
                    if (_TrollyNo.Trim() == "")
                    {
                        _TrollyNo = "0";
                    }
                    if (_Plant.Trim() == "")
                    {
                        _Plant = "0";
                    }
                    if (_VarietyCheckerCode.Length == 0)
                    {
                        _VarietyCheckerCode = " ";
                    }
                    if (SHIFT_INCH_code.Length == 0)
                    {
                        SHIFT_INCH_code = " ";
                    }
                    CDate = VibrantLib.Classes.Constr.getDateTime();
                    dtpDate.Value = CDate;
                    txtShift.Text = GWControl.GetShift(CDate).ToString();
                    if (CDate.TimeOfDay >= GWControl.CheDateTime)
                    {
                        dtpDate.Value = CDate;
                    }
                    else
                    {
                        CDate = CDate.AddDays(-1);
                        dtpDate.Value = CDate;
                    }
                    if (!Token.CheckExistIndent(txtIndentNo.Text.Trim(), 1))
                    {
                        MessageBox.Show("THIS INDENT ALREADY WEIGHTED ");
                        return;
                    }
                    if (!Token.CheckIndent(txtIndentNo.Text))
                    {
                        MessageBox.Show("THIS INDENT NOT FOUND(" + txtIndentNo.Text + ")");
                        return;
                    }
                    if (Token.CheckIndentTOKEN_HHT(txtIndentNo.Text))
                    {
                        MessageBox.Show("THIS INDENT YARD TOKEN ALREADY DONE");
                        return;
                    }
                    string TKTIME = dtpDate.Value.ToString("HHmm");
                    string Result = Token.InsertYToken(txtIndentNo.Text, GWControl.MILL_GATE_CODE.ToString(), txtCounterNo.Text, txtShift.Text, txtVillCode.Text, txtGrowerCode.Text,
                                                    CmbCaneQuality.Text.Trim(), txtVarietyCode.Text.Trim(), _TrollyNo, txtPlantID.Text.Trim(), dtpDate.Value,
                                                    Constr.currentuser, txtModeOfSupp.Text, ModeGroup.ToString(), _DriverName, _VarietyCheckerCode, SHIFT_INCH_code, TKTIME, Gname, LINE.ToString(), LINEPOS.ToString(), ISRunThrough, _ACTVarCode);
                    if (Result.Length > 0)
                    {
                        int temp;
                        if (!int.TryParse(Result, out temp))
                        {
                            MessageBox.Show("ERROR:" + Result.ToString());
                            return;
                        }
                        txtTokenNo.Text = Result;
                        Retry = 0;
                        UpdateLastData();
                        MessageBox.Show("This Yard Token Successfully Issued Token No is " + txtTokenNo.Text);
                        AllReset();
                        txtVillCode.Focus();
                        if (GWControl.ALLOW_YARD_PRINT_TOKEN >= 1)
                        {
                        RePrint:
                            string Query = "SELECT * FROM VIEW_YARD_PRINT where TK_NO_HHT=" + Result;
                            DataTable PurchyDataPrint = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyDataPrint != null && PurchyDataPrint.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(9, PurchyDataPrint);
                            if (GWControl.ALLOW_YARD_PRINT_TOKEN == 2)
                            {
                                DialogResult DRes = MessageBox.Show("Do You Want to Reprint?", "Print Confirmation", MessageBoxButtons.YesNo);
                                if (DRes == DialogResult.Yes)
                                {
                                    goto RePrint;
                                }
                            }
                        }


                    }
                    else
                    {
                        MessageBox.Show("Token Not Found From Procedure");
                    }
                }
                catch (Exception ex)
                {
                    string data = ex.Message;
                    if (data.ToLower().Contains("unique") && Retry < 13)
                    {
                        Retry = Retry + 1;
                        goto RetryInsert;
                    }
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        void UpdateLastData()
        {
            lblLasttOKEN.Text = txtTokenNo.Text;
            lblLastIndentNo.Text = txtIndentNo.Text;
            lblLastVillCode.Text = txtVillCode.Text;
            lblLastVillageName.Text = txtVillName.Text;
            lblLastGrowercode.Text = txtGrowerCode.Text;
            lblLastGrowerName.Text = txtGrowerName.Text.ToString().ToUpper();
        }
        #endregion

        #region Besic
        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtShift.Text.Trim() == "")
            {
                errorProvider1.SetError(txtShift, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCounterNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtCounterNo, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txtVillCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtVillCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVillName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtVillName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGrowerCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtGrowerCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGrowerName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtGrowerName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtModeOfSupp.Text.Trim() == "")
            {
                errorProvider1.SetError(txtModeOfSupp, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtSuppName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtSuppName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (CmbCaneQuality.Text.Trim() == "")
            {
                errorProvider1.SetError(CmbCaneQuality, "Cannot Be Blank");
                isvalidate = false;

            }
            if (txtPlantID.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPlantID, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPlantName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPlantID, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPlantID.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPlantID, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPlantName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPlantID, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVarietyCode.Text.Trim() == "")
            {
                errorProvider1.SetError(txtVarietyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtIndentNo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtIndentNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVarietyName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtVarietyName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (GWControl.VARIETY_CHECKER_IMPLEMENT == 1)
            {
                if (txtVarietyCheckerCode.Text.Trim() == "")
                {
                    errorProvider1.SetError(txtVarietyCheckerCode, "Cannot Be Blank");
                    isvalidate = false;
                }
                if (txtVarietyCheckerName.Text.Trim() == "")
                {
                    errorProvider1.SetError(txtVarietyCheckerCode, "Cannot Be Blank");
                    isvalidate = false;
                }
            }
            if (txtVarietyCode.Text == "0")
            {
                if (txtACTVARCode.Text.Trim() == "")
                {
                    errorProvider1.SetError(txtACTVARCode, "Cannot Be Blank");
                    isvalidate = false;
                }
                if (txtACTVarName.Text.Trim() == "")
                {
                    errorProvider1.SetError(txtACTVARCode, "Cannot Be Blank");
                    isvalidate = false;
                }
            }
            return isvalidate;
        }

        public void AllReset()
        {

            txtVillCode.Text = "";
            txtGrowerCode.Text = "";
            txtModeOfSupp.Text = "";
            CmbCaneQuality.SelectedIndex = 3;
            txtVarietyCode.Text = "";
            txtDriverName.Text = "";
            txtTokenNo.Text = "";
            txtTrollyNo.Text = "";
            CardNo = "";
            AltCen = "";
            groCode = "";
            txtPlantID.Text = "";
            KACHA_NO_UPDATE = 0;
            txtDriverName.Text = "";
            txtIndentNo.Text = "";
        }
        private void txtPlantID_TextChanged(object sender, EventArgs e)
        {
            txtPlantName.Text = "";
            if (txtPlantID.Text.Trim().Length > 0)
            {
                txtPlantName.Text = Acti.GetActivityNameTOPlantCode(txtPlantID.Text.Trim());
            }
        }
        private void txtVillCode_TextChanged(object sender, EventArgs e)
        {
            txtVillName.Text = "";
            if (txtVillCode.Text.Trim().Length > 0)
            {
                txtVillName.Text = new Village().get_village_Name(txtVillCode.Text.Trim());
            }
            txtGrowerCode.Text = "";
        }
        private void txtGrowerCode_TextChanged(object sender, EventArgs e)
        {
            txtModeOfSupp.Text = "";
            CmbCaneQuality.SelectedIndex = 3;
            txtVarietyCode.Text = "";
            txtDriverName.Text = "";
            txtTokenNo.Text = "";
            txtTrollyNo.Text = "";
            txtPlantID.Text = "";
            txtDriverName.Text = "";
            txtIndentNo.Text = "";
            if (txtVillName.Text.Length > 0)
            {
                Gname = new Grower().get_Grower_name(txtGrowerCode.Text, txtVillCode.Text.Trim());
                if (Gname.Length > 0)
                {
                    txtGrowerName.Text = Gname + " S/O " + new Grower().get_Grower_Fname(txtGrowerCode.Text, txtVillCode.Text.Trim());
                }
                else
                {
                    txtGrowerName.Text = "";
                }
            }
            else
            {
                txtGrowerName.Text = "";
            }
        }
        private void txtModeOfSupp_TextChanged(object sender, EventArgs e)
        {
            txtSuppName.Text = "";
            CmbCaneQuality.SelectedIndex = 3;
            txtVarietyCode.Text = "";
            txtDriverName.Text = "";
            txtTokenNo.Text = "";
            txtTrollyNo.Text = "";
            txtPlantID.Text = "";
            txtDriverName.Text = "";
            txtIndentNo.Text = "";
            txtSuppName.Text = mod.GetModName(txtModeOfSupp.Text.Trim());
        }
        private void txtVarietyCode_TextChanged(object sender, EventArgs e)
        {

            txtVarietyName.Text = "";
            CmbCaneQuality.SelectedIndex = 3;
            txtIndentNo.Text = "";
            txtPlantID.Text = "";
            txtACTVARCode.Text = "";
            //if (txtct.Text.Length > 0)
            //{
            //    string Cate = txtct.Text.Substring(0, 1);
            //    txtVarietyName.Text = vari.GetVarityName(txtVarietyCode.Text.Trim(), Cate);
            //}
            if (txtVarietyCode.Text.Trim().Length > 0)
                txtVarietyName.Text = vari.GetVarityName(txtVarietyCode.Text.Trim(), "0");
        }

        private void txtGrowerCode_Leave(object sender, EventArgs e)
        {
            if (txtGrowerCode.Text.ToString().Length > 0)
            {
                DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                dtpDate.Value = CDate;
                txtShift.Text = GWControl.GetShift(CDate).ToString();
                if (CDate.TimeOfDay >= GWControl.CheDateTime)
                {
                    dtpDate.Value = CDate;
                }
                else
                {
                    CDate = CDate.AddDays(-1);
                    dtpDate.Value = CDate;
                }
                txtModeOfSupp.Text = new Grower().get_ModeCode(txtGrowerCode.Text.Trim(), txtVillCode.Text.Trim());
                if (!gro.CheckLockWeighment(txtVillCode.Text.ToString(), txtGrowerCode.Text.ToString()))
                {
                    MessageBox.Show("This Grower is Locked");
                    txtGrowerCode.Text = "";
                    txtGrowerCode.Focus();
                    return;
                }
            }

            //if (txtModeOfSupp.Text.Length > 0)
            //{
            //    if (!Token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
            //    {
            //        MessageBox.Show("Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}");
            //        txtModeOfSupp.Text = "";
            //        txtModeOfSupp.Focus();
            //        return;
            //    }
            //}


        }
        private void txtVarietyCode_Leave(object sender, EventArgs e)
        {
            try
            {
                txtVarietyCode.Leave -= txtVarietyCode_Leave;
            RetryCheckPurchy:
                if (txtVarietyName.Text.Trim() == "" && txtVarietyCode.Text.Trim() != "")
                {
                    MessageBox.Show("Variety Not Valid");
                    txtVarietyCode.Text = "";
                    txtVarietyCode.Focus();
                    return;
                }
                if (txtVarietyCode.Text.Trim() == "")
                {
                    return;
                }
                if (txtVillCode.Text.Trim() == "" || txtVillName.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Village");
                    txtVillCode.Focus();
                    return;
                }
                if (txtGrowerCode.Text.Trim() == "" || txtGrowerName.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Grower");
                    txtGrowerCode.Focus();
                    return;
                }
                if (txtModeOfSupp.Text.Trim() == "" || txtSuppName.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Grower Mode");
                    txtModeOfSupp.Focus();
                    return;
                }
                if (txtGrowerPIN.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Grower PIN");
                    txtGrowerPIN.Focus();
                    return;
                }
                bool isPIN = CheckPin(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtGrowerPIN.Text.Trim());
                if (!isPIN)
                {
                    MessageBox.Show("GROWER PIN INVALID!");
                    txtGrowerPIN.Focus();
                    return;
                }


                DateTime STARTDT = DateTime.Now;
                DateTime ENDDT = DateTime.Now;
                getPurchyValidDateRange(out STARTDT, out ENDDT);

                txtACTVARCode.Text = "";
                txtACTVarName.Text = "";
                if (txtVarietyCode.Text.Trim() == "0")
                {
                    txtACTVARCode.Enabled = true;
                }
                else
                {
                    txtACTVARCode.Enabled = false;
                }
                //txtGrowerCode.Text.Trim(), txtVillCode.Text.Trim()
                string Stdt = STARTDT.ToString("yyyy-MM-dd").Replace('/', '-');
                string Eddt = ENDDT.ToString("yyyy-MM-dd").Replace('/', '-');
                bool FreeAReaIssue = objOutYard.CheckValidFreeArea(txtVillCode.Text.Trim(), txtVarietyCode.Text.Trim());
                if (FreeAReaIssue)
                {
                    MessageBox.Show("FREE AREA VARIETY NOT ALLOW");
                    txtVarietyCode.Text = "";
                    txtVarietyCode.Focus();
                    return;
                }
                bool IsFree = CheckFreeAllow(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarietyCode.Text.Trim(), txtModeOfSupp.Text.Trim());
                DataTable PurchyData = objOutYard.getValidIssued(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarietyCode.Text.Trim(), txtModeOfSupp.Text.Trim(), Stdt, Eddt, IsFree);
                if (PurchyData != null && PurchyData.Rows.Count > 0)
                {
                    DataTable distinctTable = PurchyData.DefaultView.ToTable(true, "IS_MODE");
                    int distinctCount = distinctTable.Rows.Count;
                    if (distinctCount == 1)
                    {
                        txtIndentNo.Text = PurchyData.Rows[0][0].ToString();
                    }
                    else
                    {
                        txtIndentNo.Focus();
                    }
                }
                else
                {
                    if (CheckFreeAllow(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarietyCode.Text.Trim(), txtModeOfSupp.Text.Trim()))
                    {

                        if (!Token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
                        {
                            MessageBox.Show("Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "} ");
                            txtVillCode.Text = "";
                            txtVillCode.Focus();
                            return;
                        }
                        if (GWControl.FACTORY_CODE == 702)
                        {
                            if (txtModeOfSupp.Text == "1" || txtModeOfSupp.Text == "5")
                            {
                                MessageBox.Show("Invalid Mode For Free Area Purchy");
                                txtVillCode.Text = "";
                                txtVillCode.Focus();
                                return;
                            }
                        }
                        if (MessageBox.Show("Indent Not Found. Do You Want To Generate Free Purchy ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                            dtpDate.Value = CDate;
                            if (CDate.TimeOfDay >= GWControl.CheDateTime)
                            {
                                dtpDate.Value = CDate;
                            }
                            else
                            {
                                CDate = CDate.AddDays(-1);
                                dtpDate.Value = CDate;
                            }
                            string TCateg = vari.GetVarityCateg(txtVarietyCode.Text.Trim());
                            string PurchyDate = CDate.ToString("yyyy-MM-dd").Replace('/', '-');                           
                            string query = @"
                                         DECLARE @pno numeric(12,0)=(SELECT S_PURCHYNO + 1 FROM SEASON)
                                       insert into ISSUED(                        IS_NO,IS_VILL,IS_GROW,IS_CATEG,IS_FTN,IS_COL,                          IS_MODE,                  is_alt_cn,IS_STATUS,IS_IS_DT,IS_DS_DT,IS_CNT_CD,   IS_SOC,IS_VARIETY,IS_CR_DATE,IS_CENTRE)
                                               Select @pno,G_VILL,   G_CODE,'" + TCateg + "',     0,     0," + txtModeOfSupp.Text.Trim() + "," + GWControl.MILL_GATE_CODE + ",        0,'" + PurchyDate + "','" + PurchyDate + "', g_cnt_cd, g_soc_cd," + txtVarietyCode.Text.Trim() + ",GETDATE(),g_cnt_cd from Grower  where g_vill =" + txtVillCode.Text.Trim() + " and g_code = " + txtGrowerCode.Text.Trim() + "; update SEASON set S_PURCHYNO = @pno; ";
                            bool dataaa = objOutYard.GenratePurchy(query);
                            if (dataaa)
                            {
                                goto RetryCheckPurchy;
                            }
                        }
                        else
                        {
                            txtVarietyCode.Focus();
                            return;
                        }
                    }
                    else
                    {
                        DataTable PurchyDataOther = objOutYard.getValidIssuedForOtherCounter(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarietyCode.Text.Trim(), txtModeOfSupp.Text.Trim(), Stdt, Eddt, IsFree);
                        if (PurchyDataOther != null && PurchyDataOther.Rows.Count > 0)
                        {
                            MessageBox.Show("Challan Not Valid For This Counter.");
                            txtVarietyCode.Text = "";
                            txtVarietyCode.Focus();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Indent Not Found");
                            txtVarietyCode.Text = "";
                            txtVarietyCode.Focus();
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                txtVarietyCode.Leave += txtVarietyCode_Leave;
            }

        }
        bool CheckFreeAllow(string Vill, string grow, string Mode, string Variety)
        {
            if (Variety == "0")
                return false;
            DataRow dr = objOutYard.getFreeFalg(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarietyCode.Text.Trim(), txtModeOfSupp.Text.Trim());
            if (dr != null)
            {
                int temp;
                int.TryParse(dr["SO_CHALLAN_FREE"].ToString(), out temp);
                if (temp == 1) return true;
                int.TryParse(dr["CR_CHALLAN_FREE"].ToString(), out temp);
                if (temp == 1) return true;
                int.TryParse(dr["C_CHALLAN_FREE"].ToString(), out temp);
                if (temp == 1) return true;
                int.TryParse(dr["VR_CHALLAN_FREE"].ToString(), out temp);
                if (temp == 1) return true;
                int.TryParse(dr["V_CHALLAN_FREE"].ToString(), out temp);
                if (temp == 1) return true;
                int.TryParse(dr["G_CHALLAN_FREE"].ToString(), out temp);
                if (temp == 1) return true;
                int.TryParse(dr["MD_CHALLAN_FREE"].ToString(), out temp);
                if (temp == 1) return true;
            }
            return false;
        }

        bool CheckRunThrough(string Vill, string grow, string Variety)
        {
            //getRunThrough
            DataRow dr = objOutYard.getRunThrough(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtVarietyCode.Text.Trim());
            if (dr != null)
            {
                int temp;
                int.TryParse(dr["G_RUN_THROUGH"].ToString(), out temp);
                if (temp == 1) return true;
                int.TryParse(dr["VR_RUN_THROUGH"].ToString(), out temp);
                if (temp == 1) return true;
            }
            return false;
        }


        private void PurchaseTokenCaneWeighment_Activated(object sender, EventArgs e)
        {
            panel2.Visible = true;
        }
        private void txtGrowerCode_Enter(object sender, EventArgs e)
        {

        }
        private void CmbCaneQuality_Enter(object sender, EventArgs e)
        {
            if (txtGrowerCode.Text.Trim() == "")
            {
                txtGrowerCode.Focus();
            }
        }
        private void txtPlantID_Enter(object sender, EventArgs e)
        {
            if (CmbCaneQuality.Text.Trim() == "")
            {
                CmbCaneQuality.Focus();
            }
        }
        private void txtVarietyCode_Enter(object sender, EventArgs e)
        {
            //if (txtPlantID.Text.Trim() == "")
            //{
            //    txtPlantID.Focus();
            //}
        }
        private void txtPlantID_Leave(object sender, EventArgs e)
        {
            if (txtPlantName.Text.Trim() == "" && txtPlantID.Text.Trim() != "")
            {
                MessageBox.Show("Cane Type Not Valid");
                txtPlantID.Text = "";
            }
        }
        private void txtVarietyCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtVarietyCodeHelp();
            }
        }
        private void txtVarietyCode_DoubleClick(object sender, EventArgs e)
        {
            txtVarietyCodeHelp();
        }
        void txtVarietyCodeHelp()
        {
            //if (txtct.Text.Length > 0)
            //{
            //    string Cate = txtct.Text.Substring(0, 1);
            //    string Query = "select cast(vr_code as varchar(10))vr_code,cast(vr_name as varchar(100))vr_name from vib_Variety where vr_catg = '" + Cate + "' order by cast(vr_code as int)";
            //    if (Cate == "0")
            //    {
            //        Query = "select cast(vr_code as VARCHAR(10))vr_code,cast(vr_name as VARCHAR(100))vr_name from vib_Variety order by cast(vr_code as int)";
            //    }
            //    DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
            //    helpdialog hvr = new helpdialog(dt, txtVarietyCode, 1);
            //    hvr.ShowDialog();
            //}

            string Query = "select cast(vr_code as VARCHAR(10))vr_code,cast(vr_name as VARCHAR(100))vr_name from vib_Variety order by cast(vr_code as int)";

            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtVarietyCode, 1);
            hvr.ShowDialog();



        }
        private void txtGrowerCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                GrowerHelp();
            }
        }

        private void txtGrowerCode_DoubleClick(object sender, EventArgs e)
        {
            GrowerHelp();
        }
        void GrowerHelp()
        {
            if (txtVillCode.Text.Length > 0 && txtVillName.Text.Length > 0)
            {
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select g_code code,g_name name,g_father father from vib_grower where g_vill='" + txtVillCode.Text + "'  order by g_code", Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtGrowerCode, 1);
                hvr.ShowDialog();
            }
        }



        //void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        //{
        //    soundplaying = false;
        //}
        //void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        //{
        //    soundplaying = true;
        //}
        public OutYardToken()
        {
            GWControl.SetData(0);
            InitializeComponent();

        }
        #endregion

        #region  NotUsed

        private void PurchaseTokenCaneWeighment_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
        private void PurchaseTokenCaneWeighment_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            //if (!soundplaying)
            //{

            //    Card smCard = null;
            //    try
            //    {
            //        timer1.Stop();
            //        smCard = new Card();
            //        smCard.SelectDevice(); smCard.establishContext(); smCard.connectCard();
            //        string cardnumber = smCard.getcardUID();
            //        if (cardnumber.Length < 1)
            //        {
            //            if (smCard.establishContext())
            //            {
            //                MessageBox.Show("Put the Card on Cardreader");
            //                CardNo = "";
            //                timer1.Start();
            //            }
            //            return;
            //        }

            //        if (CardNo == cardnumber)
            //        {
            //            timer1.Start();
            //            return;
            //        }
            //        CardNo = cardnumber;
            //        int _mg;
            //        string mg = AssCardNo.GetCardMode(CardNo);
            //        string Cno = AssCardNo.GetCardNo(CardNo);
            //        txtDriverName.Text = Cno;
            //        if (mg == null || mg == "")
            //        {
            //            MessageBox.Show("This Card Not Valid");
            //            CardNo = "";
            //            timer1.Start();
            //            return;
            //        }
            //        int.TryParse(mg, out _mg);
            //        if (_mg != ModeGroup)
            //        {
            //            MessageBox.Show("This Card Not Vaild For Mode Group " + ModeGroup);
            //            CardNo = "";
            //            timer1.Start();
            //            return;
            //        }

            //        int _CardStatus = Token.CheckCardStatus(CardNo);
            //        if (_CardStatus > 0)
            //        {
            //            string _cardmode = "";
            //            if (_CardStatus == 1)
            //                _cardmode = "Token";
            //            else if (_CardStatus == 2)
            //                _cardmode = "Gross";
            //            else if (_CardStatus == 3)
            //                _cardmode = "Tare";

            //            MessageBox.Show("This Card Allready On " + _cardmode);
            //            CardNo = "";
            //            //timer1.Interval = 500;
            //            //timer1.Start();
            //            return;
            //        }
            //        else
            //        {
            //            btnProceed_Click(btnProceed, new EventArgs());
            //        }

            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //        timer1.Start();
            //    }
            //    finally
            //    {
            //        if (smCard != null) smCard = null;
            //    }
            //}
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //float yPos = 0f;
            //int count = 0;
            //float leftMargin = 0;
            //float topMargin = 25;
            //string line = null;
            //float linesPerPage = e.MarginBounds.Height / printFont.GetHeight(e.Graphics);
            //while (count < linesPerPage)
            //{
            //    line = fileToPrint.ReadLine();
            //    if (line == null)
            //    {
            //        break;
            //    }
            //    yPos = topMargin + count * printFont.GetHeight(e.Graphics);
            //    e.Graphics.DrawString(line, printFont, Brushes.Black, leftMargin, yPos, new StringFormat());
            //    count++;
            //}
            //if (line != null)
            //{
            //    e.HasMorePages = true;
            //}
        }

        private void txtVarietyCheckerCode_Enter(object sender, EventArgs e)
        {
            if (txtVarietyCheckerCode.Text.Trim() == "")
            {
                txtVarietyCheckerCode.Focus();
            }
        }
        private void txtVarietyCheckerCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtVarietyCheckerCodeHelp();
            }
        }
        private void txtVarietyCheckerCode_DoubleClick(object sender, EventArgs e)
        {
            txtVarietyCheckerCodeHelp();
        }
        void txtVarietyCheckerCodeHelp()
        {
            if (GWControl.VARIETY_CHECKER_IMPLEMENT == 1)
            {
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(cl_code as varchar(10))Code,cast(cl_name as varchar(100))CName from VIB_CLERK order by cl_code", Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtVarietyCheckerCode, 1);
                hvr.ShowDialog();
            }
        }

        void txInchargeCodeHelp()
        {
            if (GWControl.VARIETY_CHECKER_IMPLEMENT == 1)
            {
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(cl_code as varchar(10))Code,cast(cl_name as varchar(100))CName from VIB_CLERK order by cl_code", Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtIncharge, 1);
                hvr.ShowDialog();
            }
        }

        private void txtVarietyCheckerCode_TextChanged(object sender, EventArgs e)
        {
            if (txtVarietyCheckerCode.Text.Trim().Length > 0)
            {
                string val = txtVarietyCheckerCode.Text.Trim().Replace('\'', ' ');
                txtVarietyCheckerName.Text = vari.GetCLerkName(val);
            }
        }
        private void txtVarietyCheckerCode_Leave(object sender, EventArgs e)
        {
            if (txtVarietyCheckerCode.Text.Trim().Length > 0)
                txtVarietyCheckerCode.Text = txtVarietyCheckerCode.Text.Trim().Replace('\'', ' ');

            if (txtVarietyCheckerName.Text.Trim() == "" && txtVarietyCheckerCode.Text.Trim() != "")
            {
                MessageBox.Show("Variety Checker Not Valid");
                txtVarietyCheckerCode.Text = "";
            }
            else if (txtVarietyCheckerCode.Text.Trim() == "")
            {
                txtVarietyCheckerName.Text = "";
            }
        }


        private void txtTrollyNo_Leave(object sender, EventArgs e)
        {
            txtTrollyNo.Text = txtTrollyNo.Text.Replace('\'', ' ').Trim();
            //if (GWControl.TRUCK_NO_REQUIRED == 1 && txtSuppName.Text.Trim().Length > 0 && txtTrollyNo.Text.Trim().Length > 0)
            //{
            //    string Count = VibrantLib.Classes.oracle.OracleDb.get_String(" SELECT count(*) FROM CENTRE_MODES_MAP  where CMD_MODECODE=" + txtModeOfSupp.Text + "", Constr.constr);
            //    int _count;
            //    int.TryParse(Count, out _count);
            //    if (_count == 0)
            //    {
            //        return;
            //    }
            //    Count = VibrantLib.Classes.oracle.OracleDb.get_String(" SELECT count(*) FROM vib_trucks  where tr_no='" + txtTrollyNo.Text + "'", Constr.constr);
            //    int.TryParse(Count, out _count);
            //    if (_count == 0)
            //    {
            //        MessageBox.Show("INVALID TRUCK NO");
            //        txtTrollyNo.Text = "";
            //        txtTrollyNo.Focus();
            //    }
            //}
        }
        private void txtDriverName_Leave(object sender, EventArgs e)
        {
            txtDriverName.Text = txtDriverName.Text.Replace('\'', ' ').Trim();
        }

        private void txtPlantID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtPlantIDHelp();
            }
        }
        private void txtPlantID_DoubleClick(object sender, EventArgs e)
        {
            txtPlantIDHelp();
        }
        void txtPlantIDHelp()
        {
            if (GWControl.UPDATE_PLANT_TYPE_BY_USER == 1 || txtct.Text == "0")
            {
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(cane_type_cd as VARCHAR(10))ct_code,cast(cane_type_name as VARCHAR(100))ct_name  from cane_type ", Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtPlantID, 1);
                hvr.ShowDialog();
            }
        }


        private void CmbCaneQuality_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void txtVillCode_DoubleClick(object sender, EventArgs e)
        {
            txtVillCodeHelp();
        }

        private void txtVillCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtVillCodeHelp();
            }
        }
        void txtVillCodeHelp()
        {

            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select V_code,V_name from VIB_Village order by v_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtVillCode, 1);
            hvr.ShowDialog();

        }

        private void txtModeOfSupp_DoubleClick(object sender, EventArgs e)
        {
            txtModeOfSuppHelp();
        }

        private void txtModeOfSupp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtModeOfSuppHelp();
            }
        }
        void txtModeOfSuppHelp()
        {
            //if (FreePur == 1 && GWControl.FREE_PURCHY_MODE_UPDATE == 1)
            //{
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select MD_code,MD_name from VIB_MODES where md_code in((select VMW_MODE  from VALIDATE_MODE_WB  where VMW_WB_NO='" + GWControl.KANTA_COUNTERNO + "')) order by MD_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtModeOfSupp, 1);
            hvr.ShowDialog();
            //}
        }

        private void txtTrollyNo_Enter(object sender, EventArgs e)
        {
            if (txtVarietyCode.Text.Trim() == "" && !txtVarietyCode.ReadOnly)
            {
                txtVarietyCode.Focus();
            }
        }

        private void txtTrollyNo_DoubleClick(object sender, EventArgs e)
        {
            txtTrollyNoHelp();
        }

        private void txtTrollyNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtTrollyNoHelp();
            }
        }

        void txtTrollyNoHelp()
        {
            if (GWControl.TRUCK_NO_REQUIRED == 1 && txtSuppName.Text.Trim().Length > 0)
            {
                string Count = VibrantLib.Classes.oracle.OracleDb.get_String(" SELECT count(*) FROM CENTRE_MODES_MAP  where CMD_MODECODE=" + txtModeOfSupp.Text + "", Constr.constr);
                int _count;
                int.TryParse(Count, out _count);
                if (_count == 0)
                {
                    return;
                }
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT TR_NO FROM VIB_TRUCKS ORDER BY TR_NO", Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtTrollyNo, 0);
                hvr.ShowDialog();

            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            IssuedQuery isQ = new IssuedQuery();
            isQ.ShowDialog();
        }

        private void groupBox2_EnabledChanged(object sender, EventArgs e)
        {
            BoldControlText();
        }

        private void txtUnicdoe_Enter(object sender, EventArgs e)
        {

        }







        private void txtUnicode_TextChanged(object sender, EventArgs e)
        {
            if (GWControl.UGC_IMPLEMENT == 1)
            {
                txtGrowerCode.Text = "";
            }
        }

        private void txtIncharge_TextChanged(object sender, EventArgs e)
        {
            if (txtIncharge.Text.Trim().Length > 0)
            {
                string val = txtIncharge.Text.Trim().Replace('\'', ' ');
                txtInchargeName.Text = vari.GetCLerkName(val);
            }
        }

        private void txtIncharge_Leave(object sender, EventArgs e)
        {
            if (txtIncharge.Text.Trim().Length > 0)
                txtIncharge.Text = txtIncharge.Text.Trim().Replace('\'', ' ');

            if (txtInchargeName.Text.Trim() == "" && txtIncharge.Text.Trim() != "")
            {
                MessageBox.Show("Incharge Not Valid");
                txtIncharge.Text = "";
            }
            else if (txtIncharge.Text.Trim() == "")
            {
                txtInchargeName.Text = "";
            }
        }

        private void txtIncharge_Enter(object sender, EventArgs e)
        {
            if (txtIncharge.Text.Trim() == "")
            {
                txtIncharge.Focus();
            }
        }

        private void txtIncharge_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txInchargeCodeHelp();
            }
        }

        private void txtIncharge_DoubleClick(object sender, EventArgs e)
        {
            txInchargeCodeHelp();
        }
        private void txtIndentNo_TextChanged(object sender, EventArgs e)
        {
            txtDriverName.Text = "";
            txtTokenNo.Text = "";
            txtTrollyNo.Text = "";
            txtPlantID.Text = "";
            txtDriverName.Text = "";
        }

        private void txtIndentNo_DoubleClick(object sender, EventArgs e)
        {
            txtIndentHelp();
        }
        private void txtIndentNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtIndentHelp();
            }
        }
        private void txtIndentHelp()
        {

            if (txtVillCode.Text.Trim() == "" || txtVillName.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Village");
                txtVillCode.Focus();
                return;
            }
            if (txtGrowerCode.Text.Trim() == "" || txtGrowerName.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Grower");
                txtGrowerCode.Focus();
                return;
            }
            if (txtModeOfSupp.Text.Trim() == "" || txtSuppName.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Grower Mode");
                txtModeOfSupp.Focus();
                return;
            }
            if (txtVarietyCode.Text.Trim() == "" || txtVarietyName.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Variety");
                txtVarietyCode.Focus();
                return;
            }

            DateTime STARTDT = DateTime.Now;
            DateTime ENDDT = DateTime.Now;
            getPurchyValidDateRange(out STARTDT, out ENDDT);
            string Stdt = STARTDT.ToString("yyyy-MM-dd").Replace('/', '-');
            string Eddt = ENDDT.ToString("yyyy-MM-dd").Replace('/', '-');
            string AllowVariety = VibrantLib.Classes.oracle.OracleDb.get_String("select vr_AllowedVariety from [dbo].[Variety] where vr_code=" + txtVarietyCode.Text.Trim(), Constr.constr);
            string Condition = "";
            if (AllowVariety.Length > 0)
            {
                Condition = " OR is_variety IN(" + AllowVariety + ")";
            }
            string Query = "Select IS_NO,IS_MODE,MD_NAME,format(IS_DS_DT,'dd/MM/yyyy')IS_DS_DT from ISSUED join VIB_MODES on MD_CODE = IS_MODE  where is_alt_cn=" + GWControl.MILL_GATE_CODE.ToString() + " and  IS_VILL='" + txtVillCode.Text.Trim() + "' and IS_GROW=" + txtGrowerCode.Text.Trim() + " and is_mode in (select VMW_MODE  from VALIDATE_MODE_WB  where VMW_WB_NO='" + GWControl.KANTA_COUNTERNO + "')  and IS_STATUS=0 and (is_variety=" + txtVarietyCode.Text.Trim() + " " + Condition + ") and cast(IS_DS_DT as date)>='" + Stdt + "' and cast(IS_DS_DT as date)<='" + Eddt + "' order by  IS_DS_DT,IS_NO";
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtIndentNo, 1);
            hvr.ShowDialog();
        }
        void getPurchyValidDateRange(out DateTime STARTDT, out DateTime ENDDT)
        {
            STARTDT = DateTime.Now;
            ENDDT = DateTime.Now;
            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
            dtpDate.Value = CDate;
            if (CDate.TimeOfDay >= GWControl.CheDateTime)
            {
                dtpDate.Value = CDate;
                ENDDT = CDate;
            }
            else
            {
                CDate = CDate.AddDays(-1);
                dtpDate.Value = CDate;
                ENDDT = CDate;
            }
            if (GWControl.PURCHY_VALID_DAYS > 0)
            {
                STARTDT = ENDDT.AddDays(-(GWControl.PURCHY_VALID_DAYS - 1));
            }
            ENDDT = ENDDT.AddDays(GWControl.PURCHY_ADVANCE_DAYS);
        }

        private void txtIndentNo_Leave(object sender, EventArgs e)
        {
            if (txtIndentNo.Text.Trim().Length > 0 && txtVillCode.Text.Trim().Length > 0 && txtGrowerCode.Text.Trim().Length > 0 && txtGrowerName.Text.Trim().Length > 0)
            {
                string ModeData = objOutYard.getModePurchy(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), txtIndentNo.Text.Trim());
                if (ModeData.Length > 0)
                {
                    txtModeOfSupp.TextChanged -= txtModeOfSupp_TextChanged;
                    txtModeOfSupp.Text = ModeData;
                    txtSuppName.Text = mod.GetModName(txtModeOfSupp.Text.Trim());
                    txtModeOfSupp.TextChanged += txtModeOfSupp_TextChanged;
                }
            }
        }

        private void txtModeOfSupp_Leave(object sender, EventArgs e)
        {
            //if (txtModeOfSupp.Text.Length > 0)
            //{
            //    if (!Token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
            //    {
            //        MessageBox.Show("Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}");
            //        txtModeOfSupp.Text = "";
            //        txtModeOfSupp.Focus();
            //        return;
            //    }
            //}
            txtVarietyCode.Focus();
        }

        private void txtACTVARCode_TextChanged(object sender, EventArgs e)
        {
            if (txtACTVARCode.Text.Trim().Length > 0)
                txtACTVarName.Text = vari.GetVarityName(txtACTVARCode.Text.Trim(), "0");
        }

        private void txtACTVARCode_Leave(object sender, EventArgs e)
        {
            try
            {
                txtACTVARCode.Leave -= txtACTVARCode_Leave;
                if (txtACTVarName.Text.Trim() == "" && txtACTVARCode.Text.Trim() != "")
                {
                    MessageBox.Show("Variety Not Valid");
                    txtACTVARCode.Text = "";
                    txtACTVARCode.Focus();
                    return;
                }
                if (txtACTVARCode.Text.Trim() == "")
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                txtACTVARCode.Leave += txtACTVARCode_Leave;
            }
        }

        private void txtVillCode_Leave(object sender, EventArgs e)
        {
            if (txtVillCode.Text.Trim().Length > 0 && txtVillName.Text.Trim().Length <= 0)
            {
                txtVillCode.Text = "";
                txtVillCode.Focus();
            }
            else if (txtVillCode.Text.Trim().Length > 0 && txtVillName.Text.Trim().Length>0)
            {
                if (GWControl.FACTORY_CODE == 702)
                {
                    if (!objOutYard.CheckYard(txtVillCode.Text.Trim(), GWControl.KANTA_COUNTERNO.ToString()))
                    {
                        MessageBox.Show("Invalid Yard For "+ txtVillCode.Text.Trim()+ " Village");
                        txtACTVARCode.Text = "";
                        txtACTVARCode.Focus();
                        return;
                    }
                }
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }


        #endregion

    }
}
