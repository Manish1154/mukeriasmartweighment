using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.oracle;

namespace VibrantLib.Classes.Weighment
{
    public class WReport
    {
        public DataTable getTOTALqty(string getdt)
        {
            return OracleDb.get_Dataset(@"Select sum(M_gross+M_Tare+M_joona)as Centreqty,count(m_centre)as Totalcentre from vib_mill_pur Where M_centre!=100 and CAST(m_date AS DATE)<='" + getdt + "'", Constr.constr).Tables[0];
        }
        public DataTable GetYardbalance()
        {
            return OracleDb.get_Dataset(@"select md_code_grp as tk_mode, count(*) as Nof  from vib_token left join vib_modes on md_code =tk_mode group by md_code_grp order by tk_mode", Constr.constr).Tables[0];

        }
        public DataTable GetYardbalanceupdated()
        {
            return OracleDb.get_Dataset(@"select md_code_grp as tk_mode, count(*) as Nof,g_soc_cd from vib_token left join vib_modes on md_code =tk_mode join vib_grower on tk_grower=g_code and tk_vill=g_vill group by md_code_grp,g_soc_cd order by tk_mode", Constr.constr).Tables[0];

        }
        public DataTable GetGrossData()
        {
            return OracleDb.get_Dataset(@"select md_code_grp as gr_mode,count(*)as Nof from vib_Gross left join vib_Modes on gr_mode = md_code group by md_code_grp  order by gr_mode", Constr.constr).Tables[0];

        }

        public DataTable GetGrossDataUPDATED()
        {
            return OracleDb.get_Dataset(@"select md_code_grp as gr_mode,count(*)as Nof ,g_soc_cd from vib_Gross left join vib_Modes on gr_mode = md_code  join vib_grower on GR_growr=g_code and GR_vill=g_vill group by md_code_grp,g_soc_cd  order by gr_mode", Constr.constr).Tables[0];

        }
        public DataTable GetondateCrushData(string getdt)
        {
            return OracleDb.get_Dataset(@"select md_code_grp as M_mode,count(*) as Nof, ISNULL(sum(m_gross-m_tare-m_joona),0) as Net_wt from vib_mill_pur left join vib_modes on md_code=m_mode where CAST(m_date AS DATE)='" + getdt + "' and m_centre in (100,98)   Group by md_code_grp  Order by m_mode", Constr.constr).Tables[0];
        }
        //public DataTable GetondateCrushDataupdatedup(string getdt)
        //{
        //    return OracleDb.get_Dataset(@"", Constr.constr).Tables[0];

        //}
        public DataTable GetondateCrushDataupdatedup(string getdt)
        {
            string q = "select md_code_grp as M_mode,count(*) as Nof, ISNULL(sum(m_gross-m_tare-m_joona),0) as Net_wt from vib_mill_pur left join vib_modes on md_code=m_mode where CAST(m_date AS DATE)='" + getdt + "' and m_centre in (100,98) and m_soc<50   Group by md_code_grp  Order by m_mode ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

        public DataTable GetCrush(string getdt)
        {
            string Query = @"select MD_CODE as tk_mode,MD_NAME, count(tk_mode) as Nof,cast(count(tk_mode)*dbo.getAvgp(MD_CODE,'" + getdt + "') as numeric(18,2))Wt,"+
"(select count(*) from vib_Gross where gr_mode = md_code)gross,"+
"cast((select count(*) from vib_Gross where gr_mode = md_code) * dbo.getAvgp(MD_CODE, '" + getdt + "') as numeric(18, 2))gWt,"+
"(select count(*)  from vib_mill_pur where md_code = m_mode and CAST(m_date AS DATE)= '" + getdt + "' and m_centre in (100, 98))ondatecount,"+
"(select ISNULL(sum(m_gross - m_tare - m_joona), 0)   from vib_mill_pur where md_code = m_mode and CAST(m_date AS DATE)= '" + getdt + "' and m_centre in (100, 98))ondateNet_wt,"+
"(select cast(ISNULL(avg(m_gross - m_tare - m_joona), 0) as numeric(18, 2))   from vib_mill_pur where md_code = m_mode and CAST(m_date AS DATE)= '" + getdt + "' and m_centre in (100, 98))ondateavg,"+
"(select count(*)  from vib_mill_pur where md_code = m_mode and CAST(m_date AS DATE)<= '" + getdt + "' and m_centre in (100, 98))todatecount,"+
"(select ISNULL(sum(m_gross - m_tare - m_joona), 0)   from vib_mill_pur where md_code = m_mode and CAST(m_date AS DATE)<= '" + getdt + "' and m_centre in (100, 98))todateNet_wt,"+
"(select cast(ISNULL(avg(m_gross - m_tare - m_joona), 0) as numeric(18, 2))   from vib_mill_pur where md_code = m_mode and CAST(m_date AS DATE)<= '" + getdt + "' and m_centre in (100, 98))todateavg"+
"           from vib_modes"+
"           left outer join "+
"vib_token on md_code = tk_mode "+
"group by MD_CODE,MD_NAME "+
"union all "+
"select 99, 'Centre', (select count(*) from vib_t_token) as Nof,cast((select count(*) from vib_t_token) * dbo.getAvgc('" + getdt + "') as numeric(18, 2)),"+
"(select count(*) as Nof from vib_truckdat where t_tare <= 0)gross,"+
"cast((select count(*) as Nof from vib_truckdat where t_tare <= 0) * dbo.getAvgc('" + getdt + "') as numeric(18, 2))gWt,"+
"(select count(*) as Nof  from vib_truckdat where CAST(t_date AS DATE) = '" + getdt + "' and t_tare > 0),"+
"(select ISNULL(sum(t_gross - t_tare - t_joona), 0) as net_wt from vib_truckdat where CAST(t_date AS DATE) = '" + getdt + "' and t_tare > 0),"+
"(select cast(ISNULL(avg(t_gross - t_tare - t_joona), 0) as numeric(18, 2)) as net_wt from vib_truckdat where CAST(t_date AS DATE) = '" + getdt + "' and t_tare > 0),"+
"(select count(*) as Nof  from vib_truckdat where CAST(t_date AS DATE) <= '" + getdt + "' and t_tare > 0),"+
"(select ISNULL(sum(t_gross - t_tare - t_joona), 0) as net_wt from vib_truckdat where CAST(t_date AS DATE) <= '" + getdt + "' and t_tare > 0),"+
"(select cast(ISNULL(avg(t_gross - t_tare - t_joona), 0) as numeric(18, 2)) as net_wt from vib_truckdat where CAST(t_date AS DATE) <= '" + getdt + "' and t_tare > 0)";
            return OracleDb.get_Dataset(Query, Constr.constr).Tables[0];

        }

        public DataTable GetondateCrushDataupdatedbihar(string getdt)
        {
            return OracleDb.get_Dataset(@"select md_code_grp as M_mode,count(*) as Nof, ISNULL(sum(m_gross-m_tare-m_joona),0) as Net_wt from vib_mill_pur left join vib_modes on md_code=m_mode where CAST(m_date AS DATE)='" + getdt + "' and m_centre in (100,98) and m_soc>50   Group by md_code_grp  Order by m_mode", Constr.constr).Tables[0];
        }
        public DataTable GetondateCrushDataWD()
        {
            return OracleDb.get_Dataset(@"select md_code_grp as M_mode,count(*) as Nof, ISNULL(sum(m_gross-m_tare-m_joona),0) as Net_wt from vib_mill_pur left join vib_modes on md_code=m_mode where  m_centre in (100,98)   Group by md_code_grp  Order by m_mode", Constr.constr).Tables[0];
        }

        public DataTable GettodayCrushData(string getdt)
        {
            return OracleDb.get_Dataset(@"select md_code_grp as M_mode,count(*) as Nof, ISNULL(sum(m_gross-m_tare-m_joona),0) as Net_wt from vib_mill_pur left join vib_modes on md_code=m_mode where CAST(m_date AS DATE)<='" + getdt + "' and m_centre in (100,98)   Group by md_code_grp Order by m_mode", Constr.constr).Tables[0];
        }
        public DataTable GettodayCrushDataupdatedup(string getdt)
        {
            string q = "select md_code_grp as M_mode,count(*) as Nof, ISNULL(sum(m_gross-m_tare-m_joona),0) as Net_wt from vib_mill_pur left join vib_modes on md_code=m_mode where CAST(m_date AS DATE)<='" + getdt + "' and m_centre in (100,98) and m_soc<50   Group by md_code_grp  Order by m_mode ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public DataTable GettodayCrushDataupdatedbihar(string getdt)
        {
            return OracleDb.get_Dataset(@"select md_code_grp as M_mode,count(*) as Nof, ISNULL(sum(m_gross-m_tare-m_joona),0) as Net_wt from vib_mill_pur left join vib_modes on md_code=m_mode where CAST(m_date AS DATE)<='" + getdt + "' and m_centre in (100,98) and m_soc>50   Group by md_code_grp  Order by m_mode", Constr.constr).Tables[0];
        }
    }
}
