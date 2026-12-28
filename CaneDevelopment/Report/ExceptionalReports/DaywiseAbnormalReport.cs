using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{
    public partial class DaywiseAbnormalReport : SForm
    {
        public DaywiseAbnormalReport()
        {
            InitializeComponent();
        }

        private void DaywiseAbnormalReport_Load(object sender, EventArgs e)
        {
            try
            {
                DateTime date = GWControl.GetCrussDate();
                fromDate.Value = date;
                toDate.Value = date;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the current crushing date: " + ex.Message);
                BeginInvoke(new MethodInvoker(Close));
            }
        }

        private void Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Process_Click(object sender, EventArgs e)
        {
            GenerateReport(false);
        }

        private void ExportCsv_Click(object sender, EventArgs e)
        {
            GenerateReport(true);
        }

        private void GenerateReport(bool exportCsv)
        {
            DateTime from = fromDate.Value.Date;
            DateTime to = toDate.Value.Date;
            if (from > to)
            {
                MessageBox.Show("From date must not be later than to date.");
                return;
            }

            try
            {
                DataTable records = GetRecords(from, to, approverCode.Text.Trim(), enteredBy.Text.Trim());
                if (records.Rows.Count == 0)
                {
                    MessageBox.Show("No data found for the selected filters.");
                    return;
                }

                if (exportCsv)
                {
                    using (SaveFileDialog dialog = new SaveFileDialog())
                    {
                        dialog.Filter = "CSV files (*.csv)|*.csv";
                        dialog.DefaultExt = "csv";
                        dialog.AddExtension = true;
                        dialog.FileName = "DaywiseAbnormalReport.csv";
                        if (dialog.ShowDialog(this) != DialogResult.OK)
                        {
                            return;
                        }
                        using (StreamWriter writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                        {
                            WriteCsv(writer, records);
                        }
                        MessageBox.Show("CSV export completed.");
                    }
                }
                else
                {
                    string text = FormatReport(records, from, to, approverCode.Text.Trim(), enteredBy.Text.Trim());
                    using (frmTextReport report = new frmTextReport("DaywiseAbnormalReport.txt", text))
                    {
                        report.ShowDialog(this);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show((exportCsv ? "Could not export the CSV: " : "Could not generate the abnormal report: ") + ex.Message);
            }
        }

        private static DataTable GetRecords(DateTime from, DateTime to, string approver, string user)
        {
            const string query = @"SELECT aw.AW_DATE, aw.AW_DATE_TIME,
                CASE WHEN aw.AW_TYPE = 1 THEN 'Purchase'
                     WHEN aw.AW_TYPE = 2 THEN 'Receipt'
                     ELSE 'Unknown (' + COALESCE(CONVERT(nvarchar(30), aw.AW_TYPE), 'NULL') + ')' END AS TYPE_NAME,
                CASE WHEN aw.AW_STATUS = 1 THEN 'Token'
                     WHEN aw.AW_STATUS = 2 THEN 'Gross'
                     WHEN aw.AW_STATUS = 3 THEN 'Tare'
                     ELSE 'Unknown (' + COALESCE(CONVERT(nvarchar(30), aw.AW_STATUS), 'NULL') + ')' END AS STAGE_NAME,
                CASE WHEN aw.AW_ACTION = 0 THEN 'Pending'
                     WHEN aw.AW_ACTION = 1 THEN 'Allowed'
                     ELSE 'Unknown (' + COALESCE(CONVERT(nvarchar(30), aw.AW_ACTION), 'NULL') + ')' END AS ACTION_NAME,
                aw.AW_DOC_NO, aw.AW_REF_DOC_NO, aw.AW_TRUCK, aw.AW_WB_NO, aw.AW_LOC_CD,
                aw.AW_REASON, reason.ABR_REASON, aw.AW_FST_REMARKS,
                aw.AW_APP_BY, emp.SAP_EMP_NM, aw.AW_UP_BY, usr.USER_NAME, aw.AW_UP_DATE, aw.AW_REMARK
                FROM VIB_ABNORMAL_WMNT aw
                LEFT JOIN ABNORMAL_REASON reason ON reason.ABR_CODE = aw.AW_REASON
                LEFT JOIN VIB_EMP_MAST emp ON emp.SAP_EMP_CD = aw.AW_APP_BY
                LEFT JOIN VIBUSERS usr ON usr.USER_LOGIN = aw.AW_UP_BY
                WHERE aw.AW_DATE >= @fromDate AND aw.AW_DATE < @endDate
                AND (@approver = '' OR CONVERT(nvarchar(100), aw.AW_APP_BY) = @approver)
                AND (@enteredBy = '' OR aw.AW_UP_BY = @enteredBy)
                ORDER BY aw.AW_DATE, aw.AW_DATE_TIME, aw.AW_DOC_NO, aw.AW_REASON";

            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = from;
                command.Parameters.Add("@endDate", SqlDbType.DateTime).Value = to.AddDays(1);
                command.Parameters.Add("@approver", SqlDbType.NVarChar, 100).Value = approver;
                command.Parameters.Add("@enteredBy", SqlDbType.NVarChar, 100).Value = user;
                DataTable records = new DataTable();
                adapter.Fill(records);
                return records;
            }
        }

        private static void WriteCsv(TextWriter writer, DataTable records)
        {
            WriteCsvRow(writer, "Crushing Date", "Recorded Date/Time", "Type", "Stage", "Document",
                "Reference", "Truck", "Weighbridge", "Centre", "Reason Code", "Reason", "Action",
                "Abnormal Remarks", "Approving Employee", "Entered By", "Entered By Name",
                "Approval Date/Time", "Approval Remarks");

            foreach (DataRow row in records.Rows)
            {
                WriteCsvRow(writer, Convert.ToDateTime(row["AW_DATE"]).ToString("yyyy-MM-dd"),
                    FormatDate(row["AW_DATE_TIME"]), Convert.ToString(row["TYPE_NAME"]),
                    Convert.ToString(row["STAGE_NAME"]), Convert.ToString(row["AW_DOC_NO"]),
                    Convert.ToString(row["AW_REF_DOC_NO"]), Convert.ToString(row["AW_TRUCK"]),
                    Convert.ToString(row["AW_WB_NO"]), Convert.ToString(row["AW_LOC_CD"]),
                    Convert.ToString(row["AW_REASON"]), Convert.ToString(row["ABR_REASON"]),
                    Convert.ToString(row["ACTION_NAME"]), Convert.ToString(row["AW_FST_REMARKS"]),
                    FormatApprover(row["AW_APP_BY"], row["SAP_EMP_NM"]), Convert.ToString(row["AW_UP_BY"]),
                    Convert.ToString(row["USER_NAME"]), FormatDate(row["AW_UP_DATE"]),
                    Convert.ToString(row["AW_REMARK"]));
            }
        }

        private static void WriteCsvRow(TextWriter writer, params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    writer.Write(',');
                }
                writer.Write('"');
                writer.Write(values[i].Replace("\"", "\"\""));
                writer.Write('"');
            }
            writer.WriteLine();
        }

        private static string FormatReport(DataTable records, DateTime from, DateTime to, string approver, string user)
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine(GWControl.HeaderName + GWControl.UNIT_NAME);
            report.AppendLine("DAY-WISE CANE ABNORMAL REPORT");
            report.AppendLine("Crushing date: " + from.ToString("dd/MM/yyyy") + " to " + to.ToString("dd/MM/yyyy"));
            report.AppendLine("Approving employee code: " + (approver.Length == 0 ? "All" : approver));
            report.AppendLine("Approval entered by: " + (user.Length == 0 ? "All" : user));
            DateTime? day = null;
            int number = 0;
            foreach (DataRow row in records.Rows)
            {
                DateTime recordDate = Convert.ToDateTime(row["AW_DATE"]).Date;
                if (day != recordDate)
                {
                    day = recordDate;
                    report.AppendLine();
                    report.AppendLine("========== " + recordDate.ToString("dd/MM/yyyy") + " ==========");
                }

                number++;
                report.AppendLine(number + ". Document: " + row["AW_DOC_NO"] + "  Reference: " + row["AW_REF_DOC_NO"] +
                    "  Type: " + row["TYPE_NAME"] + "  Stage: " + row["STAGE_NAME"]);
                report.AppendLine("   Recorded: " + FormatDate(row["AW_DATE_TIME"]) + "  Truck: " + row["AW_TRUCK"] +
                    "  Weighbridge: " + row["AW_WB_NO"] + "  Centre: " + row["AW_LOC_CD"]);
                report.AppendLine("   Reason: " + row["AW_REASON"] + " " + row["ABR_REASON"] +
                    "  Action: " + row["ACTION_NAME"]);
                report.AppendLine("   Abnormal remarks: " + row["AW_FST_REMARKS"]);
                report.AppendLine("   Approving employee: " + FormatApprover(row["AW_APP_BY"], row["SAP_EMP_NM"]) +
                    "  Entered by: " + row["AW_UP_BY"] + " " + row["USER_NAME"]);
                report.AppendLine("   Approval date/time: " + FormatDate(row["AW_UP_DATE"]) + "  Remarks: " + row["AW_REMARK"]);
            }
            report.AppendLine();
            report.AppendLine("Total abnormal records: " + number);
            return report.ToString();
        }

        private static string FormatDate(object value)
        {
            return value == DBNull.Value ? "" : Convert.ToDateTime(value).ToString("dd/MM/yyyy HH:mm");
        }

        private static string FormatApprover(object codeValue, object nameValue)
        {
            string code = Convert.ToString(codeValue).Trim();
            decimal numericCode;
            if (code.Length == 0 || (decimal.TryParse(code, out numericCode) && numericCode == 0))
            {
                return "Not specified";
            }

            string name = Convert.ToString(nameValue).Trim();
            return name.Length == 0 ? code + " (name unavailable)" : name + " (" + code + ")";
        }
    }
}
