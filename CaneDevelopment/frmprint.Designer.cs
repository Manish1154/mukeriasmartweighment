namespace CaneDevelopment
{
    partial class frmprint
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.crreportviewer = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.btn_dot_print = new System.Windows.Forms.Button();
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // crreportviewer
            // 
            this.crreportviewer.ActiveViewIndex = -1;
            this.crreportviewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crreportviewer.Cursor = System.Windows.Forms.Cursors.Default;
            this.crreportviewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crreportviewer.Location = new System.Drawing.Point(0, 0);
            this.crreportviewer.Name = "crreportviewer";
            this.crreportviewer.Size = new System.Drawing.Size(959, 449);
            this.crreportviewer.TabIndex = 0;
            // 
            // btn_dot_print
            // 
            this.btn_dot_print.Location = new System.Drawing.Point(502, 1);
            this.btn_dot_print.Name = "btn_dot_print";
            this.btn_dot_print.Size = new System.Drawing.Size(111, 23);
            this.btn_dot_print.TabIndex = 1;
            this.btn_dot_print.Text = "Print on LPT";
            this.btn_dot_print.UseVisualStyleBackColor = true;
            this.btn_dot_print.Click += new System.EventHandler(this.btn_dot_print_Click);
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(619, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(111, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Notepad";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmprint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(959, 449);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btn_dot_print);
            this.Controls.Add(this.crreportviewer);
            this.Name = "frmprint";
            this.Text = "frmprint";
            this.ResumeLayout(false);

        }

        #endregion

        public CrystalDecisions.Windows.Forms.CrystalReportViewer crreportviewer;
        public System.Windows.Forms.Button btn_dot_print;
        private UserManagement.UserActions userActions1;
        public System.Windows.Forms.Button button1;

    }
}