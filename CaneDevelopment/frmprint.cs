using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace CaneDevelopment
{
    public partial class frmprint : Form
    {
        public frmprint()
        {
            InitializeComponent();
        }
        #region property
        public string FileName { get; set; }
        #endregion
        private void btn_dot_print_Click(object sender, EventArgs e)
        {
            new Thread(print).Start();
        }

        public void print()
        {
            if (FileName != null)
            {
                StreamReader fileToPrint = new System.IO.StreamReader(FileName);
                string reportstring = fileToPrint.ReadToEnd();
                fileToPrint.Close();
                string findstring = "\r\n";
                int reportstringcount = reportstring.Length-1;
                int startindex = 0;
                for (int i = reportstring.Length-1; i > 1; i--,reportstringcount--)
                {
                    try
                    {
                        if (!findstring.Contains(reportstring[i]))
                        {
                            startindex = i;
                            break;
                        }
                    }
                    catch (Exception)
                    {

                        throw;
                    }

                }
                reportstring = reportstring.Substring(0, reportstringcount);
                //reportstring.
                reportstring += "\f\r\n";

                StreamWriter writetofile = new StreamWriter(FileName);
                writetofile.Write(reportstring);
                writetofile.Close();
                VibrantLib.print.Printtolpt.Print(reportstring);
            }
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(FileName);
        }
    }
}
