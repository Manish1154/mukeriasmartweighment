using sql_san;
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
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Report
{
    public partial class HourlyCrusingReportNew : SForm
    {
        decimal Cavg = 0, tsavg = 0, tmavg = 0, tlavg = 0, cntavg = 0;
        bool IsReferesh = false;
        WReport objWR = new WReport();
        public HourlyCrusingReportNew()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        string getdt = "";
        int _time = 0;
        int _gettime = 0;
        private void HourlyCrusingReport_Load(object sender, EventArgs e)
        {
            //GetFormat();
            //GetReportdt();
            //GetData();
            SetShiftHeadings();
            SetShiftRowLabels();   

            timer1.Start();

        }
        private void GetReportdt()
        {
            //string time = OracleDb.get_String(@"select prm_value from pulseparam1 where prm_id in (100025)");
            string time = OracleDb.get_String(@"select CAST(Format(s_chedatetime,'HHmm')AS INT) DatechangTime from season", Constr.constr);
            int.TryParse(time.ToString(), out _time);
            string gettime = OracleDb.get_String(@"select Format(getdate(),'HHmm')", Constr.constr);
            int.TryParse(gettime, out _gettime);
            if (_gettime < _time)
            {
                getdt = OracleDb.get_String(@"select Format(GETDATE()-1,'dd-MMM-yyyy')", Constr.constr);

            }
            else
            {
                getdt = OracleDb.get_String(@"select Format(GETDATE(),'dd-MMM-yyyy')", Constr.constr);
            }
            dateTimePicker1.Value = Convert.ToDateTime(getdt);

        }

        private void GetData()
        {
            //GetFormat();           
            //GettodayCrush();
            //GetYardbalance();
            //GetGross();
            //GetondateCrush();
            GetCrush();
            GethourlyData(getdt);
        }

        private void GetCrush()
        {
            DataTable dt = objWR.GetCrush(getdt);
            dataGridView1.DataSource = dt;
            //tk_mode	MD_NAME	Nof	Wt	gross	gWt	ondatecount	ondateNet_wt	ondateavg	todatecount	todateNet_wt	todateavg
            
            dataGridView1.Columns["tk_mode"].HeaderText = "Mode";
            dataGridView1.Columns["tk_mode"].Width =50;
            dataGridView1.Columns["MD_NAME"].HeaderText = "Name";
            dataGridView1.Columns["Nof"].HeaderText = "No.";
            dataGridView1.Columns["Nof"].Width = 80;
            dataGridView1.Columns["Wt"].HeaderText = "Weight";

            dataGridView1.Columns["gross"].HeaderText = "No.";
            dataGridView1.Columns["gWt"].HeaderText = "Weight";

            dataGridView1.Columns["ondatecount"].HeaderText = "No.";
            dataGridView1.Columns["ondateNet_wt"].HeaderText = "Weight";
            dataGridView1.Columns["ondateavg"].HeaderText = "Avg.";

            dataGridView1.Columns["todatecount"].HeaderText = "No.";
            dataGridView1.Columns["todateNet_wt"].HeaderText = "Weight";
            dataGridView1.Columns["todateavg"].HeaderText = "Avg.";
            if (dt.Rows.Count > 0)
            {
                DataRow totalRow = dt.NewRow();
                totalRow["MD_NAME"] = "TOTAL:";

                // Sum numeric columns safely
                totalRow["Nof"] = dt.AsEnumerable().Sum(r => r.Field<int?>("Nof") ?? 0);
                totalRow["Wt"] = Math.Round(dt.AsEnumerable().Sum(r => r.Field<decimal?>("Wt") ?? 0), 2);
                totalRow["gross"] = dt.AsEnumerable().Sum(r => r.Field<int?>("gross") ?? 0);
                totalRow["gWt"] = Math.Round(dt.AsEnumerable().Sum(r => r.Field<decimal?>("gWt") ?? 0), 2);
                totalRow["ondatecount"] = dt.AsEnumerable().Sum(r => r.Field<int?>("ondatecount") ?? 0);
                totalRow["ondateNet_wt"] = Math.Round(dt.AsEnumerable().Sum(r => r.Field<decimal?>("ondateNet_wt") ?? 0), 2);
                totalRow["ondateavg"] = Math.Round(dt.AsEnumerable().Average(r => r.Field<decimal?>("ondateavg") ?? 0), 2);
                totalRow["todatecount"] = dt.AsEnumerable().Sum(r => r.Field<int?>("todatecount") ?? 0);
                totalRow["todateNet_wt"] = Math.Round(dt.AsEnumerable().Sum(r => r.Field<decimal?>("todateNet_wt") ?? 0), 2);
                totalRow["todateavg"] = Math.Round(dt.AsEnumerable().Average(r => r.Field<decimal?>("todateavg") ?? 0), 2);
                dt.Rows.Add(totalRow);

                // Style the footer row
                dataGridView1.Rows[dataGridView1.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightGray;
                dataGridView1.Rows[dataGridView1.Rows.Count - 1].DefaultCellStyle.Font =
                    new  Font("Segoe UI", 11F, FontStyle.Bold); 
            }
            // Text alignment for numeric columns (Right aligned)
            dataGridView1.Columns["Nof"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["Wt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["gross"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["gWt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["ondatecount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["ondateNet_wt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["ondateavg"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["todatecount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["todateNet_wt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["todateavg"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // Make header text bold and centered
            // Make header text bold, larger, and centered
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); // 🔹 Increased font size (11)
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Optional: Header background and text color
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSteelBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;


        }

        /*
private void GetYardbalance()
{
    int _yardtotal = 0, yardtotal = 0;
    decimal avgvalue = 0, totalavg = 0;
    DataTable dt = objWR.GetYardbalance();
    if (dt.Rows.Count > 0)
    {
        for (int a = 0; a < dt.Rows.Count; a++)
        {

            if (dt.Rows[a]["TK_MODE"].ToString() == "1")
            {
                lblYardcart.Text = dt.Rows[a]["NOF"].ToString();
                int.TryParse(lblYardcart.Text, out yardtotal);
                avgvalue = yardtotal * Cavg;
                lblYardcartWgt.Text = avgvalue.ToString("0.00");

            }
            else if (dt.Rows[a]["TK_MODE"].ToString() == "2")
            {
                lblYardTrolleyS.Text = dt.Rows[a]["NOF"].ToString();
                int.TryParse(lblYardTrolleyS.Text, out yardtotal);
                avgvalue = yardtotal * tsavg;
                lblYardTrolleySWgt.Text = avgvalue.ToString("0.00");

            }
            else if (dt.Rows[a]["TK_MODE"].ToString() == "3")
            {
                lblYardTrolleyM.Text = dt.Rows[a]["NOF"].ToString();
                int.TryParse(lblYardTrolleyM.Text, out yardtotal);
                avgvalue = yardtotal * tmavg;
                lblYardTrolleyMWgt.Text = avgvalue.ToString("0.00");

            }
            else
            {
                lblYardTrolleyL.Text = dt.Rows[a]["NOF"].ToString();
                int.TryParse(lblYardTrolleyL.Text, out yardtotal);
                avgvalue = yardtotal * tlavg;
                lblYardTrolleyLWgt.Text = avgvalue.ToString("0.00");

            }

            _yardtotal = _yardtotal + yardtotal;
            totalavg = totalavg + avgvalue;
        }

    }
    lblYardcnt.Text = OracleDb.get_String("select count(*) as Nof from vib_t_token ", Constr.constr);//where tt_cnt in (select c_code from vib_centre where c_alloted =1)");
    int.TryParse(lblYardcnt.Text, out yardtotal);
    ///avg centre
    avgvalue = yardtotal * cntavg;
    lblYardcntWgt.Text = avgvalue.ToString("0.00");
    totalavg = totalavg + avgvalue;
    _yardtotal = _yardtotal + yardtotal;
    lblYardTotal.Text = _yardtotal.ToString();
    ///avg total
    lblYardTotalWgt.Text = totalavg.ToString("0.00");
}


private void GetGross()
{
   int _yardtotal = 0, yardtotal = 0;
   decimal avgvalue = 0, totalavg = 0;
   DataTable dt = objWR.GetGrossData();
   if (dt.Rows.Count > 0)
   {

       for (int a = 0; a < dt.Rows.Count; a++)
       {

           if (dt.Rows[a]["GR_MODE"].ToString() == "1")
           {
               lblDongacart.Text = dt.Rows[a]["NOF"].ToString();
               int.TryParse(lblDongacart.Text, out yardtotal);
               avgvalue = yardtotal * Cavg;
               lblDongaCartWgt.Text = avgvalue.ToString("0.00");


           }
           else if (dt.Rows[a]["gr_mode"].ToString() == "2")
           {
               lblDongaTrolleyS.Text = dt.Rows[a]["NOF"].ToString();
               int.TryParse(lblDongaTrolleyS.Text, out yardtotal);
               avgvalue = yardtotal * tsavg;
               lblDongaTrolleySWgt.Text = avgvalue.ToString("0.00");


           }
           else if (dt.Rows[a]["gr_mode"].ToString() == "3")
           {
               lblDongaTrolleyM.Text = dt.Rows[a]["NOF"].ToString();
               int.TryParse(lblDongaTrolleyM.Text, out yardtotal);
               avgvalue = yardtotal * tmavg;
               lblDongaTrolleyMWgt.Text = avgvalue.ToString("0.00");

           }
           else
           {
               lblDongaTrolleyL.Text = dt.Rows[a]["NOF"].ToString();
               int.TryParse(lblDongaTrolleyL.Text, out yardtotal);
               avgvalue = yardtotal * tlavg;
               lblDongaTrolleyLWgt.Text = avgvalue.ToString("0.00");

           }
           _yardtotal = _yardtotal + yardtotal;
           totalavg = totalavg + avgvalue;
       }

   }
   lblDongaCnt.Text = OracleDb.get_String("select count(*) as Nof from vib_truckdat where t_tare <= 0 ", Constr.constr);//and vib_t_centre in (select c_code from centre where c_alloted =1)");
   int.TryParse(lblDongaCnt.Text, out yardtotal);
   ///avg centre
   avgvalue = yardtotal * cntavg;
   lblDongacntWgt.Text = avgvalue.ToString("0.00");
   totalavg = totalavg + avgvalue;
   _yardtotal = _yardtotal + yardtotal;
   lblDongaTotal.Text = _yardtotal.ToString();
   ///avg total
   lblDongaTotalWgt.Text = totalavg.ToString("0.00");
}

private void GetondateCrush()
{
   int _yardtotal = 0, yardtotal = 0;
   decimal total = 0, _total = 0, todayavg = 0;
   DataTable dt = objWR.GetondateCrushData(getdt);
   if (dt.Rows.Count > 0)
   {
       for (int a = 0; a < dt.Rows.Count; a++)
       {
           if (dt.Rows[a]["m_mode"].ToString() == "1")
           {
               lblCrushDayCart.Text = dt.Rows[a]["NOF"].ToString();
               lblCrushDayCartWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
               int.TryParse(lblCrushDayCart.Text, out yardtotal);
               decimal.TryParse(lblCrushDayCartWgt.Text, out total);
               if (total > 0)
               {
                   todayavg = Math.Round(total / yardtotal, 2);
               }
               lblCrushDayCartAvg.Text = todayavg.ToString("0.00");
           }
           else if (dt.Rows[a]["m_mode"].ToString() == "2")
           {
               lblCrushDayTrolleyS.Text = dt.Rows[a]["NOF"].ToString();
               lblCrushDayTrolleySWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
               int.TryParse(lblCrushDayTrolleyS.Text, out yardtotal);
               decimal.TryParse(lblCrushDayTrolleySWgt.Text, out total);
               if (total > 0)
               {
                   todayavg = Math.Round(total / yardtotal, 2);
               }
               lblCrushDayTrolleySAvg.Text = todayavg.ToString("0.00");
           }
           else if (dt.Rows[a]["m_mode"].ToString() == "3")
           {
               lblCrushDayTrolleyM.Text = dt.Rows[a]["NOF"].ToString();
               lblCrushDayTrolleyMWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
               int.TryParse(lblCrushDayTrolleyM.Text, out yardtotal);
               decimal.TryParse(lblCrushDayTrolleyMWgt.Text, out total);
               if (total > 0)
               {
                   todayavg = Math.Round(total / yardtotal, 2);
               }
               lblCrushDayTrolleyMAvg.Text = todayavg.ToString("0.00");
           }
           else
           {
               lblCrushDayTrolleyL.Text = dt.Rows[a]["NOF"].ToString();
               lblCrushDayTrolleyLWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
               int.TryParse(lblCrushDayTrolleyL.Text, out yardtotal);
               decimal.TryParse(lblCrushDayTrolleyLWgt.Text, out total);
               if (total > 0)
               {
                   todayavg = Math.Round(total / yardtotal, 2);
               }
               lblCrushDayTrolleyLAvg.Text = todayavg.ToString("0.00");
           }

           _yardtotal = _yardtotal + yardtotal;
           _total = _total + total;
       }
   }
   DataRow dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as net_wt from vib_truckdat where CAST(t_date AS DATE) ='" + getdt + "' and t_tare > 0 ", Constr.constr);//and t_centre in (select c_code from vib_centre where c_alloted=1)");
   if (dr != null)
   {
       lblCrushDayCnt.Text = dr["Nof"].ToString();
       lblCrushDayCntWgt.Text = Convert.ToDecimal(dr["Net_wt"]).ToString("0.00");
       int.TryParse(lblCrushDayCnt.Text, out yardtotal);
       decimal.TryParse(lblCrushDayCntWgt.Text, out total);
       if (total > 0)
       {
           todayavg = Math.Round(total / yardtotal, 2);
       }
       lblCrushDayCntAvg.Text = todayavg.ToString("0.00");
   }
   _yardtotal = _yardtotal + yardtotal;
   lblCrushDayTotal.Text = _yardtotal.ToString();
   _total = _total + total;
   lblCrushTotalWgt.Text = _total.ToString();
   if (_total > 0)
   {
       todayavg = Math.Round(_total / _yardtotal, 2);

   }
   lblCrushTotalAvg.Text = todayavg.ToString("0.00");


}

private void GettodayCrush()
{
   int _yardtotal = 0, yardtotal = 0;
   decimal total = 0, _total = 0, todayavg = 0;
   DataTable dt = objWR.GettodayCrushData(getdt);
   if (dt.Rows.Count > 0)
   {
       for (int a = 0; a < dt.Rows.Count; a++)
       {

           if (dt.Rows[a]["m_mode"].ToString() == "1")
           {
               lblCrushToDayCart.Text = dt.Rows[a]["NOF"].ToString();
               lblCrushToDayCartWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
               int.TryParse(lblCrushToDayCart.Text, out yardtotal);
               decimal.TryParse(lblCrushToDayCartWgt.Text, out total);
               if (total > 0)
               {
                   todayavg = Math.Round(total / yardtotal, 2);
               }
               lblCrushToDayCartAvg.Text = todayavg.ToString("0.00");
               ///avg For Token & Gross
               Cavg = todayavg;


           }
           else if (dt.Rows[a]["m_mode"].ToString() == "2")
           {
               lblCrushToDayTrolleyS.Text = dt.Rows[a]["NOF"].ToString();
               lblCrushToDayTrolleySWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
               int.TryParse(lblCrushToDayTrolleyS.Text, out yardtotal);
               decimal.TryParse(lblCrushToDayTrolleySWgt.Text, out total);
               if (total > 0)
               {
                   todayavg = Math.Round(total / yardtotal, 2);
               }
               lblCrushToDayTrolleySAvg.Text = todayavg.ToString("0.00");
               ///avg For Token & Gross
               tsavg = todayavg;
           }
           else if (dt.Rows[a]["m_mode"].ToString() == "3")
           {
               lblCrushToDayTrolleyM.Text = dt.Rows[a]["NOF"].ToString();
               lblCrushToDayTrolleyMWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
               int.TryParse(lblCrushToDayTrolleyM.Text, out yardtotal);
               decimal.TryParse(lblCrushToDayTrolleyMWgt.Text, out total);
               if (total > 0)
               {
                   todayavg = Math.Round(total / yardtotal, 2);
               }
               lblCrushToDayTrolleyMAvg.Text = todayavg.ToString("0.00");
               ///avg For Token & Gross
               tmavg = todayavg;
           }
           else
           {
               lblCrushToDayTrolleyL.Text = dt.Rows[a]["NOF"].ToString();
               lblCrushToDayTrolleyLWgt.Text = Convert.ToDecimal(dt.Rows[a]["Net_wt"]).ToString("0.00");
               int.TryParse(lblCrushToDayTrolleyL.Text, out yardtotal);
               decimal.TryParse(lblCrushToDayTrolleyLWgt.Text, out total);
               if (total > 0)
               {
                   todayavg = Math.Round(total / yardtotal, 2);

               }
               lblCrushToDayTrolleyLAvg.Text = todayavg.ToString("0.00");
               ///avg For Token & Gross
               tlavg = todayavg;
           }

           _yardtotal = _yardtotal + yardtotal;
           _total = _total + total;
       }
   }
   DataRow dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as net_wt from vib_truckdat where CAST(t_date AS DATE) <='" + getdt + "' and t_tare > 0 ", Constr.constr);//and t_centre in (select c_code from vib_centre where c_alloted=1)");
   if (dr != null)
   {
       lblCrushToDayCnt.Text = dr["Nof"].ToString();
       lblCrushToDayCntWgt.Text = Convert.ToDecimal(dr["Net_wt"]).ToString("0.00");
       int.TryParse(lblCrushToDayCnt.Text, out yardtotal);
       decimal.TryParse(lblCrushToDayCntWgt.Text, out total);
       if (total > 0)
       {
           todayavg = Math.Round(total / yardtotal, 2);
       }
       lblCrushToDayCntAvg.Text = todayavg.ToString("0.00");
       ///avg For Token & Gross
       cntavg = todayavg;

   }
   _yardtotal = _yardtotal + yardtotal;
   lblCrushToDayTotal.Text = _yardtotal.ToString();
   _total = _total + total;
   lblCrushTodtTotalWgt.Text = _total.ToString("0.00");
   if (_total > 0)
   {
       todayavg = Math.Round(_total / _yardtotal, 2);
   }
   lblCrushTodtTotalAvg.Text = todayavg.ToString("0.00");
}
*/

        int Hourno = 0; decimal Hourwt = 0;
        int truckno = 0; decimal truckwt = 0;
        decimal Runingtotal = 0;
        decimal T06amTO06pm = 0; decimal T06PmTO06am = 0;
        decimal TotalCrush = 0; decimal Hourly_Crushing = 0; decimal Rate_Of_Crush = 0;
        decimal Exp_Crushing = 0; decimal Temp_Hour_Wt = 0; decimal Temp_Hour_Crushing = 0;
        int NofHour = 0;
        //int a = 0; int b = 0;
        decimal ShiftBWeightSum = 0;
        decimal ShiftCWeightSum = 0;
        private void GethourlyData(string getdt)
        {
            Hourno = 0; Hourwt = 0;
            truckno = 0; truckwt = 0;
            Runingtotal = 0; T06amTO06pm = 0; T06PmTO06am = 0;
            TotalCrush = 0; Hourly_Crushing = 0; Rate_Of_Crush = 0;
            Exp_Crushing = 0; Temp_Hour_Wt = 0; Temp_Hour_Crushing = 0;
            NofHour = 0;
            ShiftBWeightSum = 0; ShiftCWeightSum = 0;

            int shiftStartHour =GetShiftStartHour();

            //for (int i = 6; i < 14; i++)
            //{
            //    int a = i * 100;
            //    int b = (i + 1) * 100;
            for (int i = 6; i < 14; i++)
{
    int queryHour = (shiftStartHour + (i - 6)) % 24;
    int a = queryHour * 100;
    int b = (queryHour + 1) * 100;

                DataRow dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(m_gross-m_tare-M_joona),0) as Net_wt from vib_mill_pur where CAST(m_date AS DATE)='" + getdt + "' and m_centre in (1) and  CAST(m_tare_tm AS NUMERIC) >='" + a + "' and  CAST(m_tare_tm AS NUMERIC) <'" + b + "'", Constr.constr);
                if (dr != null)
                {
                    int.TryParse(dr["Nof"].ToString(), out Hourno);
                    decimal.TryParse(dr["Net_wt"].ToString(), out Hourwt);

                }

                DataRow dr1 = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as Net_wt from vib_truckdat where t_tare >0  and CAST(t_date AS DATE) ='" + getdt + "' and CAST(t_time AS NUMERIC) >='" + a + "' and CAST(t_time AS NUMERIC) <'" + b + "'", Constr.constr);
                if (dr1 != null)
                {
                    int.TryParse(dr1["Nof"].ToString(), out truckno);
                    decimal.TryParse(dr1["Net_wt"].ToString(), out truckwt);

                }

                Hourno = Hourno + truckno;
                Hourwt = Hourwt + truckwt;
                Runingtotal = Runingtotal + Hourwt;
                T06amTO06pm = T06amTO06pm + Hourwt;

                if (Hourwt > 0)
                {
                    NofHour = NofHour + 1;
                    Hourly_Crushing = Hourly_Crushing + Hourwt;
                    Temp_Hour_Wt = Hourwt;
                }

                //if (i == 6)
                //{
                //    lblsftA6wgt.Text = Hourwt.ToString("0.00");
                //    if (Hourwt > 0)
                //    {
                //        lblsftA6RuningTotal.Text = Runingtotal.ToString();
                //    }

                //}
                if (i == 6)
                {
                    lblsftA6wgt.Text = Hourwt.ToString("0.00");
                    lblsftA6RuningTotal.Text = Runingtotal.ToString("0.00");
                }

                //if (i == 7)
                //{
                //    lblsftA7wgt.Text = Hourwt.ToString("0.00");
                //    if (Hourwt > 0)
                //    {
                //        lblsftA7RuningTotal.Text = Runingtotal.ToString();
                //    }

                //}   
                if (i == 7)
                {
                    lblsftA7wgt.Text = Hourwt.ToString("0.00");
                    lblsftA7RuningTotal.Text = Runingtotal.ToString("0.00");
                }


                //if (i == 8)
                //{
                //    lblsftA8wgt.Text = Hourwt.ToString("0.00");
                //    if (Hourwt > 0)
                //    {
                //        lblsftA8RuningTotal.Text = Runingtotal.ToString();
                //    }

                //}
                if (i == 8)
                {
                    lblsftA8wgt.Text = Hourwt.ToString("0.00");
                    lblsftA8RuningTotal.Text = Runingtotal.ToString("0.00");
                }


                //if (i == 9)
                //{
                //    lblsftA9wgt.Text = Hourwt.ToString("0.00");
                //    if (Hourwt > 0)
                //    {
                //        lblsftA9RuningTotal.Text = Runingtotal.ToString();
                //    }

                //}
                if (i == 9)
                {
                    lblsftA9wgt.Text = Hourwt.ToString("0.00");
                    lblsftA9RuningTotal.Text = Runingtotal.ToString("0.00");
                }

                //if (i == 10)
                //{
                //    lblsftA10wgt.Text = Hourwt.ToString("0.00");
                //    if (Hourwt > 0)
                //    {
                //        lblsftA10RuningTotal.Text = Runingtotal.ToString();
                //    }

                //}
                if (i == 10)
                {
                    lblsftA10wgt.Text = Hourwt.ToString("0.00");
                    lblsftA10RuningTotal.Text = Runingtotal.ToString("0.00");
                }

                //if (i == 11)
                //{
                //    lblsftA11wgt.Text = Hourwt.ToString("0.00");
                //    if (Hourwt > 0)
                //    {
                //        lblsftA11RuningTotal.Text = Runingtotal.ToString();
                //    }

                //}
                if (i == 11)
                {
                    lblsftA11wgt.Text = Hourwt.ToString("0.00");
                    lblsftA11RuningTotal.Text = Runingtotal.ToString("0.00");
                }

                //if (i == 12)
                //{
                //    lblsftA12wgt.Text = Hourwt.ToString("0.00");
                //    if (Hourwt > 0)
                //    {
                //        lblsftA12RuningTotal.Text = Runingtotal.ToString();
                //    }

                //}
                if (i == 12)
                {
                    lblsftA12wgt.Text = Hourwt.ToString("0.00");
                    lblsftA12RuningTotal.Text = Runingtotal.ToString("0.00");
                }

                //if (i == 13)
                //{
                //    lblsftA13wgt.Text = Hourwt.ToString("0.00");
                //    if (Hourwt > 0)
                //    {
                //        lblsftA13RuningTotal.Text = Runingtotal.ToString();
                //    }

                //}
                if (i == 13)
                {
                    lblsftA13wgt.Text = Hourwt.ToString("0.00");
                    lblsftA13RuningTotal.Text = Runingtotal.ToString("0.00");
                }




            }
            //TotalCrush = TotalCrush + Runingtotal;
            lblsftAtotalwgt.Text = Runingtotal.ToString("0.00");
            //Runingtotal = 0;

            //for (int i = 14; i < 22; i++)
            //{
            //    int a = i * 100;
            //    int b = (i + 1) * 100;

            for (int i = 14; i < 22; i++)
            {
                int queryHour = (shiftStartHour + 8 + (i - 14)) % 24;
                int a = queryHour * 100;
                int b = (queryHour + 1) * 100;

                DataRow dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(m_gross-m_tare-M_joona),0) as Net_wt from vib_mill_pur where CAST(m_date AS DATE)='" + getdt + "' and m_centre in (1) and CAST(m_tare_tm  AS NUMERIC)  >='" + a + "' and CAST(m_tare_tm  AS NUMERIC)  <'" + b + "'", Constr.constr);
                if (dr != null)
                {
                    int.TryParse(dr["Nof"].ToString(), out Hourno);
                    decimal.TryParse(dr["Net_wt"].ToString(), out Hourwt);

                }

                DataRow dr1 = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),'0.00') as Net_wt from vib_truckdat where t_tare >0  and CAST(t_date AS DATE) ='" + getdt + "' and CAST(t_time AS NUMERIC) >='" + a + "' and CAST(t_time AS NUMERIC) <'" + b + "'", Constr.constr);
                if (dr1 != null)
                {
                    int.TryParse(dr1["Nof"].ToString(), out truckno);
                    decimal.TryParse(dr1["Net_wt"].ToString(), out truckwt);

                }

                Hourno = Hourno + truckno;
                Hourwt = Hourwt + truckwt;
                Runingtotal = Runingtotal + Hourwt;
                
                ShiftBWeightSum = ShiftBWeightSum + Hourwt;

                if (Hourwt > 0)
                {
                    NofHour = NofHour + 1;
                    Hourly_Crushing = Hourly_Crushing + Hourwt;
                    Temp_Hour_Wt = Hourwt;
                }

                if (i == 14)
                {
                 
                    //if (Hourwt > 0)
                    //{
                        lblsftB14wgt.Text = Hourwt.ToString("0.00");
                        lblsftB14RuningTotal.Text = Runingtotal.ToString("0.00");
                    //}

                    T06amTO06pm = T06amTO06pm + Hourwt;

                }

                if (i == 15)

                    //if (Hourwt > 0)
                    //{
                        {
                            lblsftB15wgt.Text = Hourwt.ToString("0.00");

                            lblsftB15RuningTotal.Text = Runingtotal.ToString("0.00");
                    //}

                    T06amTO06pm = T06amTO06pm + Hourwt;
                }
                if (i == 16)
                {
                    //if (Hourwt > 0)
                    //{
                        lblsftB16wgt.Text = Hourwt.ToString("0.00");

                        lblsftB16RuningTotal.Text = Runingtotal.ToString("0.00");
                    //}

                    T06amTO06pm = T06amTO06pm + Hourwt;
                }

                if (i == 17)
                {
                    //if (Hourwt > 0)
                    //{
                        lblsftB17wgt.Text = Hourwt.ToString("0.00");

                        lblsftB17RuningTotal.Text = Runingtotal.ToString("0.00");
                    //}

                    T06amTO06pm = T06amTO06pm + Hourwt;
                    lbl6amTo6pmCrush.Text = T06amTO06pm.ToString("0.00");
                }
                if (i == 18)
                {
                    //if (Hourwt > 0)
                    //{
                        lblsftB18wgt.Text = Hourwt.ToString("0.00");

                        lblsftB18RuningTotal.Text = Runingtotal.ToString("0.00");
                    //}

                    T06PmTO06am = T06PmTO06am + Hourwt;

                }
                if (i == 19)
                {
                    //if (Hourwt > 0)
                    //{
                        lblsftB19wgt.Text = Hourwt.ToString("0.00");

                        lblsftB19RuningTotal.Text = Runingtotal.ToString("0.00");
                    //}
                    T06PmTO06am = T06PmTO06am + Hourwt;
                }
                if (i == 20)
                {
                    //if (Hourwt > 0)
                    //{
                        lblsftB20wgt.Text = Hourwt.ToString("0.00");

                        lblsftB20RuningTotal.Text = Runingtotal.ToString("0.00");
                    //}
                    T06PmTO06am = T06PmTO06am + Hourwt;
                }
                //if (i == 21)
                //{
                //    //if (Hourwt > 0)
                //    //{
                //        lblsftB21wgt.Text = Hourwt.ToString("0.00");

                //        //lblsftB21RuningTotal.Text = Runingtotal.ToString("0.00");
                //        lblsftBtotalwgt.Text = ShiftBWeightSum.ToString("0.00");
                //    //}
                //    T06PmTO06am = T06PmTO06am + Hourwt;
                //}
                if (i == 21)
                {
                    lblsftB21wgt.Text = Hourwt.ToString("0.00");
                    lblsftB21RuningTotal.Text = Runingtotal.ToString("0.00");   // ✅ uncomment karo
                    T06PmTO06am = T06PmTO06am + Hourwt;
                }
            }
            //TotalCrush = TotalCrush + Runingtotal;
            //lblsftBtotalwgt.Text = Runingtotal.ToString("0.00");
            lblsftBtotalwgt.Text = ShiftBWeightSum.ToString("0.00");
            //Runingtotal = 0;
            //    int I = 22;

            /////shift C
            //ShiftC:
            //    int _a = I * 100;
            //    int _b = (I + 1) * 100;
            int I = 22;
            int posC = 0;

        ///shift C
        ShiftC:
            int queryHourC = (shiftStartHour + 16 + posC) % 24;
            int _a = queryHourC * 100;
            int _b = (queryHourC + 1) * 100;

            DataRow _dr = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(m_gross-m_tare-M_joona),0) as Net_wt from vib_mill_pur where CAST(m_date AS DATE)='" + getdt + "' and m_centre in (1) and CAST(m_tare_tm  AS NUMERIC)  >='" + _a + "' and CAST(m_tare_tm  AS NUMERIC)  <'" + _b + "'", Constr.constr);
            if (_dr != null)
            {
                int.TryParse(_dr["Nof"].ToString(), out Hourno);
                decimal.TryParse(_dr["Net_wt"].ToString(), out Hourwt);

            }

            DataRow dr2 = OracleDb.get_DataRow(@"select count(*) as Nof ,ISNULL(sum(t_gross-t_tare-t_joona),0) as Net_wt from vib_truckdat where t_tare >0  and CAST(t_date AS DATE) ='" + getdt + "' and CAST(t_time AS NUMERIC) >='" + _a + "' and CAST(t_time AS NUMERIC) <'" + _b + "'", Constr.constr);
            if (dr2 != null)
            {
                int.TryParse(dr2["Nof"].ToString(), out truckno);
                decimal.TryParse(dr2["Net_wt"].ToString(), out truckwt);

            }

            Hourno = Hourno + truckno;
            Hourwt = Hourwt + truckwt;
            Runingtotal = Runingtotal + Hourwt;
            ShiftCWeightSum = ShiftCWeightSum + Hourwt;

            if (Hourwt > 0)
            {
                NofHour = NofHour + 1;
                Hourly_Crushing = Hourly_Crushing + Hourwt;
                Temp_Hour_Wt = Hourwt;
            }
            if (posC == 0)
            {
                //if (Hourwt > 0)
                //{
                    lblsftC22wgt.Text = Hourwt.ToString("0.00");

                    lblsftC22RuningTotal.Text = Runingtotal.ToString("0.00");
                //}

                T06PmTO06am = T06PmTO06am + Hourwt;

            }

            if (posC == 1)
            {
                //if (Hourwt > 0)
                //{
                    lblsftC23wgt.Text = Hourwt.ToString("0.00");

                    lblsftC23RuningTotal.Text = Runingtotal.ToString("0.00");
                //}

                T06PmTO06am = T06PmTO06am + Hourwt;
            }
            if (posC == 2)
            {
                //if (Hourwt > 0)
                //{
                    lblsftC0wgt.Text = Hourwt.ToString("0.00");
  //}
                    lblsftC0RuningTotal.Text = Runingtotal.ToString("0.00");
              

                T06PmTO06am = T06PmTO06am + Hourwt;
            }

            //if (posC== 3)
            //{
            //    lblsftC1wgt.Text = Hourwt.ToString("0.00");
            //    //if (Hourwt > 0)
            //    //{
            //        lblsftC1RuningTotal.Text = Runingtotal.ToString();
            //    //}

            //    T06PmTO06am = T06PmTO06am + Hourwt;
            //    lbl6amTo6pmCrush.Text = T06amTO06pm.ToString("0.00");
            //}''

            if (posC == 3)
{
    lblsftC1wgt.Text = Hourwt.ToString("0.00");
    lblsftC1RuningTotal.Text = Runingtotal.ToString("0.00");
    T06PmTO06am = T06PmTO06am + Hourwt;
    lbl6amTo6pmCrush.Text = T06amTO06pm.ToString("0.00");
}
            if (posC == 4)
            {
                //if (Hourwt > 0)
                //{
                    lblsftC2wgt.Text = Hourwt.ToString("0.00");

                    lblsftC2RuningTotal.Text = Runingtotal.ToString("0.00");
                //}

                T06PmTO06am = T06PmTO06am + Hourwt;

            }
            if ( posC== 5)
            {
                //if (Hourwt > 0)
                //{
                    lblsftC3wgt.Text = Hourwt.ToString("0.00");

                    lblsftC3RuningTotal.Text = Runingtotal.ToString("0.00");
                //}
                T06PmTO06am = T06PmTO06am + Hourwt;
            }
            if (posC == 6)
            {
                //if (Hourwt > 0)
                //{
                    lblsftC4wgt.Text = Hourwt.ToString("0.00");

                    lblsftC4RuningTotal.Text = Runingtotal.ToString("0.00");
                //}
                T06PmTO06am = T06PmTO06am + Hourwt;
            }
            if (posC== 7)
            {
                //if (Hourwt > 0)
                ////{
                    lblsftC5wgt.Text = Hourwt.ToString("0.00");

                    lblsftC5RuningTotal.Text = Runingtotal.ToString("0.00");
                //}
                T06PmTO06am = T06PmTO06am + Hourwt;
            }

            //I = I + 1;
            //if (I == 24)
            //{
            //    I = 0;
            //}
            //if (I != 6)
            //{
            //    goto ShiftC;
            //}
            I = I + 1;
            if (I == 24)
            {
                I = 0;
            }
            posC = posC + 1;
            if (posC < 8)
            {
                goto ShiftC;
            }

            //TotalCrush = TotalCrush + Runingtotal;
            //TotalCrush = Runingtotal;
            //lblsftCtotalwgt.Text = Runingtotal.ToString("0.00");
            
            TotalCrush = Runingtotal;
            //lblsftCtotalwgt.Text = lblsftC5RuningTotal.Text;
            lblsftCtotalwgt.Text = ShiftCWeightSum.ToString("0.00");
            Rate_Of_Crush = 0;
            Exp_Crushing = 0;
            Temp_Hour_Crushing = Hourly_Crushing;
            if (NofHour > 1 && NofHour < 24)
            {
                NofHour = NofHour - 1;
                Temp_Hour_Crushing = Hourly_Crushing - Temp_Hour_Wt;
            }
            if (NofHour > 0)
            {
                decimal TempRateCrush = (Temp_Hour_Crushing / NofHour);
                Rate_Of_Crush = Math.Round(TempRateCrush, 2);
                decimal Tempcrush = (Temp_Hour_Crushing * 24) / NofHour;
                Exp_Crushing = Math.Round(Tempcrush, 2);
            }
            lblRateCrush.Text = Rate_Of_Crush.ToString("0.00");
            lblExpectedCrush.Text = Exp_Crushing.ToString("0.00");
            lbl6pmTo6amCrush.Text = T06PmTO06am.ToString("0.00");
            lbltotalcrush.Text = TotalCrush.ToString("0.00");
            Runingtotal = 0;
            //////Yesterday Crush
            DateTime _yesdt = Convert.ToDateTime(getdt).AddDays(-1);
            string dt = _yesdt.ToString("dd-MMM-yyyy");
            string _yesterday_Purchase = OracleDb.get_String(@"select ISNULL(sum(m_gross-m_tare-m_joona),0) from vib_mill_pur where CAST(m_date AS DATE) ='" + dt + "' and m_centre in (1) ", Constr.constr);
            string _yesterday_Rcpt = OracleDb.get_String(@"select ISNULL(sum(t_gross-t_tare-t_joona),0) from vib_truckdat where t_tare > 0 and CAST(t_date AS DATE) = '" + dt + "'", Constr.constr);
            decimal _Purchase = 0; decimal _yesterdayRept = 0;
            decimal.TryParse(_yesterday_Purchase.ToString(), out _Purchase);
            decimal.TryParse(_yesterday_Rcpt.ToString(), out _yesterdayRept);
            decimal YesterdayTotal = (_yesterdayRept + _Purchase);
            lblyesterday.Text = YesterdayTotal.ToString("0.00");

            //int millNof; decimal millWgt;
            //GetDailyCountWeight(dt, "MILL", out millNof, out millWgt);

            //int truckNof; decimal truckWgt;
            //GetDailyCountWeight(dt, "TRUCK", out truckNof, out truckWgt);

            //decimal YesterdayTotall = millWgt + truckWgt;



        }



        // ---------------- Helper Pad functions ----------------
        private string Pad(string val, int width)
        {
            if (val == null) val = "";
            val = val.Trim();
            if (val.Length > width) return val.Substring(0, width);
            return val.PadLeft(width);
        }

        private string PadL(string val, int width)
        {
            if (val == null) val = "";
            val = val.Trim();
            if (val.Length > width) return val.Substring(0, width);
            return val.PadRight(width);
        }

        private void AppendModeRow(StringBuilder strb, string mode,
            string yNo, string yWgt, string dNo, string dWgt,
            string onNo, string onWgt, string onAvg,
            string toNo, string toWgt, string toAvg)
        {
            strb.Append(PadL(mode, 14)
                + Pad(yNo, 6) + Pad(yWgt, 13)
                + Pad(dNo, 8) + Pad(dWgt, 13)
                + Pad(onNo, 8) + Pad(onWgt, 13) + Pad(onAvg, 9)
                + Pad(toNo, 8) + Pad(toWgt, 14) + Pad(toAvg, 9));
            strb.Append("\r\n");
        }

        private void AppendHourRow(StringBuilder strb,
            string rangeA, string wgtA, string totA,
            string rangeB, string wgtB, string totB,
            string rangeC, string wgtC, string totC)
        {
            strb.Append(PadL(rangeA, 14) + Pad(wgtA, 13) + Pad(totA, 13) + "   "
                + PadL(rangeB, 14) + Pad(wgtB, 13) + Pad(totB, 13) + "   "
                + PadL(rangeC, 16) + Pad(wgtC, 13) + Pad(totC, 13));
            strb.Append("\r\n");
        }

        // ---------------- Main Report Generator ----------------
        private void GenerateTextReport()
        {
            StringBuilder strb = new StringBuilder();

            string crushDate = dateTimePicker1.Value.ToString("dd/MM/yyyy");
            string time = lbltime.Text;

            strb.Append("\r\n");
            strb.Append("".PadRight(45) + "HOURLY CRUSHING REPORT");
            strb.Append("\r\n\r\n");
            strb.Append("Crushing Date : " + crushDate + "".PadRight(10) + "Time : " + time);
            strb.Append("\r\n");
            strb.Append("".PadRight(135, '='));
            strb.Append("\r\n");

            // ---------------- TABLE 1 : Mode wise (dataGridView1 se) ----------------
            strb.Append(PadL("Mode", 14)
                + PadL("<-- Out Yard -->", 19)
                + PadL("<-- At Donga -->", 21)
                + PadL("<----- OnDate Crushed ----->", 30)
                + PadL("<------ ToDate Crushed ------>", 31));
            strb.Append("\r\n");
            strb.Append(PadL("", 14)
                + Pad("No.", 6) + Pad("Weight", 13)
                + Pad("No.", 8) + Pad("Weight", 13)
                + Pad("No.", 8) + Pad("Weight", 13) + Pad("Avg.", 9)
                + Pad("No.", 8) + Pad("Weight", 14) + Pad("Avg.", 9));
            strb.Append("\r\n");
            strb.Append("".PadRight(135, '-'));
            strb.Append("\r\n");

            // Grid ke saare rows ko loop karke print karo (mode-wise + total row)
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string modeName = row.Cells["MD_NAME"].Value?.ToString() ?? "";

                string yNo = row.Cells["Nof"].Value?.ToString() ?? "0";
                string yWgt = row.Cells["Wt"].Value?.ToString() ?? "0.00";
                string dNo = row.Cells["gross"].Value?.ToString() ?? "0";
                string dWgt = row.Cells["gWt"].Value?.ToString() ?? "0.00";
                string onNo = row.Cells["ondatecount"].Value?.ToString() ?? "0";
                string onWgt = row.Cells["ondateNet_wt"].Value?.ToString() ?? "0.00";
                string onAvg = row.Cells["ondateavg"].Value?.ToString() ?? "0.00";
                string toNo = row.Cells["todatecount"].Value?.ToString() ?? "0";
                string toWgt = row.Cells["todateNet_wt"].Value?.ToString() ?? "0.00";
                string toAvg = row.Cells["todateavg"].Value?.ToString() ?? "0.00";

                AppendModeRow(strb, modeName,
                    yNo, yWgt, dNo, dWgt,
                    onNo, onWgt, onAvg,
                    toNo, toWgt, toAvg);

                // TOTAL row se pehle ek separator line
                if (modeName.Trim() == "TOTAL:")
                {
                    // total row ke baad kuch nahi, ye last row hi hai
                }
            }

            strb.Append("".PadRight(135, '='));
            strb.Append("\r\n\r\n");

            // ---------------- TABLE 2 : Hourly Shift wise ----------------
            int shiftStartHour = GetShiftStartHour();
            strb.Append(PadL(label46.Text, 14) + PadL(FormatHour(shiftStartHour) + " To " + FormatHour(shiftStartHour + 8), 26)
                + "   " + PadL(label64.Text, 14) + PadL(FormatHour(shiftStartHour + 8) + " To " + FormatHour(shiftStartHour + 16), 26)
                + "   " + PadL(label80.Text, 16) + PadL(FormatHour(shiftStartHour + 16) + " To " + FormatHour(shiftStartHour), 26));
            strb.Append("\r\n");
            strb.Append(PadL("", 14) + Pad("Weight", 13) + Pad("Total", 13)
                + "   " + PadL("", 14) + Pad("Weight", 13) + Pad("Total", 13)
                + "   " + PadL("", 16) + Pad("Weight", 13) + Pad("Total", 13));
            strb.Append("\r\n");
            strb.Append("".PadRight(135, '-'));
            strb.Append("\r\n");

            AppendHourRow(strb, label54.Text, lblsftA6wgt.Text, lblsftA6RuningTotal.Text,
                                 label70.Text, lblsftB14wgt.Text, lblsftB14RuningTotal.Text,
                                 lbl10.Text, lblsftC22wgt.Text, lblsftC22RuningTotal.Text);

            AppendHourRow(strb, label55.Text, lblsftA7wgt.Text, lblsftA7RuningTotal.Text,
                                 label71.Text, lblsftB15wgt.Text, lblsftB15RuningTotal.Text,
                                 lbl11.Text, lblsftC23wgt.Text, lblsftC23RuningTotal.Text);

            AppendHourRow(strb, label56.Text, lblsftA8wgt.Text, lblsftA8RuningTotal.Text,
                                 label72.Text, lblsftB16wgt.Text, lblsftB16RuningTotal.Text,
                                 lbl0.Text, lblsftC0wgt.Text, lblsftC0RuningTotal.Text);

            AppendHourRow(strb, label57.Text, lblsftA9wgt.Text, lblsftA9RuningTotal.Text,
                                 label73.Text, lblsftB17wgt.Text, lblsftB17RuningTotal.Text,
                                 lbl1.Text, lblsftC1wgt.Text, lblsftC1RuningTotal.Text);

            AppendHourRow(strb, label58.Text, lblsftA10wgt.Text, lblsftA10RuningTotal.Text,
                                 label74.Text, lblsftB18wgt.Text, lblsftB18RuningTotal.Text,
                                 lbl2.Text, lblsftC2wgt.Text, lblsftC2RuningTotal.Text);

            AppendHourRow(strb, label59.Text, lblsftA11wgt.Text, lblsftA11RuningTotal.Text,
                                 label75.Text, lblsftB19wgt.Text, lblsftB19RuningTotal.Text,
                                 lbl3.Text, lblsftC3wgt.Text, lblsftC3RuningTotal.Text);

            AppendHourRow(strb, label60.Text, lblsftA12wgt.Text, lblsftA12RuningTotal.Text,
                                 label76.Text, lblsftB20wgt.Text, lblsftB20RuningTotal.Text,
                                 lbl4.Text, lblsftC4wgt.Text, lblsftC4RuningTotal.Text);

            AppendHourRow(strb, label61.Text, lblsftA13wgt.Text, lblsftA13RuningTotal.Text,
                                 label77.Text, lblsftB21wgt.Text, lblsftB21RuningTotal.Text,
                                 lbl5.Text, lblsftC5wgt.Text, lblsftC5RuningTotal.Text);

            strb.Append("".PadRight(135, '-'));
            strb.Append("\r\n");
            strb.Append(PadL("Total :", 14) + Pad(lblsftAtotalwgt.Text, 26)
                + "   " + PadL("", 14) + Pad(lblsftBtotalwgt.Text, 26)
                + "   " + PadL("", 16) + Pad(lblsftCtotalwgt.Text, 26));
            strb.Append("\r\n");
            strb.Append("".PadRight(135, '='));
            strb.Append("\r\n\r\n");

            // ---------------- Details Section ----------------
            strb.Append(PadL("Rate Of Crush", 25) + Pad(lblRateCrush.Text, 15)
                + "        " + PadL("Expected Cane Crush (AVG) :", 30) + Pad(lblExpectedCrush.Text, 15));
            strb.Append("\r\n");
            strb.Append(PadL(label100.Text, 25) + Pad(lbl6amTo6pmCrush.Text, 15)
                + "        " + PadL(label101.Text, 30) + Pad(lbl6pmTo6amCrush.Text, 15));
            strb.Append("\r\n");
            strb.Append(PadL("Total Crushed", 25) + Pad(lbltotalcrush.Text, 15));
            strb.Append("\r\n");
            strb.Append(PadL("Crush Yesterday", 25) + Pad(lblyesterday.Text, 15));
            strb.Append("\r\n");

            // -------- Write file & show in frmTextReport --------
            try
            {
                string fileName = "Hourly Crushing Report.txt";
                FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                fs.SetLength(0);
                StreamWriter sw = new StreamWriter(fs);
                sw.Write(strb);
                sw.Close();
                fs.Close();

                frmTextReport frm = new frmTextReport(fileName, strb.ToString());
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Print_Report(object sender, EventArgs e)
        {
            GenerateTextReport();

        }



        //private void GetFormat()
        //{
        //    lbltime.Text = OracleDb.get_String(@"select Format(GETDATE(),'HH:mm AM')", Constr.constr);
        //    //token
        //    lblYardcart.Text = "    0"; lblYardcartWgt.Text = "    0.00";
        //    lblYardTrolleyS.Text = "    0"; lblYardTrolleySWgt.Text = "    0.00";
        //    lblYardTrolleyM.Text = "    0"; lblYardTrolleyMWgt.Text = "    0.00";
        //    lblYardTrolleyL.Text = "    0"; lblYardTrolleyLWgt.Text = "    0.00";
        //    lblYardcnt.Text = "    0"; lblYardcntWgt.Text = "    0.00";
        //    lblYardcnt2.Text = "    0"; lblYardcnt2Wgt.Text = "    0.00";
        //    lblYardTotal.Text = "    0"; lblYardTotalWgt.Text = "    0.00";

        //    //Gross
        //    lblDongacnt2.Text = "    0"; lblDongacnt2Wgt.Text = "    0.00";
        //    lblDongaCnt.Text = "    0"; lblDongacntWgt.Text = "    0.00";
        //    lblDongaTrolleyL.Text = "    0"; lblDongaTrolleyLWgt.Text = "    0.00";
        //    lblDongaTrolleyM.Text = "    0"; lblDongaTrolleyMWgt.Text = "    0.00";
        //    lblDongaTrolleyS.Text = "    0"; lblDongaTrolleySWgt.Text = "    0.00";
        //    lblDongacart.Text = "    0"; lblDongaCartWgt.Text = "    0.00";
        //    lblDongaTotal.Text = "    0"; lblDongaTotalWgt.Text = "    0.00";

        //    //Ondate
        //    lblCrushDayCnt2.Text = "    0"; lblCrushDayCnt2Wgt.Text = "    0.00"; lblCrushDayCartAvg.Text = "    0.00";
        //    lblCrushDayCnt.Text = "    0"; lblCrushDayCntWgt.Text = "    0.00"; lblCrushDayTrolleySAvg.Text = "    0.00";
        //    lblCrushDayTrolleyL.Text = "    0"; lblCrushDayTrolleyLWgt.Text = "    0.00"; lblCrushDayTrolleyMAvg.Text = "    0.00";
        //    lblCrushDayTrolleyM.Text = "    0"; lblCrushDayTrolleyMWgt.Text = "    0.00"; lblCrushDayTrolleyLAvg.Text = "    0.00";
        //    lblCrushDayTrolleyS.Text = "    0"; lblCrushDayTrolleySWgt.Text = "    0.00"; lblCrushDayCntAvg.Text = "    0.00";
        //    lblCrushDayCart.Text = "    0"; lblCrushDayCartWgt.Text = "    0.00"; lblCrushDayCnt2Avg.Text = "    0.00";
        //    lblCrushDayTotal.Text = "    0"; lblCrushTotalWgt.Text = "    0.00"; lblCrushTotalAvg.Text = "    0.00";

        //    //Todate
        //    lblCrushToDayCnt2.Text = "    0"; lblCrushToDayCnt2Wgt.Text = "    0.00"; lblCrushToDayCnt2Avg.Text = "    0.00";
        //    lblCrushToDayCnt.Text = "    0"; lblCrushToDayCntWgt.Text = "    0.00"; lblCrushToDayCntAvg.Text = "    0.00";
        //    lblCrushToDayTrolleyL.Text = "    0"; lblCrushToDayTrolleyLWgt.Text = "    0.00"; lblCrushToDayTrolleyLAvg.Text = "    0.00";
        //    lblCrushToDayTrolleyM.Text = "    0"; lblCrushToDayTrolleyMWgt.Text = "    0.00"; lblCrushToDayTrolleyMAvg.Text = "    0.00";
        //    lblCrushToDayTrolleyS.Text = "    0"; lblCrushToDayTrolleySWgt.Text = "    0.00"; lblCrushToDayTrolleySAvg.Text = "    0.00";
        //    lblCrushToDayCart.Text = "    0"; lblCrushToDayCartWgt.Text = "    0.00"; lblCrushToDayCartAvg.Text = "    0.00";
        //    lblCrushToDayTotal.Text = "    0"; lblCrushTodtTotalWgt.Text = "    0.00"; lblCrushTodtTotalAvg.Text = "    0.00";

        //    // 06 AM TO 02 PM                     ToDate
        //    lblsftA6wgt.Text = "    0.00"; lblsftA13RuningTotal.Text = "    0.00";
        //    lblsftA7wgt.Text = "    0.00"; lblsftA12RuningTotal.Text = "    0.00";
        //    lblsftA8wgt.Text = "    0.00"; lblsftA11RuningTotal.Text = "    0.00";
        //    lblsftA9wgt.Text = "    0.00"; lblsftA10RuningTotal.Text = "    0.00";
        //    lblsftA10wgt.Text = "    0.00"; lblsftA9RuningTotal.Text = "    0.00";
        //    lblsftA11wgt.Text = "    0.00"; lblsftA8RuningTotal.Text = "    0.00";
        //    lblsftA12wgt.Text = "    0.00"; lblsftA7RuningTotal.Text = "    0.00";
        //    lblsftA13wgt.Text = "    0.00"; lblsftA6RuningTotal.Text = "    0.00";
        //    lblsftAtotalwgt.Text = "    0.00";

        //    // 02 PM TO 10 PM                     ToDate
        //    lblsftB21wgt.Text = "    0.00"; lblsftB21RuningTotal.Text = "    0.00";
        //    lblsftB20wgt.Text = "    0.00"; lblsftB20RuningTotal.Text = "    0.00";
        //    lblsftB19wgt.Text = "    0.00"; lblsftB19RuningTotal.Text = "    0.00";
        //    lblsftB18wgt.Text = "    0.00"; lblsftB18RuningTotal.Text = "    0.00";
        //    lblsftB17wgt.Text = "    0.00"; lblsftB17RuningTotal.Text = "    0.00";
        //    lblsftB16wgt.Text = "    0.00"; lblsftB16RuningTotal.Text = "    0.00";
        //    lblsftB15wgt.Text = "    0.00"; lblsftB15RuningTotal.Text = "    0.00";
        //    lblsftB14wgt.Text = "    0.00"; lblsftB14RuningTotal.Text = "    0.00";
        //    lblsftBtotalwgt.Text = "    0.00";

        //    // 02 PM TO 10 PM                     ToDate
        //    lblsftC5wgt.Text = "    0.00"; lblsftC5RuningTotal.Text = "    0.00";
        //    lblsftC4wgt.Text = "    0.00"; lblsftC4RuningTotal.Text = "    0.00";
        //    lblsftC3wgt.Text = "    0.00"; lblsftC3RuningTotal.Text = "    0.00";
        //    lblsftC2wgt.Text = "    0.00"; lblsftC2RuningTotal.Text = "    0.00";
        //    lblsftC1wgt.Text = "    0.00"; lblsftC1RuningTotal.Text = "    0.00";
        //    lblsftC0wgt.Text = "    0.00"; lblsftC0RuningTotal.Text = "    0.00";
        //    lblsftC23wgt.Text = "    0.00"; lblsftC23RuningTotal.Text = "    0.00";
        //    lblsftC22wgt.Text = "    0.00"; lblsftC22RuningTotal.Text = "    0.00";
        //    lblsftCtotalwgt.Text = "    0.00";

        //    //details
        //    lblRateCrush.Text = "    0.00"; lblExpectedCrush.Text = "    0.00";
        //    lbl6amTo6pmCrush.Text = "    0.00"; lbl6pmTo6amCrush.Text = "    0.00";
        //    lbltotalcrush.Text = "    0.00";
        //    if (IsReferesh)
        //    {
        //        #region Label Update
        //        lblYardcart.Update(); lblYardcartWgt.Update();
        //        lblYardTrolleyS.Update(); lblYardTrolleySWgt.Update();
        //        lblYardTrolleyM.Update(); lblYardTrolleyMWgt.Update();
        //        lblYardTrolleyL.Update(); lblYardTrolleyLWgt.Update();
        //        lblYardcnt.Update(); lblYardcntWgt.Update();
        //        lblYardcnt2.Update(); lblYardcnt2Wgt.Update();
        //        lblYardTotal.Update(); lblYardTotalWgt.Update();

        //        //Gross
        //        lblDongacnt2.Update(); lblDongacnt2Wgt.Update();
        //        lblDongaCnt.Update(); lblDongacntWgt.Update();
        //        lblDongaTrolleyL.Update(); lblDongaTrolleyLWgt.Update();
        //        lblDongaTrolleyM.Update(); lblDongaTrolleyMWgt.Update();
        //        lblDongaTrolleyS.Update(); lblDongaTrolleySWgt.Update();
        //        lblDongacart.Update(); lblDongaCartWgt.Update();
        //        lblDongaTotal.Update(); lblDongaTotalWgt.Update();

        //        //Ondate
        //        lblCrushDayCnt2.Update(); lblCrushDayCnt2Wgt.Update(); lblCrushDayCartAvg.Update();
        //        lblCrushDayCnt.Update(); lblCrushDayCntWgt.Update(); lblCrushDayTrolleySAvg.Update();
        //        lblCrushDayTrolleyL.Update(); lblCrushDayTrolleyLWgt.Update(); lblCrushDayTrolleyMAvg.Update();
        //        lblCrushDayTrolleyM.Update(); lblCrushDayTrolleyMWgt.Update(); lblCrushDayTrolleyLAvg.Update();
        //        lblCrushDayTrolleyS.Update(); lblCrushDayTrolleySWgt.Update(); lblCrushDayCntAvg.Update();
        //        lblCrushDayCart.Update(); lblCrushDayCartWgt.Update(); lblCrushDayCnt2Avg.Update();
        //        lblCrushDayTotal.Update(); lblCrushTotalWgt.Update(); lblCrushTotalAvg.Update();

        //        //Todate
        //        lblCrushToDayCnt2.Update(); lblCrushToDayCnt2Wgt.Update(); lblCrushToDayCnt2Avg.Update();
        //        lblCrushToDayCnt.Update(); lblCrushToDayCntWgt.Update(); lblCrushToDayCntAvg.Update();
        //        lblCrushToDayTrolleyL.Update(); lblCrushToDayTrolleyLWgt.Update(); lblCrushToDayTrolleyLAvg.Update();
        //        lblCrushToDayTrolleyM.Update(); lblCrushToDayTrolleyMWgt.Update(); lblCrushToDayTrolleyMAvg.Update();
        //        lblCrushToDayTrolleyS.Update(); lblCrushToDayTrolleySWgt.Update(); lblCrushToDayTrolleySAvg.Update();
        //        lblCrushToDayCart.Update(); lblCrushToDayCartWgt.Update(); lblCrushToDayCartAvg.Update();
        //        lblCrushToDayTotal.Update(); lblCrushTodtTotalWgt.Update(); lblCrushTodtTotalAvg.Update();

        //        // 06 AM TO 02 PM                     ToDate
        //        lblsftA6wgt.Update(); lblsftA13RuningTotal.Update();
        //        lblsftA7wgt.Update(); lblsftA12RuningTotal.Update();
        //        lblsftA8wgt.Update(); lblsftA11RuningTotal.Update();
        //        lblsftA9wgt.Update(); lblsftA10RuningTotal.Update();
        //        lblsftA10wgt.Update(); lblsftA9RuningTotal.Update();
        //        lblsftA11wgt.Update(); lblsftA8RuningTotal.Update();
        //        lblsftA12wgt.Update(); lblsftA7RuningTotal.Update();
        //        lblsftA13wgt.Update(); lblsftA6RuningTotal.Update();
        //        lblsftAtotalwgt.Update();

        //        // 02 PM TO 10 PM                     ToDate
        //        lblsftB21wgt.Update(); lblsftB21RuningTotal.Update();
        //        lblsftB20wgt.Update(); lblsftB20RuningTotal.Update();
        //        lblsftB19wgt.Update(); lblsftB19RuningTotal.Update();
        //        lblsftB18wgt.Update(); lblsftB18RuningTotal.Update();
        //        lblsftB17wgt.Update(); lblsftB17RuningTotal.Update();
        //        lblsftB16wgt.Update(); lblsftB16RuningTotal.Update();
        //        lblsftB15wgt.Update(); lblsftB15RuningTotal.Update();
        //        lblsftB14wgt.Update(); lblsftB14RuningTotal.Update();
        //        lblsftBtotalwgt.Update();

        //        // 02 PM TO 10 PM                     ToDate
        //        lblsftC5wgt.Update(); lblsftC5RuningTotal.Update();
        //        lblsftC4wgt.Update(); lblsftC4RuningTotal.Update();
        //        lblsftC3wgt.Update(); lblsftC3RuningTotal.Update();
        //        lblsftC2wgt.Update(); lblsftC2RuningTotal.Update();
        //        lblsftC1wgt.Update(); lblsftC1RuningTotal.Update();
        //        lblsftC0wgt.Update(); lblsftC0RuningTotal.Update();
        //        lblsftC23wgt.Update(); lblsftC23RuningTotal.Update();
        //        lblsftC22wgt.Update(); lblsftC22RuningTotal.Update();
        //        lblsftCtotalwgt.Update();

        //        //details
        //        lblRateCrush.Update(); lblExpectedCrush.Update();
        //        lbl6amTo6pmCrush.Update(); lbl6pmTo6amCrush.Update();
        //        lbltotalcrush.Update();
        //        #endregion
        //    }


        //   // Thread.Sleep(500);
        //}

        private void button1_Click(object sender, EventArgs e)//refresh
        {
            IsReferesh = true;
            GetReportdt();
            SetShiftHeadings();
            SetShiftRowLabels();
            dateTimePicker1.Value = Convert.ToDateTime(getdt.ToString());
            GetData();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                timer1.Stop();
                GetReportdt();
                SetShiftHeadings();
                SetShiftRowLabels();
                GetData();
                dateTimePicker1.Value = Convert.ToDateTime(getdt.ToString());
                lbltime.Text = OracleDb.get_String(@"select Format(GETDATE(),'HH:mm')", Constr.constr);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                timer1.Interval = 1000 * 300;
                timer1.Start();
            }
        }



        //public int i { get; set; }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            getdt = dateTimePicker1.Value.ToString("dd-MMM-yyyy");
            button1.Focus();
            GetData();
        }

        private void lbltime_TextChanged(object sender, EventArgs e)
        {
            //string closetime = DateTime.Now.ToString("HHmm");
            //int _close = 0;
            //int.TryParse(closetime.ToString(), out _close);
            //if (_close == _time)
            //{
            //    GetReportdt();
            //    dateTimePicker1.Value = Convert.ToDateTime(getdt.ToString()); 
            //}
        }
        private int GetShiftStartHour()
        {
            return GWControl.CheDateTime.Hours;
        }
        private string FormatHour(int hour24)
        {
            hour24 = ((hour24 % 24) + 24) % 24;
            string ampm = (hour24 < 12) ? "AM" : "PM";
            int h12 = hour24 % 12;
            if (h12 == 0) h12 = 12;
            return h12.ToString() + " " + ampm;
        }
        private void SetShiftHeadings()
        {
            int shiftStartHour = GetShiftStartHour();

            label46.Text = "Shift B";
            label64.Text = "Shift C";
            label80.Text = "Shift A";

            int aStart = shiftStartHour;
            int aEnd = (shiftStartHour + 8) % 24;
            int bStart = aEnd;
            int bEnd = (shiftStartHour + 16) % 24;
            int cStart = bEnd;
            int cEnd = shiftStartHour;

            label49.Text = "< ----- " + FormatHour(aStart) + " To " + FormatHour(aEnd) + " ----->";
            label67.Text = "< ----- " + FormatHour(bStart) + " To " + FormatHour(bEnd) + " ----->";
            label83.Text = "< ----- " + FormatHour(cStart) + " To " + FormatHour(cEnd) + " ----->";

            // ---- naya add kiya ----
            int half1Start = shiftStartHour;
            int half1End = (shiftStartHour + 12) % 24;
            int half2Start = half1End;
            int half2End = shiftStartHour;

            label100.Text = " " + FormatHour(half1Start) + "  TO   " + FormatHour(half1End);
            label101.Text = " " + FormatHour(half2Start) + "  TO   " + FormatHour(half2End);
        }
        private void SetShiftRowLabels()
        {
            int shiftStartHour = GetShiftStartHour();

            Label[] shiftALabels = { label54, label55, label56, label57, label58, label59, label60, label61 };
            Label[] shiftBLabels = { label70, label71, label72, label73, label74, label75, label76, label77 };
            Label[] shiftCLabels = { lbl10, lbl11, lbl0, lbl1, lbl2, lbl3, lbl4, lbl5 };

            SetHourRangeLabels(shiftALabels, shiftStartHour);
            SetHourRangeLabels(shiftBLabels, (shiftStartHour + 8) % 24);
            SetHourRangeLabels(shiftCLabels, (shiftStartHour + 16) % 24);
        }
        private void SetHourRangeLabels(Label[] labels, int startHour)
        {
            for (int idx = 0; idx < labels.Length; idx++)
            {
                int h1 = (startHour + idx) % 24;
                int h2 = (h1 + 1) % 24;
                labels[idx].Text = FormatHour(h1) + " To " + FormatHour(h2);
            }
        }
        private void GetDailyCountWeight(string getdt, string sourceType, out int nof, out decimal wgt)
        {
            nof = 0;
            wgt = 0;

            if (sourceType == "MILL")
            {
                DataRow dr = OracleDb.get_DataRow(
                    @"select count(*) as Nof ,ISNULL(sum(m_gross - m_tare - M_joona), 0) as Net_wt 
              from vib_mill_pur 
              where CAST(m_date AS DATE) = '" + getdt + @"' 
              and m_centre in (1)", Constr.constr);
                if (dr != null)
                {
                    int.TryParse(dr["Nof"].ToString(), out nof);
                    decimal.TryParse(dr["Net_wt"].ToString(), out wgt);
                }
            }
            else if (sourceType == "TRUCK")
            {
                DataRow dr = OracleDb.get_DataRow(
                    @"select count(*) as Nof ,ISNULL(sum(t_gross - t_tare - t_joona), 0) as Net_wt 
              from vib_truckdat 
              where t_tare > 0 
              and CAST(t_date AS DATE) = '" + getdt + "'", Constr.constr);
                if (dr != null)
                {
                    int.TryParse(dr["Nof"].ToString(), out nof);
                    decimal.TryParse(dr["Net_wt"].ToString(), out wgt);
                }
            }
        }

    }
}
