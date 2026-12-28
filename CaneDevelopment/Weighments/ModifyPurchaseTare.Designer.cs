namespace CaneDevelopment.Weighment
{
    partial class ModifyPurchaseTare
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPurchaseNo;
        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.Label lblTare;
        private System.Windows.Forms.Label lblJoona;
        private System.Windows.Forms.Label lblNetWeight;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblSmpAmount;
        private System.Windows.Forms.TextBox txtPurchaseNo;
        private System.Windows.Forms.TextBox txtGross;
        private System.Windows.Forms.TextBox txtTare;
        private System.Windows.Forms.TextBox txtJoona;
        private System.Windows.Forms.TextBox txtNetWeight;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.TextBox txtSmpAmount;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblChanges;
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
            this.lblPurchaseNo = new System.Windows.Forms.Label();
            this.lblGross = new System.Windows.Forms.Label();
            this.lblTare = new System.Windows.Forms.Label();
            this.lblJoona = new System.Windows.Forms.Label();
            this.lblNetWeight = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblSmpAmount = new System.Windows.Forms.Label();
            this.txtPurchaseNo = new System.Windows.Forms.TextBox();
            this.txtGross = new System.Windows.Forms.TextBox();
            this.txtTare = new System.Windows.Forms.TextBox();
            this.txtJoona = new System.Windows.Forms.TextBox();
            this.txtNetWeight = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.txtSmpAmount = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblChanges = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            SetLabel(this.lblPurchaseNo, "Purchase Tare No", 24, 34);
            SetLabel(this.lblGross, "Gross Wt", 24, 76);
            SetLabel(this.lblTare, "Tare Wt", 24, 118);
            SetLabel(this.lblJoona, "Joona", 24, 160);
            SetLabel(this.lblAmount, "Amount", 384, 76);
            SetLabel(this.lblSmpAmount, "SMP Amount", 384, 118);
            SetLabel(this.lblNetWeight, "Net Wt", 384, 160);
            this.txtPurchaseNo.Font = new System.Drawing.Font("Calibri", 11F);
            this.txtPurchaseNo.Location = new System.Drawing.Point(170, 30);
            this.txtPurchaseNo.MaxLength = 9;
            this.txtPurchaseNo.Name = "txtPurchaseNo";
            this.txtPurchaseNo.Size = new System.Drawing.Size(180, 25);
            this.txtPurchaseNo.TextChanged += new System.EventHandler(this.txtPurchaseNo_TextChanged);
            this.txtPurchaseNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPurchaseNo_KeyDown);
            this.txtPurchaseNo.Leave += new System.EventHandler(this.txtPurchaseNo_Leave);
            SetReadOnly(this.txtGross, 170, 72, "txtGross");
            this.txtTare.Font = new System.Drawing.Font("Calibri", 11F);
            this.txtTare.Location = new System.Drawing.Point(170, 114);
            this.txtTare.MaxLength = 12;
            this.txtTare.Name = "txtTare";
            this.txtTare.Size = new System.Drawing.Size(180, 25);
            this.txtTare.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTare.TextChanged += new System.EventHandler(this.txtTare_TextChanged);
            SetReadOnly(this.txtJoona, 170, 156, "txtJoona");
            SetReadOnly(this.txtAmount, 490, 72, "txtAmount");
            SetReadOnly(this.txtSmpAmount, 490, 114, "txtSmpAmount");
            SetReadOnly(this.txtNetWeight, 490, 156, "txtNetWeight");
            this.btnSave.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(170, 202);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(95, 30);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.lblChanges.AutoEllipsis = true;
            this.lblChanges.Font = new System.Drawing.Font("Calibri", 10F);
            this.lblChanges.Location = new System.Drawing.Point(24, 248);
            this.lblChanges.Name = "lblChanges";
            this.lblChanges.Size = new System.Drawing.Size(700, 42);
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Font = new System.Drawing.Font("Calibri", 10F);
            this.lblStatus.Location = new System.Drawing.Point(24, 296);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(700, 32);
            this.Name = "ModifyPurchaseTare";
            this.Text = "Modify Purchase Tare";
            this.ClientSize = new System.Drawing.Size(750, 345);
            this.Font = new System.Drawing.Font("Calibri", 10F);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblChanges);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtSmpAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.txtNetWeight);
            this.Controls.Add(this.txtJoona);
            this.Controls.Add(this.txtTare);
            this.Controls.Add(this.txtGross);
            this.Controls.Add(this.txtPurchaseNo);
            this.Controls.Add(this.lblSmpAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblNetWeight);
            this.Controls.Add(this.lblJoona);
            this.Controls.Add(this.lblTare);
            this.Controls.Add(this.lblGross);
            this.Controls.Add(this.lblPurchaseNo);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static void SetLabel(System.Windows.Forms.Label label, string text, int x, int y)
        {
            label.AutoSize = true;
            label.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            label.Location = new System.Drawing.Point(x, y);
            label.Text = text;
        }

        private static void SetReadOnly(System.Windows.Forms.TextBox textBox, int x, int y, string name)
        {
            textBox.Font = new System.Drawing.Font("Calibri", 11F);
            textBox.Location = new System.Drawing.Point(x, y);
            textBox.Name = name;
            textBox.ReadOnly = true;
            textBox.Size = new System.Drawing.Size(180, 25);
            textBox.TabStop = false;
            textBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        }
    }
}
