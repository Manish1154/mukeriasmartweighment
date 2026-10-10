using AlarmCSharpDemo;
using CaneDevelopment.Weighments.Other;
using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Speech;

namespace CaneDevelopment.Weighments
{
    public partial class ControlRoom : SForm
    {
       
        AlarmDemo anpr = new AlarmDemo();
        //CHCNetSDK.REALDATACALLBACK RealData1 = null;
        //CHCNetSDK.REALDATACALLBACK RealData2 = null;
        //CHCNetSDK.REALDATACALLBACK RealData3 = null;
        //CHCNetSDK.REALDATACALLBACK RealData4 = null;
        //CHCNetSDK.REALDATACALLBACK RealData5 = null;
        //CHCNetSDK.REALDATACALLBACK RealData6 = null;
        //CHCNetSDK.REALDATACALLBACK RealData7 = null;
        //CHCNetSDK.REALDATACALLBACK RealData8 = null;        
        private Int32 m_lRealHandle1 = -1;
        private Int32 m_lRealHandle2 = -1;
        private Int32 m_lRealHandle3 = -1;
        private Int32 m_lRealHandle4 = -1;
        private Int32 m_lRealHandle5 = -1;
        private Int32 m_lRealHandle6 = -1;
        private Int32 m_lRealHandle7 = -1;
        private Int32 m_lRealHandle8 = -1;    
        private uint iLastErr = 0;
        int marqueeX;          
        public ControlRoom()
        {
            InitializeComponent();          
        }

        List<string> Clist = new List<string>();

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
        void PlayCamera3(string AnprUser)
        {
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo.hPlayWnd = RealPlayWnd3.Handle;//Ô¤ÀÀ´°¿Ú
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
            m_lRealHandle3 = CHCNetSDK.NET_DVR_RealPlay_V40(Convert.ToInt32(AnprUser), ref lpPreviewInfo, null, pUser);
            if (m_lRealHandle3 < 0)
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
        void PlayCamera4(string AnprUser)
        {
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo.hPlayWnd = RealPlayWnd4.Handle;//Ô¤ÀÀ´°¿Ú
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
            m_lRealHandle4 = CHCNetSDK.NET_DVR_RealPlay_V40(Convert.ToInt32(AnprUser), ref lpPreviewInfo, null, pUser);
            if (m_lRealHandle4 < 0)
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

        void PlayCamera5(string AnprUser)
        {
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo.hPlayWnd = RealPlayWnd5.Handle;//Ô¤ÀÀ´°¿Ú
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
            m_lRealHandle5 = CHCNetSDK.NET_DVR_RealPlay_V40(Convert.ToInt32(AnprUser), ref lpPreviewInfo, null, pUser);
            if (m_lRealHandle5 < 0)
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
        void PlayCamera6(string AnprUser)
        {
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo.hPlayWnd = RealPlayWnd6.Handle;//Ô¤ÀÀ´°¿Ú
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
            m_lRealHandle6 = CHCNetSDK.NET_DVR_RealPlay_V40(Convert.ToInt32(AnprUser), ref lpPreviewInfo, null, pUser);
            if (m_lRealHandle6 < 0)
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

        void PlayCamera7(string AnprUser)
        {
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo.hPlayWnd = RealPlayWnd7.Handle;//Ô¤ÀÀ´°¿Ú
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
            m_lRealHandle7 = CHCNetSDK.NET_DVR_RealPlay_V40(Convert.ToInt32(AnprUser), ref lpPreviewInfo, null, pUser);
            if (m_lRealHandle7 < 0)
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

        void PlayCamera8(string AnprUser)
        {
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo.hPlayWnd = RealPlayWnd8.Handle;//Ô¤ÀÀ´°¿Ú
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
            m_lRealHandle8 = CHCNetSDK.NET_DVR_RealPlay_V40(Convert.ToInt32(AnprUser), ref lpPreviewInfo, null, pUser);
            if (m_lRealHandle8 < 0)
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




        //public void RealDataCallBack(Int32 lRealHandle, UInt32 dwDataType, IntPtr pBuffer, UInt32 dwBufSize, IntPtr pUser)
        //{
        //    if (dwBufSize > 0)
        //    {
        //        byte[] sData = new byte[dwBufSize];
        //        Marshal.Copy(pBuffer, sData, 0, (Int32)dwBufSize);

        //        string str = "ÊµÊ±Á÷Êý¾Ý.ps";
        //        FileStream fs = new FileStream(str, FileMode.Create);
        //        int iLen = (int)dwBufSize;
        //        fs.Write(sData, 0, iLen);
        //        fs.Close();
        //    }
        //}


        private void ControlRoom_Load(object sender, EventArgs e)
        {           
            GB1.Visible = false;
            GB2.Visible = false;
            GB3.Visible = false;
            GB4.Visible = false;
            GB5.Visible = false;
            GB6.Visible = false;
            GB7.Visible = false;
            GB8.Visible = false;
            RealPlayWnd1.Visible = false;
            RealPlayWnd2.Visible = false;
            RealPlayWnd3.Visible = false;
            RealPlayWnd4.Visible = false;
            RealPlayWnd5.Visible = false;
            RealPlayWnd6.Visible = false;
            RealPlayWnd7.Visible = false;
            RealPlayWnd8.Visible = false;                        
            timer1.Enabled = true;           
            //timer1.Interval = 1000 * 5;
            tableLayoutPanel1.SetColumnSpan(dataGridView1, 2);
            dataGridView1.ScrollBars = ScrollBars.Both;
            //timer2.Enabled = true;                  
            string Query = @"select top(8) k_id,K_KANTA_NAME,K_CAMERAI_IP,K_CAMERAI_USER,K_CAMERAI_PASS from KANTA where K_CAMERA_MODE>0 order by K_KANTA_NAME";
            DataTable dt = OracleDb.get_Table(Query, Constr.constr);
            if (!(dt != null && dt.Rows.Count > 0))
            {
                MessageBox.Show("No Active Counter Found");
                return;
            }
            int Counter = 1;
            foreach (DataRow item in dt.Rows)
            {
                string AnprUser = "";
                int KID = Convert.ToInt32(item["k_id"].ToString());
                string K_KANTA_NAME = item["K_KANTA_NAME"].ToString();
                string K_CAMERAI_IP = item["K_CAMERAI_IP"].ToString();
                string K_CAMERAI_USER = item["K_CAMERAI_USER"].ToString();
                string K_CAMERAI_PASS = item["K_CAMERAI_PASS"].ToString();
                string K_PORT = "8000";
                //K_CAMERAI_USER = "admin";
                //K_CAMERAI_PASS = "Vibrant@2017";
                //K_CAMERAI_IP = "192.168.1.249";

                switch (Counter)
                {
                    
                    case 1:
                        {
                            GB1.Visible = true;
                            RealPlayWnd1.Visible = true;
                            GB1.Text = K_KANTA_NAME.ToUpper();
                            AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                            if(AnprUser.Trim().Length>0)PlayCamera1(AnprUser);
                            RealPlayWnd1.Tag = KID;
                            if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                            break;
                        }
                    case 2:
                        {
                            GB2.Visible = true;
                            RealPlayWnd2.Visible = true;
                            GB2.Text = K_KANTA_NAME.ToUpper();
                            AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                            if (AnprUser.Trim().Length > 0) PlayCamera2(AnprUser);
                            RealPlayWnd2.Tag = KID;
                            if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                            break;
                        }
                    case 3:
                        {
                            GB3.Visible = true;
                            RealPlayWnd3.Visible = true;
                            GB3.Text = K_KANTA_NAME.ToUpper();
                            AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                            if (AnprUser.Trim().Length > 0) PlayCamera3(AnprUser);
                            RealPlayWnd3.Tag = KID;
                            if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                            break;
                        }
                    case 4:
                        {
                            GB4.Visible = true;
                            RealPlayWnd4.Visible = true;
                            GB4.Text = K_KANTA_NAME.ToUpper();
                            AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                            if (AnprUser.Trim().Length > 0) PlayCamera4(AnprUser);
                            RealPlayWnd4.Tag = KID;
                            if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                            break;
                        }
                    case 5:
                        {

                            GB5.Visible = true;
                            RealPlayWnd5.Visible = true;
                            GB5.Text = K_KANTA_NAME.ToUpper();
                            AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                            if (AnprUser.Trim().Length > 0) PlayCamera5(AnprUser);
                            RealPlayWnd5.Tag = KID;
                            if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                            break;
                        }
                    case 6:
                        {
                            GB6.Visible = true;
                            RealPlayWnd6.Visible = true;
                            GB6.Text = K_KANTA_NAME.ToUpper();
                            AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                            if (AnprUser.Trim().Length > 0) PlayCamera6(AnprUser);
                            RealPlayWnd6.Tag = KID;
                            if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                            break;
                        }
                    case 7:
                        {
                            GB7.Visible = true;
                            RealPlayWnd7.Visible = true;
                            GB7.Text = K_KANTA_NAME.ToUpper();
                            AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                            if (AnprUser.Trim().Length > 0) PlayCamera7(AnprUser);
                            RealPlayWnd7.Tag = KID;
                            if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                            break;
                        }
                    case 8:
                        {
                            GB8.Visible = true;
                            RealPlayWnd8.Visible = true;
                            GB8.Text = K_KANTA_NAME.ToUpper();
                            AnprUser = anpr.btnLogin_Click(K_CAMERAI_IP, K_PORT, K_CAMERAI_USER, K_CAMERAI_PASS);
                            if (AnprUser.Trim().Length > 0) PlayCamera8(AnprUser);
                            RealPlayWnd8.Tag = KID;
                            if (AnprUser.Trim().Length > 0) Clist.Add(AnprUser);
                            break;
                        }
                }
                Counter++;
            }
            //string[] AnprUserList = new string[1];
            //string AnprUser = anpr.btnLogin_Click(anpripdata[0], anpripdata[1], GWControl.KANTA_CameraI_User, GWControl.KANTA_CameraI_Pass);
            //string AnprUser = anpr.btnLogin_Click("192.168.1.249", "8000", "admin", "Vibrant@2017");
            //AnprUserList[0] = AnprUser;
            //anpr.btn_SetAlarm_Click(AnprUserList);
            //string AnprUser = anpr.btnLogin_Click("192.168.191.131", "8000", "admin", "ra123456");
            //PlayCamera1(AnprUser); Thread.Sleep(1000);
            //PlayCamera2(AnprUser); Thread.Sleep(1000);
            //PlayCamera3(AnprUser); Thread.Sleep(1000);
            //PlayCamera4(AnprUser); Thread.Sleep(1000);
            //PlayCamera5(AnprUser); Thread.Sleep(1000);
            //PlayCamera6(AnprUser); Thread.Sleep(5000);
            //PlayCamera7(AnprUser); Thread.Sleep(5000);
            //PlayCamera8(AnprUser); Thread.Sleep(5000);        
        }
       

        private void pictureBox2_DoubleClick(object sender, EventArgs e)
        {
            PictureBox p = (PictureBox)sender;
          //  MessageBox.Show(p.Tag.ToString());
            ControlRoomPopup pop = new ControlRoomPopup(p.Tag.ToString());
            pop.ShowDialog();
        }

        private void ControlRoom_FormClosing(object sender, FormClosingEventArgs e)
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

        private void RealPlayWnd2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                timer1.Stop();
                #region OLD CODE
                DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
                if (CDate.TimeOfDay >= GWControl.CheDateTime)
                {
                }
                else
                {
                    CDate = CDate.AddDays(-1);
                }
                int CHours = Convert.ToInt32(CDate.ToString("HH"));
                int LastHours = CHours;
                if ((CHours - 1) < 0)
                {
                    LastHours = 23;
                }
                string CurrentDate = CDate.ToString("dd-MMM-yyyy");
                string Query = "Select isnull((select sum(m_gross-m_tare-m_joona) from vib_mill_pur where m_centre=" + GWControl.MILL_GATE_CODE + "),0)+ isnull((select sum(t_gross - t_tare - t_joona) from vib_truckdat where t_tare > 0),0)wt ";
                string ToDate = OracleDb.get_String(Query, Constr.constr);
                Query = @"select isnull((select sum(m_gross - m_tare - m_joona) from vib_mill_pur where m_centre = " + GWControl.MILL_GATE_CODE + " and m_date = '" + CurrentDate + "'),0)+        isnull((select sum(t_gross - t_tare - t_joona) from vib_truckdat where t_tare > 0 and t_date = '" + CurrentDate + "'),0) Today ";
                string ONDate = OracleDb.get_String(Query, Constr.constr);
                //Query = @"select NVL((select sum(m_gross - m_tare - m_joona) from vib_mill_pur where m_centre = " + GWControl.MILL_GATE_CODE + " and m_date = '" + CurrentDate + "' and ),0)+        NVL((select sum(t_gross - t_tare - t_joona) from vib_truckdat where t_tare > 0 and t_date = '" + CurrentDate + "' and ),0) Today from dual";
                //string CurrentHours = OracleDb.get_String(Query, Constr.constr);
                lblMarqee.Text = "OnDate:" + ONDate + " Totate:" + ToDate;
                #endregion

                Query = @"
SELECT 'PurchaseGross' as Type, gr_wb_no WbNo,gr_token Token,gr_qty QTY,grosstime Time,gr_indno
FROM (
    SELECT 
        gr_token,
        gr_qty,
        gr_wb_no,
        gr_indno,
        format(gr_date_time,'dd-MM-yyyy hh:mm tt')grosstime,
        ROW_NUMBER() OVER(PARTITION BY gr_wb_no ORDER BY gr_date_time DESC) AS rn
    FROM VIB_GROSS
)x
WHERE rn <= 2
UNION ALL
SELECT 'ReceiptGross' as ttype,T_GR_WB_NO ,T_GETPASS,T_GROSS,grosstime,T_challan
FROM (
    SELECT 
        T_GETPASS,
        T_GROSS,
        T_GR_WB_NO,
        T_challan,
        format(T_GR_DATE_TIME,'dd-MM-yyyy hh:mm tt')grosstime,
        ROW_NUMBER() OVER(PARTITION BY T_GR_WB_NO ORDER BY T_GR_DATE_TIME DESC) AS rn
    FROM VIB_TRUCKDAT WHERE T_TARE=0
)x
WHERE rn <= 2
union all
SELECT 'PurchaseTare' as ttype, M_tr_wb_no,m_tok_no,qty,ttime,m_ind_no
FROM (
    SELECT 
        m_tok_no,
        isnull((m_gross-m_tare-M_joona),0)qty,
        M_tr_wb_no,m_ind_no,
        format(m_tr_date_time,'dd-MM-yyyy hh:mm tt')ttime,
        ROW_NUMBER() OVER(PARTITION BY M_tr_wb_no ORDER BY m_tr_date_time DESC) AS rn
    FROM vib_mill_pur where m_centre in (select (Con_value) from Weight_param WHERE Con_id IN (8))
)x
WHERE rn <= 2
union all
SELECT 'ReceiptTare' as ttype,T_TR_WB_NO ,T_GETPASS,WT,Ttime,T_challan
FROM (
    SELECT 
        T_GETPASS,
        (T_GROSS-T_TARE-T_JOONA)WT,
        T_TR_WB_NO,
        format(T_TR_DATE_TIME,'dd-MM-yyyy hh:mm tt')Ttime,T_challan,
        ROW_NUMBER() OVER(PARTITION BY T_TR_WB_NO ORDER BY T_TR_DATE_TIME DESC) AS rn
    FROM VIB_TRUCKDAT WHERE T_TARE>0
)x
WHERE rn <= 2
";
                DataTable DT = OracleDb.get_Dataset(Query, Constr.constr).Tables[0];
                dataGridView1.DataSource = DT.DefaultView;
                dataGridView1.Columns["Type"].HeaderText = "Type";
                dataGridView1.Columns["WbNo"].HeaderText = "WB NO";
                dataGridView1.Columns["Token"].HeaderText = "TOKEN";
                dataGridView1.Columns["QTY"].HeaderText = "Qty";
                dataGridView1.Columns["Time"].HeaderText = "Gross Time";
                dataGridView1.Columns["Time"].Width = 125;
                dataGridView1.Columns["gr_indno"].Visible = false;
            }
            catch (Exception ex)
            {
            }
            finally
            {
                timer1.Start();
                timer1.Interval = 1000*5;
            }
        }
        int pRESS = 0;

        private void timer2_Tick(object sender, EventArgs e)
        {
            //try
            //{
            //    timer2.Stop();                
            //    marqueeX -= 5; // Move left
            //    if (marqueeX < -lblMarqee.Width)
            //    {
            //        marqueeX = this.Width; // Reset position
            //    }
            //    lblMarqee.Location = new Point(marqueeX, lblMarqee.Location.Y);               

            //}
            //catch (Exception ex)
            //{
            //}
            //finally
            //{
            //    timer2.Start();
            //    timer2.Interval = 100;
            //}
        }

        private void RealPlayWnd8_Click(object sender, EventArgs e)
        {
           
        }

        private void ControlRoom_Click(object sender, EventArgs e)
        {
          
        }

        private void lblMarqee_Click(object sender, EventArgs e)
        {
            pRESS = 1;
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                timer1.Stop();
                timer2.Stop();
                string stringType = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                string StringIndNoChallan = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                var detailForm = new CaneDevelopment.Enquiry.ControlRoomView(stringType, StringIndNoChallan);
                detailForm.ShowDialog();
                timer1.Start();
                timer2.Start();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //timer1.Stop();
            //timer2.Stop();
            //CaneDevelopment.Report.HourlyCrusingReport frm = new CaneDevelopment.Report.HourlyCrusingReport(true);
            //frm.ShowDialog();
            //timer1.Start();
            //timer2.Start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //timer1.Stop();
            //timer2.Stop();
            //CaneDevelopment.Weighments.Abnormal_Allow frm = new CaneDevelopment.Weighments.Abnormal_Allow(true);
            //frm.ShowDialog();
            //timer1.Start();
            //timer2.Start();
        }
    }
}
