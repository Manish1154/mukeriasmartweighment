using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlarmCSharpDemo;
using CaneDevelopment.Weighments.Other;

namespace CaneDevelopment.Weighments
{
    public partial class CameraPopup : Form
    {
        private Int32 m_lRealHandle1 = -1;
        private Int32 m_lRealHandle2 = -1;
        private uint iLastErr = 0;

        AlarmDemo anpr = new AlarmDemo();
        List<string> Clist = new List<string>();
        private string Kid = "";
        public CameraPopup(string _kid)
        {
            InitializeComponent();
            Kid = _kid;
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

        private void CameraPopup_Load(object sender, EventArgs e)
        {
            string[] DataCam = Kid.Split('~');
            if (DataCam.Length == 4)
            {
                string K_CAMERAI_IP = DataCam[0];
                string K_PORT = DataCam[1];
                string K_CAMERAI_USER = DataCam[2];
                string K_CAMERAI_PASS = DataCam[3];
                string AnprUser = "";
                AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                if (AnprUser.Trim().Length > 0) PlayCamera1(AnprUser);
                if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
            }
        }

        private void CameraPopup_FormClosing(object sender, FormClosingEventArgs e)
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
    }
}
