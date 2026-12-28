using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace VibrantLib.Classes.Weighment
{
    public class PreTokenData : PurTokenCaneWt
    {
        public new bool CheckExistIndent(string indent, int TGT)
        {
            decimal indentNo;
            if (!decimal.TryParse(indent, NumberStyles.None, CultureInfo.InvariantCulture, out indentNo))
            {
                throw new ArgumentException("Indent must be a non-negative integer.", nameof(indent));
            }

            if (!base.CheckExistIndent(indent, TGT))
            {
                return false;
            }

            if (TGT != 1)
            {
                return true;
            }

            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.PreToken WHERE PTK_INDNO = @indentNo",
                connection))
            {
                SqlParameter indentParameter = new SqlParameter("@indentNo", SqlDbType.Decimal);
                indentParameter.Precision = 13;
                indentParameter.Scale = 0;
                indentParameter.Value = indentNo;
                command.Parameters.Add(indentParameter);

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) == 0;
            }
        }

        public bool IsManualTokenAvailable(int manualTokenNo)
        {
            if (manualTokenNo < 1 || manualTokenNo > 999999999)
                throw new ArgumentOutOfRangeException(nameof(manualTokenNo));

            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(
                @"SELECT CASE WHEN
                    EXISTS (SELECT 1 FROM dbo.PreToken WHERE PTK_MANUAL_TK_NO = @manualNo AND PTK_DELETE = 0)
                    OR EXISTS (SELECT 1 FROM dbo.VIB_TOKEN WHERE TK_MANUAL_TK_NO = @manualNo)
                    OR EXISTS (SELECT 1 FROM dbo.VIB_GROSS WHERE GR_MANUAL_TK_NO = @manualNo)
                    OR EXISTS (SELECT 1 FROM dbo.VIB_MILL_PUR WHERE M_MANUAL_TK_NO = @manualNo)
                  THEN 0 ELSE 1 END", connection))
            {
                command.Parameters.Add("@manualNo", SqlDbType.Int).Value = manualTokenNo;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) == 1;
            }
        }

        public DataTable GetPreTokenPrintData(int preTokenNo)
        {
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(
                "SELECT * FROM dbo.VIEW_PRE_TOKEN_PRINT WHERE PTK_NO = @preTokenNo", connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@preTokenNo", SqlDbType.Int).Value = preTokenNo;
                DataTable data = new DataTable();
                adapter.Fill(data);
                return data;
            }
        }

        public DataRow GetPreTokenForPurchase(int preTokenNo)
        {
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(
                @"SELECT p.*, i.IS_VILL AS ISSUED_VILL, i.IS_GROW AS ISSUED_GROW FROM dbo.PreToken p
                  INNER JOIN dbo.ISSUED i ON i.IS_NO = p.PTK_INDNO AND i.IS_STATUS = 11
                  WHERE p.PTK_NO = @preTokenNo", connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@preTokenNo", SqlDbType.Int).Value = preTokenNo;
                DataTable data = new DataTable();
                adapter.Fill(data);
                return data.Rows.Count == 1 ? data.Rows[0] : null;
            }
        }

        public string IssuePurchaseToken(int preTokenNo, byte[] preTokenVersion, string cardNo, int counterNo,
            string shift, DateTime date, int tokenTime, string user, string frontImage, string backImage)
        {
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand("dbo.GW_PRETOKEN_TO_TOKEN", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@pretokenno", SqlDbType.Int).Value = preTokenNo;
                command.Parameters.Add("@pretokenversion", SqlDbType.Binary, 8).Value = preTokenVersion;
                command.Parameters.Add("@cardno", SqlDbType.Decimal).Value = decimal.Parse(cardNo, CultureInfo.InvariantCulture);
                command.Parameters.Add("@counterno", SqlDbType.Int).Value = counterNo;
                command.Parameters.Add("@shift", SqlDbType.VarChar, 1).Value = shift;
                command.Parameters.Add("@tdate", SqlDbType.DateTime).Value = date;
                command.Parameters.Add("@tktime", SqlDbType.Int).Value = tokenTime;
                command.Parameters.Add("@tuser", SqlDbType.VarChar, 30).Value = user;
                command.Parameters.Add("@fimg", SqlDbType.VarChar, 50).Value = frontImage;
                command.Parameters.Add("@bimg", SqlDbType.VarChar, 50).Value = backImage;
                SqlParameter result = command.Parameters.Add("@res", SqlDbType.VarChar, 100);
                result.Direction = ParameterDirection.Output;
                connection.Open();
                command.ExecuteNonQuery();
                if (result.Value == null || result.Value == DBNull.Value)
                    throw new InvalidOperationException("Purchase token procedure did not return a result.");
                return result.Value.ToString();
            }
        }

        public string InsertPreToken(
            string indentNo,
            string centerCode,
            string counterNo,
            string shift,
            string villageCode,
            string growerCode,
            string caneCategory,
            string caneQuality,
            string varietyCode,
            string trolleyNo,
            string frontImage,
            string backImage,
            string caneType,
            string badCaneCode,
            DateTime date,
            string user,
            string mode,
            string modeGroup,
            string driver,
            string tokenJoona,
            string make,
            string varietyCheckerCode,
            string manualTokenNo,
            string factoryVehicleNo,
            string tokenTime,
            string growerName,
            string subMode,
            string varietySlip,
            int yardLineNo)
        {
            string caneQualityCode = OracleDb.get_String(
                "Select Code from CropCondition where Name='" + caneQuality + "'",
                Constr.constr);

            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand("GW_PRETOKEN", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new SqlParameter("indentno", indentNo));
                command.Parameters.Add(new SqlParameter("centercode", centerCode));
                command.Parameters.Add(new SqlParameter("counterno", counterNo));
                command.Parameters.Add(new SqlParameter("shift", shift));
                command.Parameters.Add(new SqlParameter("villcode", villageCode));
                command.Parameters.Add(new SqlParameter("growercode", growerCode));
                command.Parameters.Add(new SqlParameter("canecategory", caneCategory));
                command.Parameters.Add(new SqlParameter("canequality", caneQualityCode));
                command.Parameters.Add(new SqlParameter("varietycode", varietyCode));
                command.Parameters.Add(new SqlParameter("trollyno", trolleyNo));
                command.Parameters.Add(new SqlParameter("fimg", frontImage));
                command.Parameters.Add(new SqlParameter("bimg", backImage));
                command.Parameters.Add(new SqlParameter("cane_type", caneType));
                command.Parameters.Add(new SqlParameter("bdcd", badCaneCode));

                SqlParameter dateParameter = new SqlParameter("tdate", date);
                dateParameter.DbType = DbType.DateTime;
                command.Parameters.Add(dateParameter);

                command.Parameters.Add(new SqlParameter("tuser", user));
                command.Parameters.Add(new SqlParameter("tmode", mode));
                command.Parameters.Add(new SqlParameter("modegrp", modeGroup));
                command.Parameters.Add(new SqlParameter("driver", driver));
                command.Parameters.Add(new SqlParameter("token_joona", tokenJoona));
                command.Parameters.Add(new SqlParameter("make", make));
                command.Parameters.Add(new SqlParameter("var_c_code", varietyCheckerCode));
                command.Parameters.Add(new SqlParameter("manual_tk_no", manualTokenNo));
                command.Parameters.Add(new SqlParameter("fact_veh_no", factoryVehicleNo));
                command.Parameters.Add(new SqlParameter("tktime", tokenTime));
                command.Parameters.Add(new SqlParameter("gname", growerName));
                command.Parameters.Add(new SqlParameter("submode", subMode));
                command.Parameters.Add(new SqlParameter("varietyslip", varietySlip));
                command.Parameters.Add(new SqlParameter("yard_line", yardLineNo));

                SqlParameter resultParameter = new SqlParameter("res", SqlDbType.VarChar, 30);
                resultParameter.Direction = ParameterDirection.Output;
                command.Parameters.Add(resultParameter);

                connection.Open();
                command.ExecuteNonQuery();

                return resultParameter.Value == null || resultParameter.Value == DBNull.Value
                    ? string.Empty
                    : resultParameter.Value.ToString();
            }
        }
    }
}
