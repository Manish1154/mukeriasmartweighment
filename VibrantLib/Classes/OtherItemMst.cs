using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class OtherItemMst : comman.Comman
    {

        /*IT_CODE,
    IT_DESC,
    IT_SUGAR_FLAG,
    IT_INOUT,
    IT_VIBCD*/
        public DataSet Getdata()
        {           
            string Query = "SELECT IT_CODE,IT_DESC, IT_SUGAR_FLAG,IT_INOUT,IT_VIBCD FROM VIB_OTHER_ITEM ORDER BY IT_CODE";
            return oracle.OracleDb.get_Dataset(Query,Constr.constr);
        }
        public bool InsertUser(string IT_CODE, string IT_DESC, string IT_SUGAR_FLAG, string IT_INOUT, string IT_VIBCD)
        {               
            bool flag = false;           
            string query = "insert into VIB_OTHER_ITEM(IT_CODE,IT_DESC, IT_SUGAR_FLAG,IT_INOUT,IT_VIBCD) values('" + IT_CODE + "','"+ IT_DESC + "','"+ IT_SUGAR_FLAG + "','"+ IT_INOUT + "','"+ IT_VIBCD + "')";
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
       
        public bool DeleteUser(String USER_LOGIN)
        {

            bool flag = false;
            string query = "delete from VIB_OTHER_ITEM where  IT_CODE='" + USER_LOGIN + "'";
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


        public bool UpdateControl(string IT_CODE, string IT_DESC, string IT_SUGAR_FLAG, string IT_INOUT, string IT_VIBCD)
        {

            bool flag = false;
            string query = "update  VIB_OTHER_ITEM set IT_DESC='" + IT_DESC + "',IT_SUGAR_FLAG='" + IT_SUGAR_FLAG + "',IT_INOUT='" + IT_INOUT + "',IT_VIBCD='" + IT_VIBCD + "' where IT_CODE='" + IT_CODE + "'";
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

        public DataRow getDataRow(string IT_CODE)
        {
            string Query = "Select * from VIB_OTHER_ITEM where IT_CODE='" + IT_CODE + "'";
            return oracle.OracleDb.get_DataRow(Query,Constr.constr);
        }

        public string Getconrolid(string IT_CODE)
        {
            string Query = "select IT_DESC  from VIB_OTHER_ITEM where IT_CODE='" + IT_CODE + "' ";
            return oracle.OracleDb.get_String(Query, Constr.constr);

        }

        public string GetVibName(string IT_CODE)
        {
            string Query = "SELECT IT_NAME FROM VIB_OTH_VIB_CODE where IT_CODE='"+ IT_CODE + "' ";
            return oracle.OracleDb.get_String(Query, Constr.constr);

        }
    }

}
