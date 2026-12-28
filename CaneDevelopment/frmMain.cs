using AlarmCSharpDemo;
using CaneDevelopment.Weighment;
using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Model;
using VibrantLib.utility;

namespace CaneDevelopment
{
    public partial class frmMain : Form
    {
        /*
        //ALTER TABLE VIBUSERS ALTER COLUMN LAST_LOGIN_DATE DATETIME;
        //ALTER TABLE VIB_LOG ALTER COLUMN L_UP_DATE DATETIME
        //ALTER TABLE USER_LOG ALTER COLUMN USR_LOGINDTTM DATETIME;
        //ALTER TABLE USER_LOG ALTER COLUMN USR_LOGOUTDTTM DATETIME;    
        alter table  TOKEN_HHT add   TK_ACVAR_HHT NUMERIC(5) NOT NULL DEFAULT(0)
        alter table  TOKEN_HHT add   TK_DRIVER NUMERIC(20) NOT NULL DEFAULT('')
        alter table  TOKEN_HHT add   TK_TROLLEY NUMERIC(10) NOT NULL DEFAULT('')
         */
        private int EXEVerion = 1;
        void UpdateDB(string Query)
        {
            try
            {
               
                 VibrantLib.Classes.oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            }
            catch (Exception ex)
            {
                string Message = ex.ToString();
            }
        }


        private ToolStripMenuItem temp;
        private string ServerName = "";
        BackgroundWorker bgInsert = null;
        public frmMain()
        {
            try
            {
                try
                {
                    if (!Directory.Exists(@"log"))
                    {
                        // Create the directory
                        Directory.CreateDirectory(@"log");
                        //Console.WriteLine($"Folder created at: {folderPath}");
                    }
                    if (!Directory.Exists(@"ImgFileBackup"))
                    {
                        // Create the directory
                        Directory.CreateDirectory(@"ImgFileBackup");
                        //Console.WriteLine($"Folder created at: {folderPath}");
                    }
                    if (!Directory.Exists(@"FTP"))
                    {
                        // Create the directory
                        Directory.CreateDirectory(@"FTP");
                        //Console.WriteLine($"Folder created at: {folderPath}");
                    }
                }
                catch (Exception ex)
                {
                }
                System.IO.File.WriteAllText("QueryLog.txt", String.Empty);
                GWControl.DBQUERY_LOG = 1;
                string Config = ConfigurationManager.ConnectionStrings["connmain"].ConnectionString.ToString();
                string[] readText = System.IO.File.ReadAllLines("server.txt");
                int i = 0;
                string IP = "", User = "", Password = "", DataBase = "";
                string PrKey = "vib26021";
                string PbKey = "vib26022";
                foreach (string s in readText)
                {
                    if (i == 0)
                    {
                        //IP = "DESKTOP-H0TD6NF";
                        IP = EncryptData.Decrypt(s, PrKey, PbKey);
                        ServerName = IP;
                    }
                    else if (i == 1)
                    {
                        User = EncryptData.Decrypt(s, PrKey, PbKey);
                    }
                    else if (i == 2)
                    {
                        Password = EncryptData.Decrypt(s, PrKey, PbKey);
                    }
                    i++;
                }

                Config = String.Format(Config, IP, User, Password);
                string Config2 = ConfigurationManager.ConnectionStrings["consec"].ConnectionString;
                string[] readText2 = System.IO.File.ReadAllLines("server2.txt");
                string IP2 = EncryptData.Decrypt(readText2[0], PrKey, PbKey);
                string User2 = EncryptData.Decrypt(readText2[1], PrKey, PbKey);
                string Password2 = EncryptData.Decrypt(readText2[2], PrKey, PbKey);
                Constr.consec = String.Format(Config2, IP2, User2, Password2);
                // MessageBox.Show(Config);
                //Connection.sqlcon = new ConnectionWork().setConnection(Config);
                //Connection.sqlcon.Open();
                //if (Connection.sqlcon.State == ConnectionState.Open)
                //{
                //connectionpool.sqlpool.Add(Connection.sqlcon);
                Constr.Mainconstr = Config;
                frmLogin login = new frmLogin();
                login.ShowDialog();
                InitializeComponent();
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Application.Exit();
            }
        }
        #region properties
        public string SetStatusMessage
        {
            get
            {
                return this.toolstrip_message.Text;
            }

            set
            {
                this.toolstrip_message.Text = value;
            }
        }
        public string CurrentMenu { get; set; }
        #endregion
        #region Objects
        VibrantLib.UserManagement.Usermanagement usermanagement = new VibrantLib.UserManagement.Usermanagement();
        #endregion

        public void SplashStart()
        {
            Application.Run(new SplaceScreen());
        }
        SForm frm = null;

        Panel[] menupanels;
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private void Form1_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
                
        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
              
                this.Hide();
                #region Update Query
                UpdateDB("ALTER TABLE Vib_log ADD L_id INT NOT NULL IDENTITY(1,1) primary key;");
                #endregion
                if (GWControl.DLLVerion != EXEVerion)
                {
                    MessageBox.Show("EXE AND DLL VERSION MISMATCH " + EXEVerion+" / "+ GWControl.DLLVerion);
                    Application.Exit();
                    return;
                }
                // MessageBox.Show(Logs.LogType.FormOpen.ToString());
                //Constr.TransCon = new ConnectionWork().setConnection(Constr.constr);
                //Constr.TransCon.Open();
                if (DateTime.Now < new DateTime(2030, 9, 30))
                {
                    this.toolstrip_message.Text = "";
                    foreach (Control ctr in this.Controls)
                    {
                        //if (ctr is MdiClient)
                        //    ctr.BackgroundImage = Properties.Resources.Bindal;
                        if (ctr is MdiClient)
                            ctr.BackgroundImage = Properties.Resources.IMG_20160321_082545;
                    }
                    this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                    label11.Text = this.Text;
                    this.WindowState = FormWindowState.Maximized;
                    VibrantLib.Classes.Constr.ComPort = "COM3";
                    //LBLUserName.Text = "WELCOME  " + Constr.currentuserName+("2.4");
                    Constr.EXEDate = "RD 13.10.2026";
                    LBLUserName.Text = "" + Constr.currentuser.Trim() + ("V2.4(" + Constr.EXEDate + ")");
                    //LBLDatabaseName.Text = "DB  " + Constr.DatabaseName;
                    LBLUserName.ForeColor = Color.Red;
                    System.IO.File.WriteAllText("ErrorLog.txt", String.Empty);
                }
                //lblBuldDate.Text = "V" + Application.ProductVersion;
                #region user management and role checking       



                ///check user allready login or not 
                ///create date 2016-10-25
                ///
                //if (usermanagement.Get_UserLogin(Constr.currentuser))
                //{
                //    /// if allready login
                //    /// 
                //    User user = Constr.user;
                //    if (user.computer_id == Environment.MachineName && user.ip == VibrantLib.utility.utility.GetIPAddress())
                //    {
                //        /// if same computer the avoid this
                //        /// 

                //    }
                //    else
                //    {
                //        MessageBox.Show("This user '" + user.u_name + "' allready Login in another Computer '" + user.computer_id + "' and ip '" + user.ip + "' \nPlease Contact Administrator ", "Allready Login");                   
                //    }
                //}
                //else
                //{
                //    usermanagement.Set_UserLogin(Constr.currentuser);
                //}

                /// hide all menus
                /// created 2016-10-2 updated 2016-11-08
                /// 
                //WebClient client = new WebClient();
                string response = "false";
                //if(Constr.user.u_admin_login==1)
                //{
                //    response = "true";
                //}
                //try
                //{
                //    client.Proxy = System.Net.HttpWebRequest.GetSystemWebProxy();
                //    response = client.DownloadString("http://6.2.2.4/visplcmsmain/cmsapi/isadmin/" + Constr.currentuser);

                //}
                //catch (Exception ex)
                //{
                //    //client.Proxy = System.Net.HttpWebRequest.GetSystemWebProxy();
                //    //response = client.DownloadString("http://6.2.2.4/visplcmsmain/cmsapi/isadmin/" + Constr.currentuser);
                //}


                //if (!(response.ToString().ToLower().Trim() == "true"))
                //{
                //    #region hide all menus
                //    foreach (ToolStripMenuItem topmenuitem in menuStrip1.Items)
                //    {
                //        HideAllMenuItems(topmenuitem);
                //        topmenuitem.Visible = false;
                //    }

                //    #endregion

                //    #region get all action of this user
                //    //// created 2016-10-2
                //    List<formaction> userformactions = usermanagement.GetUserAllActions();
                //    ShowMenuAccordingToAction(userformactions);
                //    #endregion


                //}
                //else
                //{
                //    // show all databases to connect
                //    //VibrantLib.Classes.UserDatabases userdatabases = new UserDatabases();
                //    //List<MDatabase> dblist= userdatabases.GetSeasonForUserList(Constr.currentuser);
                //    //foreach(MDatabase mdb in dblist)
                //    //{
                //    //    ToolStripMenuItem item = new ToolStripMenuItem();
                //    //    item.Text = mdb.Season;
                //    //    item.Tag = mdb;
                //    //    item.Click += dbitem_Click;
                //    //    item.CheckOnClick = true;
                //    //    databasesConnectionToolStripMenuItem.DropDownItems.Add(item);
                //    //    if(mdb.Database==Constr.DatabaseName)
                //    //    {
                //    //        temp = item;
                //    //        temp.CheckState = CheckState.Checked;
                //    //    }
                //    //}
                //}



                #endregion

                #region reset date format
                //if (utility.CheckAndUpdateDate())
                //{
                //    MessageBox.Show("Please Restart Software");
                //    Application.Exit();
                //}
                #endregion

                #region check version for new
                ////if (!utility.ChackForNewVersion())
                ////{
                ////    MessageBox.Show("Please Contact To IT For New Software Version");
                ////    Application.Exit();
                ////}
                #endregion

                //new Thread(showclock).Start();
                #region set Current date and time on screen
                //DateTime currentdatetime = Constr.getDateTime();
                //TimeSpan utctimespan = TimeZone.CurrentTimeZone.GetUtcOffset(currentdatetime);
                SetStatusMessage = ("Welcome ( " + Constr.UserName).ToUpper() + " )";

                #endregion
                //timer1.Start();
                //DateTime currentdatetime = Constr.getDateTime();

                //MessageBox.Show(currentdatetime.Month.ToString("MM"));
                if (Constr.constr != null)
                {
                    DataTable dt = GWControl.getActionUser(Constr.currentuser);
                    if (Constr.currentuser.ToLower() != "su")
                    {
                        foreach (ToolStripMenuItem main in menuStrip1.Items)
                        {
                            #region MainMenu                   
                            DataRow[] dr = dt.Select("AM_NAME='" + main.Name.ToLower() + "'");
                            if (dr.Count() > 0)
                            {
                                if (dr[0]["AU_UCODE"].ToString().Length > 0)
                                {
                                    main.Visible = true;
                                }
                                else
                                {
                                    main.Visible = false;
                                }
                            }
                            #endregion

                            foreach (ToolStripMenuItem sub1 in main.DropDownItems)
                            {
                                bool SubEnable = false;
                                #region Sub1
                                dr = dt.Select("AM_NAME='" + sub1.Name.ToLower() + "'");
                                if (dr.Count() > 0)
                                {
                                    if (dr[0]["AU_UCODE"].ToString().Length > 0)
                                    {
                                        sub1.Visible = true;
                                        SubEnable = true;
                                    }
                                    else
                                    {
                                        sub1.Visible = false;
                                        SubEnable = false;
                                    }
                                }
                                //bool MainEnable = false;
                                int founddata = 0;
                                #endregion
                                foreach (ToolStripMenuItem sub2 in sub1.DropDownItems)
                                {
                                    #region Sub2
                                    dr = dt.Select("AM_NAME='" + sub2.Name.ToLower() + "'");
                                    if (dr.Count() > 0)
                                    {
                                        if (dr[0]["AU_UCODE"].ToString().Length > 0)
                                        {
                                            sub2.Visible = true;
                                            SubEnable = true;
                                            founddata = 1;
                                        }
                                        else
                                        {
                                            sub2.Visible = false;
                                            if (founddata == 0)
                                            {
                                                SubEnable = false;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        sub2.Visible = false;
                                    }
                                    #endregion
                                }
                                sub1.Visible = SubEnable;
                            }
                        }
                    }
                    transferOtherPurchaseToolStripMenuItem.Visible =
                        string.Equals((Constr.currentuser ?? string.Empty).Trim(), "SU", StringComparison.OrdinalIgnoreCase);
                    #region Default Show
                    //changePasswordToolStripMenuItem.Visible = true;
                    #endregion

                    GWControl.SetData(0);
                    GWControl.setLogin();

                    if (GWControl.MANUAL_WEIGHTMENT == 1)
                    {
                        preTokenToolStripMenuItem.Visible = false;
                        exitCounterToolStripMenuItem.Visible = false;
                        cardReissuanceToolStripMenuItem.Visible = false;
                        cardNumberAsignToolStripMenuItem.Visible = false;
                        cardFreeToolStripMenuItem.Visible = false;
                        label11.Text = "MANUAL YADU(" + GWControl.KANTA_COUNTERNO + ")";
                    }
                    else
                    {
                        preTokenToolStripMenuItem.Visible = true;
                        label11.Text = "SMART YADU(" + GWControl.KANTA_COUNTERNO + ")";
                    }
                    if (GWControl.OTH_TOKEN_IMPLEMENT != 1)
                    {
                        gatePassToolStripMenuItem.Visible = false;
                    }
                    if (GWControl.FACTORY_CODE != 50)
                    {
                        overWeightToolStripMenuItem.Visible = false;
                    }
                    if (GWControl.FACTORY_CODE != 60)
                    {
                        //giraGannaToolStripMenuItem.Visible = false;
                    }
                    //if (GWControl.FACTORY_CODE == 72)
                    //{
                    //    foreach (Control ctr in this.Controls)
                    //    {
                    //        if (ctr is MdiClient)
                    //            ctr.BackgroundImage = Properties.Resources.Bindal;
                    //    }
                    //}
                    //else
                    //{
                    //    foreach (Control ctr in this.Controls)
                    //    {
                    //        if (ctr is MdiClient)
                    //            ctr.BackgroundImage = Properties.Resources.IMG_20160321_082545;
                    //    }
                    //}

                    //else
                    //{
                    //    gatePassToolStripMenuItem.Visible = false;
                    //}
                    //DateTime dtNow = VibrantLib.Classes.Constr.getDateTime();
                    //SYSTEMTIME st = new SYSTEMTIME();
                    //st.wYear = (short)dtNow.Year; // must be short
                    //st.wMonth = (short)dtNow.Month;
                    //st.wDay = (short)dtNow.Day;
                    //st.wHour = (short)dtNow.Hour;
                    //st.wMinute = (short)dtNow.Minute;
                    //st.wSecond = (short)dtNow.Second;
                    //SetSystemTime(ref st);
                    // ActivityToolStripMenuItem.Visible = false;
                    if (GWControl.DBQUERY_LOG == 0) System.IO.File.WriteAllText("QueryLog.txt", String.Empty);
                    this.Refresh();
                    LBLDatabaseName.Text = "CS:" + GWControl.SEASON;
                    lblServer.Text = ServerName;

                }
                bgInsert = new BackgroundWorker();
                bgInsert.DoWork += isSyncForInsert;// Local To Server
                bgInsert.RunWorkerCompleted += rewriteOnlineStatus;
                bgInsert.RunWorkerAsync();
                this.Show();
                weighmentToolStripMenuItem.Select();
                menuStrip1.Focus();
                //weighmentToolStripMenuItem.Select();
                //new Thread(CheckVersion).Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace);
            }
        }


        private void rewriteOnlineStatus(object sender, RunWorkerCompletedEventArgs e)
        {
            //Subs.Connection connection = new Subs.Connection();
            //changeStatus(connection.isDbAvail());
        }

        private void isSyncForInsert(object sender, DoWorkEventArgs e)
        {
            while (true)
            {
                try
                {
                    try
                    {
                        DirectoryInfo ds = new DirectoryInfo(@"FTP");
                        FileInfo[] Filesftp = ds.GetFiles("*.*");
                        foreach (FileInfo file in Filesftp)
                        {
                            file.Delete();
                        }
                    }
                    catch (Exception)
                    {
                    }
                    DirectoryInfo d = new DirectoryInfo(@"ImgFileBackup");
                    FileInfo[] Files = d.GetFiles("*.*").Where(
                                                        file => (file.Extension.ToLower() == ".bmp" ||
                                                        file.Extension.ToLower() == ".jpg" ||
                                                        file.Extension.ToLower() == ".jpeg" ||
                                                        file.Extension.ToLower() == ".png" ||
                                                        file.Extension.ToLower() == ".gif" ||
                                                        file.Extension.ToLower() == ".tiff" ||
                                                        file.Extension.ToLower() == ".webp")
                                                        && file.CreationTime <= DateTime.Now.AddSeconds(-10)
                                                        )
                                         .ToArray();
                    if(Files.Count()==0)
                    {
                        SetStatusMessageToolTip("FTP>>> No File Found "+DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") );
                    }
                    foreach (FileInfo file in Files)
                    {
                        string filepathNew = @"FTP/" + file.Name;
                        if (GWControl.IMAGE_COMPRESS_PERCENT < 100 && file.Extension.ToLower() == ".bmp")
                        {
                            try
                            {
                                Image validimage = Image.FromFile(file.FullName);
                                new VibrantLib.images().compressImage(new Bitmap(validimage)).Save(filepathNew);
                                validimage.Dispose();
                            }
                            catch (Exception ex)
                            {
                            }
                        }
                        if (!System.IO.File.Exists(filepathNew))
                        {
                            filepathNew = file.FullName;
                        }
                        Image image = Image.FromFile(filepathNew);
                        MemoryStream mStream = new MemoryStream();
                        image.Save(mStream, image.RawFormat);
                        byte[] byteimage = mStream.ToArray();
                        System.Net.FtpWebRequest clsRequest = (System.Net.FtpWebRequest)System.Net.WebRequest.Create(@"ftp://" + GWControl.FTPIP + @"/" + file.Name);
                        clsRequest.Credentials = new System.Net.NetworkCredential(GWControl.FTPUSER, GWControl.FTPPASSWORD);
                        clsRequest.Method = System.Net.WebRequestMethods.Ftp.UploadFile;
                        System.IO.Stream clsStream = clsRequest.GetRequestStream();
                        clsStream.Write(byteimage, 0, byteimage.Length);
                        clsStream.Close();
                        clsStream.Dispose();
                        mStream.Dispose();
                        mStream.Close();
                        image.Dispose();
                        file.Delete();
                        if (System.IO.File.Exists(filepathNew))
                        {
                            System.IO.File.Delete(filepathNew);
                        }
                    }
                }
                catch (Exception ex)
                {
                    SetStatusMessageToolTip("FTP>>>" + ex.Message);
                }
                finally
                {
                    System.Threading.Thread.Sleep(1000 * 30);
                }
            }
        }
        public void SetStatusMessageToolTip(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(SetStatusMessageToolTip), message);
                return;
            }
            toolstrip_message.Text = message;
        }

        void dbitem_Click(object sender, EventArgs e)
        {
            try
            {
                temp.CheckState = CheckState.Unchecked;
                ToolStripMenuItem item = (ToolStripMenuItem)sender;
                string connectionstring = "Data source={0};  Initial Catalog={1};user id={2};password={3}; MultipleActiveResultSets=True";
                if (connectionpool.sqlpool.Count > 1)
                {
                    SqlConnection con = connectionpool.sqlpool[0];
                    if (con.State == ConnectionState.Open)
                    {
                        MDatabase mdb = (MDatabase)item.Tag;
                        con.Close();
                        string pwd = VibrantLib.utility.utility.ByteToString(mdb.Password);
                        Constr.constr = string.Format(connectionstring, mdb.Server, mdb.Database, mdb.UserID, pwd);
                        Constr.DatabaseName = mdb.Database;
                        Connection.sqlcon = new SqlConnection(Constr.constr);
                        connectionpool.sqlpool[0] = Connection.sqlcon;
                        Connection.sqlcon.Open();
                        if (mdb.Database == Constr.DatabaseName)
                        {
                            temp = null;
                            temp = item;
                            temp.CheckState = CheckState.Checked;
                        }
                        MessageBox.Show("Connection Changed");
                        LBLDatabaseName.Text = "DB  " + Constr.DatabaseName;
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        //public void CheckVersion()
        //{
        //    VibrantLib.Classes.Season season = new VibrantLib.Classes.Season();
        //    string softwareversion = Application.ProductVersion;
        //    if (season.IsHigherVersion(softwareversion))
        //    {
        //        if (season.UpdateSoftwareVersion(softwareversion))
        //        {
        //            ControlParameters parameters = new ControlParameters();
        //            parameters.Initialize();
        //            // query initialize
        //            season.ExecuteInitQuery(Properties.Resources.query);

        //        }
        //        else
        //        {
        //            MessageBox.Show(utility.LibraryErrorMsg);
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Please Contact To IT For New Software Version");
        //          Application.Exit();

        //    }
        //}
        IEnumerable<string> menulist;
        private void ShowMenuAccordingToAction(List<formaction> userformactions)
        {
            menulist = userformactions.Select(s => s.menu).Distinct();
            foreach (ToolStripItem menu in menuStrip1.Items)
            {
                visibletruelist.Add(menu);
                visiblerelatedmenu((ToolStripMenuItem)menu);
                visibletruelist.Remove(menu);
            }
        }

        List<ToolStripItem> visibletruelist = new List<ToolStripItem>();
        private void visiblerelatedmenu(ToolStripMenuItem topmenu)
        {
            foreach (ToolStripItem menu in topmenu.DropDownItems)
            {
                if (menulist.Contains(menu.Name))
                {
                    menu.Visible = true;
                    setvisiblefromlist();
                }
                else
                {
                    visibletruelist.Add(menu);
                    visiblerelatedmenu((ToolStripMenuItem)menu);
                    visibletruelist.Remove(menu);
                }
            }

        }

        private void setvisiblefromlist()
        {
            foreach (ToolStripItem item in visibletruelist)
            {
                item.Visible = true;
            }
        }
        private void HideAllMenuItems(ToolStripMenuItem topmenuitem)
        {
            foreach (ToolStripMenuItem menuitem in topmenuitem.DropDownItems)
            {
                if (menuitem.DropDownItems.Count > 0)
                {
                    HideAllMenuItems(menuitem);
                    menuitem.Visible = false;
                }
                else
                {
                    menuitem.Visible = false;
                }
            }
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEMTIME
        {
            public short wYear;
            public short wMonth;
            public short wDayOfWeek;
            public short wDay;
            public short wHour;
            public short wMinute;
            public short wSecond;
            public short wMilliseconds;
        }
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetSystemTime(ref SYSTEMTIME st);

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                timer1.Stop();
                LBLDateTime.Text = Constr.getDateTimeWL().ToString("dd/MM/yyyy hh:mm tt");
            }
            catch (Exception ex)
            {
                timer1.Interval = 1000 * 60;
                timer1.Start();
            }
            finally
            {
                timer1.Interval = 1000 * 60;
                timer1.Start();
            }
        }
        public void activateSideMenu(Panel menuPanel)
        {
            menuPanel.Visible = true;
            foreach (Panel p in menupanels)
            {
                if (p != menuPanel && p.Visible)
                {
                    p.Visible = false;
                }
            }
        }
        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void reprintLogReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ReprintLogReport();
            callform(reprintLogReportToolStripMenuItem);
        }

        private void activityToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void transactionsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public void callform(ToolStripMenuItem menuitem)
        {
            CurrentMenu = menuitem.Name;
            bool match = false;
            foreach (Form form in this.MdiChildren)
            {
                if (frm.Text == form.Text)
                {
                    form.Activate();
                    TabPage tp = ((TabPage)form.Tag);
                    tabForm.SelectedTab = tp;
                    match = true;
                }
            }
            if (match == false)
            {
                tabForm.Visible = true;
                TabPage tp = new TabPage(frm.Text.Trim());
                tp.Enter += tp_Enter;
                tp.Tag = frm;
                frm.Tag = tp;
                tabForm.TabPages.Add(tp);
                tabForm.SelectedTab = tp;
                frm.FormClosed += frm_FormClosed;

                frm.MdiParent = this;
                frm.MenuName = CurrentMenu;
                Constr.CurrentFormName = string.Format("{0}/{1}={2}", CurrentMenu, frm.Name, frm.Text);
                frm.Dock = DockStyle.Fill;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.Show();
                if (frm.Controls.ContainsKey("p_main"))
                {
                    new works().SetInCenter(frm, frm.Controls["p_main"]);
                }
                frm.Activated += frm_Activated;
                frm = null;
            }
        }

        public void CloseAndOpenform(SForm frm, ToolStripMenuItem menuitem)
        {
            this.frm = frm;
            CurrentMenu = menuitem.Name;
            foreach (Form form in this.MdiChildren)
            {
                if (frm.Text == form.Text)
                {
                    form.Close();
                }
            }

            tabForm.Visible = true;
            TabPage tp = new TabPage(frm.Text.Trim());
            tp.Enter += tp_Enter;
            tp.Tag = frm;
            frm.Tag = tp;
            tabForm.TabPages.Add(tp);
            tabForm.SelectedTab = tp;
            frm.FormClosed += frm_FormClosed;

            frm.MdiParent = this;
            frm.MenuName = CurrentMenu;
            Constr.CurrentFormName = string.Format("{0}/{1}={2}", CurrentMenu, frm.Name, frm.Text);
            frm.Dock = DockStyle.Fill;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Show();
            if (frm.Controls.ContainsKey("p_main"))
            {
                new works().SetInCenter(frm, frm.Controls["p_main"]);
            }
            frm.Activated += frm_Activated;
            frm = null;

        }
        public void OpenMToken(string centreCode, string challanNo)
        {
            CloseAndOpenform(new Weighment.MToken(centreCode, challanNo), purchaseTokenToolStripMenuItem);
        }

        public void OpenMToken(string centreCode, string challanNo, string otherIssuedSprNo)
        {
            CloseAndOpenform(new Weighment.MToken(centreCode, challanNo, otherIssuedSprNo), purchaseTokenToolStripMenuItem);
        }

        public void OpenMToken(string centreCode, string challanNo, string otherIssuedSprNo, string challanCentreCode)
        {
            CloseAndOpenform(new Weighment.MToken(centreCode, challanNo, otherIssuedSprNo, challanCentreCode), purchaseTokenToolStripMenuItem);
        }

        void frm_Activated(object sender, EventArgs e)
        {
            SForm activatedform = (SForm)sender;
            CurrentMenu = activatedform.MenuName;
        }

        private void callform()
        {

            bool match = false;
            foreach (Form form in this.MdiChildren)
            {
                if (frm.Text == form.Text)
                {
                    form.Activate();
                    TabPage tp = ((TabPage)form.Tag);
                    tabForm.SelectedTab = tp;
                    match = true;
                }
            }
            if (match == false)
            {
                tabForm.Visible = true;
                TabPage tp = new TabPage(frm.Text.Trim());
                tp.Enter += tp_Enter;
                tp.Tag = frm;
                frm.Tag = tp;
                tabForm.TabPages.Add(tp);
                tabForm.SelectedTab = tp;
                frm.FormClosed += frm_FormClosed;

                frm.MdiParent = this;

                frm.Dock = DockStyle.Fill;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.Show();
                if (frm.Controls.ContainsKey("p_main"))
                {
                    new works().SetInCenter(frm, frm.Controls["p_main"]);
                }

            }
        }


        void frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                Form frm = (Form)sender;
                TabPage tp = (TabPage)frm.Tag;
                tabForm.TabPages.Remove(tp);

                // get active mdi children
                Form activeform = this.ActiveMdiChild;
                tp = (TabPage)activeform.Tag;
                tp.Select();
            }
            catch
            { }

        }

        void tp_Enter(object sender, EventArgs e)
        {
            try
            {
                TabPage tp = ((TabPage)sender);
                Form frm = (Form)tp.Tag;
                frm.Activate();
            }
            catch
            {

            }

        }

        public string Current_Status
        {
            get
            {
                return this.lbl_work_status.Text;
            }
            set
            {
                this.lbl_work_status.Text = value;
            }
        }

        /// <summary>
        /// Sunil Code 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
            foreach (Control ctr in this.Controls)
            {
                if (ctr is MdiClient)
                    ctr.BackgroundImage = Properties.Resources.IMG_20160321_082545;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            /// when form will going to close
            /// created 2016-10-25
            /// User will Free when close
            /// 
            //usermanagement.Set_UserLogout();
            if (Connection.sqlcon != null)
                Connection.sqlcon.Close();
            GWControl.setLogOut();


            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {

                    CHCNetSDK.NET_DVR_Cleanup();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error disconnecting: " + ex.Message);
                }
            });

        }


        private void purchaseTokenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MPurchaseTokenCaneWeighment();
                callform(purchaseTokenToolStripMenuItem);
            }
            else
            {
                frm = new Weighment.PurchaseTokenCaneWeighment();
                callform(purchaseTokenToolStripMenuItem);
            }
        }

        private void preTokenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT != 0)
            {
                return;
            }

            frm = new Weighment.PreTokenCaneWeighment();
            callform(preTokenToolStripMenuItem);
        }

        private void centreTokenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MToken();
                callform(purchaseTokenToolStripMenuItem);
            }
            else
            {
                frm = new Weighment.Token();
                callform(centreTokenToolStripMenuItem);
            }
        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.SetPort();
            callform(settingToolStripMenuItem);
        }

        private void transferOtherPurchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Weighment.TransferOtherPurchaseForm transferForm = new Weighment.TransferOtherPurchaseForm())
            {
                transferForm.ShowDialog(this);
            }
        }

        private void paymentLockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new Weighments.MillPurchyPaymentLock();
            //callform(paymentLockToolStripMenuItem);
        }

        private void cancleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new Weighments.CancelForm();
            //callform(cancleToolStripMenuItem);
        }

        private void checkPrintFromToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new Check_Form();
            //callform(checkPrintFromToolStripMenuItem);
        }

        private void dailyCrushingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void centreReceiptsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void yardPositionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        bool CheckAnOtherWeightForm()
        {
            List<string> frmnames = new List<string>();
            frmnames.Add("PurchaseGrossCaneWeighment");
            frmnames.Add("Gross Weighment (Truck) (CanTrGross)");
            frmnames.Add("PurchaseTareCaneWeighment");
            frmnames.Add("Centre Tare Weighment (Truck)");
            bool CheckFormOpen = false;
            foreach (Form form in this.MdiChildren)
            {
                if (frm.Text == form.Text)
                {
                    return false;
                }
                if (frmnames.Any(s => s.Contains(form.Text)))
                {
                    MessageBox.Show("Please Close " + form.Text + " First");
                    CheckFormOpen = true;
                    break;
                }
            }
            return CheckFormOpen;
        }



        //private void parameterGroupToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frm = new Parameters.ParameterGroup();
        //    callform(parameterGroupToolStripMenuItem);
        //}

        private void centreGrossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MGrossWeighment();
                if (!CheckAnOtherWeightForm())
                {
                    callform(centreGrossToolStripMenuItem);
                }
            }
            else
            {
                frm = new Weighment.GrossWeighment();
                callform(centreGrossToolStripMenuItem);
            }
        }

        private void purchaseGrossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1 && GWControl.FACTORY_CODE != 50)
            {
                frm = new Weighment.MPurchaseGrossCaneWeighment();
                if (!CheckAnOtherWeightForm())
                {
                    callform(purchaseTokenToolStripMenuItem);
                }
            }
            else if (GWControl.MANUAL_WEIGHTMENT == 1 && GWControl.FACTORY_CODE == 50)
            {
                frm = new Weighment.MPurchaseGrossCaneWeighment_Gola();
                if (!CheckAnOtherWeightForm())
                {
                    callform(purchaseTokenToolStripMenuItem);
                }
            }
            else
            {
                frm = new Weighment.PurchaseGrossCaneWeighment();
                callform(purchaseGrossToolStripMenuItem);
            }
        }

        private void purchaseTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MPurchaseTareCaneWeighment();
                if (!CheckAnOtherWeightForm())
                {
                    callform(purchaseTareToolStripMenuItem);
                }
            }
            else
            {
                frm = new Weighment.PurchaseTareCaneWeighment();
                callform(purchaseTareToolStripMenuItem);
            }
        }

        private void centreTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 1)
            {
                frm = new Weighment.MTareWeighment();
                if (!CheckAnOtherWeightForm())
                {
                    callform(centreTareToolStripMenuItem);
                }
            }
            else
            {
                frm = new Weighment.TareWeighment();
                callform(centreTareToolStripMenuItem);
            }

        }

        private void modifyPurchaseGrossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighment.ModifyPurchaseGross();
            callform(modifyPurchaseGrossToolStripMenuItem);
        }

        private void modifyPurchaseTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighment.ModifyPurchaseTare();
            callform(modifyPurchaseTareToolStripMenuItem);
        }

        private void modifyCenterGrossTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighment.ModifyCenterGrossTare();
            callform(modifyCenterGrossTareToolStripMenuItem);
        }

        private void cancelRecieptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new Weighments.RecieptCancel();
            //callform(cancelRecieptToolStripMenuItem);
        }

        //private void gatePurchaseToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frm = new CaneDevelopment.Weighments.GatePurchase();
        //    callform(gatePurchaseToolStripMenuItem);
        //}

        private void cardNumberAsignToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.AsignCardNumber();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new CaneDevelopment.Weighments.UsbPrint();
            //callform(printToolStripMenuItem);
        }

        private void purchyModifiedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Constr.user.u_code == 1001)
            {
                frm = new CaneDevelopment.Weighments.PurchyModification();
                callform(cardNumberAsignToolStripMenuItem);
            }
        }

        private void hourlyCrushToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Report.FrmHourlyCrushingReport();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void crushReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CrushReport();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void weightmentsheetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.WieghtmentSheet();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void dailyCrushingReportToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Report.frmDailyCrushingReoprt();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void centreReceiptsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Reports.Centre.frmCenWisCaneRecSumm();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void enquiryToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void centrePurchseCheckListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CentreWiseCheckList();
            callform(cardNumberAsignToolStripMenuItem);
        }

        private void yardPositionToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

            frm = new CaneDevelopment.Report.YardPosition();
            callform(cardNumberAsignToolStripMenuItem);

        }

        private void cardFreeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.CardFree();
            callform(cardFreeToolStripMenuItem);

        }

        private void transporterToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }


        private void returnBankSummaryCoopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ReturnBankSummary();
            //callform(bankSummaryToolStripMenuItem);    
        }

        private void gateFreeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new CaneDevelopment.Report.FreePurchyUpdate();
            //callform(gateFreeToolStripMenuItem);
        }

        private void hHCControlToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void kantaMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.Katta();
            callform(kantaMasterToolStripMenuItem);
        }

        private void parameterSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ParameterSetting();
            callform(parameterSettingToolStripMenuItem);
        }

        private void refreshParameterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Constr.constr != null)
            {
                GWControl.SetData(0);
                MessageBox.Show("PARAMETER REFRESH SUCCESSFULLY");
                //TYPE PRINT.VIB>LPT1"
                //ProcessStartInfo processinfo = new ProcessStartInfo("cmd.exe", "/c TYPE PRINT.VIB");
                //Process.Start(processinfo);

            }
        }

        private void purchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Enquiry.PurchaseReIssuance();
            callform(purchaseToolStripMenuItem);
        }

        private void purchaseExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.PURCHASE_EXIT_COUNTER_IMPLEMENT == 1)
            {
                frm = new PurchaseExit();
                callform(purchaseExitToolStripMenuItem);
            }
            else
            {
                MessageBox.Show("EXIT COUNTER NOT ALLOWED");
            }
        }

        private void centreExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.CENTRE_EXIT_COUNTER_IMPLEMENT == 1)
            {
                frm = new CentreExit();
                callform(centreExitToolStripMenuItem);
            }
            else
            {
                MessageBox.Show("EXIT COUNTER NOT ALLOWED");
            }
        }

        private void centreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Enquiry.CentreReIssuance();
            callform(centreToolStripMenuItem);
        }

        private void printSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Tool.PurchyPrintingSetting();
            callform(printSettingToolStripMenuItem);
        }
        private void purchaseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new Weighment.PurchaseReprint();
            callform(printSettingToolStripMenuItem);
        }

        private void centreToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new Weighment.CentreReprint();
            callform(centreToolStripMenuItem1);
        }

        private void purchaseToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frm = new Enquiry.PurchaseCancel();
            callform(purchaseToolStripMenuItem2);
        }

        private void centreToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frm = new Enquiry.CentreCancel();
            callform(centreToolStripMenuItem2);
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void allowParameterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.WeightmentParamUser();
            callform(allowParameterToolStripMenuItem);
        }
        private void actionMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ActionMenu();
            callform(actionMenuToolStripMenuItem);
        }

        private void actionUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ActionUser();
            callform(actionUserToolStripMenuItem);
        }

        private void userMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.UserMaster();
            callform(userMasterToolStripMenuItem);
        }

        private void allowAbnormalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.Abnormal_Allow();
            callform(allowAbnormalToolStripMenuItem);
        }

        private void validateCounterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ValidateCounter();
            callform(validateCounterToolStripMenuItem);
        }

        private void abnormalControlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.AbnormalControl();
            callform(abnormalControlToolStripMenuItem);
        }

        private void abnormalRightsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.AbnormalRights();
            callform(abnormalRightsToolStripMenuItem);
        }

        private void abnormalApprovedUserRightsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.AbnormalAppRights();
            callform(abnormalApprovedUserRightsToolStripMenuItem);
        }

        private void manualTokenNoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ManualTokenNo();
            callform(manualTokenNoToolStripMenuItem);
        }

        private void userReleaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.UserRelease();
            callform(userReleaseToolStripMenuItem);
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ChangePassword();
            callform(changePasswordToolStripMenuItem);
        }
        private void enquiryToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Enquiry.WeighmentsEnquiry();
            callform(enquiryToolStripMenuItem1);
        }

        private void issuedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.IssuedQuery();
            callform(issuedQueryToolStripMenuItem);
        }

        private void purchaseTokenToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.TokenEnquiry(purchaseTokenToolStripMenuItem1);
            callform(purchaseTokenToolStripMenuItem1);
        }

        private void purchaseGrossToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.GrossEnquiry(purchaseGrossToolStripMenuItem1);
            callform(purchaseGrossToolStripMenuItem1);
        }

        private void centreTokenToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.TruckTokenEnquiry(centreTokenToolStripMenuItem1);
            callform(centreTokenToolStripMenuItem1);
        }

        private void centreGrossToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.TruckdatEnq(centreGrossToolStripMenuItem1);
            callform(centreGrossToolStripMenuItem1);
        }

        private void millPurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.MillPurSearch(millPurToolStripMenuItem);
            callform(millPurToolStripMenuItem);
        }

        private void challanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.ChallanEnquiry(challanToolStripMenuItem);
            callform(challanToolStripMenuItem);
        }

        private void gatePendingGrossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.GrossPending();
            callform(gatePendingGrossToolStripMenuItem);
        }

        private void gatePendingTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.TarePending();
            callform(gatePendingTareToolStripMenuItem);
        }

        private void centrePendingGrossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.TokenPending();
            callform(centrePendingGrossToolStripMenuItem);
        }

        private void centrePendingTareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CentreTarePending();
            callform(centrePendingTareToolStripMenuItem);
        }
        private void frmMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (tabForm.TabCount == 0)
            {
                weighmentToolStripMenuItem.Select();
                menuStrip1.Focus();
            }
            else if (e.KeyData == Keys.F10)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do You Want Exit ?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pressmudToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Pressmud();
            callform(pressmudToolStripMenuItem);
        }

        private void cancelPressmudToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.PressmudCancel();
            callform(cancelPressmudToolStripMenuItem);
        }

        private void pressmudSpecialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.PressmudSpecial();
            callform(pressmudSpecialToolStripMenuItem);
        }

        private void pressmudReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.PresssMudBookingReport();
            callform(pressmudReportToolStripMenuItem);
        }

        private void gatePassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int Is_Smart = 0;
            try
            {
                if (ConfigurationManager.AppSettings["OthSmart"].ToString() != null)
                {
                    int.TryParse(ConfigurationManager.AppSettings["OthSmart"].ToString(), out Is_Smart);
                }
            }
            catch (Exception ex)
            {
            }


            if (Is_Smart == 1)
            {
                frm = new CaneDevelopment.Weighments.Other.Oth_GatePassSmart();
                callform(gatePassToolStripMenuItem);
            }
            else
            {
                frm = new CaneDevelopment.Weighments.Other.Oth_GatePass();
                callform(gatePassToolStripMenuItem);
            }
        }

        private void weightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int Is_Smart = 0;
            try
            {
                if (ConfigurationManager.AppSettings["OthSmart"].ToString() != null)
                {
                    int.TryParse(ConfigurationManager.AppSettings["OthSmart"].ToString(), out Is_Smart);
                }
            }
            catch (Exception ex)
            {
            }
            if (GWControl.OTH_TOKEN_IMPLEMENT == 1)
            {
                if (Is_Smart == 1)
                {
                    frm = new CaneDevelopment.Weighment.Other.Oth_SugarWeightSmart();
                    callform(gatePassToolStripMenuItem);
                }
                else
                {
                    frm = new CaneDevelopment.Weighment.Other.Oth_SugarWeight();
                    callform(gatePassToolStripMenuItem);
                }
            }
            else
            {
                frm = new CaneDevelopment.Weighment.Other.Oth_SugarWeightWT();
                callform(weightToolStripMenuItem);
            }
        }

        private void hourlyCrusingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.FACTORY_CODE == 63)
            {
                frm = new CaneDevelopment.Report.HCrusingReport();
                callform(hourlyCrusingReportToolStripMenuItem);
            }
            else
            {
                frm = new CaneDevelopment.Report.HourlyCrusingReportNew();
                callform(hourlyCrusingReportToolStripMenuItem);
            }
        }

        private void allowAbnormalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other.Oth_Abnormal_Allow();
            callform(allowAbnormalToolStripMenuItem1);
        }

        private void cancelToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighment.Other.Oth_Cancel();
            callform(cancelToolStripMenuItem1);
        }

        private void reprintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighment.Other.Oth_Reprint();
            callform(reprintToolStripMenuItem);
        }

        private void sugarDistributionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.SugarSales();
            callform(sugarDistributionToolStripMenuItem);
        }

        private void enquiryToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other.OtherTokenEnquiry(enquiryToolStripMenuItem2);
            callform(enquiryToolStripMenuItem2);
        }
        private void dongaLimitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighments.ValidateYard(dongaLimitToolStripMenuItem);
            callform(dongaLimitToolStripMenuItem);
        }

        private void otherWeightmwntReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Report.OtherWeightReport();
            callform(otherWeightmwntReportToolStripMenuItem);
        }

        private void abnormalRightsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Oth_AbnormalRights();
            callform(abnormalRightsToolStripMenuItem1);
        }

        private void itemMaterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other_ItemMaster();
            callform(itemMaterToolStripMenuItem);
        }

        private void serverPrintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.ServerPrint();
            //callform(serverPrintToolStripMenuItem);
        }

        private void gatePassToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Other.Dist_GatePass();
            callform(gatePassToolStripMenuItem1);
        }

        private void weightToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighment.Other.Dist_Weight();
            callform(weightToolStripMenuItem1);
        }

        private void purchyPortingToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frm = new CaneDevelopment.Weighments.PurchyPorting();
            //callform(purchyPortingToolStripMenuItem);
        }

        private void actualTareWtMoreThanMaxTareWtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualTareWtisMorethanMaxTareWt();
            callform(actualTareWtMoreThanMaxTareWtToolStripMenuItem);
        }

        private void actualTareWtMoreThanMaxTareWtToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualTareWtislessthanMinTareWt();
            callform(actualTareWtMoreThanMaxTareWtToolStripMenuItem);
        }

        private void actualTareWtMoreThanMaxTareWtReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualTRWtisMorethanMaxTRWtinRecipt();
            callform(actualTareWtMoreThanMaxTareWtReciptToolStripMenuItem);
        }

        private void actualTareWtLessThanMinTareWtReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualTRWtisLessthanMinTRWtinRecipt();
            callform(actualTareWtLessThanMinTareWtReciptToolStripMenuItem);
        }

        private void actualGrossWtMoreThanMaxGrossWtToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frm = new CaneDevelopment.Report.ActualGrossWtisMorethanMaxGrossWt();
            callform(actualGrossWtMoreThanMaxGrossWtToolStripMenuItem);
        }

        private void actualGrossWtLessThanLessGrossWtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualGrossWtislessthanMinGrossWt();
            callform(actualGrossWtLessThanLessGrossWtToolStripMenuItem);
        }

        private void grossAndTokenMaxTimeDiffInHourToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffinTokenAndGrossTimemorethXhour();
            callform(grossAndTokenMaxTimeDiffInHourToolStripMenuItem);
        }

        private void grossAndTokenMinTimeDiffInHourToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffinTokenAndGrossTimeminmumthXhour();
            callform(grossAndTokenMinTimeDiffInHourToolStripMenuItem);
        }

        private void grossWeightDifferenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.GrossWeightDiffrenceinRecipt();
            callform(grossWeightDifferenceToolStripMenuItem);
        }

        private void grossWeightDifferenceInMinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffingrosstareMintimeinminutes();
            callform(grossWeightDifferenceInMinToolStripMenuItem);
        }

        private void grossWeightDifferenceInHoursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffingrosstaretimeMorethaninhour();
            callform(grossWeightDifferenceInHoursToolStripMenuItem);
        }

        private void tareWeightDifferenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.TareWeightDifferenceinRecipt();
            callform(tareWeightDifferenceToolStripMenuItem);
        }

        private void unserialTokenToGrossInPurchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.UnserialTokenToGrossinPurchase();
            callform(unserialTokenToGrossInPurchaseToolStripMenuItem);
        }

        private void unserialTokenToGrossInReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.UnserialTokenToGrossinRecipt();
            callform(unserialTokenToGrossInReciptToolStripMenuItem);
        }

        private void hourlyArrivalToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.HourlyCaneArrivalinNos();
            callform(hourlyArrivalToolStripMenuItem);
        }

        private void giraGannaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.GiraGanna();
           // callform(giraGannaToolStripMenuItem);
        }

        private void hourlyArrivalQtyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.HourlyCaneArrivalinQtls();
            callform(hourlyArrivalQtyToolStripMenuItem);
        }

        private void hourlyUnloadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.HourlyUnloadedVechicles();
            callform(hourlyUnloadToolStripMenuItem);
        }

        private void consecutiveGrossWeightDifferencePurchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ConsecutiveGrossWeightDiffrencePurchase();
            callform(consecutiveGrossWeightDifferencePurchaseToolStripMenuItem);
        }

        private void centreTruckLastTareAndNextTokenTimeDiffrenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CentretrucklastTrAndnextTokenTime();
            callform(centreTruckLastTareAndNextTokenTimeDiffrenceToolStripMenuItem);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CentretrucklastTrAndnextTokenTime();
            callform(centreTruckLastTareAndNextTokenTimeDiffrenceToolStripMenuItem);
        }

        private void toolStripTruckTransit_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ChallanPendingReport();
            callform(toolStripTruckTransit);
        }

        private void overWeightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.OverWeightEnq(overWeightToolStripMenuItem);
            callform(overWeightToolStripMenuItem);
        }

        private void grossWtAndTareWtTimeDifferenceLessThanInMinutesReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffingrosstareMintimeinminutesinRecipt();
            callform(grossWtAndTareWtTimeDifferenceLessThanInMinutesReciptToolStripMenuItem);
        }

        private void grossWtAndTareWtTimeDifferenceMoreThanInHoursReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffingrosstareMorethantimeinHoursinRecipt();
            callform(grossWtAndTareWtTimeDifferenceMoreThanInHoursReciptToolStripMenuItem);
        }

        private void grossAndTokenTimeDifferenceInLessThanInMinutesReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffinTokenAndGrossTimeminmuminMinutesinRecipt();
            callform(grossAndTokenTimeDifferenceInLessThanInMinutesReciptToolStripMenuItem);
        }

        private void grossAndTokenTimeDifferenceInMoreThanInHoursReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DiffinTokenAndGrossTimeMorethanXhourinRecipt();
            callform(grossAndTokenTimeDifferenceInMoreThanInHoursReciptToolStripMenuItem);
        }

        private void actualGrossWtMoreThanMaxGrossWtInReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualGrossWtisMorethanMaxGrossWtinRecipt();
            callform(actualGrossWtMoreThanMaxGrossWtInReciptToolStripMenuItem);
        }

        private void actualGrossWtLessThanMaxGrossWtInReciptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.ActualGrossWtislessthanMinGrossWtinRecipt();
            callform(actualGrossWtLessThanMaxGrossWtInReciptToolStripMenuItem);
        }

        private void varietyChangedReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.VarietyChangedform();
            callform(varietyChangedReportsToolStripMenuItem);
        }

        private void moreThanOneWeighmentForAParticularGrowerInADayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.Morethanoneweighmentforparticulargrowerinaday();
            callform(moreThanOneWeighmentForAParticularGrowerInADayToolStripMenuItem);
        }

        private void allInOneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.AllinoneReports();
            callform(allInOneToolStripMenuItem);
        }

        private void daywiseAbnormalReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.DaywiseAbnormalReport();
            callform(daywiseAbnormalReportToolStripMenuItem);
        }

        private void exitCounterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighment.OtherExit();
            callform(exitCounterToolStripMenuItem1);
        }

        private void crushingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Report.CrushingReport();
            callform(crushingReportToolStripMenuItem);
        }

        private void modeMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.ModeMaster();
            callform(manualTokenNoToolStripMenuItem);
        }

        private void centreMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.CentreMaster();
            callform(centreMasterToolStripMenuItem);
        }

        private void officerMasterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.OfficerMaster();
            callform(officerMasterToolStripMenuItem1);
        }

        private void villageMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.VillageMaster();
            callform(villageMasterToolStripMenuItem);
        }

        private void growerMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.GrowerMaster();
            callform(growerMasterToolStripMenuItem);
        }

        private void truckMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.Truck();
            callform(truckMasterToolStripMenuItem);
        }

        private void purchaseGrossVerifyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GWControl.MANUAL_WEIGHTMENT == 0)
            {
                frm = new Weighment.VerifyGross();
                callform(purchaseGrossVerifyToolStripMenuItem);
            }
            else
            {
                verifyGrossToolStripMenuItem.Visible = false;
            }

        }

        private async void testToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm = new CaneDevelopment.Weighments.WeightForm();
            //callform(purchaseGrossVerifyToolStripMenuItem);
            Stopwatch sw = Stopwatch.StartNew();
            CaneDevelopment.Weighments.AiAPI aiAPI = new Weighments.AiAPI();
           string REs= await aiAPI.CallAPI("http://192.168.2.151:5052/process"
                   , "C:/Users/Administrator/Desktop/Testdataset/A26010104000202001042871.bmp"
                  , "C:/Users/Administrator/Desktop/Testdataset/WB1-101762117122-20260103_150153TF.bmp"
                  , "C:/Users/Administrator/Desktop/Testdataset/WB6-232815152768-20260106_123659TF.bmp"
                  , ""
                  , "U1_TEST"
                   , "WB1_TEST"
                   , "TARE"
                   );
            sw.Stop();
            if (!REs.Contains("VIBException"))
            {
                var Data = aiAPI.ProcessData(REs);
                //Data.status
                MessageBox.Show(REs + "  Second=>>" + sw.ElapsedMilliseconds / 1000);
            }
            else
            {
                REs = REs.Replace("VIBException", "");
                MessageBox.Show(REs);
            }

        }
        private void yardTokenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new Weighment.OutYardToken();
            callform(yardTokenToolStripMenuItem);
        }

        private void modeGroupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.ModeGroupMaster();
            callform(modeGroupToolStripMenuItem);
        }

        private void subModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Master.subModeMaster();
            callform(subModeToolStripMenuItem);
        }

        private void varietyChangeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.VarietyChange();
            callform(varietyChangeToolStripMenuItem);
        }

        private void purchaseToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.PurchaseLock();
            callform(purchaseToolStripMenuItem4);
        }

        private void centreToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.Enquiry.CentreLock();
            callform(centreToolStripMenuItem3);
        }

        private void controlRoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm = new CaneDevelopment.Weighments.ControlRoom();
            callform(controlRoomToolStripMenuItem);
        }


        //private void pressmudToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frm = new CaneDevelopment.Weighments.Pressmud();
        //    callform(pressmudToolStripMenuItem);
        //}

        //private void cancelPressmudToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frm = new CaneDevelopment.Weighments.PressmudCancel();
        //    callform(cancelPressmudToolStripMenuItem);
        //}
    }
}
