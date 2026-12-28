using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighment
{
    internal static class ReprintLog
    {
        public static string GetLatestReprintText(string reprintType, string documentNo)
        {
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"SELECT dbo.GetLatestReprintText(@ReprintType, @DocumentNo)";
                command.Parameters.Add("@ReprintType", SqlDbType.VarChar, 10).Value = reprintType;
                command.Parameters.Add("@DocumentNo", SqlDbType.VarChar, 50).Value = documentNo;

                connection.Open();
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? string.Empty : result.ToString();
            }
        }

        public static void Add(string reprintType, string documentNo)
        {
            string userName = Constr.currentuser;
            if (string.IsNullOrWhiteSpace(userName))
            {
                MessageBox.Show("The print request was sent, but the reprint log was not saved because the current user is unavailable.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(Constr.constr))
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"INSERT INTO dbo.VIB_REPRINT_LOG
                                            (REPRINT_TYPE, DOC_NO, USER_NAME, REPRINT_DATETIME)
                                            VALUES (@ReprintType, @DocumentNo, @UserName, GETDATE())";
                    command.Parameters.Add("@ReprintType", SqlDbType.VarChar, 10).Value = reprintType;
                    command.Parameters.Add("@DocumentNo", SqlDbType.VarChar, 50).Value = documentNo;
                    command.Parameters.Add("@UserName", SqlDbType.VarChar, 100).Value = userName;
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The print request was sent, but the reprint log could not be saved: " + ex.Message);
            }
        }
    }
}
