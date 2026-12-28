using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.utility;

namespace WeightB
{
    internal static class Program
    {
        private const string PublicKey = "vib26021";
        private const string PrivateKey = "vib26022";

        [STAThread]
        private static void Main()
        {
            try
            {
                InitializeSecondaryConnection();
                using (SqlConnection connection = new SqlConnection(Constr.consec))
                {
                    connection.Open();
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                using (frmLogin login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                Application.Run(new frmMain());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to start WeightB. Check the secondary connection configuration and server2.txt.\r\n\r\n" + ex.Message,
                    "WeightB startup error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void InitializeSecondaryConnection()
        {
            string[] serverDetails = File.ReadAllLines("server2.txt");
            if (serverDetails.Length < 3)
            {
                throw new InvalidDataException("server2.txt must contain encrypted server, user ID, and password on its first three lines.");
            }

            string template = ConfigurationManager.ConnectionStrings["consec"].ConnectionString;
            string server = EncryptData.Decrypt(serverDetails[0], PublicKey, PrivateKey);
            string userId = EncryptData.Decrypt(serverDetails[1], PublicKey, PrivateKey);
            string password = EncryptData.Decrypt(serverDetails[2], PublicKey, PrivateKey);

            Constr.consec = string.Format(template, server, userId, password);
            Constr.Mainconstr = Constr.consec;
        }
    }
}
