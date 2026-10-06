using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
    public class OutYardTokenCL
    {
        public DataTable getValidIssued(string vill, string grow, string Variety, string Mode, string startdt, string EndDate, bool ISFree)
        {
            string AllowVariety = VibrantLib.Classes.oracle.OracleDb.get_String("select vr_AllowedVariety from [dbo].[Variety] where vr_code=" + Variety, Constr.constr);
            string Condition = "";
            if (AllowVariety.Length > 0)
            {
                Condition = " OR is_variety IN(" + AllowVariety + ")";
            }
            string Query = "";
            if (ISFree)
            {
                Query = @"Select  IS_NO,IS_MODE  from ISSUED  where  is_alt_cn=" + GWControl.MILL_GATE_CODE.ToString() + " and IS_VILL='" + vill + "' and IS_GROW=" + grow + "  and is_mode in (select VMW_MODE  from VALIDATE_MODE_WB  where VMW_WB_NO='" + GWControl.KANTA_COUNTERNO + "') and is_mode='" + Mode + "'   and IS_STATUS=0 and (is_variety=" + Variety + " " + Condition + ") and cast(IS_DS_DT as date)>='" + startdt + "' and cast(IS_DS_DT as date)<='" + EndDate + "' order by  IS_DS_DT,IS_NO";
            }
            else
            {
                Query = @"Select  IS_NO,IS_MODE  from ISSUED  where  is_alt_cn=" + GWControl.MILL_GATE_CODE.ToString() + " and IS_VILL='" + vill + "' and IS_GROW=" + grow + "  and is_mode in (select VMW_MODE  from VALIDATE_MODE_WB  where VMW_WB_NO='" + GWControl.KANTA_COUNTERNO + "')   and IS_STATUS=0  and (is_variety=" + Variety + " " + Condition + ") and cast(IS_DS_DT as date)>='" + startdt + "' and cast(IS_DS_DT as date)<='" + EndDate + "' order by  IS_DS_DT,IS_NO";
            }
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }


        public DataTable getValidIssuedForOtherCounter(string vill, string grow, string Variety, string Mode, string startdt, string EndDate, bool ISFree)
        {
            string AllowVariety = VibrantLib.Classes.oracle.OracleDb.get_String("select vr_AllowedVariety from [dbo].[Variety] where vr_code=" + Variety, Constr.constr);
            string Condition = "";
            if (AllowVariety.Length > 0)
            {
                Condition = " OR is_variety IN(" + AllowVariety + ")";
            }
            string Query = "";
            if (ISFree)
            {
                Query = @"Select  IS_NO,IS_MODE  from ISSUED  where  is_alt_cn=" + GWControl.MILL_GATE_CODE.ToString() + " and IS_VILL='" + vill + "' and IS_GROW=" + grow + "    and IS_STATUS=0 and (is_variety=" + Variety + " " + Condition + ") and cast(IS_DS_DT as date)>='" + startdt + "' and cast(IS_DS_DT as date)<='" + EndDate + "' order by  IS_DS_DT,IS_NO";
            }
            else
            {
                Query = @"Select  IS_NO,IS_MODE  from ISSUED  where  is_alt_cn=" + GWControl.MILL_GATE_CODE.ToString() + " and IS_VILL='" + vill + "' and IS_GROW=" + grow + "    and IS_STATUS=0  and (is_variety=" + Variety + " " + Condition + ") and cast(IS_DS_DT as date)>='" + startdt + "' and cast(IS_DS_DT as date)<='" + EndDate + "' order by  IS_DS_DT,IS_NO";
            }
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }


        public string CheckValidIssued(string vill, string grow, string Variety, string Mode, string startdt, string EndDate, string Purchyno)
        {
            string AllowVariety = VibrantLib.Classes.oracle.OracleDb.get_String("select vr_AllowedVariety from [dbo].[Variety] where vr_code=" + Variety, Constr.constr);
            string Condition = "";
            if (AllowVariety.Length > 0)
            {
                Condition = " OR is_variety IN(" + AllowVariety + ")";
            }
            string Query = @"Select  IS_NO from ISSUED where is_no=" + Purchyno + " and is_alt_cn=" + GWControl.MILL_GATE_CODE.ToString() + "  and IS_VILL='" + vill + "' and IS_GROW=" + grow + "  and IS_MODE=" + Mode + " and IS_STATUS=0 and (is_variety=" + Variety + " " + Condition + ") and cast(IS_DS_DT as date)>='" + startdt + "' and cast(IS_DS_DT as date)<='" + EndDate + "' order by  IS_DS_DT,IS_NO";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public string getModePurchy(string vill, string grow, string Purchyno)
        {
            string Query = @"Select  IS_mode from ISSUED where   is_alt_cn=" + GWControl.MILL_GATE_CODE.ToString() + " and is_no=" + Purchyno + " and IS_VILL='" + vill + "' and IS_GROW=" + grow + "  and IS_NO=" + Purchyno + "  and IS_STATUS=0";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }


        //public string CheckValidIssued(string vill, string grow, string Variety, string Mode)
        //{
        //    string Query = @"Select top(1) IS_NO from ISSUED where IS_VILL='" + vill + "' and IS_GROW=" + grow + "  and IS_MODE=" + Mode + " and IS_STATUS=0 and is_variety=" + Variety + "  order by  IS_DS_DT,IS_NO";
        //    return oracle.OracleDb.get_String(Query, Constr.constr);
        //}

        public bool CheckValidFreeArea(string vill, string Variety)
        {
            string Query = @"Select cast(isnull(V_FreeAreaVillFlag,0) as int) from Village where v_code=" + vill;
            int VillageFLG = Convert.ToInt32(oracle.OracleDb.get_String(Query, Constr.constr));
            Query = @"Select cast(isnull(VR_ALLOW_FREE_AREA,0) as int) from Variety where vr_code=" + Variety;
            int VarietyFLG = Convert.ToInt32(oracle.OracleDb.get_String(Query, Constr.constr));
            if (VillageFLG == 0)
            {
                return false;
            }
            if (VillageFLG == 1 && VarietyFLG == 1)
            {
                return false;
            }
            return true;
        }

        public bool CheckYard(string vill, string Counter)
        {
            string Query = @"select count(*) from Village where v_code="+ vill + " and v_yard_flag=(select top(1) k_yard from kanta where K_ID="+ Counter + ")";           
            int VillFLG = Convert.ToInt32(oracle.OracleDb.get_String(Query, Constr.constr));
            if (VillFLG == 0)
            {
                return false;
            }           
            return true;
        }


        public bool CheckVariety(string vill, string grow, string Variety)
        {
            string Query = @"SELECT count(*) FROM PLOTS_VIB
WHERE GH_vILL=" + vill + " AND GH_gROW=" + grow + " AND GH_VRCD=" + Variety + " and GH_AREAACRE>0";
            int AreaFound = Convert.ToInt32(oracle.OracleDb.get_String(Query, Constr.constr));          
            if (AreaFound == 0)
            {
                return false;
            }
            return true;
        }





        public DataRow getModeGroup(int MdCode)
        {
            string Query = @"Select LINEFROM,LINETO,MAXVEHICLE from MODEGROUP WHERE MODECODE=" + MdCode;
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataRow getLastData(int MdCode)
        {
            string Query = @"select top(1) TK_CUR_LINE_HHT,TK_CUR_POS_HHT from TOKEN_HHT where TK_MODE_HHT in(Select MD_CODE from MODES where MD_GROUP=" + MdCode + ") order by TK_NO_HHT desc";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataRow getFreeFalg(string vill, string grow, string Variety, string Mode)
        {
            string Query = @"select cast( SO_CHALLAN_FREE as int)SO_CHALLAN_FREE,
cast(CR_CHALLAN_FREE as int) CR_CHALLAN_FREE,
cast(C_CHALLAN_FREE as int)C_CHALLAN_FREE, 
cast(isnull((Select VR_CHALLAN_FREE from Vib_Variety where vr_code=" + Variety + "),0)as int)VR_CHALLAN_FREE," + @"
cast(V_CHALLAN_FREE as int)V_CHALLAN_FREE,
cast(G_CHALLAN_FREE as int)G_CHALLAN_FREE,
cast(isnull((Select MD_CHALLAN_FREE from VIB_MODES where MD_CODE= " + Mode + "),0) as int)MD_CHALLAN_FREE " + @"
from [dbo].[VIB_grower]left outer join VIB_Village on v_code=g_vill
left outer join VIB_centre on  c_code=g_alt_cn
left outer join vib_society on g_soc_cd=so_code
left outer join CIRCLE on CR_CODE=v_circle
where g_vill=" + vill + " and g_code=" + grow + "";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }

        public DataRow getRunThrough(string vill, string grow, string Variety)
        {
            string Query = @"select cast( G_RUN_THROUGH as int)G_RUN_THROUGH, 
cast(isnull((Select VR_RUN_THROUGH from Vib_Variety where vr_code=" + Variety + "),0)as int)VR_RUN_THROUGH from [dbo].[VIB_grower] where g_vill=" + vill + " and g_code=" + grow + "";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }

        public bool GenratePurchy(string Query)
        {
            int data = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            return data > 0 ? true : false;
        }


    }
}
