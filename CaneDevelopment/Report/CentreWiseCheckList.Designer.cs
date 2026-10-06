namespace CaneDevelopment.Report
{
    partial class CentreWiseCheckList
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
            this.txtCenterFrom = new System.Windows.Forms.TextBox();
            this.txtCenterTo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.label14 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.san_form1 = new sql_san.san_form(this.components);
            this.cbOnlyUnprint = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // txtCenterFrom
            // 
            this.txtCenterFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtCenterFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCenterFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCenterFrom.Location = new System.Drawing.Point(132, 97);
            this.txtCenterFrom.MaxLength = 3;
            this.txtCenterFrom.Name = "txtCenterFrom";
            this.san_form1.Setrequiered(this.txtCenterFrom, false);
            this.san_form1.Setserial(this.txtCenterFrom, 0);
            this.txtCenterFrom.Size = new System.Drawing.Size(100, 23);
            this.txtCenterFrom.TabIndex = 72;
            this.txtCenterFrom.Text = "0";
            // 
            // txtCenterTo
            // 
            this.txtCenterTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtCenterTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterTo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCenterTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCenterTo.Location = new System.Drawing.Point(268, 97);
            this.txtCenterTo.MaxLength = 3;
            this.txtCenterTo.Name = "txtCenterTo";
            this.san_form1.Setrequiered(this.txtCenterTo, false);
            this.san_form1.Setserial(this.txtCenterTo, 0);
            this.txtCenterTo.Size = new System.Drawing.Size(100, 23);
            this.txtCenterTo.TabIndex = 73;
            this.txtCenterTo.Text = "9999";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(49, 102);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(79, 13);
            this.label6.TabIndex = 79;
            this.label6.Text = "Center From:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(236, 102);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 80;
            this.label5.Text = "To:";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(268, 125);
            this.dtpTo.Name = "dtpTo";
            this.san_form1.Setrequiered(this.dtpTo, false);
            this.san_form1.Setserial(this.dtpTo, 0);
            this.dtpTo.Size = new System.Drawing.Size(100, 20);
            this.dtpTo.TabIndex = 75;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(132, 126);
            this.dtpFrom.Name = "dtpFrom";
            this.san_form1.Setrequiered(this.dtpFrom, false);
            this.san_form1.Setserial(this.dtpFrom, 0);
            this.dtpFrom.Size = new System.Drawing.Size(100, 20);
            this.dtpFrom.TabIndex = 74;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(55, 131);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(62, 13);
            this.label14.TabIndex = 77;
            this.label14.Text = "Date From :";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(236, 131);
            this.label17.Name = "label17";
            this.san_form1.Setrequiered(this.label17, false);
            this.san_form1.Setserial(this.label17, 0);
            this.label17.Size = new System.Drawing.Size(26, 13);
            this.label17.TabIndex = 78;
            this.label17.Text = "To :";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(163, 175);
            this.button1.Name = "button1";
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(111, 27);
            this.button1.TabIndex = 76;
            this.button1.Text = "Process";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // san_form1
            // 
            this.san_form1.check_exist = null;
            this.san_form1.current_form = this;
            this.san_form1.delete_work = null;
            this.san_form1.DirectFormFill = null;
            this.san_form1.fill_formgrid = null;
            this.san_form1.form_validation = null;
            this.san_form1.helplist = new sql_san.helpwork[0];
            this.san_form1.is_closeonescape = false;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            this.san_form1.num_fields = new sql_san.numberfields[0];
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // cbOnlyUnprint
            // 
            this.cbOnlyUnprint.AutoSize = true;
            this.cbOnlyUnprint.Location = new System.Drawing.Point(58, 175);
            this.cbOnlyUnprint.Name = "cbOnlyUnprint";
            this.san_form1.Setrequiered(this.cbOnlyUnprint, false);
            this.san_form1.Setserial(this.cbOnlyUnprint, 0);
            this.cbOnlyUnprint.Size = new System.Drawing.Size(84, 17);
            this.cbOnlyUnprint.TabIndex = 81;
            this.cbOnlyUnprint.Text = "Only Unprint";
            this.cbOnlyUnprint.UseVisualStyleBackColor = true;
            // 
            // CentreWiseCheckList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(480, 408);
            this.Controls.Add(this.cbOnlyUnprint);
            this.Controls.Add(this.txtCenterFrom);
            this.Controls.Add(this.txtCenterTo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.button1);
            this.Name = "CentreWiseCheckList";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Centre Wise CheckList";
            this.Load += new System.EventHandler(this.CentreWiseCheckList_Load);
            this.Controls.SetChildIndex(this.button1, 0);
            this.Controls.SetChildIndex(this.label17, 0);
            this.Controls.SetChildIndex(this.label14, 0);
            this.Controls.SetChildIndex(this.dtpFrom, 0);
            this.Controls.SetChildIndex(this.dtpTo, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.label6, 0);
            this.Controls.SetChildIndex(this.txtCenterTo, 0);
            this.Controls.SetChildIndex(this.txtCenterFrom, 0);
            this.Controls.SetChildIndex(this.cbOnlyUnprint, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCenterFrom;
        private System.Windows.Forms.TextBox txtCenterTo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button button1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.CheckBox cbOnlyUnprint;
    }
}