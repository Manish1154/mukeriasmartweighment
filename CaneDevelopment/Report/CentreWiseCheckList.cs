using CaneDevelopment.Reports;
using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CaneDevelopment.Report
{
    public partial class CentreWiseCheckList : SForm
    {
        public CentreWiseCheckList()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.Report.WeightmentSheet obj = new VibrantLib.Classes.Report.WeightmentSheet();
        private void CentreWiseCheckList_Load(object sender, EventArgs e)
        {
            san_form1.start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string rep = "";
            if(cbOnlyUnprint.Checked)
            {
                rep = "0";
            }
            
            DataSet ds = obj.getReport(txtCenterFrom.Text.Trim(), txtCenterTo.Text.Trim(), dtpFrom.Value, dtpTo.Value,rep);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                string FileName = "PaymentCheckList.txt";
                CaneDevelopment.Report.cr_Report.CentreDatePayment CrReport = new CaneDevelopment.Report.cr_Report.CentreDatePayment();
                CrReport.SetDataSource(ds.Tables[0]);
                CrReport.Export(ReportSettings.SetReportRowCol(70, 15, FileName));
                frmprint frprint = new frmprint();
                frprint.crreportviewer.ReportSource = CrReport;
                frprint.FileName = FileName;
                frprint.ShowDialog();
                Cursor.Current = Cursors.Default;
               
            }
            else
            {
                MessageBox.Show("Data Not Found");
            }
        }
    }
}
