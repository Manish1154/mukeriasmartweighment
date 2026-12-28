namespace CaneDevelopment.Report
{
    partial class ReprintLogReport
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblDocument = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.fromDate = new System.Windows.Forms.DateTimePicker();
            this.toDate = new System.Windows.Forms.DateTimePicker();
            this.users = new System.Windows.Forms.ComboBox();
            this.documentNo = new System.Windows.Forms.TextBox();
            this.types = new System.Windows.Forms.ComboBox();
            this.btnProcess = new System.Windows.Forms.Button();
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
            this.p_main.Size = new System.Drawing.Size(490, 270);
            this.p_main.TabIndex = 0;
            //
            // grpFilters
            //
            this.grpFilters.BackColor = System.Drawing.SystemColors.Control;
            this.grpFilters.Controls.Add(this.lblFrom);
            this.grpFilters.Controls.Add(this.lblTo);
            this.grpFilters.Controls.Add(this.lblUser);
            this.grpFilters.Controls.Add(this.lblDocument);
            this.grpFilters.Controls.Add(this.lblType);
            this.grpFilters.Controls.Add(this.fromDate);
            this.grpFilters.Controls.Add(this.toDate);
            this.grpFilters.Controls.Add(this.users);
            this.grpFilters.Controls.Add(this.documentNo);
            this.grpFilters.Controls.Add(this.types);
            this.grpFilters.Controls.Add(this.btnProcess);
            this.grpFilters.Controls.Add(this.btnClose);
            this.grpFilters.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpFilters.Location = new System.Drawing.Point(3, 3);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(484, 264);
            this.grpFilters.TabIndex = 0;
            this.grpFilters.TabStop = false;
            this.grpFilters.Text = "Reprint Log Report";
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(22, 38);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "Date from";
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(250, 38);
            this.lblTo.Name = "lblTo";
            this.lblTo.Text = "To";
            //
            // lblUser
            //
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(22, 78);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "User";
            //
            // lblDocument
            //
            this.lblDocument.AutoSize = true;
            this.lblDocument.Location = new System.Drawing.Point(22, 118);
            this.lblDocument.Name = "lblDocument";
            this.lblDocument.Text = "Document no.";
            //
            // lblType
            //
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(22, 158);
            this.lblType.Name = "lblType";
            this.lblType.Text = "Type";
            //
            // fromDate
            //
            this.fromDate.CustomFormat = "dd/MM/yyyy";
            this.fromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fromDate.Location = new System.Drawing.Point(105, 33);
            this.fromDate.Name = "fromDate";
            this.fromDate.Size = new System.Drawing.Size(110, 23);
            this.fromDate.TabIndex = 0;
            //
            // toDate
            //
            this.toDate.CustomFormat = "dd/MM/yyyy";
            this.toDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.toDate.Location = new System.Drawing.Point(285, 33);
            this.toDate.Name = "toDate";
            this.toDate.Size = new System.Drawing.Size(110, 23);
            this.toDate.TabIndex = 1;
            //
            // users
            //
            this.users.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.users.FormattingEnabled = true;
            this.users.Location = new System.Drawing.Point(105, 75);
            this.users.Name = "users";
            this.users.Size = new System.Drawing.Size(290, 23);
            this.users.TabIndex = 2;
            //
            // documentNo
            //
            this.documentNo.Location = new System.Drawing.Point(105, 115);
            this.documentNo.MaxLength = 50;
            this.documentNo.Name = "documentNo";
            this.documentNo.Size = new System.Drawing.Size(290, 23);
            this.documentNo.TabIndex = 3;
            //
            // types
            //
            this.types.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.types.FormattingEnabled = true;
            this.types.Location = new System.Drawing.Point(105, 155);
            this.types.Name = "types";
            this.types.Size = new System.Drawing.Size(290, 23);
            this.types.TabIndex = 4;
            //
            // btnProcess
            //
            this.btnProcess.Location = new System.Drawing.Point(185, 205);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(100, 30);
            this.btnProcess.TabIndex = 5;
            this.btnProcess.Text = "&Process";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            //
            // btnClose
            //
            this.btnClose.Location = new System.Drawing.Point(295, 205);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // ReprintLogReport
            //
            this.AcceptButton = this.btnProcess;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(570, 380);
            this.Controls.Add(this.p_main);
            this.Name = "ReprintLogReport";
            this.Text = "Reprint Log Report";
            this.Load += new System.EventHandler(this.ReprintLogReport_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.GroupBox grpFilters;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblDocument;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.DateTimePicker fromDate;
        private System.Windows.Forms.DateTimePicker toDate;
        private System.Windows.Forms.ComboBox users;
        private System.Windows.Forms.TextBox documentNo;
        private System.Windows.Forms.ComboBox types;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnClose;
    }
}
