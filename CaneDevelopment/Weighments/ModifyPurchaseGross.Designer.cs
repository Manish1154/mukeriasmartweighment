namespace CaneDevelopment.Weighment
{
    partial class ModifyPurchaseGross
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblGrossNo;
        private System.Windows.Forms.Label lblGrossWt;
        private System.Windows.Forms.TextBox txtGrossNo;
        private System.Windows.Forms.TextBox txtGrossWt;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblStatus;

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
            this.lblGrossNo = new System.Windows.Forms.Label();
            this.lblGrossWt = new System.Windows.Forms.Label();
            this.txtGrossNo = new System.Windows.Forms.TextBox();
            this.txtGrossWt = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblGrossNo.AutoSize = true;
            this.lblGrossNo.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            this.lblGrossNo.Location = new System.Drawing.Point(28, 36);
            this.lblGrossNo.Name = "lblGrossNo";
            this.lblGrossNo.Size = new System.Drawing.Size(105, 18);
            this.lblGrossNo.Text = "Gross Slip No";
            this.txtGrossNo.Font = new System.Drawing.Font("Calibri", 11F);
            this.txtGrossNo.Location = new System.Drawing.Point(160, 32);
            this.txtGrossNo.MaxLength = 8;
            this.txtGrossNo.Name = "txtGrossNo";
            this.txtGrossNo.Size = new System.Drawing.Size(190, 25);
            this.txtGrossNo.TextChanged += new System.EventHandler(this.txtGrossNo_TextChanged);
            this.txtGrossNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGrossNo_KeyDown);
            this.txtGrossNo.Leave += new System.EventHandler(this.txtGrossNo_Leave);
            this.lblGrossWt.AutoSize = true;
            this.lblGrossWt.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            this.lblGrossWt.Location = new System.Drawing.Point(28, 80);
            this.lblGrossWt.Name = "lblGrossWt";
            this.lblGrossWt.Size = new System.Drawing.Size(68, 18);
            this.lblGrossWt.Text = "Gross Wt";
            this.txtGrossWt.Font = new System.Drawing.Font("Calibri", 11F);
            this.txtGrossWt.Location = new System.Drawing.Point(160, 76);
            this.txtGrossWt.Name = "txtGrossWt";
            this.txtGrossWt.Size = new System.Drawing.Size(190, 25);
            this.txtGrossWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnSave.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(160, 122);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(95, 30);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Font = new System.Drawing.Font("Calibri", 10F);
            this.lblStatus.Location = new System.Drawing.Point(28, 170);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(500, 35);
            this.Name = "ModifyPurchaseGross";
            this.Text = "Modify Purchase Gross";
            this.ClientSize = new System.Drawing.Size(560, 230);
            this.Font = new System.Drawing.Font("Calibri", 10F);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtGrossWt);
            this.Controls.Add(this.txtGrossNo);
            this.Controls.Add(this.lblGrossWt);
            this.Controls.Add(this.lblGrossNo);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
