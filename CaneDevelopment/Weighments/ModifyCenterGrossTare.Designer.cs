namespace CaneDevelopment.Weighment
{
    partial class ModifyCenterGrossTare
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblGetPass;
        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.Label lblTare;
        private System.Windows.Forms.Label lblJoona;
        private System.Windows.Forms.Label lblNet;
        private System.Windows.Forms.Label lblToken;
        private System.Windows.Forms.Label lblTareDate;
        private System.Windows.Forms.Label lblGrossDate;
        private System.Windows.Forms.Label lblTokenDate;
        private System.Windows.Forms.Label lblTransporter;
        private System.Windows.Forms.Label lblLoader;
        private System.Windows.Forms.TextBox txtGetPass;
        private System.Windows.Forms.TextBox txtGross;
        private System.Windows.Forms.TextBox txtTare;
        private System.Windows.Forms.TextBox txtJoona;
        private System.Windows.Forms.TextBox txtNetWeight;
        private System.Windows.Forms.TextBox txtToken;
        private System.Windows.Forms.TextBox txtTareDate;
        private System.Windows.Forms.TextBox txtGrossDate;
        private System.Windows.Forms.TextBox txtTokenDate;
        private System.Windows.Forms.ComboBox cmbTransporter;
        private System.Windows.Forms.ComboBox cmbLoader;
        private System.Windows.Forms.Label lblTareNote;
        private System.Windows.Forms.Label lblChanges;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnSave;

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
            this.lblGetPass = new System.Windows.Forms.Label();
            this.lblGross = new System.Windows.Forms.Label();
            this.lblTare = new System.Windows.Forms.Label();
            this.lblJoona = new System.Windows.Forms.Label();
            this.lblNet = new System.Windows.Forms.Label();
            this.lblToken = new System.Windows.Forms.Label();
            this.lblTareDate = new System.Windows.Forms.Label();
            this.lblGrossDate = new System.Windows.Forms.Label();
            this.lblTokenDate = new System.Windows.Forms.Label();
            this.lblTransporter = new System.Windows.Forms.Label();
            this.lblLoader = new System.Windows.Forms.Label();
            this.txtGetPass = new System.Windows.Forms.TextBox();
            this.txtGross = new System.Windows.Forms.TextBox();
            this.txtTare = new System.Windows.Forms.TextBox();
            this.txtJoona = new System.Windows.Forms.TextBox();
            this.txtNetWeight = new System.Windows.Forms.TextBox();
            this.txtToken = new System.Windows.Forms.TextBox();
            this.txtTareDate = new System.Windows.Forms.TextBox();
            this.txtGrossDate = new System.Windows.Forms.TextBox();
            this.txtTokenDate = new System.Windows.Forms.TextBox();
            this.cmbTransporter = new System.Windows.Forms.ComboBox();
            this.cmbLoader = new System.Windows.Forms.ComboBox();
            this.lblTareNote = new System.Windows.Forms.Label();
            this.lblChanges = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            SetLabel(this.lblGetPass, "Get Pass", 24, 34);
            SetLabel(this.lblGross, "Gross Wt", 24, 76);
            SetLabel(this.lblTare, "Tare Wt", 24, 118);
            SetLabel(this.lblJoona, "Joona", 24, 160);
            SetLabel(this.lblToken, "Token Number", 385, 34);
            SetLabel(this.lblTareDate, "Tare Date", 385, 76);
            SetLabel(this.lblGrossDate, "Gross Date", 385, 118);
            SetLabel(this.lblTokenDate, "Token Date", 385, 160);
            SetLabel(this.lblNet, "Net Wt", 385, 202);
            SetLabel(this.lblTransporter, "Transporter", 24, 244);
            SetLabel(this.lblLoader, "Loader", 385, 244);
            this.txtGetPass.Font = new System.Drawing.Font("Calibri", 11F);
            this.txtGetPass.Location = new System.Drawing.Point(130, 30);
            this.txtGetPass.MaxLength = 8;
            this.txtGetPass.Name = "txtGetPass";
            this.txtGetPass.Size = new System.Drawing.Size(190, 25);
            this.txtGetPass.TextChanged += new System.EventHandler(this.txtGetPass_TextChanged);
            this.txtGetPass.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGetPass_KeyDown);
            this.txtGetPass.Leave += new System.EventHandler(this.txtGetPass_Leave);
            SetEditable(this.txtGross, 130, 72, "txtGross");
            this.txtGross.TextChanged += new System.EventHandler(this.txtGross_TextChanged);
            SetEditable(this.txtTare, 130, 114, "txtTare");
            this.txtTare.TextChanged += new System.EventHandler(this.txtTare_TextChanged);
            SetReadOnly(this.txtJoona, 130, 156, "txtJoona", 190);
            SetReadOnly(this.txtToken, 500, 30, "txtToken", 210);
            SetReadOnly(this.txtTareDate, 500, 72, "txtTareDate", 210);
            SetReadOnly(this.txtGrossDate, 500, 114, "txtGrossDate", 210);
            SetReadOnly(this.txtTokenDate, 500, 156, "txtTokenDate", 210);
            SetReadOnly(this.txtNetWeight, 500, 198, "txtNetWeight", 210);
            SetCombo(this.cmbTransporter, 130, 240, "cmbTransporter");
            this.cmbTransporter.SelectedIndexChanged += new System.EventHandler(this.cmbTransporter_SelectedIndexChanged);
            SetCombo(this.cmbLoader, 500, 240, "cmbLoader");
            this.cmbLoader.SelectedIndexChanged += new System.EventHandler(this.cmbLoader_SelectedIndexChanged);
            this.lblTareNote.AutoEllipsis = true;
            this.lblTareNote.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.lblTareNote.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTareNote.Location = new System.Drawing.Point(130, 278);
            this.lblTareNote.Name = "lblTareNote";
            this.lblTareNote.Size = new System.Drawing.Size(600, 22);
            this.lblChanges.AutoEllipsis = true;
            this.lblChanges.Font = new System.Drawing.Font("Calibri", 10F);
            this.lblChanges.Location = new System.Drawing.Point(24, 310);
            this.lblChanges.Name = "lblChanges";
            this.lblChanges.Size = new System.Drawing.Size(706, 42);
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Font = new System.Drawing.Font("Calibri", 10F);
            this.lblStatus.Location = new System.Drawing.Point(24, 358);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(706, 26);
            this.btnSave.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(130, 394);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(95, 30);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.Name = "ModifyCenterGrossTare";
            this.Text = "Modify Center Gross And Tare";
            this.ClientSize = new System.Drawing.Size(760, 445);
            this.Font = new System.Drawing.Font("Calibri", 10F);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblChanges);
            this.Controls.Add(this.lblTareNote);
            this.Controls.Add(this.cmbLoader);
            this.Controls.Add(this.cmbTransporter);
            this.Controls.Add(this.txtNetWeight);
            this.Controls.Add(this.txtTokenDate);
            this.Controls.Add(this.txtGrossDate);
            this.Controls.Add(this.txtTareDate);
            this.Controls.Add(this.txtToken);
            this.Controls.Add(this.txtJoona);
            this.Controls.Add(this.txtTare);
            this.Controls.Add(this.txtGross);
            this.Controls.Add(this.txtGetPass);
            this.Controls.Add(this.lblLoader);
            this.Controls.Add(this.lblTransporter);
            this.Controls.Add(this.lblNet);
            this.Controls.Add(this.lblTokenDate);
            this.Controls.Add(this.lblGrossDate);
            this.Controls.Add(this.lblTareDate);
            this.Controls.Add(this.lblToken);
            this.Controls.Add(this.lblJoona);
            this.Controls.Add(this.lblTare);
            this.Controls.Add(this.lblGross);
            this.Controls.Add(this.lblGetPass);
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

        private static void SetEditable(System.Windows.Forms.TextBox textBox, int x, int y, string name)
        {
            textBox.Font = new System.Drawing.Font("Calibri", 11F);
            textBox.Location = new System.Drawing.Point(x, y);
            textBox.MaxLength = 14;
            textBox.Name = name;
            textBox.Size = new System.Drawing.Size(190, 25);
            textBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        }

        private static void SetReadOnly(System.Windows.Forms.TextBox textBox, int x, int y, string name, int width)
        {
            textBox.Font = new System.Drawing.Font("Calibri", 11F);
            textBox.Location = new System.Drawing.Point(x, y);
            textBox.Name = name;
            textBox.ReadOnly = true;
            textBox.Size = new System.Drawing.Size(width, 25);
            textBox.TabStop = false;
            textBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        }

        private static void SetCombo(System.Windows.Forms.ComboBox comboBox, int x, int y, string name)
        {
            comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox.Font = new System.Drawing.Font("Calibri", 11F);
            comboBox.FormattingEnabled = true;
            comboBox.Location = new System.Drawing.Point(x, y);
            comboBox.Name = name;
            comboBox.Size = new System.Drawing.Size(230, 26);
        }
    }
}
