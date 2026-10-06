using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CaneDevelopment.Reports
{
    public class ReportSettings
    {
        public static ExportOptions SetReportRowCol(int rows, int col, string DestinationFile)
        {
            DiskFileDestinationOptions destinationkoptions = new DiskFileDestinationOptions()
            {
                DiskFileName = DestinationFile
            };
            TextFormatOptions formatoptions = new TextFormatOptions()
            {
                LinesPerPage = rows,
                CharactersPerInch = col
            };

            ExportOptions exportopt = new ExportOptions()
            {
                ExportDestinationType = ExportDestinationType.DiskFile,
                ExportFormatType = ExportFormatType.Text,
                ExportDestinationOptions = destinationkoptions,
                ExportFormatOptions = formatoptions
            };
            return exportopt;
        }

        internal static void ReportOpenExport(string fileName, ReportClass CrReport, System.Data.DataTable dt)
        {
            Cursor.Current = Cursors.WaitCursor;
            CrReport.SetDataSource(dt);
            CrReport.Export(ReportSettings.SetReportRowCol(70, 15, fileName));
            frmprint frprint = new frmprint();
            frprint.crreportviewer.ReportSource = CrReport;
            frprint.FileName = fileName;
           // frprint.ShowDialog();
            Cursor.Current = Cursors.Default;
        }
    }
}
