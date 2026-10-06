using NFCcardreader;
using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighment
{
    public partial class OtherExit : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        OtherWmntQuery other = new OtherWmntQuery();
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
        int KACHA_NO_UPDATE = 0;
        int Retry = 0;
        string CardNo = "";
        string istype = "";
        public static int Kg50 = 0;
        public static int Kg100 = 0;
        DateTime dtPurchasedt = new DateTime();
        #endregion

        #region Camera Code     
        public void PlayCam()
        {
            cmd = new VibrantLib.Server.Command();

            if (GWControl.KANTA_COUNTERNO != 0)
            {
                string CMode = GWControl.KANTA_CAMERA_MODE.ToString();
                int.TryParse(CMode, out CameraMode);
                axVLCPlugin21.Visible = false;
                axVLCPlugin22.Visible = false;
                if (CameraMode == 0)
                {
                    return;
                }
                if (CameraMode == 1 || CameraMode == 3)
                {
                    string userid = GWControl.KANTA_CameraI_User.ToString();
                    string password = GWControl.KANTA_CameraI_Pass.ToString();
                    string ip = GWControl.KANTA_CameraI_IP.ToString();
                    password = HttpUtility.UrlEncode(password);
                    userid = HttpUtility.UrlEncode(userid);
                    string url = string.Format(GWControl.VLCFRONT, userid, password, ip);
                    var uri = new Uri(url);
                    axVLCPlugin21.Visible = true;
                    var convertedURI = uri.AbsoluteUri;
                    axVLCPlugin21.playlist.add(convertedURI);
                    axVLCPlugin21.playlist.play();
                }
                if (CameraMode == 2 || CameraMode == 3)
                {
                    string userid2 = GWControl.KANTA_CameraII_User.ToString();
                    string password2 = GWControl.KANTA_CameraII_Pass.ToString();
                    string ip2 = GWControl.KANTA_CameraII_IP.ToString();
                    password2 = HttpUtility.UrlEncode(password2);
                    userid2 = HttpUtility.UrlEncode(userid2);
                    string url2 = string.Format(GWControl.VLCBACK, userid2, password2, ip2);
                    var uri2 = new Uri(url2);
                    axVLCPlugin22.Visible = true;
                    var convertedURI2 = uri2.AbsoluteUri;
                    axVLCPlugin22.playlist.add(convertedURI2);
                    axVLCPlugin22.playlist.play();
                }
            }
        }
        void streamPlayerControl1_StreamStarted()
        {

            panel2.Visible = true;
            axVLCPlugin21.Visible = true;

        }
        private void streamPlayerControl1_StreamFailed()
        {
            if (CameraMode == 0)
            {
                return;
            }
            if (CameraMode == 1 || CameraMode == 3)
            {
                axVLCPlugin21.Visible = false;
                panel2.Visible = false;
                MessageBox.Show("Please Check Camera");
            }

        }
        void streamPlayerControl2_StreamStarted()
        {
            panel2.Visible = true;
            axVLCPlugin22.Visible = true;
        }
        private void streamPlayerControl2_StreamFailed()
        {
            if (CameraMode == 0)
            {
                return;
            }
            if (CameraMode == 2 || CameraMode == 3)
            {
                axVLCPlugin22.Visible = false;
                panel2.Visible = false;
                MessageBox.Show("Please Check Camera");
            }
        }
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
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "ok");
            }
            lblPort.Text = "LPT:" + GWControl.KANTA_LPTCENTRE.ToString();
            san_form1.start();
            if (GWControl.KANTA_COUNTERNO != 0)
            {
                //txtCounterNo.Text = GWControl.KANTA_COUNTERNO.ToString();
                //if (GWControl.KANTA_PEXITCOUNTER != 1)
                //{
                //    MessageBox.Show("Transaction Not Allowed ");
                //    this.BeginInvoke(new MethodInvoker(Close));
                //    return;
                //}
                //PlayCam();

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
            if (CameraMode > 0)
            {
                //Thread.Sleep(200);
                //if (CameraMode == 1 || CameraMode == 3)
                //{
                //    if (axVLCPlugin21.playlist.isPlaying)
                //        streamPlayerControl1_StreamStarted();
                //    else
                //        streamPlayerControl1_StreamFailed();
                //}
                //if (CameraMode == 2 || CameraMode == 3)
                //{
                //    if (axVLCPlugin22.playlist.isPlaying)
                //        streamPlayerControl2_StreamStarted();
                //    else
                //        streamPlayerControl2_StreamFailed();
                //}
            }
            panel2.Visible = true;
            axVLCPlugin21.Visible = false;
            axVLCPlugin22.Visible = false;
        }

        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            #region Card               
            try
            {
                errorProvider1.Clear();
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
                    if (_CardStatus == 7)
                        _cardmode = "Token";                    
                    else if (_CardStatus == 8)
                    {
                        string tokenNo = OracleDb.get_String("Select Oth_No from VIB_OTHER_CANE WHERE oth_card_no='" + Cno + "' and OTH_EXIT_FLAG=0 order by Oth_No desc", Constr.constr);
                        if (tokenNo.Trim().Length == 0)
                        {
                            MessageBox.Show("DATA NOT FOUND FOR THIS CARD " + Cno);
                            return;
                        }
                        DataSet Ds = other.TokenData_ForExit(tokenNo);
                        if (Ds.Tables[0].Rows.Count > 0)
                        {
                            txtTruck.Text = Ds.Tables[0].Rows[0]["Oth_truck"].ToString();
                            txtTokenNo.Text = Ds.Tables[0].Rows[0]["Oth_No"].ToString();
                            string Tdate = Ds.Tables[0].Rows[0]["oth_Token_Date"].ToString();
                            txtTokenDT.Text = Tdate.ToString();
                            txtTokenTime.Text = Ds.Tables[0].Rows[0]["Oth_Token_Time"].ToString();
                            txtGrossWt.Text = Ds.Tables[0].Rows[0]["Oth_Gross"].ToString();
                            txtGrossTime.Text = Ds.Tables[0].Rows[0]["Oth_Gross_Time"].ToString();
                            string GDtate = Ds.Tables[0].Rows[0]["Oth_Gross_date"].ToString();
                            txtGrossDT.Text = GDtate.ToString();
                            txtTareWt.Text = Ds.Tables[0].Rows[0]["Oth_tare"].ToString();
                            txtTareTime.Text = Ds.Tables[0].Rows[0]["oth_tare_Time"].ToString();
                            string TareDt = Ds.Tables[0].Rows[0]["oth_Tare_date"].ToString();
                            txtTareDT.Text = TareDt.ToString();
                            txtItemCode.Text = Ds.Tables[0].Rows[0]["oth_item"].ToString();
                            txtNarration.Text = Ds.Tables[0].Rows[0]["oth_narration"].ToString();
                            txtDriverName.Text = Ds.Tables[0].Rows[0]["Oth_Driver"].ToString();
                            txtAddress.Text = Ds.Tables[0].Rows[0]["oth_Add"].ToString();
                            //Kg50 = Convert.ToInt32(Ds.Tables[0].Rows[0]["oth_50_bags"].ToString());
                            //Kg100 = Convert.ToInt32(Ds.Tables[0].Rows[0]["oth_100_bags"].ToString());
                            txtFinalWt.Text = Ds.Tables[0].Rows[0]["netWt"].ToString();
                            txtCardNo.Text = Ds.Tables[0].Rows[0]["oth_card_no"].ToString();
                            string val = Ds.Tables[0].Rows[0]["Oth_wmnt_Type"].ToString();
                            //CHEKBAG(Kg50, Kg100);
                            CheckParty();
                            if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
                            {
                                txtPartyCode.Text = Ds.Tables[0].Rows[0]["oth_supplier"].ToString();
                                txtPartyName.Text = Ds.Tables[0].Rows[0]["oth_party_name"].ToString();

                                txtPartyCode.ReadOnly = false;
                                txtPartyName.ReadOnly = true;   
                            }
                            else
                            {
                                txtPartyName.Text = Ds.Tables[0].Rows[0]["oth_party_name"].ToString();
                            }
                            if (val == "1")
                            {
                                cbWmntType.SelectedIndex = 0;
                            }
                            else if (val == "2")
                            {
                                cbWmntType.SelectedIndex = 1;
                            }
                            try
                            {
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
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                        else
                        {
                            MessageBox.Show("NO DATA FOUND TOKEN NO " + tokenNo);
                            return;
                        }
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
                MessageBox.Show(ex.ToString());
                return;
            }
            #endregion
        }
        public void CheckParty()
        {
            if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
            {
                txtPartyCode.Visible = true;
                txtPartyName.Width = 249;
                txtPartyName.Visible = true;
                txtPartyName.Location = new Point(223, 152);
                txtPartyName.Width = 187;
                txtPartyCode.TabStop = true;
                txtPartyName.TabStop = false;
                txtPartyName.ReadOnly = true;
            }
            else
            {
                txtPartyCode.Visible = false;
                txtPartyName.Visible = true;
                txtPartyName.Location = new Point(109, 187);
                txtPartyName.BackColor = System.Drawing.Color.PapayaWhip;
                txtPartyName.Width = 294;
                txtPartyCode.TabStop = false;
                txtPartyName.TabStop = true;
                txtPartyName.ReadOnly = false;
            }
        }
        public void CHEKBAG(int Kg5, int Kg10)
        {
            txt50kgBag.Text = "";
            txt100Kgbag.Text = "";
            if (Kg5 > 0 || Kg10 > 0)
            {
                txt50kgBag.Text = Kg5.ToString();
                txt100Kgbag.Text = Kg10.ToString();
                cbItemType.SelectedIndex = 0;
                txt50kgBag.Visible = true;
                txt100Kgbag.Visible = true;
                cbItemType.Visible = true;
                lblType.Visible = true;
                lbl50.Visible = true;
                lbl100.Visible = true;
            }
            else
            {
                txt50kgBag.Visible = false;
                txt100Kgbag.Visible = false;
                cbItemType.Visible = false;
                lblType.Visible = false;
                lbl50.Visible = false;
                lbl100.Visible = false;
            }
        }
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    if (MessageBox.Show("Do You Want Process ?", "Process Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        string Query = "";
                        Query = "update VIB_OTHER_CANE set OTH_EXIT_OPER='" + Constr.currentuser + "',OTH_EXIT_DATE=GETDATE(),  OTH_EXIT_FLAG=1 where OTH_NO ='" + txtTokenNo.Text.Trim() + "'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        Query = "update CARDNUMBER set SC_CRD_RUN_STATUS=0 where SC_NUMBER='" + txtCardNo.Text + "'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);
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
            bool Val = true;
            if (txtTokenNo.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtTokenNo, "Enter Token");
                Val = false;
            }                      
            if (txtTruck.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtTruck, "Enter Truck No");
                Val = false;
            }
            if (txtItemCode.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtItemCode, "Enter Item Code");
                Val = false;
            }            
            return Val;
        }

        public void AllReset()
        {
            txtTokenNo.Text = "";
            txtTareWt.Text = "";
            txtGrossWt.Text = "";
            txtFinalWt.Text = "";
            txtDriverName.Text = "";
            txt100Kgbag.Text = "";
            txt50kgBag.Text = "";
            txtAddress.Text = "";
            txtDriverName.Text = "";
            txtFinalWt.Text = "";
            txtGrossDT.Text = "";
            txtGrossTime.Text = "";
            txtGrossWt.Text = "";
            txtItemCode.Text = "";
            txtItemName.Text = "";
            txtNarration.Text = "";
            txtPartyCode.Text = "";
            txtPartyName.Text = "";
            txtTareDT.Text = "";
            txtTareTime.Text = "";
            txtTareWt.Text = "";
            txtTokenDT.Text = "";
            cbWmntType.SelectedIndex = -1;
            txtTokenNo.Text = "";
            txtTokenTime.Text = "";
            cbItemType.SelectedIndex = -1;
            txtTruck.Text = "";
            txtCardNo.Text = "";
            pictureFTare.Image = null;
            pictureBTare.Image = null;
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



        public OtherExit()
        {
            GWControl.SetData(0);
            if (GWControl.KANTA_XP_SYSTEM == 1)
            {
                System.IO.File.WriteAllText("vibclose.txt", "");
                System.Diagnostics.Process.Start("CloseError.exe");
            }

            InitializeComponent();
        }

        private void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            txtItemName.Text = "";
            if (txtItemCode.Text.Length > 0)
            {
                txtItemName.Text = other.Itemname(txtItemCode.Text.Trim());
            }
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
