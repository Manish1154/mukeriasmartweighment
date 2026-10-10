using AlarmCSharpDemo;
using CaneDevelopment.Weighments.Other;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighments
{
    public partial class ControlRoomPopup : Form
    {
        private Int32 m_lRealHandle1 = -1;
        private Int32 m_lRealHandle2 = -1;
        private uint iLastErr = 0;
      
        AlarmDemo anpr = new AlarmDemo();
        List<string> Clist = new List<string>(); 
        private string Kid = "";
        public ControlRoomPopup(string _kid)
        {
            InitializeComponent();
            Kid = _kid;
        }

        private void ControlRoomPopup_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    foreach (string cuser in Clist)
                    {
                        bool tuser = CHCNetSDK.NET_DVR_StopRealPlay(Convert.ToInt32(cuser));
                        tuser = CHCNetSDK.NET_DVR_Logout(Convert.ToInt32(cuser));
                    }
                    CHCNetSDK.NET_DVR_Cleanup();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error disconnecting: " + ex.Message);
                }
            });
        }
        void PlayCamera1(string AnprUser)
        {

            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo.hPlayWnd = RealPlayWnd1.Handle;//Ô¤ÀÀ´°¿Ú
            lpPreviewInfo.lChannel = 1;//Ô¤teÀÀµÄÉè±¸Í¨µÀ
            lpPreviewInfo.dwStreamType = 0;//ÂëÁ÷ÀàÐÍ£º0-Ö÷ÂëÁ÷£¬1-×ÓÂëÁ÷£¬2-ÂëÁ÷3£¬3-ÂëÁ÷4£¬ÒÔ´ËÀàÍÆ
            lpPreviewInfo.dwLinkMode = 0;//Á¬½Ó·½Ê½£º0- TCP·½Ê½£¬1- UDP·½Ê½£¬2- ¶à²¥·½Ê½£¬3- RTP·½Ê½£¬4-RTP/RTSP£¬5-RSTP/HTTP 
            lpPreviewInfo.bBlocked = true; //0- ·Ç×èÈûÈ¡Á÷£¬1- ×èÈûÈ¡Á÷
            lpPreviewInfo.dwDisplayBufNum = 1; //²¥·Å¿â²¥·Å»º³åÇø×î´ó»º³åÖ¡Êý
            lpPreviewInfo.byProtoType = 0;
            lpPreviewInfo.byPreviewMode = 0;
            //if (RealData1 == null)
            //{
            //    RealData1 = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);//Ô¤ÀÀÊµÊ±Á÷»Øµ÷º¯Êý
            //}
            IntPtr pUser = new IntPtr();//ÓÃ»§Êý¾Ý           
            m_lRealHandle1 = CHCNetSDK.NET_DVR_RealPlay_V40(Convert.ToInt32(AnprUser), ref lpPreviewInfo, null, pUser);
            if (m_lRealHandle1 < 0)
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                string str = "NET_DVR_RealPlay_V40 failed, error code= " + iLastErr; //Ô¤ÀÀÊ§°Ü£¬Êä³ö´íÎóºÅ
                MessageBox.Show(str);
                return;
            }
            else
            {
                //Ô¤ÀÀ³É¹¦
                // btnPreview.Text = "Stop Live View";
            }
        }
        void PlayCamera2(string AnprUser)
        {
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo.hPlayWnd = RealPlayWnd2.Handle;//Ô¤ÀÀ´°¿Ú
            lpPreviewInfo.lChannel = 1;//Ô¤teÀÀµÄÉè±¸Í¨µÀ
            lpPreviewInfo.dwStreamType = 0;//ÂëÁ÷ÀàÐÍ£º0-Ö÷ÂëÁ÷£¬1-×ÓÂëÁ÷£¬2-ÂëÁ÷3£¬3-ÂëÁ÷4£¬ÒÔ´ËÀàÍÆ
            lpPreviewInfo.dwLinkMode = 0;//Á¬½Ó·½Ê½£º0- TCP·½Ê½£¬1- UDP·½Ê½£¬2- ¶à²¥·½Ê½£¬3- RTP·½Ê½£¬4-RTP/RTSP£¬5-RSTP/HTTP 
            lpPreviewInfo.bBlocked = true; //0- ·Ç×èÈûÈ¡Á÷£¬1- ×èÈûÈ¡Á÷
            lpPreviewInfo.dwDisplayBufNum = 1; //²¥·Å¿â²¥·Å»º³åÇø×î´ó»º³åÖ¡Êý
            lpPreviewInfo.byProtoType = 0;
            lpPreviewInfo.byPreviewMode = 0;
            //if (RealData1 == null)
            //{
            //    RealData1 = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);//Ô¤ÀÀÊµÊ±Á÷»Øµ÷º¯Êý
            //}
            IntPtr pUser = new IntPtr();//ÓÃ»§Êý¾Ý           
            m_lRealHandle2 = CHCNetSDK.NET_DVR_RealPlay_V40(Convert.ToInt32(AnprUser), ref lpPreviewInfo, null, pUser);
            if (m_lRealHandle2 < 0)
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                string str = "NET_DVR_RealPlay_V40 failed, error code= " + iLastErr; //Ô¤ÀÀÊ§°Ü£¬Êä³ö´íÎóºÅ
                MessageBox.Show(str);
                return;
            }
            else
            {
                //Ô¤ÀÀ³É¹¦
                // btnPreview.Text = "Stop Live View";
            }
        }

        private void ControlRoomPopup_Load(object sender, EventArgs e)
        {
            string Query = @"select top(1) k_id,K_KANTA_NAME,K_CAMERAI_IP,K_CAMERAI_USER,K_CAMERAI_PASS,K_CAMERAII_IP,K_CAMERAII_USER,K_CAMERAII_PASS,K_CAMERA_MODE from KANTA where K_CAMERA_MODE>0  and k_id=" + Kid + "";
            DataTable dt = OracleDb.get_Table(Query, Constr.constr);
            if (!(dt != null && dt.Rows.Count > 0))
            {                          
                MessageBox.Show("No Active Counter Found");
                return;
            }           
            foreach (DataRow item in dt.Rows)
            {
                int KID = Convert.ToInt32(item["k_id"].ToString());
                string K_KANTA_NAME = item["K_KANTA_NAME"].ToString();
                string K_CAMERAI_IP = item["K_CAMERAI_IP"].ToString();
                string K_CAMERAI_USER = item["K_CAMERAI_USER"].ToString();
                string K_CAMERAI_PASS = item["K_CAMERAI_PASS"].ToString();
                string K_CAMERAII_IP = item["K_CAMERAII_IP"].ToString();
                string K_CAMERAII_USER = item["K_CAMERAII_USER"].ToString();
                string K_CAMERAII_PASS = item["K_CAMERAII_PASS"].ToString();
                string K_CAMERA_MODE= item["K_CAMERA_MODE"].ToString();
                string K_PORT = "8000";
                string AnprUser = "";
                this.Text = K_KANTA_NAME;
                //K_CAMERAI_USER = "admin";
                //K_CAMERAI_PASS = "Vibrant@2017";
                //K_CAMERAI_IP = "192.168.1.249";

                //K_CAMERAII_USER = "admin";
                //K_CAMERAII_PASS = "Vibrant@2017";
                //K_CAMERAII_IP = "192.168.1.249";


                if (K_CAMERA_MODE == "1" || K_CAMERA_MODE == "3")
                {
                    AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                    if (AnprUser.Trim().Length > 0) PlayCamera1(AnprUser);
                    if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                }
                AnprUser = "";
                if (K_CAMERA_MODE == "2" || K_CAMERA_MODE == "3")
                {
                    AnprUser = anpr.btnLogin_Click(K_CAMERAII_IP, K_PORT, K_CAMERAII_USER, K_CAMERAII_PASS);
                    if (AnprUser.Trim().Length > 0) PlayCamera2(AnprUser);
                    if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                }                
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
