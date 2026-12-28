using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using sql_san;

namespace VibrantLib.Classes
{
    public class ModeMasterCla : comman.Comman
    {
        public ModeMasterCla()
        {
            TableName = "Modes";
        }
        #region Sub Mode Master
        public bool UpdateSubModeMaster(string MdCode, string MdName, string MinGrWt, string MaxGrWt, string MinTrWt, string MaxTrWt, string MinNetWt, string MaxNetWt)
        {
            bool flag = false;
            string query = "Update submodes Set Md_Name='" + MdName + "',MD_MIN_GR='" + MinGrWt + "',MD_MAX_GROSS='" + MaxGrWt + "',MD_MIN_TARE='" + MinTrWt + "',MD_MAX_TARE_LIMIT='" + MaxTrWt + "',MD_MIN_NT='" + MinNetWt + "',MD_MAX_NT='" + MaxNetWt + "'  Where Md_Code='" + MdCode + "'";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }


        public DataRow getSubModeName(string Code)
        {
            string q = @"Select Md_Code,Md_Name,MD_MIN_GR,MD_MAX_GROSS,MD_MIN_TARE,MD_MAX_TARE_LIMIT,MD_MIN_NT,Md_Max_Nt from submodes where md_code=" + Code + "";
            return oracle.OracleDb.get_DataRow(q, Constr.constr);
        }
        #endregion


        public bool UpdateMode(string MdCode,string MdName,string MinGrWt,string MaxGrWt,string MinTrWt,string MaxTrWt,string MinNetWt,string MaxNetWt, decimal GrossDeductionPercent)
        {
            const string query = @"UPDATE Vib_Modes SET Md_Name=@name, MD_MIN_GR=@minGross,
                MD_MAX_GROSS=@maxGross, MD_MIN_TARE=@minTare, MD_MAX_TARE_LIMIT=@maxTare,
                MD_MIN_NT=@minNet, MD_MAX_NT=@maxNet, MD_GR_DEDUCT_PER=@grossDeduction
                WHERE Md_Code=@code";
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@name", MdName);
                command.Parameters.AddWithValue("@minGross", MinGrWt);
                command.Parameters.AddWithValue("@maxGross", MaxGrWt);
                command.Parameters.AddWithValue("@minTare", MinTrWt);
                command.Parameters.AddWithValue("@maxTare", MaxTrWt);
                command.Parameters.AddWithValue("@minNet", MinNetWt);
                command.Parameters.AddWithValue("@maxNet", MaxNetWt);
                command.Parameters.AddWithValue("@code", MdCode);
                SqlParameter deduction = command.Parameters.Add("@grossDeduction", SqlDbType.Decimal);
                deduction.Precision = 5;
                deduction.Scale = 2;
                deduction.Value = GrossDeductionPercent;
                connection.Open();
                if (GWControl.DBQUERY_LOG == 1)
                    oracle.OracleDb.LogQuery("UpdateMode", "ModeMasterCla", query);
                return command.ExecuteNonQuery() > 0;
            }
        }
        public bool InsertVibLog(string L_CODE1, string L_CODE2, string L_TABLE, string L_Column, string L_OLD_VALUE, string L_NEW_VALUE, string AppBy = "0", string Remark = " ")
        {
            bool flag = false;
            string query = "insert into VIB_LOG(L_CODE1,  L_CODE2,  L_TABLE,L_Column  ,L_OLD_VALUE,  L_NEW_VALUE,  L_MAC_ADD,  L_L_IP,  L_I_IP,  L_COM_NAME,  L_CPU_NO,  L_HD_NO,  L_UP_DATE,  L_UP_BY,  L_APP_BY,  L_REMARK) values('" + L_CODE1 + "','" + L_CODE2 + "','" + L_TABLE + "','" + L_Column + "','" + L_OLD_VALUE + "','" + L_NEW_VALUE + "','" + GWControl.MACAddress + "','" + GWControl.LocalIPAddress + "','" + GWControl.InternetIP + "','" + GWControl.HostName + "','" + GWControl.CPUID + "','" + GWControl.HDID + "',getdate(),'" + Constr.currentuser + "','" + AppBy + "','" + Remark + "')";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }
        public DataRow getModeName(string Code)
        {
            string q = @"Select Md_Code,Md_Name,MD_MIN_GR,MD_MAX_GROSS,MD_MIN_TARE,MD_MAX_TARE_LIMIT,MD_MIN_NT,Md_Max_Nt,MD_GR_DEDUCT_PER from VIB_MODES where md_code=" + Code + "";
            return oracle.OracleDb.get_DataRow(q, Constr.constr);
        }
        public DataTable getMode(string Code)
        {
            string q = @"Select Md_Code,Md_Name from VIB_MODES";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
        public bool InsertTruck(string Vehicle_Code, string Vehicle_Name, string Vehicle_Owner, string Owner_mobile, string Vehicle_driver, string Driver_mobile, string Driver_licence,string Vehicle_Insurance,string Vehicle_Insu_Comp,string Vehicle_Insu_validdate,string Vehicle_Type)
        {
            bool flag = false;
            string query = @"Insert Into Truck_Master(Vehicle_Code, Vehicle_Name, Vehicle_Owner, Owner_mobile, Vehicle_driver, Driver_mobile, Driver_licence,Vehicle_Insurance,Vehicle_Insu_Comp,Vehicle_Insu_validdate,Vehicle_Type)
                             Values('" + Vehicle_Code+"','"+ Vehicle_Name+"','"+ Vehicle_Owner+"','"+ Owner_mobile+"','"+ Vehicle_driver+"','"+ Driver_mobile+"','"+ Driver_licence+"','"+ Vehicle_Insurance+"','"+ Vehicle_Insu_Comp+"','"+ Vehicle_Insu_validdate+"','"+ Vehicle_Type + "')";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }
        public bool UpdateTruck(string Tcode,string Vehicle_Code, string Vehicle_Name, string Vehicle_Owner, string Owner_mobile, string Vehicle_driver, string Driver_mobile, string Driver_licence, string Vehicle_Insurance, string Vehicle_Insu_Comp, string Vehicle_Insu_validdate,string Vehicle_Type)
        {
            bool flag = false;
            string query = @"UPDATE Truck_Master 
                     SET Vehicle_Code = '" + Vehicle_Code + @"',
                         Vehicle_Name = '" + Vehicle_Name + @"',
                         Vehicle_Owner = '" + Vehicle_Owner + @"',
                         Owner_mobile = '" + Owner_mobile + @"',
                         Vehicle_driver = '" + Vehicle_driver + @"',
                         Driver_mobile = '" + Driver_mobile + @"',
                         Driver_licence = '" + Driver_licence + @"',
                         Vehicle_Insurance='" + Vehicle_Insurance + @"',
                         Vehicle_Insu_Comp='" + Vehicle_Insu_Comp + @"',
                         Vehicle_Insu_validdate='" + Vehicle_Insu_validdate + @"',
                         Vehicle_Type='"+ Vehicle_Type + @"'
                         WHERE Vehicle_sr = '" + Tcode + "'";

            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        #region Mode Group Master
        public bool UpdateModeGroup(string MgCode, string MgdName, string Mgytoken, string Mglinefrom, string Mglineto, string Mgmaxvehicle, string Mglastytoken, string Mgjumbnext, string Mgjumbback, string Mgtokenno, string Mggrossno, string Mgmillpurno, string Mglasttoken, string Mgjumbnexttoken, string Mgjumbbacktoken)
        {
            bool flag = false;
            string query = "Update modegroup Set MODENAME='" + MgdName + "',YTOKEN='" + Mgytoken + "',LINEFROM='" + Mglinefrom + "',LINETO='" + Mglineto + "',MAXVEHICLE='" + Mgmaxvehicle + "',LASTYTOKEN='" + Mglastytoken + "',JUMPNEXT='" + Mgjumbnext + "' ,JUMPBACK='" + Mgjumbback + "' ,TOKEN_NO='" + Mgtokenno + "',GROSS_NO='" + Mggrossno + "',MILLPUR_NO='" + Mgmillpurno + "',LASTTOKEN='" + Mglasttoken + "',JUMPNEXT_TOKEN='" + Mgjumbnexttoken + "',JUMPBACK_TOKEN='" + Mgjumbbacktoken + "'Where MODECODE='" + MgCode + "'";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }



        public DataRow getModeGroupName(string Code)
        {
            string q = @"Select MODECODE,MODENAME,YTOKEN,LINEFROM,LINETO,MAXVEHICLE,LASTYTOKEN,JUMPNEXT,JUMPBACK,TOKEN_NO,GROSS_NO,MILLPUR_NO,LASTTOKEN,JUMPNEXT_TOKEN,JUMPBACK_TOKEN from ModeGroup where MODECODE=" + Code + "";
            return oracle.OracleDb.get_DataRow(q, Constr.constr);
        }

        #endregion

        public DataTable GetTruckData(string TCode)
        {
            string Add = "";
            if (TCode !="")
            {
                Add = "Where Vehicle_Code Like '" + TCode + "%'";
            }
            string q = @"Select Vehicle_sr, [Vehicle_Code], [Vehicle_Name], [Vehicle_Owner], [Owner_mobile], [Vehicle_driver], [Driver_mobile], [Driver_licence],Vehicle_Insurance,Vehicle_Insu_Comp,Vehicle_Insu_validdate from TRUCK_MASTER " + Add+"";
            return oracle.OracleDb.get_Dataset(q, Constr.constr).Tables[0];
        }
        public DataTable GetTruckUpdateData(string TCode)
        {
            string q = @"Select [Vehicle_Code], [Vehicle_Name],Vehicle_Type, [Vehicle_Owner], [Owner_mobile], [Vehicle_driver], [Driver_mobile], [Driver_licence],Vehicle_Insurance,Vehicle_Insu_Comp,Vehicle_Insu_validdate from TRUCK_MASTER Where Vehicle_sr='" + TCode + "'";
            return oracle.OracleDb.get_Dataset(q, Constr.constr).Tables[0];                                                                                                            
        }
        public string CheckTruckNo(string Code)
        {
            string Q = "Select Count(Vehicle_Code) from TRUCK_MASTER where Vehicle_Code='"+Code+"'";
            return oracle.OracleDb.get_String(Q, Constr.constr);
        }
        public DataSet GetvehicleDetails()
        {
            string Query = "SELECT VT_CODE,VT_NAME FROM VehicleType ORDER BY VT_CODE";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }

    }
}
