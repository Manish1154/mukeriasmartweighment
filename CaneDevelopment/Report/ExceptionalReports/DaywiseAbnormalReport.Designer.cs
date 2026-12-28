namespace CaneDevelopment.Report
{
    partial class DaywiseAbnormalReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.p_main = new System.Windows.Forms.Panel();
            this.grpFilters = new System.Windows.Forms.GroupBox();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.lblApprover = new System.Windows.Forms.Label();
            this.lblEnteredBy = new System.Windows.Forms.Label();
            this.lblAll = new System.Windows.Forms.Label();
            this.fromDate = new System.Windows.Forms.DateTimePicker();
            this.toDate = new System.Windows.Forms.DateTimePicker();
            this.approverCode = new System.Windows.Forms.TextBox();
            this.enteredBy = new System.Windows.Forms.TextBox();
            this.btnProcess = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.p_main.SuspendLayout();
            this.grpFilters.SuspendLayout();
            this.SuspendLayout();
            //
            // p_main
            //
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.grpFilters);
            this.p_main.Location = new System.Drawing.Point(40, 60);
            this.p_main.Name = "p_main";
            this.p_main.Size = new System.Drawing.Size(540, 230);
            this.p_main.TabIndex = 0;
            //
            // grpFilters
            //
            this.grpFilters.BackColor = System.Drawing.SystemColors.Control;
            this.grpFilters.Controls.Add(this.lblFromDate);
            this.grpFilters.Controls.Add(this.lblToDate);
            this.grpFilters.Controls.Add(this.lblApprover);
            this.grpFilters.Controls.Add(this.lblEnteredBy);
            this.grpFilters.Controls.Add(this.lblAll);
            this.grpFilters.Controls.Add(this.fromDate);
            this.grpFilters.Controls.Add(this.toDate);
            this.grpFilters.Controls.Add(this.approverCode);
            this.grpFilters.Controls.Add(this.enteredBy);
            this.grpFilters.Controls.Add(this.btnProcess);
            this.grpFilters.Controls.Add(this.btnExportCsv);
            this.grpFilters.Controls.Add(this.btnClose);
            this.grpFilters.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpFilters.Location = new System.Drawing.Point(3, 3);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(534, 224);
            this.grpFilters.TabIndex = 0;
            this.grpFilters.TabStop = false;
            this.grpFilters.Text = "Day-wise Cane Abnormal Report";
            //
            // lblFromDate
            //
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Location = new System.Drawing.Point(20, 38);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Text = "Crushing date from";
            //
            // lblToDate
            //
            this.lblToDate.AutoSize = true;
            this.lblToDate.Location = new System.Drawing.Point(337, 38);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Text = "To";
            //
            // lblApprover
            //
            this.lblApprover.AutoSize = true;
            this.lblApprover.Location = new System.Drawing.Point(20, 77);
            this.lblApprover.Name = "lblApprover";
            this.lblApprover.Text = "Approving employee code";
            //
            // lblEnteredBy
            //
            this.lblEnteredBy.AutoSize = true;
            this.lblEnteredBy.Location = new System.Drawing.Point(20, 112);
            this.lblEnteredBy.Name = "lblEnteredBy";
            this.lblEnteredBy.Text = "Approval entered by (login)";
            //
            // lblAll
            //
            this.lblAll.AutoSize = true;
            this.lblAll.Location = new System.Drawing.Point(200, 145);
            this.lblAll.Name = "lblAll";
            this.lblAll.Text = "Leave either code blank for all.";
            //
            // fromDate
            //
            this.fromDate.CustomFormat = "dd/MM/yyyy";
            this.fromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fromDate.Location = new System.Drawing.Point(203, 33);
            this.fromDate.Name = "fromDate";
            this.fromDate.Size = new System.Drawing.Size(110, 23);
            this.fromDate.TabIndex = 0;
            //
            // toDate
            //
            this.toDate.CustomFormat = "dd/MM/yyyy";
            this.toDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.toDate.Location = new System.Drawing.Point(367, 33);
            this.toDate.Name = "toDate";
            this.toDate.Size = new System.Drawing.Size(110, 23);
            this.toDate.TabIndex = 1;
            //
            // approverCode
            //
            this.approverCode.Location = new System.Drawing.Point(203, 74);
            this.approverCode.MaxLength = 100;
            this.approverCode.Name = "approverCode";
            this.approverCode.Size = new System.Drawing.Size(200, 23);
            this.approverCode.TabIndex = 2;
            //
            // enteredBy
            //
            this.enteredBy.Location = new System.Drawing.Point(203, 109);
            this.enteredBy.MaxLength = 100;
            this.enteredBy.Name = "enteredBy";
            this.enteredBy.Size = new System.Drawing.Size(200, 23);
            this.enteredBy.TabIndex = 3;
            //
            // btnProcess
            //
            this.btnProcess.Location = new System.Drawing.Point(150, 176);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(95, 30);
            this.btnProcess.TabIndex = 4;
            this.btnProcess.Text = "&Process";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.Process_Click);
            //
            // btnExportCsv
            //
            this.btnExportCsv.Location = new System.Drawing.Point(255, 176);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(110, 30);
            this.btnExportCsv.TabIndex = 5;
            this.btnExportCsv.Text = "Export &CSV";
            this.btnExportCsv.UseVisualStyleBackColor = true;
            this.btnExportCsv.Click += new System.EventHandler(this.ExportCsv_Click);
            //
            // btnClose
            //
            this.btnClose.Location = new System.Drawing.Point(375, 176);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 30);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.Close_Click);
            //
            // DaywiseAbnormalReport
            //
            this.AcceptButton = this.btnProcess;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 340);
            this.Controls.Add(this.p_main);
            this.Name = "DaywiseAbnormalReport";
            this.Text = "Day-wise Cane Abnormal Report";
            this.Load += new System.EventHandler(this.DaywiseAbnormalReport_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.GroupBox grpFilters;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Label lblApprover;
        private System.Windows.Forms.Label lblEnteredBy;
        private System.Windows.Forms.Label lblAll;
        private System.Windows.Forms.DateTimePicker fromDate;
        private System.Windows.Forms.DateTimePicker toDate;
        private System.Windows.Forms.TextBox approverCode;
        private System.Windows.Forms.TextBox enteredBy;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnClose;
    }
}
