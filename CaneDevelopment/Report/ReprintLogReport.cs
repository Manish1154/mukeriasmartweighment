using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{
    public partial class ReprintLogReport : SForm
    {
        public ReprintLogReport()
        {
            InitializeComponent();
        }

        private void ReprintLogReport_Load(object sender, EventArgs e)
        {
            try
            {
                DateTime today = Constr.getDateTime().Date;
                fromDate.Value = today;
                toDate.Value = today;
                users.Items.Add(new FilterOption(null, "All users"));
                types.Items.Add(new FilterOption(null, "All types"));
                using (SqlConnection connection = new SqlConnection(Constr.constr))
                using (SqlCommand command = new SqlCommand(
                    @"SELECT DISTINCT USER_NAME FROM dbo.VIB_REPRINT_LOG ORDER BY USER_NAME;
                      SELECT DISTINCT REPRINT_TYPE FROM dbo.VIB_REPRINT_LOG ORDER BY REPRINT_TYPE", connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string user = reader.GetString(0);
                            users.Items.Add(new FilterOption(user, user));
                        }
                        if (!reader.NextResult())
                        {
                            throw new InvalidOperationException("Reprint types were not returned.");
                        }
                        while (reader.Read())
                        {
                            string type = reader.GetString(0);
                            types.Items.Add(new FilterOption(type, DescribeType(type)));
                        }
                    }
                }
                users.SelectedIndex = 0;
                types.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load reprint report filters: " + ex.Message);
                BeginInvoke(new MethodInvoker(Close));
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            DateTime from = fromDate.Value.Date;
            DateTime to = toDate.Value.Date;
            if (from > to)
            {
                MessageBox.Show("From date must not be later than to date.");
                return;
            }

            FilterOption selectedUser = users.SelectedItem as FilterOption;
            FilterOption selectedType = types.SelectedItem as FilterOption;
            string user = selectedUser == null ? null : selectedUser.Value;
            string type = selectedType == null ? null : selectedType.Value;
            string document = documentNo.Text.Trim();
            if (document.Length == 0)
            {
                document = null;
            }
            try
            {
                DataTable records = GetRecords(from, to, user, type, document);
                if (records.Rows.Count == 0)
                {
                    MessageBox.Show("No reprint records found for the selected filters.");
                    return;
                }

                string text = FormatReport(records, from, to, user, type, document);
                using (frmTextReport report = new frmTextReport("ReprintLogReport.txt", text))
                {
                    report.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not generate the reprint log report: " + ex.Message);
            }
        }

        private static DataTable GetRecords(DateTime from, DateTime to, string user, string type, string document)
        {
            const string query = @"SELECT REPRINT_DATETIME, REPRINT_TYPE, DOC_NO, USER_NAME,
                DENSE_RANK() OVER (ORDER BY DOC_NO) AS DOCUMENT_GROUP
                FROM dbo.VIB_REPRINT_LOG
                WHERE REPRINT_DATETIME >= @fromDate AND REPRINT_DATETIME < @endDate
                AND (@user IS NULL OR USER_NAME = @user)
                AND (@type IS NULL OR REPRINT_TYPE = @type)
                AND (@document IS NULL OR DOC_NO = @document)
                ORDER BY DOC_NO, REPRINT_DATETIME, REPRINT_ID";

            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = from;
                command.Parameters.Add("@endDate", SqlDbType.DateTime).Value = to.AddDays(1);
                command.Parameters.Add("@user", SqlDbType.VarChar, 100).Value = (object)user ?? DBNull.Value;
                command.Parameters.Add("@type", SqlDbType.VarChar, 10).Value = (object)type ?? DBNull.Value;
                command.Parameters.Add("@document", SqlDbType.VarChar, 50).Value = (object)document ?? DBNull.Value;
                DataTable records = new DataTable();
                adapter.Fill(records);
                return records;
            }
        }

        private static string FormatReport(DataTable records, DateTime from, DateTime to, string user, string type, string document)
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine(GWControl.HeaderName + GWControl.UNIT_NAME);
            report.AppendLine("REPRINT LOG REPORT");
            report.AppendLine("From: " + from.ToString("dd/MM/yyyy") + "  To: " + to.ToString("dd/MM/yyyy"));
            report.AppendLine("User: " + (user ?? "All users"));
            report.AppendLine("Type: " + (type == null ? "All types" : DescribeType(type)) +
                "  Document: " + (document ?? "All documents"));
            report.AppendLine();
            int number = 0;
            int groupCount = 0;
            long currentGroup = 0;
            foreach (DataRow row in records.Rows)
            {
                long group = Convert.ToInt64(row["DOCUMENT_GROUP"]);
                if (group != currentGroup)
                {
                    if (currentGroup != 0)
                    {
                        report.AppendLine("Reprints for document: " + groupCount);
                        report.AppendLine();
                    }
                    currentGroup = group;
                    groupCount = 0;
                    report.AppendLine("Document: " + row["DOC_NO"]);
                }
                number++;
                groupCount++;
                report.AppendLine(number + ". " + Convert.ToDateTime(row["REPRINT_DATETIME"]).ToString("dd/MM/yyyy HH:mm:ss") +
                    "  Type: " + DescribeType(Convert.ToString(row["REPRINT_TYPE"])) +
                    "  Document: " + row["DOC_NO"] + "  User: " + row["USER_NAME"]);
            }
            if (currentGroup != 0)
            {
                report.AppendLine("Reprints for document: " + groupCount);
            }
            report.AppendLine();
            report.AppendLine("Total reprints: " + number);
            return report.ToString();
        }

        private static string DescribeType(string type)
        {
            switch (type.Trim().ToUpperInvariant())
            {
                case "PR-PT": return "Purchase pre-token";
                case "PR-T": return "Purchase token";
                case "PR-G": return "Purchase gross";
                case "PR-TR": return "Purchase tare";
                case "T-T": return "Centre token";
                case "T-G": return "Centre gross";
                case "T-TR": return "Centre tare";
                default: return "Unknown (" + type + ")";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private sealed class FilterOption
        {
            public readonly string Value;
            private readonly string label;

            public FilterOption(string value, string label)
            {
                Value = value;
                this.label = label;
            }

            public override string ToString()
            {
                return label;
            }
        }
    }
}
