using CaneDevelopment.Weighments;
using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Speech;
using CaneDevelopment.Weighments.Other;

namespace CaneDevelopment.Weighment
{
    public partial class PurchaseTokenCaneWeighment : SForm
    {


        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Weighment.PreTokenData preToken = new VibrantLib.Classes.Weighment.PreTokenData();
        VibrantLib.Classes.Weighment.TGT tgt = new VibrantLib.Classes.Weighment.TGT();
        VibrantLib.Classes.Weighment.SetDate setd = new VibrantLib.Classes.Weighment.SetDate();
        VibrantLib.Classes.Payment.CashPayment.BorderRate Bo = new VibrantLib.Classes.Payment.CashPayment.BorderRate();
        VibrantLib.Classes.Grower gro = new VibrantLib.Classes.Grower();
        VibrantLib.Classes.Activity.IssuedInsert Issu = new VibrantLib.Classes.Activity.IssuedInsert();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        VibrantLib.Classes.CropCondition CropCon = new CropCondition();
        VibrantLib.Classes.Center cent = new Center();
        VibrantLib.Classes.Varity vari = new Varity();
        VibrantLib.Classes.ModeOfSupply mod = new ModeOfSupply();
        VibrantLib.Classes.Cane cane = new Cane();
        VibrantLib.Classes.ActivitySmall Acti = new ActivitySmall();
        SmartCard smCard = new SmartCard();
        public static SerialPort Port1 = new SerialPort();
        Speaker speaker = new Speaker();
        public static SerialPort port = new SerialPort("COM1", 9600, Parity.None, 8, StopBits.One);
        DigitizerType digitizer = new DigitizerType();
        #endregion

        #region Variable creation
        bool soundplaying = false;
        string s = "";
        int CountSWt = 0; string PWt = "0";
        int MinTokenWeight = 0;
        int LastWeigtReadTime = 0;
        public static int CameraMode = 0;
        public static int ModeGroup = 0;
        public static int G_STATE = 0;
        string FImagName = " ", BImagName = " "; string InsKatta = ""; string SpkKatta = "";
        int loadedPreTokenNo = 0;
        int? loadedGrowerCode;
        byte[] loadedPreTokenVersion;
        int timer1willstart = 1, Retry = 0;
        string CardNo = "";
        bool card = false;
        string groCode = ""; string Unicode = ""; string AltCen = ""; int FreePur = 0;
        int fromdb = 0;
        string istype = "";
        public static bool ReadWeightflg = false;
        #endregion

        private VlcCamera.Connection frontCamera;
        private VlcCamera.Connection backCamera;

        private void cameraStatusTimer_Tick(object sender, EventArgs e)
        {
            if (frontCamera != null)
                frontCamera.Update();
            if (backCamera != null)
                backCamera.Update();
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
            gv_dispaly.Visible = false;
            if (GWControl.FACTORY_CODE == 701 || GWControl.FACTORY_CODE == 702)
            {
                gv_dispaly.Visible = true;
                UpdateOutYardPosition();
            }
            label27.Text = "WEIGHTPORT:" + GWControl.KANTA_WEIGHTPORTNAME.ToString() + "   LPT:" + GWControl.KANTA_LPTPURCHASE.ToString();
            san_form1.start();
            panel6.Visible = true;
            // setLastToken();
            txtManualTokenNo.Enabled = true;
            if (GWControl.FACTORY_VEHCLE_NO_IMPLEMENT == 0)
            {
                txtFactoryVehcleNo.Enabled = false;
            }
            if (GWControl.BINDING_FLAG_IMPLEMENT == 0)
            {
                txtBindingFlag.Enabled = false;
            }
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
            if (GWControl.TRACTOR_MAKE_IMPLEMENT == 1)
            {
                CBTrolleyMake.Enabled = true;
                DataSet dttm = CropCon.getTractorMake();
                CBTrolleyMake.DataSource = dttm.Tables[0];
                CBTrolleyMake.DisplayMember = "TM_NAME";
                if (CBTrolleyMake.Items.Count > 0) CBTrolleyMake.SelectedIndex = 0;
            }
            else
            {
                CBTrolleyMake.Enabled = false;
            }
            if (GWControl.TOKEN_MODE_CHANGE == 1)
            {
                lblModeChange.Visible = true;
                cbModeChange.Visible = true;
                cbModeChange.Enabled = true;
            }
            else
            {
                lblModeChange.Visible = false;
                cbModeChange.Visible = false;
                cbModeChange.Enabled = false;
            }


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
                axVLCPlugin21.Visible = false;
                axVLCPlugin22.Visible = false;
                string CMode = GWControl.KANTA_CAMERA_MODE.ToString();
                int.TryParse(CMode, out CameraMode);
                if (CameraMode == 1 || CameraMode == 3)
                {
                    frontCamera = new VlcCamera.Connection(axVLCPlugin21, lblFrontCameraStatus, "FRONT",
                        GWControl.VLCFRONT, GWControl.KANTA_CameraI_User, GWControl.KANTA_CameraI_Pass, GWControl.KANTA_CameraI_IP);
                    frontCamera.Update();
                }
                if (CameraMode == 2 || CameraMode == 3)
                {
                    backCamera = new VlcCamera.Connection(axVLCPlugin22, lblBackCameraStatus, "BACK",
                        GWControl.VLCBACK, GWControl.KANTA_CameraII_User, GWControl.KANTA_CameraII_Pass, GWControl.KANTA_CameraII_IP);
                    backCamera.Update();
                }

            }
            else
            {
                MessageBox.Show("Please Set Counter No. from Setting");
                panel2.Enabled = false;
            }
            if (GWControl.KANTA_TOKWB == 1)
            {
                if (GWControl.KANTA_COUNTERNO != 0)
                {
                    Port1.PortName = GWControl.KANTA_WEIGHTPORTNAME.ToString();
                }
                else
                {
                    Mess += "\n Set Weight indicator Port";
                }
                if (Mess == "")
                {
                    try
                    {
                        if (Port1.IsOpen)
                            Port1.Close();
                        Port1.BaudRate = GWControl.KANTA_BAUDRATE;
                        //port.RtsEnable = true;
                        //port.DtrEnable = true;
                        Port1.Open();
                        Port1.DataReceived += new SerialDataReceivedEventHandler(Port1_DataReceived);
                    }
                    catch (Exception ex)
                    {

                    }
                    timer2.Start();
                }
            }
            else
            {
                panel3.Enabled = true;
                panel6.Visible = false;
            }
            speaker.OnPlayComplete += speaker_OnPlayComplete;
            speaker.OnPlayStarted += speaker_OnPlayStarted;
            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (CameraMode > 0)
            {
                if (GWControl.FACTORY_CODE == 51)
                {
                    axVLCPlugin21.Size = new Size(285, 260);
                    axVLCPlugin22.Size = new Size(285, 260);
                    axVLCPlugin21.Location = new Point(729, 22);
                    axVLCPlugin22.Location = new Point(729, 290);
                }
                Thread.Sleep(200);
                cameraStatusTimer.Start();
                cameraStatusTimer_Tick(this, EventArgs.Empty);
            }
            if (GWControl.UGC_IMPLEMENT == 1)
            {
                lblUnicode.Visible = true;
                txtUnicode.Visible = true;
                txtUnicode.TabStop = true;
                txtGrowerCode.Enabled = false;
                txtGrowerCode.TabStop = false;
                lblGrowUnicode.Visible = true;
            }
            else
            {
                lblUnicode.Visible = false;
                txtUnicode.Visible = false;
                txtUnicode.TabStop = false;
                txtUnicode.Enabled = false;
                lblGrowUnicode.Visible = false;
            }
        }


        private void btnProceed_Click(object sender, EventArgs e)
        {
            bool issued = false;
            Retry = 0;
            RetryInsert:
            string Cno = "";
            if (validate())
            {

                if (GWControl.KANTA_TOKWB == 1)
                {
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        ReadWeightflg = false;
                        LastWeigtReadTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
                        while (!ReadWeightflg)
                        {
                            Thread.Sleep(100);
                        }
                        int _diff = Convert.ToInt32(DateTime.Now.ToString("HHmmss")) - LastWeigtReadTime;
                        if (_diff > 5)
                        {
                            this.Cursor = Cursors.Default;
                            return;
                        }
                        this.Cursor = Cursors.Default;
                    }
                    catch (Exception ex)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Weight Digitizer Not Connected");
                        return;
                    }
                }
                string MG = mod.GetModGroup(txtModeOfSupp.Text.Trim());
                int.TryParse(MG, out ModeGroup);
                if (ModeGroup < 1 || ModeGroup > 8)
                {
                    MessageBox.Show("Mode Group Not Found");
                    return;
                }
                if (GWControl.TOKEN_MODE_WEBRIDGE_GROUP == 1)
                {
                    if (!Token.CheckModeforCounter(GWControl.KANTA_COUNTERNO, txtModeOfSupp.Text, txtVillCode.Text))
                    {
                        MessageBox.Show("Invalid Counter{" + GWControl.KANTA_COUNTERNO + "} For This Mode{" + txtModeOfSupp.Text + "}");
                        return;
                    }
                }
                if (!gro.CheckLockWeighment(txtVillCode.Text.ToString(), txtGrowerCode.Text.ToString()))
                {
                    MessageBox.Show("This Grower is Locked");
                    return;
                }


                if (FreePur == 1 && GWControl.FREE_PURCHY_IMPLEMENT == 1 && GWControl.FREE_PURCHY_SOC_AND_VILLAGE_SOC_CHECK == 1)
                {
                    string Query = @"SELECT ISNULL((select is_soc from vib_issued where is_no=" + txtIndent.Text + "),0)is_soc, ISNULL((select v_soc_cd from vib_Village where v_code=" + txtVillCode.Text + "),0)v_soc_cd FROM dual";
                    DataRow dr = OracleDb.get_DataRow(Query, Constr.constr);
                    int VillageSoc, PurchySoc;
                    if (dr != null)
                    {
                        int.TryParse(dr["is_soc"].ToString(), out PurchySoc);
                        int.TryParse(dr["v_soc_cd"].ToString(), out VillageSoc);
                        if (VillageSoc != PurchySoc)
                        {
                            MessageBox.Show("PURCHY SOCIETY{" + PurchySoc + "} NOT MATCH WITH VILLAGE SOCIETY {" + VillageSoc + "}");
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("PURCHY SOC CHECKING HAVE ISSUE");
                    }
                }


                #region Shift Check
                if (GWControl.SHIFT_TIMING_IMPLEMENT == 1 && istype != "BURNT")
                {
                    int VillageShiftStart, VillageShiftEnd, ModeShiftFree, GrowerShiftFree, IS_SHIFT_FREE;
                    string Query = @"select V_TIME_FR,V_TIME_TO,G_FREE_SHIFT,ISNULL((select MD_FREE_SHIFT from vib_modes where md_code=" + txtModeOfSupp.Text + "),0) as MD_FREE_SHIFT,ISNULL((select IS_SHIFT_FREE from vib_issued where is_no=" + txtIndent.Text + "),0) as IS_SHIFT_FREE from vib_grower join vib_village on v_code=g_vill where  g_vill=" + txtVillCode.Text + " and g_code=" + txtGrowerCode.Text + "";
                    DataRow dr = OracleDb.get_DataRow(Query, Constr.constr);
                    if (dr != null)
                    {
                        int.TryParse(dr["V_TIME_FR"].ToString(), out VillageShiftStart);
                        int.TryParse(dr["V_TIME_TO"].ToString(), out VillageShiftEnd);
                        int.TryParse(dr["MD_FREE_SHIFT"].ToString(), out ModeShiftFree);
                        int.TryParse(dr["G_FREE_SHIFT"].ToString(), out GrowerShiftFree);
                        int.TryParse(dr["IS_SHIFT_FREE"].ToString(), out IS_SHIFT_FREE);
                        string DSMS = "";
                        bool IsValidShift = Token.ShiftCheck(ModeShiftFree, VillageShiftStart, VillageShiftEnd, GrowerShiftFree, txtIndent.Text.Trim(), IS_SHIFT_FREE, txtVillCode.Text, txtGrowerCode.Text, out DSMS);
                        if (!IsValidShift)
                        {
                            if (DSMS.Trim().Length > 0) { MessageBox.Show(DSMS); }
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("SHIFT QUERY HAVE ISSUE");
                    }
                }
                #endregion

                #region Card               
                try
                {
                    bool IsConnected = false;
                    string cardnumber = smCard.getCardNumber(out IsConnected);
                    if (cardnumber.Length < 1)
                    {
                        if (IsConnected)
                        {
                            speaker.Speak(@"WAV\PUT TOKEN CARD FOR NEXT WEIGHMENT.wav");
                            MessageBox.Show("Put the Card on Cardreader");
                        }
                        CardNo = "";
                        return;
                    }
                    CardNo = cardnumber;
                    int _mg;
                    string mg = AssCardNo.GetCardMode(CardNo);
                    Cno = AssCardNo.GetCardNo(CardNo);
                    if (mg == null || mg == "")
                    {
                        MessageBox.Show("This Card Not Valid");
                        CardNo = "";
                        return;
                    }
                    int.TryParse(mg, out _mg);

                    if (GWControl.FACTORY_CODE == 703)
                    {
                        if (_mg != 1)
                        {
                            MessageBox.Show("This Card Not Vaild For Mode Group " + ModeGroup);
                            CardNo = "";
                            return;
                        }
                    }
                    else if (GWControl.FACTORY_CODE == 702)
                    {
                        if (!((_mg == 1 && (ModeGroup == 1 || ModeGroup == 5)) || (_mg == 2 && (ModeGroup == 2)) || (_mg == 3 && (ModeGroup == 3 || ModeGroup == 4))))
                        {
                            MessageBox.Show("This Card Not Vaild For Mode Group " + ModeGroup);
                            CardNo = "";
                            return;
                        }
                    }
                    else if (_mg != ModeGroup)
                    {
                        MessageBox.Show("This Card Not Vaild For Mode Group " + ModeGroup);
                        CardNo = "";
                        return;
                    }

                    int _CardStatus = Token.CheckCardStatus(CardNo);
                    if (_CardStatus > 0)
                    {
                        string _cardmode = "";
                        if (_CardStatus == 1)
                            _cardmode = "Token";
                        else if (_CardStatus == 2)
                            _cardmode = "Gross";
                        else if (_CardStatus == 3)
                            _cardmode = "Tare";
                        MessageBox.Show("This Card Allready On " + _cardmode);
                        CardNo = "";
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return;
                }
                //}

                #endregion

                if (GWControl.KANTA_TOKWB == 1)
                {
                    int _tempValue;
                    int.TryParse(lblwt.Text, out _tempValue);
                    if (!(_tempValue >= MinTokenWeight))
                    {
                        string sms = string.Format("WEIGHT LESS THEN LIMIT \n Token Wt:{0} Min Token Wt: {1}", s, MinTokenWeight.ToString());
                        MessageBox.Show(sms);
                        return;
                    }
                }
                if (GWControl.BURNT_INDENNO_CHECK == 1 && txtct.Text == "0")
                {
                    if (!Token.CheckBurntCane(txtIndent.Text.Trim()))
                    {
                        MessageBox.Show("THIS INDENT NOT ALLOW AS BURN CANE");
                        return;
                    }
                }


                try
                {
                    #region Image Save
                    if (Retry == 0)
                    {
                        FImagName = " "; BImagName = " ";
                        string imageTime = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                        string imageError;
                        if (CameraMode == 1 || CameraMode == 3)
                        {
                            FImagName = "WB_" + GWControl.KANTA_COUNTERNO + "_" + txtIndent.Text + "-" + imageTime + "TF.bmp";
                            if (!VlcCamera.Capture(axVLCPlugin21, FImagName, "front", out imageError))
                            {
                                MessageBox.Show("Front image not saved or copied to server: " + imageError + "\nPurchase token issuance stopped.");
                                return;
                            }
                            if (!string.IsNullOrWhiteSpace(imageError))
                                MessageBox.Show(imageError + " IMAGE NOT COPIED TO SERVER");
                        }
                        if (CameraMode == 2 || CameraMode == 3)
                        {
                            BImagName = "WB_" + GWControl.KANTA_COUNTERNO + "_" + txtIndent.Text + "-" + imageTime + "TB.bmp";
                            if (!VlcCamera.Capture(axVLCPlugin22, BImagName, "back", out imageError))
                            {
                                MessageBox.Show("Back image not saved or copied to server: " + imageError + "\nPurchase token issuance stopped.");
                                return;
                            }
                            if (!string.IsNullOrWhiteSpace(imageError))
                                MessageBox.Show(imageError + " IMAGE NOT COPIED TO SERVER");
                        }
                    }
                    #endregion                  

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
                    string TKTIME = dtpDate.Value.ToString("HHmm");


                    #region LastCheck
                    if (GWControl.BAD_CANE_LIMIT_IMPLEMENT == 1)
                    {
                        if (!Token.CheckBadCaneSupp(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim()))
                        {
                            //GWControl.SetData(11);
                            //string indentno = GWControl.ALLOW_BAD_CANE_INDENT_NUMBER.ToString();
                            //if (indentno != txtIndent.Text.Trim())
                            if (!GWControl.getTRANS_BYPASS(3, txtIndent.Text.Trim()))
                            {
                                MessageBox.Show("Bad cane Supply Limit Over");
                                return;
                            }
                        }
                    }
                    if (!Token.CheckExistIndent(txtIndent.Text.Trim(), 1))
                    {
                        MessageBox.Show("THIS INDENT ALREADY WEIGHTED ");
                        return;
                    }
                    int _FnO;
                    int.TryParse(txtFactoryVehcleNo.Text.Trim(), out _FnO);
                    if (_FnO > 0)
                    {
                        if (_FnO > GWControl.FACTORY_VEHCLE_MAX)
                        {
                            MessageBox.Show("FACTORY VEHCLE MAX LIMIT EXCEEDED");
                            return;
                        }
                        DateTime LastTareTime = Token.getLastFactoryVehcletare(txtFactoryVehcleNo.Text.Trim());
                        if (LastTareTime != new DateTime())
                        {
                            TimeSpan day = Convert.ToDateTime(Constr.getDateTime()) - LastTareTime;
                            if (day.TotalMinutes < 0)
                            {
                                MessageBox.Show("LAST TARE DATE '" + LastTareTime.ToString("dd/MM/yyyy tt") + "'");
                                return;
                            }
                            if (day.TotalMinutes < GWControl.FACTORY_VEHCLE_MIN_TIME_DIFF_TARE_TO_TOKEN)
                            {
                                MessageBox.Show("PLEASE WAIT  " + (int)(GWControl.FACTORY_VEHCLE_MIN_TIME_DIFF_TARE_TO_TOKEN - day.TotalMinutes) + " MINUTES FOR NEXT TOKEN");
                                return;
                            }
                        }
                        int Status = Token.CheckFACTORYVEHCLENOInTG(txtFactoryVehcleNo.Text.Trim());
                        if (Status > 0)
                        {
                            string mgs = "";
                            switch (Status)
                            {
                                case 1:
                                    mgs = "THIS VEHCLE IN TOKEN"; break;
                                case 2:
                                    mgs = "THIS VEHCLE IN GROSS"; break;
                            }
                            MessageBox.Show(mgs);
                            return;
                        }
                    }
                    #endregion                    

                    string Result = preToken.IssuePurchaseToken(loadedPreTokenNo, loadedPreTokenVersion, Cno,
                        Convert.ToInt32(txtCounterNo.Text), txtShift.Text, dtpDate.Value,
                        Convert.ToInt32(TKTIME), Constr.currentuser, FImagName, BImagName);
                    if (Result.Length > 0)
                    {
                        int temp;
                        if (!int.TryParse(Result, out temp))
                        {
                            MessageBox.Show("ERROR:" + Result.ToString());
                            return;
                        }
                        issued = true;
                        txtTokenNo.Text = Result;
                        Retry = 0;
                        speaker.Speak(@"WAV\token issued.wav");
                        //  setLastToken();
                        UpdateLastData();
                        if (GWControl.FACTORY_CODE == 701 || GWControl.FACTORY_CODE == 702)
                        {
                            gv_dispaly.Visible = true;
                            UpdateOutYardPosition();
                        }
                        if (GWControl.AUDIT_LOG_IMPLEMENT == 1 && GWControl.KANTA_TOKWB == 1)
                        {
                            int wkg, txtnumber, Cardmode;
                            int.TryParse(lblwt.Text, out wkg);
                            int.TryParse(txtTokenNo.Text.Trim(), out txtnumber);
                            string mg = AssCardNo.GetCardModebyCardNumber(Cno);
                            int.TryParse(mg, out Cardmode);
                            decimal Qtls = (decimal)wkg / 100;
                            GWControl.InsertAUDIT_TXN(txtnumber.ToString(), "4", Qtls.ToString(), txtCounterNo.Text.Trim(), Constr.currentuser, Cno, Cardmode.ToString());
                        }
                        MessageBox.Show("This Token Successfully Issued  Token No is " + txtTokenNo.Text + " \n And Card Number is " + Cno);
                        txtIndent.Text = "";
                        txtPreTokenNo.Text = "";
                        AllReset();
                        txtPreTokenNo.Focus();
                        if (GWControl.ALLOW_PRINT_TOKEN == 1)
                        {
                            string Query = "SELECT * FROM VIEW_TOKEN_PRINT where tk_no=" + Result;
                            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
                            if (PurchyData != null && PurchyData.Rows.Count == 0)
                            {
                                MessageBox.Show("Data Not Found");
                                return;
                            }
                            GWControl Ctrl = new GWControl();
                            Ctrl.GetPurchyData(1, PurchyData);
                        }
                        if (GWControl.KANTA_TOKWB == 1)
                        {
                            panel3.Enabled = false;
                            panel6.Visible = true;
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
                    System.Data.SqlClient.SqlException sqlException = ex as System.Data.SqlClient.SqlException;
                    if (!issued && sqlException != null && sqlException.Number == 50001)
                    {
                        loadedPreTokenNo = 0;
                        loadedPreTokenVersion = null;
                        txtIndent.Text = "";
                        AllReset();
                        txtPreTokenNo.Focus();
                    }
                    if (!issued && data.ToLower().Contains("unique") && Retry < 13)
                    {
                        Retry = Retry + 1;
                        goto RetryInsert;
                    }
                    if (issued)
                    {
                        txtPreTokenNo.Text = "";
                        AllReset();
                        txtPreTokenNo.Focus();
                    }
                    MessageBox.Show((issued ? "Token was issued, but a subsequent operation failed: " : "") + ex.ToString());
                }
            }
        }

        private void UpdateLastData()
        {
            lblLastIndentNo.Text = txtIndent.Text;
            lblLasttOKEN.Text = txtTokenNo.Text;
            lblLastVillCode.Text = txtVillCode.Text;
            lblLastVillageName.Text = txtVillName.Text;
            lblLastGrowercode.Text = txtGrowerCode.Text;
            lblLastGrowerName.Text = txtGrowerName.Text.ToString().ToUpper();
        }

        private void txtPreTokenNo_TextChanged(object sender, EventArgs e)
        {
            loadedPreTokenNo = 0;
            loadedPreTokenVersion = null;
            txtIndent.Text = "";
            AllReset();
            txtYardLineNo.Text = "";
        }

        private void txtPreTokenNo_Leave(object sender, EventArgs e)
        {
            if (txtPreTokenNo.Text.Trim().Length == 0)
                return;

            int number;
            if (!int.TryParse(txtPreTokenNo.Text.Trim(), out number) || number < 1)
            {
                MessageBox.Show("Invalid pre-token number");
                txtPreTokenNo.Focus();
                return;
            }
            if (number == loadedPreTokenNo)
                return;

            try
            {
                DataRow row = preToken.GetPreTokenForPurchase(number);
                if (row == null)
                {
                    MessageBox.Show("Pre-token not found or already used");
                    txtPreTokenNo.Focus();
                    return;
                }

                int category = Convert.ToInt32(row["PTK_CATEG"]);
                string categoryName;
                switch (category)
                {
                    case 0: categoryName = "BURNT"; break;
                    case 10: categoryName = "EARLY"; break;
                    case 20: categoryName = "GENERAL"; break;
                    case 30: categoryName = "REJECTED"; break;
                    default: throw new InvalidOperationException("Invalid pre-token cane category");
                }

                txtIndent.Text = row["PTK_INDNO"].ToString();
                txtCenterCode.Text = row["PTK_INDCN"].ToString();
                groCode = row["PTK_GROWER"].ToString();
                FreePur = Convert.ToInt32(row["ISSUED_VILL"]) == 0 || Convert.ToInt32(row["ISSUED_GROW"]) == 0 ? 1 : 0;
                txtVillCode.Text = row["PTK_VILL"].ToString();
                txtModeOfSupp.Text = row["PTK_MODE"].ToString();
                int.TryParse(mod.GetModGroup(txtModeOfSupp.Text.Trim()), out ModeGroup);
                if (ModeGroup < 1 || ModeGroup > 8)
                    throw new InvalidOperationException("Mode group not found");

                istype = category == 0 ? "BURNT" : "";
                CmbCaneCategory.Items.Clear();
                CmbCaneCategory.Items.Add(categoryName);
                CmbCaneCategory.SelectedIndex = 0;
                txtct.Text = category.ToString();
                DataTable qualities = (DataTable)CmbCaneQuality.DataSource;
                CmbCaneQuality.SelectedValue = Convert.ChangeType(row["PTK_QUALITY"], qualities.Columns["cc_code"].DataType);
                if (CmbCaneQuality.SelectedIndex < 0)
                    throw new InvalidOperationException("Pre-token cane quality not found");
                txtPlantID.Text = row["PTK_RP"].ToString();
                txtVarietyCode.Text = row["PTK_VAR"].ToString();
                txtVarietyCheckerCode.Text = row["PTK_VAR_C_CODE"].ToString().Trim();
                txtDriverName.Text = row["PTK_DRIVER"].ToString();
                txtTrollyNo.Text = row["PTK_TROLLEY"].ToString();
                txtBindingFlag.Text = row["T_TOKEN_JOONA"].ToString();
                CBTrolleyMake.DataSource = null;
                CBTrolleyMake.Items.Clear();
                CBTrolleyMake.Items.Add(row["PTK_TR_MAKE"].ToString());
                CBTrolleyMake.SelectedIndex = 0;
                txtFactoryVehcleNo.Text = row["PTK_FACT_VEH_NO"].ToString();
                txtManualTokenNo.Text = row["PTK_MANUAL_TK_NO"].ToString();
                txtYardLineNo.Text = row["PTK_YARD_LINE"].ToString();
                dtpD.Value = Convert.ToDateTime(row["PTK_INDDT"]);
                txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                DateTime current = Constr.getDateTime();
                dtpDate.Value = current;
                txtShift.Text = GWControl.GetShift(current).ToString();

                txtVillCode.Enabled = false;
                txtGrowerCode.Enabled = true;
                txtGrowerCode.TabStop = true;
                txtUnicode.Enabled = false;
                txtModeOfSupp.Enabled = false;
                cbModeChange.Enabled = false;
                CmbCaneCategory.Enabled = false;
                CmbCaneQuality.Enabled = false;
                txtPlantID.Enabled = false;
                txtVarietyCode.Enabled = false;
                txtVarietyCheckerCode.Enabled = false;
                txtDriverName.Enabled = false;
                txtTrollyNo.Enabled = false;
                txtBindingFlag.Enabled = false;
                CBTrolleyMake.Enabled = false;
                txtFactoryVehcleNo.Enabled = false;
                cbSubMode.Enabled = false;
                loadedPreTokenVersion = (byte[])row["PTK_ROW_VERSION"];
                loadedGrowerCode = Convert.ToInt32(row["PTK_GROWER"]);
                loadedPreTokenNo = number;
            }
            catch (Exception ex)
            {
                loadedPreTokenNo = 0;
                loadedPreTokenVersion = null;
                txtIndent.Text = "";
                AllReset();
                txtYardLineNo.Text = "";
                MessageBox.Show("Unable to load pre-token: " + ex.Message);
                txtPreTokenNo.Focus();
            }
        }

        #endregion

        #region Besic


        void UpdateOutYardPosition()
        {
            DataTable dtYard = Token.getOutYardStatus();
            if (dtYard != null && dtYard.Rows.Count > 0)
            {
                gv_dispaly.DataSource = dtYard;
            }
            else
            {
                gv_dispaly.DataSource = null;
            }


        }


        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            int number;
            if (!int.TryParse(txtPreTokenNo.Text.Trim(), out number) || number != loadedPreTokenNo || number < 1 || loadedPreTokenVersion == null)
            {
                errorProvider1.SetError(txtPreTokenNo, "Load a valid pre-token");
                isvalidate = false;
            }
            else if (!GrowerCodeMatches(txtGrowerCode.Text, loadedGrowerCode))
            {
                const string message = "Enter the grower code matching the temporary token.";
                errorProvider1.SetError(txtGrowerCode, message);
                txtGrowerCode.Focus();
                return false;
            }
            if (txtCenterCode.Text == "")
            {
                errorProvider1.SetError(txtCenterCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtCenterName.Text == "")
            {
                errorProvider1.SetError(txtCenterName, "Cannot Be Blank");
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
            if (istype != "BURNT")
            {
                if (CmbCaneCategory.Text == "")
                {
                    errorProvider1.SetError(CmbCaneCategory, "Cannot Be Blank");
                    isvalidate = false;
                }
                if (CmbCaneQuality.Text == "")
                {
                    errorProvider1.SetError(CmbCaneQuality, "Cannot Be Blank");
                    isvalidate = false;

                }
                if (txtPlantID.Text == "")
                {
                    errorProvider1.SetError(txtPlantID, "Cannot Be Blank");
                    isvalidate = false;
                }
                if (txtPlantName.Text == "")
                {
                    errorProvider1.SetError(txtPlantID, "Cannot Be Blank");
                    isvalidate = false;
                }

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

            if (string.IsNullOrWhiteSpace(txtVarietyCheckerCode.Text))
            {
                errorProvider1.SetError(txtVarietyCheckerCode, "Variety checker cannot be blank");
                isvalidate = false;
            }
            else if (GWControl.VARIETY_CHECKER_IMPLEMENT == 1 && string.IsNullOrWhiteSpace(txtVarietyCheckerName.Text))
            {
                errorProvider1.SetError(txtVarietyCheckerCode, "Cannot Be Blank");
                isvalidate = false;
            }

            return isvalidate;
        }

        private static bool GrowerCodeMatches(string enteredCode, int? expectedCode)
        {
            int code;
            return expectedCode.HasValue && enteredCode != null
                && int.TryParse(enteredCode.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out code)
                && code == expectedCode.Value;
        }

        private void txtBindingFlag_Leave(object sender, EventArgs e)
        {
            if (txtBindingFlag.Text.Trim() == "")
            {
                txtBindingFlag.Text = "0";
            }
            else if (txtBindingFlag.Text.Trim() != "0" && txtBindingFlag.Text.Trim() != "1")
            {
                MessageBox.Show("Value Should be 1 or 0");
                txtBindingFlag.Text = "0";
                txtBindingFlag.Focus();
            }
        }
        public void AllReset()
        {
            loadedPreTokenNo = 0;
            loadedPreTokenVersion = null;
            loadedGrowerCode = null;
            txtVillCode.Text = "";
            txtUnicode.Text = "";
            lblGrowUnicode.Text = "";
            txtGrowerCode.Text = "";
            txtModeOfSupp.Text = "";
            CmbCaneCategory.Text = "";
            CmbCaneQuality.SelectedIndex = 3;
            txtVarietyCode.Text = "";
            txtDriverName.Text = "";
            txtManualTokenNo.Text = "";
            txtTokenNo.Text = "";
            txtYardLineNo.Text = "";
            txtTrollyNo.Text = "";
            CardNo = "";
            AltCen = "";
            groCode = "";
            txtPlantID.Text = "";
            txtIndent.TabStop = true;
            txtCenterCode.Text = "";
            txtDriverName.Text = "";
            txtBindingFlag.Text = "0";
            //txtVarietyCheckerCode.Text = "";
            //txtVarietyCheckerName.Text = "";
            txtManualTokenNo.Text = "";
            if (CBTrolleyMake.Items.Count > 0)
            {
                CBTrolleyMake.SelectedIndex = 0;
            }
            txtFactoryVehcleNo.Text = "";
            CmbCaneCategory.Items.Clear();
            cbSubMode.DataSource = null;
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
            txtVillName.Text = new Village().get_village_Name(txtVillCode.Text.Trim());
            txtUnicode.Text = "";
            txtGrowerCode.Text = "";
        }
        private void txtGrowerCode_TextChanged(object sender, EventArgs e)
        {
            if (txtVillName.Text.Length > 0 && GrowerCodeMatches(txtGrowerCode.Text, loadedGrowerCode))
            {
                errorProvider1.SetError(txtGrowerCode, "");
                txtGrowerName.Text = new Grower().get_Grower_name(groCode, txtVillCode.Text.Trim());
                txtSoHo.Text = new Grower().get_Grower_Fname(groCode, txtVillCode.Text.Trim());
            }
            else
            {
                txtGrowerName.Text = "";
                txtSoHo.Text = "";
                if (loadedGrowerCode.HasValue && txtGrowerCode.Text.Trim().Length > 0)
                    errorProvider1.SetError(txtGrowerCode, "Enter the grower code matching the temporary token.");
                else
                    errorProvider1.SetError(txtGrowerCode, "");
            }
        }
        private void txtModeOfSupp_TextChanged(object sender, EventArgs e)
        {
            txtSuppName.Text = mod.GetModName(txtModeOfSupp.Text.Trim());
            cbSubMode.DataSource = null;
            if (txtSuppName.Text.Length > 0)
            {
                MinTokenWeight = Convert.ToInt32(mod.getTokenFlg(txtModeOfSupp.Text.Trim()));
                txtManualTokenNo.Text = "";
            }
        }
        private void txtVarietyCode_TextChanged(object sender, EventArgs e)
        {
            if (txtct.Text.Length > 0)
            {
                string Cate = txtct.Text.Substring(0, 1);
                txtVarietyName.Text = vari.GetVarityName(txtVarietyCode.Text.Trim(), Cate);
            }
        }
        private void txtCenterCode_TextChanged(object sender, EventArgs e)
        {
            txtCenterName.Text = cent.get_CentreName(txtCenterCode.Text.Trim());
        }
        private void txtGrowerCode_Leave(object sender, EventArgs e)
        {
            if (loadedGrowerCode.HasValue && !GrowerCodeMatches(txtGrowerCode.Text, loadedGrowerCode))
                errorProvider1.SetError(txtGrowerCode, "Enter the grower code matching the temporary token.");
            else
                errorProvider1.SetError(txtGrowerCode, "");
        }
        private void txtVarietyCode_Leave(object sender, EventArgs e)
        {
            if (txtVarietyName.Text.Trim() == "" && txtVarietyCode.Text.Trim() != "")
            {
                MessageBox.Show("Variety Not Valid");
                txtVarietyCode.Text = "";
                txtVarietyCode.Focus();
            }
        }
        private void PurchaseTokenCaneWeighment_Activated(object sender, EventArgs e)
        {
            panel2.Visible = true;
        }
        private void txtGrowerCode_Enter(object sender, EventArgs e)
        {
            if (txtIndent.Text.Trim() == "")
            {
                txtPreTokenNo.Focus();
            }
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
            if (txtPlantID.Text.Trim() == "")
            {
                txtPlantID.Focus();
            }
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
            if (e.KeyCode == Keys.F1 && txtct.Text.Length > 0)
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
            if (txtct.Text.Length > 0)
            {
                string Cate = txtct.Text.Substring(0, 1);
                string Query = "select cast(code as VARCHAR(10))vr_code,cast(name as VARCHAR(100))vr_name from GlobalVariety where SucroseType = '" + Cate + "' order by cast(code as int)";
                if (Cate == "0")
                {
                    Query = "select cast(code as VARCHAR(10))vr_code,cast(name as VARCHAR(100))vr_name from GlobalVariety order by cast(code as int)";
                }
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table(Query, Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtVarietyCode, 1);
                hvr.ShowDialog();
            }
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
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select g_code code,g_name name,g_father father from vib_grower where g_vill='" + txtVillCode.Text + "' order by g_code", Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtGrowerCode, 1);
                hvr.ShowDialog();
            }
        }
        void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        {
            soundplaying = false;
        }
        void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        {
            soundplaying = true;
        }
        public PurchaseTokenCaneWeighment()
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
        private void timerwork()
        {
            string TempS = "";
            #region timer code
            if (!soundplaying)
            {
                try
                {
                    timer2.Stop();
                    int _diff = Convert.ToInt32(DateTime.Now.ToString("HHmmss")) - LastWeigtReadTime;
                    if (_diff > 30)
                    {
                        s = "";
                    }
                    if (s != null && s != "")
                    {
                        double TDouble = 0;
                        if (!Double.TryParse(s, out TDouble))
                        {
                            return;
                        }
                        else
                        {
                            TempS = s;
                        }
                        if (TempS == "0" && Convert.ToInt32(PWt) > 0)
                        {
                            CountSWt = 0;
                        }
                        if (PWt == TempS || Convert.ToInt32(PWt) + 5 >= Convert.ToInt32(TempS) || Convert.ToInt32(PWt) - 5 >= Convert.ToInt32(TempS))
                        {
                            CountSWt++;
                            CountSWt = CountSWt > 500 ? 500 : CountSWt;
                        }
                        else
                        {
                            CountSWt = 0;
                        }
                        PWt = TempS;
                        lblGrossWT.Text = s;
                        lblwt.Text = s;
                        if (CountSWt > 30 && s != "0")
                        {
                            if (GWControl.DISPLAY_TOKEN_WEIGHT == 1)
                            {
                                lblGrossWT.Text = s;
                                lblGrossWT.ForeColor = Color.Green;
                                lblGrossWT.Font = new Font("Calibri", 24, FontStyle.Bold);
                            }
                            else
                            {
                                lblGrossWT.Text = "INDICATOR CONNECTED";
                                lblGrossWT.ForeColor = Color.Green;
                                lblGrossWT.Font = new Font("Calibri", 12, FontStyle.Bold);
                            }
                        }
                        else
                        {
                            if (GWControl.DISPLAY_TOKEN_WEIGHT == 1)
                            {
                                lblGrossWT.ForeColor = Color.Red;
                                lblGrossWT.Font = new Font("Calibri", 24, FontStyle.Bold);
                            }
                            else
                            {
                                lblGrossWT.Text = "INDICATOR CONNECTED";
                                lblGrossWT.ForeColor = Color.Green;
                                lblGrossWT.Font = new Font("Calibri", 12, FontStyle.Bold);
                            }

                        }
                        if (CountSWt > 20 && Convert.ToInt32(s) == 0)
                        {
                            panel3.Enabled = true;
                            panel6.Visible = false;
                            card = true;
                            if (txtIndent.Text.Trim().Length == 0 && CountSWt < 25)
                            {
                                txtPreTokenNo.Focus();
                            }
                        }
                    }
                    else
                    {
                        if (GWControl.DISPLAY_TOKEN_WEIGHT == 1)
                        {
                            lblGrossWT.Text = "";
                        }
                        else
                        {
                            lblGrossWT.Text = "INDICATOR NOT CONNECTED";
                            lblGrossWT.ForeColor = Color.Red;
                            lblGrossWT.Font = new Font("Calibri", 12, FontStyle.Bold);
                        }

                    }
                }
                catch (Exception ex)
                {

                }
                finally
                {
                    if (timer1willstart == 1)
                        timer2.Start();
                }
            }
            #endregion
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (s != null && s != "")
            {
                timerwork();
            }
            else
            {
                lblGrossWT.Text = "INDICATOR NOT CONNECTED";
                lblGrossWT.ForeColor = Color.Red;
                lblGrossWT.Font = new Font("Calibri", 12, FontStyle.Bold);
            }
        }
        private void PurchaseTokenCaneWeighment_FormClosing(object sender, FormClosingEventArgs e)
        {
            cameraStatusTimer.Stop();
            txtIndent.Text = "";
            txtManualTokenNo.Text = "";

            if (timer1.Enabled)
            {
                timer1.Stop();
            }
            if (timer2.Enabled)
            {
                timer2.Stop();
            }
            Port1.Close();
            try
            {
                if (frontCamera != null && frontCamera.HasPlaylistItem)
                    axVLCPlugin21.playlist.stop();
                if (backCamera != null && backCamera.HasPlaylistItem)
                    axVLCPlugin22.playlist.stop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to stop VLC cameras: " + ex.Message);
            }

        }
        private void PurchaseTokenCaneWeighment_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Stop();
            }
            if (timer2.Enabled)
            {
                timer2.Stop();
            }
            Port1.Close();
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
            //speaker.Speak(@"WAV\token issued.wav");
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
        private void PrintTokenNo()
        {
            DataSet Dset = null;
            try
            {

                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = Token.GetPrintToken(txtTokenNo.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    //string gCode = dt.Rows[0]["T_VillCode"].ToString().Trim() + "/" + dt.Rows[0]["T_GrowerCode"].ToString().Trim();
                    //TextWriter port = new StreamWriter("LPT1");

                    //port.Write("                          RANA SUGARS LTD.. KARIMGANJ                          ");
                    //port.Write("                      *  C  A  N  E  -  T  O  K  E  N  *                       ");
                    //port.Write("                                                                               ");
                    //port.Write("===============================================================================");
                    //port.Write("  Token Number     : " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(20) + "  Time         : " + DateTime.Now.ToShortTimeString() + "");
                    //port.Write("  Date             : " + DateTime.Now.ToString("dd/MM/yyyy").PadRight(20) + "  Year         : 2017-2018");
                    //port.Write("  Society Location : " + dt.Rows[0]["so_name"].ToString().Trim().PadRight(20) + "  Cane Variety : " + dt.Rows[0]["T_CaneCategory"].ToString().Trim() + "");
                    //port.Write("  Supply Ticket No.: " + dt.Rows[0]["T_IndentNo"].ToString().Trim().PadRight(20) + "");
                    //port.Write("  Grower  Code     : " + gCode.Trim().PadRight(20) + "  Supply Mode  : " + dt.Rows[0]["md_name"].ToString().Trim() + " ");
                    //port.Write("  Grower  Name     : " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(20) + "  Operator     : " + dt.Rows[0]["u_name"].ToString().Trim() + "");
                    //port.Write("  Father  Name     : " + dt.Rows[0]["g_father"].ToString().Trim().PadRight(20) + "  Hologram No. : " + dt.Rows[0]["T_HologramNo"].ToString().Trim() + "");
                    //port.Write("  Village  Name    : " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(20) + "");
                    //port.Write("  Billa  Number    : " + dt.Rows[0]["T_BillaNo"].ToString().Trim().PadRight(20) + "  Signature    :");
                    //port.Write("                                                                               ");
                    //port.Write("===============================================================================");
                    //port.Close();
                    //FileStream fs2 = new FileStream("PrintToken.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);


                    //StreamWriter sr2;
                    string gCode = dt.Rows[0]["T_VillCode"].ToString().Trim() + "/" + dt.Rows[0]["T_GrowerCode"].ToString().Trim();
                    //sr2 = new StreamWriter(fs2);
                    //sr2.WriteLine("                          RANA SUGARS LTD.. KARIMGANJ                          ");
                    //sr2.WriteLine("                      *  C  A  N  E  -  T  O  K  E  N  *                       ");
                    //sr2.WriteLine("                                                                               ");
                    //sr2.WriteLine("===============================================================================");
                    //sr2.WriteLine("  Token Number     : " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(20) + "  Time         : " + DateTime.Now.ToShortTimeString() + "");
                    //sr2.WriteLine("  Date             : " + DateTime.Now.ToString("dd/MM/yyyy").PadRight(20) + "  Year         : 2017-2018");
                    //sr2.WriteLine("  Society Location : " + dt.Rows[0]["so_name"].ToString().Trim().PadRight(20) + "  Cane Variety : " + dt.Rows[0]["T_CaneCategory"].ToString().Trim() + "");
                    //sr2.WriteLine("  Supply Ticket No.: " + dt.Rows[0]["T_IndentNo"].ToString().Trim().PadRight(20) + "");
                    //sr2.WriteLine("  Grower  Code     : " + gCode.Trim().PadRight(20) + "  Supply Mode  : " + dt.Rows[0]["md_name"].ToString().Trim() + " ");
                    //sr2.WriteLine("  Grower  Name     : " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(20) + "  Operator     : " + dt.Rows[0]["u_name"].ToString().Trim() + "");
                    //sr2.WriteLine("  Father  Name     : " + dt.Rows[0]["g_father"].ToString().Trim().PadRight(20) + "  Hologram No. : " + dt.Rows[0]["T_HologramNo"].ToString().Trim() + "");
                    //sr2.WriteLine("  Village  Name    : " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(20) + "");
                    //sr2.WriteLine("  Billa  Number    : " + dt.Rows[0]["T_BillaNo"].ToString().Trim().PadRight(20) + "  Signature    :");
                    //sr2.WriteLine("                                                                               ");
                    //sr2.WriteLine("===============================================================================");
                    //sr2.Close();
                    //fs2.Close();
                    //Cursor.Current = Cursors.Default;
                    //PrintToPrint();
                    //Weighments.FrmPrint frmprint = new Weighments.FrmPrint();
                    //Weighments.CrpeToken crReport = new Weighments.CrpeToken();
                    //frmprint.crystalReportViewer1.ReportSource = crReport;
                    //frmprint.crystalReportViewer1.RefreshReport();
                    //frmprint.ShowDialog();
                    //Cursor.Current = Cursors.Default;


                    StringBuilder sbuilder = new StringBuilder();

                    string Header = Token.getUnitName();
                    sbuilder.Append("                       " + Header.PadRight(34) + "                      ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                      *  C  A  N  E  -  T  O  K  E  N  *                       ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("===============================================================================");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("  Token Number     : " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(20) + "  Time         : " + DateTime.Now.ToShortTimeString() + "");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("  Date             : " + DateTime.Now.ToString("dd/MM/yyyy").PadRight(20) + "  Year         : 2017-2018");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("  Society Location : " + dt.Rows[0]["so_name"].ToString().Trim().PadRight(20) + "  Cane Variety : " + dt.Rows[0]["Name"].ToString().Trim() + "");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("  Supply Ticket No.: " + dt.Rows[0]["T_IndentNo"].ToString().Trim().PadRight(20) + "");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("  Grower  Code     : " + gCode.Trim().PadRight(20) + "  Supply Mode  : " + dt.Rows[0]["md_name"].ToString().Trim() + " ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("  Grower  Name     : " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(20) + "  Operator     : " + dt.Rows[0]["u_name"].ToString().Trim() + "");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("  Father  Name     : " + dt.Rows[0]["g_father"].ToString().Trim().PadRight(20) + "  Hologram No. : " + dt.Rows[0]["T_HologramNo"].ToString().Trim() + "");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("  Village  Name    : " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(20) + "");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("  Billa  Number    : " + dt.Rows[0]["T_BillaNo"].ToString().Trim().PadRight(20) + "  Signature    :");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("===============================================================================");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    sbuilder.Append("                                                                               ");
                    sbuilder.Append(VibrantLib.print.Printtolpt.crlf);
                    VibrantLib.print.Printtolpt.Print(sbuilder.ToString());
                    Cursor.Current = Cursors.Default;
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (Dset != null) Dset = null;
                Cursor.Current = Cursors.Default;
            }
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
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(cl_code as VARCHAR(10))Code,cast(cl_name as VARCHAR(100))CName from VIB_CLERK order by cl_code", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtVarietyCheckerCode, 1);
            hvr.ShowDialog();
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
        private void CmbCaneCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtVarietyCode.Text = "";
            if (CmbCaneCategory.SelectedItem == null)
                return;
            string Data = CmbCaneCategory.SelectedItem.ToString();
            if (Data.Length > 0)
            {
                txtct.Text = cane.GetCaneTypeCode(Data);
                txtManualTokenNo.Text = "";
            }
        }
        private void txtFactoryVehcleNo_Leave(object sender, EventArgs e)
        {
            if (txtFactoryVehcleNo.Text.Trim().Length > 0 && GWControl.FACTORY_VEHCLE_NO_IMPLEMENT == 1)
            {
                int _FnO;
                int.TryParse(txtFactoryVehcleNo.Text.Trim(), out _FnO);
                if (_FnO > GWControl.FACTORY_VEHCLE_MAX)
                {
                    MessageBox.Show("FACTORY VEHCLE MAX LIMIT EXCEEDED");
                    txtFactoryVehcleNo.Text = "";
                    txtFactoryVehcleNo.Focus();
                    return;
                }
                DateTime LastTareTime = Token.getLastFactoryVehcletare(txtFactoryVehcleNo.Text.Trim());
                if (LastTareTime != new DateTime())
                {
                    TimeSpan day = Convert.ToDateTime(Constr.getDateTime()) - LastTareTime;
                    if (day.TotalMinutes < 0)
                    {
                        MessageBox.Show("LAST TARE DATE '" + LastTareTime.ToString("dd/MM/yyyy tt") + "'");
                        txtFactoryVehcleNo.Text = "";
                        txtFactoryVehcleNo.Focus();
                        return;
                    }
                    if (day.TotalMinutes < GWControl.FACTORY_VEHCLE_MIN_TIME_DIFF_TARE_TO_TOKEN)
                    {
                        MessageBox.Show("PLEASE WAIT  " + (int)(GWControl.FACTORY_VEHCLE_MIN_TIME_DIFF_TARE_TO_TOKEN - day.TotalMinutes) + " MINUTES FOR NEXT TOKEN");
                        txtFactoryVehcleNo.Text = "";
                        txtFactoryVehcleNo.Focus();
                        return;
                    }
                }
                int Status = Token.CheckFACTORYVEHCLENOInTG(txtFactoryVehcleNo.Text.Trim());
                if (Status > 0)
                {
                    string mgs = "";
                    switch (Status)
                    {
                        case 1:
                            mgs = "THIS VEHCLE IN TOKEN"; break;
                        case 2:
                            mgs = "THIS VEHCLE IN GROSS"; break;
                    }
                    MessageBox.Show(mgs);
                    txtFactoryVehcleNo.Text = "";
                    txtFactoryVehcleNo.Focus();
                    return;
                }
                else
                {
                    btnProceed.Focus();
                }
            }
            else
            {
                btnProceed.Focus();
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
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select cast(cane_type_cd as VARCHAR(10))ct_code,cast(cane_type_name as VARCHAR(100))ct_name  from cane_type ", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtPlantID, 1);
            hvr.ShowDialog();
        }


        private void CmbCaneQuality_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (GWControl.BAD_CANE_LIMIT_IMPLEMENT == 1 && txtVillCode.Text.Trim().Length > 0 && txtGrowerCode.Text.Trim().Length > 0 && txtGrowerName.Text.Trim().Length > 0 && CmbCaneQuality.Text.ToString().ToLower() == "bad")
            //{
            //    if (!Token.CheckBadCaneSupp(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim()))
            //    {
            //        string indentno = GWControl.SetData(11).ToString();
            //        if (indentno != txtIndent.Text.Trim())
            //        {
            //            MessageBox.Show("Bad cane Supply Limit Over");
            //            AllReset();
            //            txtIndent.Text = "";
            //            txtIndent.Focus();
            //            return;
            //        }
            //    }
            //}
        }

        private void cbModeChange_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbModeChange.SelectedIndex >= 0)
            {
                txtModeOfSupp.Text = cbModeChange.SelectedValue.ToString();
            }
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
            if (FreePur == 1)
            {
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select V_code,V_name from VIB_Village order by v_code", Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtVillCode, 1);
                hvr.ShowDialog();
            }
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
            if (FreePur == 1)
            {
                DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select MD_code,MD_name from VIB_MODES order by MD_code", Constr.constr);
                helpdialog hvr = new helpdialog(dt, txtModeOfSupp, 1);
                hvr.ShowDialog();
            }
        }

        private void txtTrollyNo_Enter(object sender, EventArgs e)
        {
            if (txtVarietyCode.Text.Trim() == "")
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

        private void button1_Click(object sender, EventArgs e)
        {
            IssuedQuery isQ = new IssuedQuery();
            isQ.ShowDialog();
        }

        private void txtUnicode_TextChanged(object sender, EventArgs e)
        {
            txtGrowerCode.Text = "";
        }

        private void txtUnicode_Leave(object sender, EventArgs e)
        {
            #region Old
            //if (txtVillName.Text.Trim().Length > 0 && txtUnicode.Text.Trim().Length > 0)
            //{
            //    if (txtUnicode.Text.Trim().Length < 5)
            //    {
            //        MessageBox.Show("PLEASE ENTER MINIMUM LAST 5 DIGIT OF UGC");
            //        txtUnicode.Text = "";
            //        txtUnicode.Focus();
            //        return;
            //    }
            //    if (FreePur == 0)
            //    {
            //        if (txtUnicode.Text.Trim().Length > Unicode.Trim().Length)
            //        {
            //            MessageBox.Show(" ENTRE UGC LENGTH SHOULD BE LESS THAN GROWER UGC LENGTH" + txtUnicode.Text.Trim().Length + "/" + Unicode.Trim().Length);
            //            txtUnicode.Text = "";
            //            txtUnicode.Focus();
            //            return;
            //        }
            //        string _Temp = Unicode.Trim().Substring(Unicode.Trim().Length - txtUnicode.Text.Trim().Length);
            //        if (_Temp == txtUnicode.Text.Trim())
            //        {
            //            txtGrowerCode.Text = groCode;
            //            txtGrowerCode_Leave(txtGrowerCode, new EventArgs());
            //        }
            //        else
            //        {
            //            MessageBox.Show("UGC NOT MATCH");
            //            txtUnicode.Text = "";
            //            txtUnicode.Focus();
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        //get_Grower_CodeByUnicode
            //        string _temp = gro.get_Grower_CodeByUnicode(txtUnicode.Text.Trim(), txtVillCode.Text);
            //        if (_temp.Trim().Length <= 0)
            //        {
            //            MessageBox.Show("UGC NOT FOUND");
            //            txtUnicode.Text = "";
            //            txtUnicode.Focus();
            //            return;
            //        }
            //        txtGrowerCode.Text = _temp;
            //        txtGrowerCode_Leave(txtGrowerCode, new EventArgs());
            //    }

            //}
            #endregion

            if (txtVillName.Text.Trim().Length > 0 && txtUnicode.Text.Trim().Length > 0)
            {
                if (FreePur == 0)
                {
                    if (txtUnicode.Text.Trim().Length < 5)
                    {
                        //Check Only Grower
                        string DSMS;
                        if (gro.CheckGrower_ByCode(txtUnicode.Text, groCode, out DSMS, false))
                        {
                            txtGrowerCode.Text = groCode;
                            txtGrowerCode_Leave(txtGrowerCode, new EventArgs());
                        }
                        else
                        {
                            MessageBox.Show(DSMS);
                            txtUnicode.Text = "";
                            txtUnicode.Focus();
                        }
                    }
                    else
                    {
                        if (!gro.CheckUnicode(txtUnicode.Text, Unicode))
                        {
                            string DSMS;
                            if (gro.CheckGrower_ByCode(txtUnicode.Text, groCode, out DSMS, true))
                            {
                                txtGrowerCode.Text = groCode;
                                txtGrowerCode_Leave(txtGrowerCode, new EventArgs());
                            }
                            else
                            {
                                MessageBox.Show(DSMS);
                                txtUnicode.Text = "";
                                txtUnicode.Focus();
                            }
                        }
                        else
                        {
                            txtGrowerCode.Text = groCode;
                            txtGrowerCode_Leave(txtGrowerCode, new EventArgs());
                        }
                    }
                }
                else
                {
                    //get_Grower_CodeByUnicode
                    string _temp = gro.getGrowerForFree(txtUnicode.Text, txtVillCode.Text);
                    if (_temp.Trim().Length <= 0)
                    {
                        MessageBox.Show("UGC NOT FOUND");
                        txtUnicode.Text = "";
                        txtUnicode.Focus();
                        return;
                    }
                    txtGrowerCode.Text = _temp;
                    txtGrowerCode_Leave(txtGrowerCode, new EventArgs());
                }
            }


        }

        private void txtUnicode_Enter(object sender, EventArgs e)
        {
            if (txtIndent.Text.Trim() == "")
            {
                txtPreTokenNo.Focus();
            }
        }

        private void txtVarietySlip_Leave(object sender, EventArgs e)
        {
            if (txtVarietySlip.Text.Trim().Length > 0 && GWControl.VARIETY_SLIP_IMPLEMENT != 0)
            {
                int Status = Token.CheckVarietySlipinTGT(txtVarietySlip.Text.Trim());
                if (Status > 0)
                {
                    string mgs = "";
                    switch (Status)
                    {
                        case 1:
                            mgs = "Variety Slip NO IN TOKEN"; break;
                        case 2:
                            mgs = "Variety Slip NO IN GROSS"; break;
                        case 3:
                            mgs = "Variety Slip NO IN TARE"; break;
                    }
                    MessageBox.Show(mgs);
                    txtVarietySlip.Text = "";
                    txtVarietySlip.Focus();
                    return;
                }
            }
        }

        private void Port1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {

            try
            {
                LastWeigtReadTime = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
                digitizer.getWeight(Port1, GWControl.KANTA_DIGITIZERTYPE, out s);
                ReadWeightflg = true;
            }
            catch (Exception ex)
            {
                ReadWeightflg = false;
                System.IO.File.AppendAllText("ErrorLog.txt", ex.Message + Environment.NewLine);
            }
        }
        void setLastToken()
        {
            DataRow dr = Token.getLastToken();
            if (dr != null)
            {
                lblLastCart.Text = dr["cart"].ToString();
                lblLastTrolley.Text = dr["trolley"].ToString();
                lblLastTactorCart.Text = dr["tactorcart"].ToString();
            }
        }
        #endregion

    }
}
