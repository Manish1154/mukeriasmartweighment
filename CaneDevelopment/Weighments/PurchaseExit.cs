using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighment
{
    public partial class PurchaseExit : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        SmartCard smCard = new SmartCard();
        Speaker speaker = new Speaker();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        #endregion

        #region Variable creation  
        bool soundplaying = false;
        string TokKantaFlg = "";
        public static int CameraMode = 0;
        public static int ModeGroup = 0;
        string FImagName = " ", BImagName = " ";
        int Retry = 0;
        string CardNo = "";
        int? loadedManualTokenNo;
        string istype = "";
        DateTime dtPurchasedt = new DateTime();
        private VlcCamera.Connection frontCamera;
        private VlcCamera.Connection backCamera;
        #endregion

        private void cameraStatusTimer_Tick(object sender, EventArgs e)
        {
            if (frontCamera != null)
                frontCamera.Update();
            if (backCamera != null)
                backCamera.Update();
        }

        private void StopCamera(AxAXVLC.AxVLCPlugin2 player, string cameraName)
        {
            try
            {
                player.playlist.stop();
            }
            catch (System.Runtime.InteropServices.COMException ex)
            {
                MessageBox.Show("Unable to stop " + cameraName + " VLC camera: " + ex.Message);
            }
        }

        private void PurchaseExit_FormClosing(object sender, FormClosingEventArgs e)
        {
            cameraStatusTimer.Stop();
            if (frontCamera != null && frontCamera.HasPlaylistItem)
                StopCamera(axVLCPlugin21, "front");
            if (backCamera != null && backCamera.HasPlaylistItem)
                StopCamera(axVLCPlugin22, "back");
        }

        #region Main Code
        private void PurchaseTokenCaneWeighment_Load(object sender, EventArgs e)
        {
            if (GWControl.KANTA_COUNTERNO <= 0)
            {
                MessageBox.Show("COUNTER NO NOT SET");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "ok");
            }
            lblPort.Text = "LPT:" + GWControl.KANTA_LPTCENTRE.ToString();
            san_form1.start();
            if (GWControl.KANTA_COUNTERNO != 0)
            {
                txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                if (GWControl.KANTA_PEXITCOUNTER != 1)
                {
                    MessageBox.Show("Transaction Not Allowed ");
                    this.BeginInvoke(new MethodInvoker(Close));
                    return;
                }
                CameraMode = GWControl.KANTA_CAMERA_MODE;
                if (CameraMode > 0)
                {
                    if (GWControl.FACTORY_CODE == 51)
                    {
                        axVLCPlugin21.Size = new Size(285, 260);
                        axVLCPlugin22.Size = new Size(285, 260);
                        axVLCPlugin22.Location = new Point(850, 315);
                        lblBackCameraStatus.Location = new Point(850, 295);
                    }
                    if (CameraMode == 1 || CameraMode == 3)
                    {
                        frontCamera = new VlcCamera.Connection(axVLCPlugin21, lblFrontCameraStatus, "FRONT",
                            GWControl.VLCFRONT, GWControl.KANTA_CameraI_User,
                            GWControl.KANTA_CameraI_Pass, GWControl.KANTA_CameraI_IP);
                        frontCamera.Update();
                    }
                    if (CameraMode == 2 || CameraMode == 3)
                    {
                        backCamera = new VlcCamera.Connection(axVLCPlugin22, lblBackCameraStatus, "BACK",
                            GWControl.VLCBACK, GWControl.KANTA_CameraII_User,
                            GWControl.KANTA_CameraII_Pass, GWControl.KANTA_CameraII_IP);
                        backCamera.Update();
                    }
                    if (frontCamera != null || backCamera != null)
                    {
                        cameraStatusTimer.Start();
                        cameraStatusTimer_Tick(this, EventArgs.Empty);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Set Counter No. from Setting");
                panel2.Enabled = false;
            }
            speaker.OnPlayComplete += speaker_OnPlayComplete;
            speaker.OnPlayStarted += speaker_OnPlayStarted;
            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (GWControl.TARE_PRE_PRINTED_SLIP == 1)
            {
                txtPrintslip.Enabled = true;
            }
            else
            {
                txtPrintslip.Enabled = false;
            }
            panel2.Visible = true;
         
        }

        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            #region Card               
            try
            {
                errorProvider1.Clear();
                        string purchaseNo = txtMillPurNo.Text.Trim();
                        AllReset();
                        MessageBox.Show("Purchase exit completed successfully. Purchase No: " + purchaseNo,
                "Purchase Exit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bool IsConnected = false;
                string cardnumber = smCard.getCardNumber(out IsConnected);
                if (cardnumber.Length < 1)
                {
                    if (IsConnected)
                        MessageBox.Show("Put the Card on Cardreader");
                    CardNo = "";
                    return;
                }
                CardNo = cardnumber;
                string Cno = AssCardNo.GetCardNo(CardNo);
                int _CardStatus = Token.CheckCardStatus(CardNo);
                if (_CardStatus > 0)
                {
                    string _cardmode = "";
                    if (_CardStatus == 1)
                        _cardmode = "Token";
                    else if (_CardStatus == 2)
                        _cardmode = "Gross";
                    else if (_CardStatus == 3)
                    {
                        string indentNo = OracleDb.get_String("Select M_IND_NO from VIB_MILL_PUR WHERE M_card_no='" + Cno + "' and M_EXIT_OPR=' '", Constr.constr);
                        if (indentNo.Trim().Length == 0)
                        {
                            MessageBox.Show("DATA NOT FOUND IN TARE FOR THIS CARD " + Cno);
                            return;
                        }
                        string Query = @" select M_NUMBER,    M_VILL,  V_NAME,   M_GROW, G_NAME,
                                    G_FATHER,  M_SOC,   M_CENTRE,  c_name ,M_DATE,     M_MODE,  MD_NAME,
                                    M_CATEG, VARGROUP.NAME AS CATEGNAME,
                                    M_VAR, GlobalVariety.name VR_NAME, M_IND_NO,    M_IND_DT,    M_IND_CN,   M_GROSS,   M_TARE,    M_JOONA,  M_AMOUNT,   M_SMP_AMT,  M_PREMIUM,  M_O_GROSS,  M_O_TARE,  M_O_JOONA,  M_O_AMOUNT,     
                                    M_O_SMPAMT,       M_BRIDG,  M_SHIFT,  M_BAD_CANE,   M_TOK_NO,    M_TOK_OPR,   M_TOK_DT,  M_TOK_TM,    M_GROS_NO,  M_GROS_OPR,    M_GROS_DT,   M_GROS_TM,  M_TARE_OPR,  M_TARE_DT,  M_TARE_TM,    M_TROLLEY,    M_NAME,    M_W_CLERK,  M_STAMP,    M_QUALITY,       M_DRIVER,      M_RP,  M_REPRINT,  M_CARD_NO,      M_GROSS_CATEG,  M_GROSS_BAD_CANE,    M_TOKEN_JOONA,   M_T_DATE_TIME,  M_GR_DATE_TIME,  M_TR_DATE_TIME, 
                                    M_T_WB_NO,  M_GR_WB_NO,  M_TR_WB_NO,         M_TR_MAKE,   M_VAR_C_CODE,  M_MANUAL_TK_NO, M_YARD_LINE,  M_FACT_VEH_NO,   M_FIMG,
                                    M_BIMG,M_GR_FIMG,M_GR_BIMG, M_TK_FIMG,M_TK_BIMG,
                                    CropCondition.NAME AS CONDITIONNAME,
                                    Cane_type.CANE_TYPE_NAME AS RPNAME,
                                    (m_gross-m_tare-m_joona)M_finalwt, GlobalVariety.name vr_name,CL_NAME,M_TR_MAKE,M_TR_DATE_TIME
                                    from VIB_MILL_PUR
                                    LEFT OUTER JOIN VIB_VILLAGE ON V_CODE = M_VILL
                                    LEFT OUTER JOIN VIB_GROWER ON G_VILL = m_VILL AND G_CODE = m_GROW
                                    LEFT OUTER JOIN VIB_MODES ON VIB_MODES.MD_CODE = m_MODE
                                    LEFT OUTER JOIN VARGROUP ON VARGROUP.CODE = m_CATEG
                                    LEFT OUTER JOIN GlobalVariety ON GlobalVariety.code = m_VAR
                                    LEFT OUTER JOIN CropCondition ON CropCondition.CODE = m_QUALITY
                                    LEFT OUTER JOIN VIB_CLERK ON VIB_CLERK.CL_CODE = m_VAR_C_CODE
                                    LEFT OUTER JOIN Cane_type ON Cane_type.CANE_TYPE_CD = m_RP
                                    LEFT OUTER JOIN VIB_Centre ON c_code = m_centre
                                    where M_ind_no= '" + indentNo + "' AND M_CARD_NO = '" + Cno + "' AND M_EXIT_OPR = ' '";
                        DataTable dt = OracleDb.get_Table(Query, Constr.constr);
                        if (dt.Rows.Count == 1)
                        {
                            txtIndent.Text = dt.Rows[0]["M_IND_NO"].ToString();
                            txtVillCode.Text = dt.Rows[0]["M_VILL"].ToString();
                            txtVillName.Text = dt.Rows[0]["v_name"].ToString();
                            txtGrowerCode.Text = dt.Rows[0]["M_GROW"].ToString();
                            txtGrowerName.Text = dt.Rows[0]["G_NAME"].ToString();
                            txtSoHo.Text = dt.Rows[0]["G_FATHER"].ToString();
                            txtModeOfSupp.Text = dt.Rows[0]["M_MODE"].ToString();
                            txtSuppName.Text = dt.Rows[0]["MD_NAME"].ToString();
                            txtVarietyCode.Text = dt.Rows[0]["M_VAR"].ToString();
                            txtVarietyName.Text = dt.Rows[0]["vr_name"].ToString();
                            txtCategory.Text = dt.Rows[0]["CATEGNAME"].ToString();
                            txtCardNo.Text = dt.Rows[0]["M_CARD_NO"].ToString();
                            txtYardLineNo.Text = dt.Rows[0]["M_YARD_LINE"].ToString();
                            txtTrollyNo.Text = dt.Rows[0]["M_TROLLEY"].ToString();
                            txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                            txtShift.Text = dt.Rows[0]["M_SHIFT"].ToString();
                            //txtCenterCode.Text = dt.Rows[0]["M_CENTRE"].ToString();
                            //txtCenterName.Text = dt.Rows[0]["C_NAME"].ToString();
                            //txtCounterNo.Text = dt.Rows[0]["M_BRIDG"].ToString();
                            txtPlantID.Text = dt.Rows[0]["M_RP"].ToString();
                            txtPlantName.Text = dt.Rows[0]["RPNAME"].ToString();
                            txtQuality.Text = dt.Rows[0]["CONDITIONNAME"].ToString();
                            txtTokenNo.Text = dt.Rows[0]["M_TOK_NO"].ToString();
                            txtTareWt.Text = dt.Rows[0]["M_TARE"].ToString();
                            txtGrossWt.Text = dt.Rows[0]["M_GROSS"].ToString();
                            txtJoonaWt.Text = dt.Rows[0]["M_JOONA"].ToString();
                            txtFinalWt.Text = dt.Rows[0]["M_finalwt"].ToString();
                            txtDriverName.Text = dt.Rows[0]["M_DRIVER"].ToString();
                            txtGrossSlipNo.Text = dt.Rows[0]["M_GROS_NO"].ToString();
                            txtMillPurNo.Text = dt.Rows[0]["M_NUMBER"].ToString();
                            dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["M_date"].ToString());
                            dtpD.Value = Convert.ToDateTime(dt.Rows[0]["M_IND_DT"].ToString());
                            dtPurchasedt = Convert.ToDateTime(dt.Rows[0]["M_TR_DATE_TIME"].ToString());
                            txtVarietyCheckerCode.Text = dt.Rows[0]["m_VAR_C_CODE"].ToString();
                            txtVarietyCheckerName.Text = dt.Rows[0]["CL_NAME"].ToString();
                            txtTrolleyMake.Text = dt.Rows[0]["M_TR_MAKE"].ToString();
                            txtFactoryVehcleNo.Text = dt.Rows[0]["M_FACT_VEH_NO"].ToString();
                            txtPurchyAmount.Text = dt.Rows[0]["M_AMOUNT"].ToString();
                            loadedManualTokenNo = Convert.ToInt32(dt.Rows[0]["M_MANUAL_TK_NO"]);
                            txtManualTokenNo.Enabled = true;
                            txtManualTokenNo.Focus();
                        }
                        else
                        {
                            MessageBox.Show("EXPECTED ONE PENDING TARE RECORD FOR CARD " + Cno);
                            return;
                        }
                    }
                    else if (_CardStatus > 3)
                    {
                        MessageBox.Show("THIS CARD NOT VALID IN PURCHASE");
                        return;
                    }
                    if (_cardmode != "")
                    {
                        MessageBox.Show("This Card Allready On " + _cardmode);
                        return;
                    }
                    CardNo = "";
                }
                else
                {
                    MessageBox.Show("CARD NOT ISSUED (CARD STATUS IS ZERO");
                    return;
                }
            }
            catch (Exception ex)
            {
                AllReset();
                MessageBox.Show(ex.ToString());
                return;
            }
            #endregion
        }
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    if (MessageBox.Show("Do You Want Process ?", "Process Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        if (GWControl.PURCHASE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE > 0)
                        {
                            if (GWControl.CheckAbnormalStatus("1", txtMillPurNo.Text.Trim(), "22"))
                            {
                                string SMS = "ALREADY TAG WITH  REASON(22)  \"MAX TIME GAP BETWEEN TATE TO EXIT TIME - PURCHASE  \"";
                                MessageBox.Show(SMS);
                                return;
                            }
                            DateTime currenttime = Constr.getDateTime();
                            TimeSpan diff = currenttime.Subtract(dtPurchasedt);
                            if (diff.TotalMinutes > GWControl.PURCHASE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE)
                            {
                                if (!GWControl.CheckAbnormalAllow("1", txtMillPurNo.Text.Trim(), "22"))
                                {
                                    GWControl.InsertAbnormal("1", txtMillPurNo.Text, "0", txtModeOfSupp.Text, "0", txtCounterNo.Text, "3", "22", "0", "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " MAX GAP TARE TO EXIT:" + GWControl.PURCHASE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE);
                                    MessageBox.Show("ABNORMALLY COMING LATE FOR EXIT");
                                    return;
                                }
                            }
                        }
                        if (GWControl.TARE_PRE_PRINTED_SLIP == 1)
                        {
                            string SqlQuery = "SELECT STATUS,ST_NO from STAT_CONTROL_GATE WHERE ST_NO='" + txtPrintslip.Text + "' AND ST_MODE IN(SELECT MD_GROUP FROM VIB_MODES WHERE MD_CODE='" + txtModeOfSupp.Text + "')";
                            DataRow dr = OracleDb.get_DataRow(SqlQuery, Constr.constr);
                            if (dr != null)
                            {
                                if (dr["STATUS"].ToString().ToUpper() == "Y")
                                {
                                    MessageBox.Show("THIS SLIP ALREADEY IN USED");
                                    return;
                                }
                                else if (dr["STATUS"].ToString().ToUpper() == "C")
                                {
                                    MessageBox.Show("THIS SLIP ALREADEY CANCEL");
                                    return;
                                }
                                else if (dr["STATUS"].ToString().ToUpper().Length > 0)
                                {
                                    MessageBox.Show("INVALID STATUS FOUND IN THIS SLIP NO");
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("SLIP NO NOT FOUND");
                                return;
                            }
                        }
                        //Print Data
                        string Query = "";
                        int manualTokenNo = int.Parse(txtManualTokenNo.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture);
                        string exitCondition = " where M_NUMBER=" + txtMillPurNo.Text.Trim()
                            + " and M_CARD_NO=" + txtCardNo.Text.Trim()
                            + " and M_MANUAL_TK_NO=" + manualTokenNo.ToString(CultureInfo.InvariantCulture)
                            + " and M_EXIT_OPR=' '";
                        if (GWControl.TARE_PRE_PRINTED_SLIP == 1)
                        {
                            Query = "update VIB_MILL_PUR set M_EXIT_OPR='" + Constr.currentuser + "',M_EXIT_DT=CAST(GETDATE() AS DATE),  M_EXIT_TM=Format(GETDATE(),'HHmm'),M_STATNO='"+ txtPrintslip.Text + "'" + exitCondition;
                        }
                        else
                        {
                            Query = "update VIB_MILL_PUR set M_EXIT_OPR='" + Constr.currentuser + "',M_EXIT_DT=CAST(GETDATE() AS DATE),  M_EXIT_TM=Format(GETDATE(),'HHmm')" + exitCondition;
                        }
                        if (OracleDb.ExecuteNonQuery(Query, Constr.constr) != 1)
                        {
                            MessageBox.Show("PENDING CARD RECORD OR MANUAL TOKEN NUMBER HAS CHANGED. SCAN THE CARD AGAIN.");
                            AllReset();
                            return;
                        }
                        if (GWControl.TARE_PRE_PRINTED_SLIP == 1)
                        {
                            Query = "update STAT_CONTROL_GATE set STATUS='Y' where ST_NO='" + txtPrintslip.Text + "'";
                            OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        }
                        Query = "update CARDNUMBER set SC_CRD_RUN_STATUS=0 where SC_NUMBER='" + txtCardNo.Text + "'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        Query = "update ABNORMAL_WMNT set AW_TRAN_CMP=1 where AW_TYPE='1' AND AW_DOC_NO='" + txtMillPurNo.Text + "' AND AW_REASON='22'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        if (GWControl.ALLOW_PRINT_TARE_ON_EXIT == 1)
                        {
                            Query = "SELECT * FROM VIEW_MILLPUR_PRINT where m_number=" + txtMillPurNo.Text;
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(3, PurchyData);
                        }
                        if (GWControl.TARE_PRE_PRINTED_SLIP == 1)
                        {
                            int PPSlip;
                            int.TryParse(txtPrintslip.Text, out PPSlip);
                            if (PPSlip > 0)
                            {
                                PPSlip++;
                                txtPrintslip.Text = PPSlip.ToString();
                            }
                        }
                            AllReset();
                    }
                    else
                    {
                        MessageBox.Show("Canceled");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        #endregion

        #region Besic
        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;

            if (!ManualTokenMatches(txtManualTokenNo.Text, loadedManualTokenNo))
            {
                errorProvider1.SetError(txtManualTokenNo, "Enter the metal token number matching the scanned card");
                isvalidate = false;
            }
            if (txtShift.Text == "")
            {
                errorProvider1.SetError(txtShift, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCounterNo.Text == "")
            {
                errorProvider1.SetError(txtCounterNo, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtIndent.Text == "")
            {
                errorProvider1.SetError(txtIndent, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVillCode.Text == "")
            {
                errorProvider1.SetError(txtVillCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVillName.Text == "")
            {
                errorProvider1.SetError(txtVillName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGrowerCode.Text == "")
            {
                errorProvider1.SetError(txtGrowerCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGrowerName.Text == "")
            {
                errorProvider1.SetError(txtGrowerName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtModeOfSupp.Text == "")
            {
                errorProvider1.SetError(txtModeOfSupp, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtSuppName.Text == "")
            {
                errorProvider1.SetError(txtSuppName, "Cannot Be Blank");
                isvalidate = false;
            }

            if (txtVarietyCode.Text == "")
            {
                errorProvider1.SetError(txtVarietyCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVarietyName.Text == "")
            {
                errorProvider1.SetError(txtVarietyName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVarietyCheckerCode.Text == "")
            {
                errorProvider1.SetError(txtVarietyCheckerCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVarietyCheckerName.Text == "")
            {
                errorProvider1.SetError(txtVarietyCheckerCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (GWControl.TARE_PRE_PRINTED_SLIP == 1)
            {
                if (txtPrintslip.Text == "")
                {
                    errorProvider1.SetError(txtPrintslip, "Cannot Be Blank");
                    isvalidate = false;
                }
            }
            return isvalidate;
        }

        private static bool ManualTokenMatches(string enteredTokenNo, int? expectedTokenNo)
        {
            int manualTokenNo;
            return expectedTokenNo.HasValue
                && int.TryParse(enteredTokenNo.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out manualTokenNo)
                && manualTokenNo == expectedTokenNo.Value;
        }

        public void AllReset()
        {
            loadedManualTokenNo = null;
            CardNo = "";
            txtIndent.Text = "";
            txtVillCode.Text = "";
            txtVillName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";
            txtCategory.Text = "";
            txtCardNo.Text = "";
            txtManualTokenNo.Text = "";
            txtManualTokenNo.Enabled = false;
            txtYardLineNo.Text = "";
            txtTrollyNo.Text = "";
            txtTokenNo.Text = "";
            txtShift.Text = "";
            txtPlantID.Text = "";
            txtPlantName.Text = "";
            txtQuality.Text = "";
            dtpDate.Value = DateTime.Now;
            txtTokenNo.Text = "";
            txtTareWt.Text = "";
            txtGrossWt.Text = "";
            txtJoonaWt.Text = "";
            txtFinalWt.Text = "";
            txtDriverName.Text = "";
            txtGrossSlipNo.Text = "";
            txtMillPurNo.Text = "";
            dtpDate.Value = DateTime.Now;
            txtVarietyCheckerCode.Text = "";
            txtVarietyCheckerName.Text = "";
            txtTrolleyMake.Text = "";
            txtFactoryVehcleNo.Text = "";
            txtPurchyAmount.Text = "";
          
        }
        void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        {
            soundplaying = false;
        }
        void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        {
            soundplaying = true;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }



        public PurchaseExit()
        {
            GWControl.SetData(0);
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "");
                System.Diagnostics.Process.Start("CloseError.exe");
            }

            InitializeComponent();
        }

        #endregion

        #region  NotUsed

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

    }
}
