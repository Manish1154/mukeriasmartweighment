using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighment
{
    public sealed class TransferOtherPurchaseForm : Form
    {
        private readonly DateTimePicker transferDatePicker;
        private readonly Button compareCountButton;
        private readonly Button transferButton;
        private readonly Label statusLabel;
        private bool isBusy;

        public TransferOtherPurchaseForm()
        {
            Text = "Transfer Other Purchase";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new System.Drawing.Size(590, 150);

            Label dateLabel = new Label
            {
                AutoSize = true,
                Location = new System.Drawing.Point(20, 32),
                Text = "Transaction date:"
            };

            transferDatePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd-MM-yyyy",
                Location = new System.Drawing.Point(135, 27),
                Width = 145,
                Value = DateTime.Today
            };

            compareCountButton = new Button
            {
                Location = new System.Drawing.Point(295, 26),
                Size = new System.Drawing.Size(125, 28),
                Text = "Compare Count"
            };
            compareCountButton.Click += compareCountButton_Click;

            transferButton = new Button
            {
                Location = new System.Drawing.Point(435, 26),
                Size = new System.Drawing.Size(120, 28),
                Text = "Transfer"
            };
            transferButton.Click += transferButton_Click;

            statusLabel = new Label
            {
                AutoEllipsis = true,
                Location = new System.Drawing.Point(20, 75),
                Size = new System.Drawing.Size(535, 55),
                Text = "Choose a date, then compare counts or transfer its records."
            };

            Controls.Add(dateLabel);
            Controls.Add(transferDatePicker);
            Controls.Add(compareCountButton);
            Controls.Add(transferButton);
            Controls.Add(statusLabel);
            FormClosing += TransferOtherPurchaseForm_FormClosing;
        }

        private async void compareCountButton_Click(object sender, EventArgs e)
        {
            DateTime transferDate = transferDatePicker.Value.Date;
            SetBusy(true, "Comparing main and Consec record counts...");

            try
            {
                CountComparison counts = await Task.Run(() => CompareCounts(transferDate));
                statusLabel.Text = string.Format(
                    "Date: {0:dd-MM-yyyy} | Main: {1:N0} | Consec: {2:N0} | Difference: {3:N0}",
                    transferDate,
                    counts.MainCount,
                    counts.ConsecCount,
                    counts.MainCount - counts.ConsecCount);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not compare transaction counts. " + ex.Message,
                    "Transfer Other Purchase", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Count comparison failed.";
            }
            finally
            {
                SetBusy(false, statusLabel.Text);
            }
        }

        private async void transferButton_Click(object sender, EventArgs e)
        {
            DateTime transferDate = transferDatePicker.Value.Date;
            DialogResult confirmation = MessageBox.Show(
                this,
                "Transfer TRUCKDAT records with T_DATE on " +
                transferDate.ToString("dd-MM-yyyy") +
                " where ISNULL(T_TARE, 0) > 0 and T_TRF_CNT > 0 to Consec? " +
                "Main database rows will be deleted only after the destination records are verified.",
                "Confirm Transfer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true, "Transferring records...");
            try
            {
                int transferredCount = await Task.Run(() => TransferDate(transferDate));
                statusLabel.Text = string.Format(
                    "Transferred {0:N0} record(s) for {1:dd-MM-yyyy}.",
                    transferredCount,
                    transferDate);
                MessageBox.Show(this, statusLabel.Text, "Transfer Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Transfer failed. Main database records were retained unless the transfer completed. " + ex.Message,
                    "Transfer Other Purchase", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Transfer failed. Review the error message.";
            }
            finally
            {
                SetBusy(false, statusLabel.Text);
            }
        }

        private void SetBusy(bool busy, string status)
        {
            isBusy = busy;
            transferDatePicker.Enabled = !busy;
            compareCountButton.Enabled = !busy;
            transferButton.Enabled = !busy;
            statusLabel.Text = status;
            UseWaitCursor = busy;
        }

        private void TransferOtherPurchaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isBusy)
            {
                e.Cancel = true;
            }
        }

        private static CountComparison CompareCounts(DateTime transferDate)
        {
            DateTime nextDate = transferDate.AddDays(1);
            string division = GetDivision();
            return new CountComparison
            {
                MainCount = GetDateCount(Constr.constr, transferDate, nextDate, division),
                ConsecCount = GetDateCount(Constr.consec, transferDate, nextDate, division)
            };
        }

        private static string GetDivision()
        {
            string division = ConfigurationManager.AppSettings["Division"];
            if (string.IsNullOrWhiteSpace(division))
            {
                throw new InvalidOperationException("The Division application setting is missing or empty.");
            }

            division = division.Trim();
            if (division.Length > 2)
            {
                throw new InvalidOperationException("The Division application setting cannot exceed 2 characters.");
            }

            return division;
        }

        private static long GetDateCount(string connectionString, DateTime fromDate, DateTime toDate, string division)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "SELECT COUNT_BIG(*) FROM dbo.TRUCKDAT " +
                "WHERE T_DATE >= @FromDate AND T_DATE < @ToDate " +
                "AND ISNULL(T_TARE, 0) > 0 AND T_TRF_CNT > 0 AND T_DIVN = @Division",
                connection))
            {
                AddTransferParameters(command, fromDate, toDate, division);
                connection.Open();
                return Convert.ToInt64(command.ExecuteScalar());
            }
        }

        private static int TransferDate(DateTime transferDate)
        {
            DateTime nextDate = transferDate.AddDays(1);
            string division = GetDivision();
            using (SqlConnection sourceConnection = new SqlConnection(Constr.constr))
            {
                sourceConnection.Open();
                using (SqlTransaction sourceTransaction = sourceConnection.BeginTransaction(IsolationLevel.Serializable))
                {
                    DataTable truckData = new DataTable();
                    using (SqlCommand selectCommand = new SqlCommand(
                        "SELECT * FROM dbo.TRUCKDAT WITH (UPDLOCK, HOLDLOCK) " +
                        "WHERE T_DATE >= @FromDate AND T_DATE < @ToDate " +
                        "AND ISNULL(T_TARE, 0) > 0 AND T_TRF_CNT > 0 AND T_DIVN = @Division",
                        sourceConnection,
                        sourceTransaction))
                    {
                        AddTransferParameters(selectCommand, transferDate, nextDate, division);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(selectCommand))
                        {
                            adapter.Fill(truckData);
                        }
                    }

                    if (truckData.Rows.Count == 0)
                    {
                        sourceTransaction.Commit();
                        return 0;
                    }

                    using (SqlConnection destinationConnection = new SqlConnection(Constr.consec))
                    {
                        destinationConnection.Open();
                        using (SqlTransaction destinationTransaction = destinationConnection.BeginTransaction(IsolationLevel.Serializable))
                        {
                            using (SqlCommand createStageCommand = new SqlCommand(
                                "IF OBJECT_ID(N'tempdb..#TransferOtherPurchase') IS NOT NULL " +
                                "DROP TABLE #TransferOtherPurchase; " +
                                "SELECT TOP (0) * INTO #TransferOtherPurchase FROM dbo.TRUCKDAT",
                                destinationConnection,
                                destinationTransaction))
                            {
                                createStageCommand.ExecuteNonQuery();
                            }

                            DataTable destinationColumns = GetTransferableColumns(destinationConnection, destinationTransaction);
                            List<string> columnNames = new List<string>();
                            List<string> quotedColumnNames = new List<string>();
                            foreach (DataRow column in destinationColumns.Rows)
                            {
                                string columnName = column["name"].ToString();
                                if (truckData.Columns.Contains(columnName))
                                {
                                    columnNames.Add(columnName);
                                    quotedColumnNames.Add(QuoteIdentifier(columnName));
                                }
                            }

                            if (!columnNames.Contains("T_GETPASS") ||
                                !columnNames.Contains("T_CHALLAN") ||
                                !columnNames.Contains("T_TRF_CNT") ||
                                !columnNames.Contains("T_DIVN"))
                            {
                                throw new InvalidOperationException(
                                    "The source and destination TRUCKDAT tables must both contain T_GETPASS, T_CHALLAN, T_TRF_CNT, and T_DIVN.");
                            }

                            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(
                                destinationConnection,
                                SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.CheckConstraints,
                                destinationTransaction))
                            {
                                bulkCopy.DestinationTableName = "#TransferOtherPurchase";
                                foreach (string columnName in columnNames)
                                {
                                    bulkCopy.ColumnMappings.Add(columnName, columnName);
                                }

                                bulkCopy.WriteToServer(truckData);
                            }

                            using (SqlCommand replaceCommand = new SqlCommand(
                                "DELETE targetRow " +
                                "FROM dbo.TRUCKDAT AS targetRow " +
                                "INNER JOIN #TransferOtherPurchase AS sourceRow " +
                                "ON targetRow.T_GETPASS = sourceRow.T_GETPASS " +
                                "AND targetRow.T_CHALLAN = sourceRow.T_CHALLAN " +
                                "AND (targetRow.T_TRF_CNT = sourceRow.T_TRF_CNT " +
                                "OR (targetRow.T_TRF_CNT IS NULL AND sourceRow.T_TRF_CNT IS NULL)) " +
                                "WHERE targetRow.T_DIVN = @Division AND sourceRow.T_DIVN = @Division; " +
                                "INSERT INTO dbo.TRUCKDAT (" + string.Join(", ", quotedColumnNames.ToArray()) + ") " +
                                "SELECT " + string.Join(", ", quotedColumnNames.ToArray()) +
                                " FROM #TransferOtherPurchase WHERE T_DIVN = @Division;",
                                destinationConnection,
                                destinationTransaction))
                            {
                                replaceCommand.Parameters.Add("@Division", SqlDbType.VarChar, 2).Value = division;
                                replaceCommand.ExecuteNonQuery();
                            }

                            foreach (DataRow row in truckData.Rows)
                            {
                                using (SqlCommand rateCommand = new SqlCommand(
                                    "dbo.GW_B_UPDATE_TK_RATE",
                                    destinationConnection,
                                    destinationTransaction))
                                {
                                    rateCommand.CommandType = CommandType.StoredProcedure;

                                    SqlParameter grossSlipParameter = rateCommand.Parameters.Add("@GrossSlipNo", SqlDbType.Decimal);
                                    grossSlipParameter.Precision = 8;
                                    grossSlipParameter.Scale = 0;
                                    grossSlipParameter.Value = row["T_GETPASS"];

                                    SqlParameter challanParameter = rateCommand.Parameters.Add("@ChallanNo", SqlDbType.Decimal);
                                    challanParameter.Precision = 13;
                                    challanParameter.Scale = 0;
                                    challanParameter.Value = row["T_CHALLAN"];

                                    rateCommand.ExecuteNonQuery();
                                }
                            }

                            using (SqlCommand verifyCommand = new SqlCommand(
                                "SELECT COUNT_BIG(*) FROM #TransferOtherPurchase AS sourceRow " +
                                "WHERE sourceRow.T_DIVN = @Division " +
                                "AND (SELECT COUNT_BIG(*) FROM dbo.TRUCKDAT AS targetRow " +
                                "WHERE targetRow.T_GETPASS = sourceRow.T_GETPASS " +
                                "AND targetRow.T_CHALLAN = sourceRow.T_CHALLAN " +
                                "AND targetRow.T_DIVN = sourceRow.T_DIVN " +
                                "AND (targetRow.T_TRF_CNT = sourceRow.T_TRF_CNT " +
                                "OR (targetRow.T_TRF_CNT IS NULL AND sourceRow.T_TRF_CNT IS NULL))) <> 1",
                                destinationConnection,
                                destinationTransaction))
                            {
                                verifyCommand.Parameters.Add("@Division", SqlDbType.VarChar, 2).Value = division;
                                if (Convert.ToInt64(verifyCommand.ExecuteScalar()) != 0)
                                {
                                    throw new InvalidOperationException(
                                        "One or more destination records could not be verified; the main records were retained.");
                                }
                            }

                            destinationTransaction.Commit();
                        }
                    }

                    using (SqlCommand deleteSourceCommand = new SqlCommand(
                        "DECLARE @DeletedRows TABLE (T_GETPASS NUMERIC(8, 0) NOT NULL PRIMARY KEY); " +
                        "DELETE FROM dbo.TRUCKDAT " +
                        "OUTPUT deleted.T_GETPASS INTO @DeletedRows " +
                        "WHERE T_DATE >= @FromDate AND T_DATE < @ToDate " +
                        "AND ISNULL(T_TARE, 0) > 0 AND T_TRF_CNT > 0 AND T_DIVN = @Division; " +
                        "SELECT COUNT(*) FROM @DeletedRows;",
                        sourceConnection,
                        sourceTransaction))
                    {
                        AddTransferParameters(deleteSourceCommand, transferDate, nextDate, division);
                        int deletedCount = Convert.ToInt32(deleteSourceCommand.ExecuteScalar());
                        if (deletedCount != truckData.Rows.Count)
                        {
                            throw new InvalidOperationException(
                                "The number of main database records deleted did not match the transferred batch.");
                        }
                    }

                    sourceTransaction.Commit();
                    return truckData.Rows.Count;
                }
            }
        }

        private static DataTable GetTransferableColumns(SqlConnection sourceConnection, SqlTransaction sourceTransaction)
        {
            DataTable columns = new DataTable();
            using (SqlCommand command = new SqlCommand(
                "SELECT c.name FROM sys.columns c " +
                "INNER JOIN sys.types t ON c.user_type_id = t.user_type_id " +
                "WHERE c.object_id = OBJECT_ID(N'dbo.TRUCKDAT') AND c.is_computed = 0 " +
                "AND t.name NOT IN (N'timestamp', N'rowversion') ORDER BY c.column_id",
                sourceConnection,
                sourceTransaction))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                adapter.Fill(columns);
            }

            return columns;
        }

        private static string QuoteIdentifier(string identifier)
        {
            return "[" + identifier.Replace("]", "]]") + "]";
        }

        private static void AddTransferParameters(SqlCommand command, DateTime fromDate, DateTime toDate, string division)
        {
            command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
            command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
            command.Parameters.Add("@Division", SqlDbType.VarChar, 2).Value = division;
        }

        private sealed class CountComparison
        {
            public long MainCount { get; set; }
            public long ConsecCount { get; set; }
        }
    }
}
