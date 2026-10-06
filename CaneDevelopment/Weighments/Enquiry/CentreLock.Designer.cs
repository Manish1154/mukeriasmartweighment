namespace CaneDevelopment.Weighments.Enquiry
{
    partial class CentreLock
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
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            this.txtChallanNo = new System.Windows.Forms.TextBox();
            this.txtTokenTime = new System.Windows.Forms.TextBox();
            this.txtCentreCode = new System.Windows.Forms.TextBox();
            this.txtArrTime = new System.Windows.Forms.TextBox();
            this.txtDepTime = new System.Windows.Forms.TextBox();
            this.txtTransCode = new System.Windows.Forms.TextBox();
            this.txtNill = new System.Windows.Forms.TextBox();
            this.txtCardNo = new System.Windows.Forms.TextBox();
            this.txtCentreBal = new System.Windows.Forms.TextBox();
            this.txtTruckNo = new System.Windows.Forms.TextBox();
            this.txtCentreClerkCode = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.txtlockstatus = new System.Windows.Forms.GroupBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.label18 = new System.Windows.Forms.Label();
            this.lblDateFormat = new System.Windows.Forms.Label();
            this.txtDepDate = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtCentreClerkName = new System.Windows.Forms.TextBox();
            this.txtTokenDate = new System.Windows.Forms.TextBox();
            this.lblTokenTime = new System.Windows.Forms.Label();
            this.lblTokenNo = new System.Windows.Forms.Label();
            this.lblTokenDate = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtCentreName = new System.Windows.Forms.TextBox();
            this.txtTransName = new System.Windows.Forms.TextBox();
            this.lblSrno = new System.Windows.Forms.Label();
            this.lblCalender = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblPurchyType = new System.Windows.Forms.Label();
            this.lblCentre = new System.Windows.Forms.Label();
            this.lblFTNCOL = new System.Windows.Forms.Label();
            this.lblVariety = new System.Windows.Forms.Label();
            this.lblPurchyMode = new System.Windows.Forms.Label();
            this.txtArrDate = new System.Windows.Forms.TextBox();
            this.san_form1 = new sql_san.san_form(this.components);
            this.txtGatess = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtGrosswt = new System.Windows.Forms.TextBox();
            this.p_main.SuspendLayout();
            this.txtlockstatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtChallanNo
            // 
            this.txtChallanNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtChallanNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtChallanNo.Location = new System.Drawing.Point(121, 46);
            this.txtChallanNo.MaxLength = 10;
            this.txtChallanNo.Name = "txtChallanNo";
            this.san_form1.Setrequiered(this.txtChallanNo, false);
            this.san_form1.Setserial(this.txtChallanNo, 0);
            this.txtChallanNo.Size = new System.Drawing.Size(120, 23);
            this.txtChallanNo.TabIndex = 0;
            this.txtChallanNo.TextChanged += new System.EventHandler(this.txtChallanNo_TextChanged);
            this.txtChallanNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtChallanNo_KeyPress);
            this.txtChallanNo.Leave += new System.EventHandler(this.txtChallanNo_Leave);
            // 
            // txtTokenTime
            // 
            this.txtTokenTime.BackColor = System.Drawing.SystemColors.Window;
            this.txtTokenTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTokenTime.Location = new System.Drawing.Point(559, 46);
            this.txtTokenTime.MaxLength = 4;
            this.txtTokenTime.Name = "txtTokenTime";
            this.txtTokenTime.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtTokenTime, false);
            this.san_form1.Setserial(this.txtTokenTime, 0);
            this.txtTokenTime.Size = new System.Drawing.Size(100, 23);
            this.txtTokenTime.TabIndex = 2;
            // 
            // txtCentreCode
            // 
            this.txtCentreCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCentreCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtCentreCode.Location = new System.Drawing.Point(121, 72);
            this.txtCentreCode.MaxLength = 4;
            this.txtCentreCode.Name = "txtCentreCode";
            this.txtCentreCode.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtCentreCode, false);
            this.san_form1.Setserial(this.txtCentreCode, 0);
            this.txtCentreCode.Size = new System.Drawing.Size(66, 23);
            this.txtCentreCode.TabIndex = 3;
            // 
            // txtArrTime
            // 
            this.txtArrTime.BackColor = System.Drawing.SystemColors.Window;
            this.txtArrTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtArrTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtArrTime.Location = new System.Drawing.Point(220, 124);
            this.txtArrTime.MaxLength = 4;
            this.txtArrTime.Name = "txtArrTime";
            this.txtArrTime.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtArrTime, false);
            this.san_form1.Setserial(this.txtArrTime, 0);
            this.txtArrTime.Size = new System.Drawing.Size(47, 23);
            this.txtArrTime.TabIndex = 9;
            // 
            // txtDepTime
            // 
            this.txtDepTime.BackColor = System.Drawing.SystemColors.Window;
            this.txtDepTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDepTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtDepTime.Location = new System.Drawing.Point(612, 124);
            this.txtDepTime.MaxLength = 4;
            this.txtDepTime.Name = "txtDepTime";
            this.txtDepTime.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtDepTime, false);
            this.san_form1.Setserial(this.txtDepTime, 0);
            this.txtDepTime.Size = new System.Drawing.Size(47, 23);
            this.txtDepTime.TabIndex = 11;
            // 
            // txtTransCode
            // 
            this.txtTransCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtTransCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTransCode.Location = new System.Drawing.Point(121, 150);
            this.txtTransCode.MaxLength = 10;
            this.txtTransCode.Name = "txtTransCode";
            this.txtTransCode.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtTransCode, false);
            this.san_form1.Setserial(this.txtTransCode, 0);
            this.txtTransCode.Size = new System.Drawing.Size(47, 23);
            this.txtTransCode.TabIndex = 12;
            // 
            // txtNill
            // 
            this.txtNill.BackColor = System.Drawing.SystemColors.Window;
            this.txtNill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNill.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtNill.Location = new System.Drawing.Point(559, 72);
            this.txtNill.MaxLength = 1;
            this.txtNill.Name = "txtNill";
            this.txtNill.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtNill, false);
            this.san_form1.Setserial(this.txtNill, 0);
            this.txtNill.Size = new System.Drawing.Size(100, 23);
            this.txtNill.TabIndex = 4;
            // 
            // txtCardNo
            // 
            this.txtCardNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtCardNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCardNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtCardNo.Location = new System.Drawing.Point(559, 150);
            this.txtCardNo.MaxLength = 9;
            this.txtCardNo.Name = "txtCardNo";
            this.txtCardNo.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtCardNo, false);
            this.san_form1.Setserial(this.txtCardNo, 0);
            this.txtCardNo.Size = new System.Drawing.Size(100, 23);
            this.txtCardNo.TabIndex = 133;
            // 
            // txtCentreBal
            // 
            this.txtCentreBal.BackColor = System.Drawing.SystemColors.Window;
            this.txtCentreBal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreBal.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtCentreBal.Location = new System.Drawing.Point(559, 98);
            this.txtCentreBal.MaxLength = 11;
            this.txtCentreBal.Name = "txtCentreBal";
            this.txtCentreBal.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtCentreBal, false);
            this.san_form1.Setserial(this.txtCentreBal, 0);
            this.txtCentreBal.Size = new System.Drawing.Size(100, 23);
            this.txtCentreBal.TabIndex = 7;
            // 
            // txtTruckNo
            // 
            this.txtTruckNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtTruckNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTruckNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTruckNo.Location = new System.Drawing.Point(121, 98);
            this.txtTruckNo.MaxLength = 10;
            this.txtTruckNo.Name = "txtTruckNo";
            this.txtTruckNo.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtTruckNo, false);
            this.san_form1.Setserial(this.txtTruckNo, 0);
            this.txtTruckNo.Size = new System.Drawing.Size(120, 23);
            this.txtTruckNo.TabIndex = 5;
            // 
            // txtCentreClerkCode
            // 
            this.txtCentreClerkCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCentreClerkCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreClerkCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtCentreClerkCode.Location = new System.Drawing.Point(121, 177);
            this.txtCentreClerkCode.MaxLength = 10;
            this.txtCentreClerkCode.Name = "txtCentreClerkCode";
            this.txtCentreClerkCode.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtCentreClerkCode, false);
            this.san_form1.Setserial(this.txtCentreClerkCode, 0);
            this.txtCentreClerkCode.Size = new System.Drawing.Size(47, 23);
            this.txtCentreClerkCode.TabIndex = 14;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.txtlockstatus);
            this.p_main.Location = new System.Drawing.Point(32, 46);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(685, 382);
            this.p_main.TabIndex = 3;
            // 
            // txtlockstatus
            // 
            this.txtlockstatus.BackColor = System.Drawing.SystemColors.Control;
            this.txtlockstatus.Controls.Add(this.checkBox1);
            this.txtlockstatus.Controls.Add(this.btnUpdate);
            this.txtlockstatus.Controls.Add(this.txtGatess);
            this.txtlockstatus.Controls.Add(this.txtGrosswt);
            this.txtlockstatus.Controls.Add(this.label2);
            this.txtlockstatus.Controls.Add(this.txtCardNo);
            this.txtlockstatus.Controls.Add(this.label18);
            this.txtlockstatus.Controls.Add(this.lblDateFormat);
            this.txtlockstatus.Controls.Add(this.txtDepTime);
            this.txtlockstatus.Controls.Add(this.txtDepDate);
            this.txtlockstatus.Controls.Add(this.label16);
            this.txtlockstatus.Controls.Add(this.txtCentreClerkCode);
            this.txtlockstatus.Controls.Add(this.txtCentreClerkName);
            this.txtlockstatus.Controls.Add(this.txtTokenTime);
            this.txtlockstatus.Controls.Add(this.txtTokenDate);
            this.txtlockstatus.Controls.Add(this.lblTokenTime);
            this.txtlockstatus.Controls.Add(this.lblTokenNo);
            this.txtlockstatus.Controls.Add(this.lblTokenDate);
            this.txtlockstatus.Controls.Add(this.txtChallanNo);
            this.txtlockstatus.Controls.Add(this.label15);
            this.txtlockstatus.Controls.Add(this.txtCentreBal);
            this.txtlockstatus.Controls.Add(this.txtNill);
            this.txtlockstatus.Controls.Add(this.txtCentreName);
            this.txtlockstatus.Controls.Add(this.txtCentreCode);
            this.txtlockstatus.Controls.Add(this.txtTransName);
            this.txtlockstatus.Controls.Add(this.txtTransCode);
            this.txtlockstatus.Controls.Add(this.lblSrno);
            this.txtlockstatus.Controls.Add(this.lblCalender);
            this.txtlockstatus.Controls.Add(this.btnExit);
            this.txtlockstatus.Controls.Add(this.txtArrTime);
            this.txtlockstatus.Controls.Add(this.txtTruckNo);
            this.txtlockstatus.Controls.Add(this.lblPurchyType);
            this.txtlockstatus.Controls.Add(this.lblCentre);
            this.txtlockstatus.Controls.Add(this.lblFTNCOL);
            this.txtlockstatus.Controls.Add(this.lblVariety);
            this.txtlockstatus.Controls.Add(this.lblPurchyMode);
            this.txtlockstatus.Controls.Add(this.txtArrDate);
            this.txtlockstatus.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtlockstatus.Location = new System.Drawing.Point(2, 2);
            this.txtlockstatus.Name = "txtlockstatus";
            this.san_form1.Setrequiered(this.txtlockstatus, false);
            this.san_form1.Setserial(this.txtlockstatus, 0);
            this.txtlockstatus.Size = new System.Drawing.Size(682, 378);
            this.txtlockstatus.TabIndex = 0;
            this.txtlockstatus.TabStop = false;
            this.txtlockstatus.Text = "Centre Lock";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(121, 235);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.checkBox1.Name = "checkBox1";
            this.san_form1.Setrequiered(this.checkBox1, false);
            this.san_form1.Setserial(this.checkBox1, 0);
            this.checkBox1.Size = new System.Drawing.Size(58, 19);
            this.checkBox1.TabIndex = 1;
            this.checkBox1.Text = "IsLock";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUpdate.Location = new System.Drawing.Point(234, 276);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnUpdate, false);
            this.san_form1.Setserial(this.btnUpdate, 0);
            this.btnUpdate.Size = new System.Drawing.Size(96, 32);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "&Update";
            this.btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(501, 154);
            this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label18.Name = "label18";
            this.san_form1.Setrequiered(this.label18, false);
            this.san_form1.Setserial(this.label18, 0);
            this.label18.Size = new System.Drawing.Size(54, 15);
            this.label18.TabIndex = 134;
            this.label18.Text = "Card No.";
            // 
            // lblDateFormat
            // 
            this.lblDateFormat.AutoSize = true;
            this.lblDateFormat.Location = new System.Drawing.Point(256, 17);
            this.lblDateFormat.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDateFormat.Name = "lblDateFormat";
            this.san_form1.Setrequiered(this.lblDateFormat, false);
            this.san_form1.Setserial(this.lblDateFormat, 0);
            this.lblDateFormat.Size = new System.Drawing.Size(159, 15);
            this.lblDateFormat.TabIndex = 132;
            this.lblDateFormat.Text = "Date Format : DD-MM-YYYY";
            // 
            // txtDepDate
            // 
            this.txtDepDate.BackColor = System.Drawing.SystemColors.Window;
            this.txtDepDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDepDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtDepDate.Location = new System.Drawing.Point(513, 124);
            this.txtDepDate.MaxLength = 10;
            this.txtDepDate.Name = "txtDepDate";
            this.txtDepDate.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtDepDate, false);
            this.san_form1.Setserial(this.txtDepDate, 0);
            this.txtDepDate.Size = new System.Drawing.Size(98, 23);
            this.txtDepDate.TabIndex = 10;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(44, 181);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(76, 15);
            this.label16.TabIndex = 122;
            this.label16.Text = "Centre Clerk";
            // 
            // txtCentreClerkName
            // 
            this.txtCentreClerkName.BackColor = System.Drawing.SystemColors.Window;
            this.txtCentreClerkName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreClerkName.Enabled = false;
            this.txtCentreClerkName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtCentreClerkName.Location = new System.Drawing.Point(169, 177);
            this.txtCentreClerkName.MaxLength = 25;
            this.txtCentreClerkName.Name = "txtCentreClerkName";
            this.txtCentreClerkName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtCentreClerkName, false);
            this.san_form1.Setserial(this.txtCentreClerkName, 0);
            this.txtCentreClerkName.Size = new System.Drawing.Size(192, 23);
            this.txtCentreClerkName.TabIndex = 121;
            // 
            // txtTokenDate
            // 
            this.txtTokenDate.BackColor = System.Drawing.SystemColors.Window;
            this.txtTokenDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTokenDate.Location = new System.Drawing.Point(335, 46);
            this.txtTokenDate.MaxLength = 10;
            this.txtTokenDate.Name = "txtTokenDate";
            this.txtTokenDate.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtTokenDate, false);
            this.san_form1.Setserial(this.txtTokenDate, 0);
            this.txtTokenDate.Size = new System.Drawing.Size(100, 23);
            this.txtTokenDate.TabIndex = 1;
            // 
            // lblTokenTime
            // 
            this.lblTokenTime.AutoSize = true;
            this.lblTokenTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTokenTime.Location = new System.Drawing.Point(488, 50);
            this.lblTokenTime.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTokenTime.Name = "lblTokenTime";
            this.san_form1.Setrequiered(this.lblTokenTime, false);
            this.san_form1.Setserial(this.lblTokenTime, 0);
            this.lblTokenTime.Size = new System.Drawing.Size(75, 15);
            this.lblTokenTime.TabIndex = 72;
            this.lblTokenTime.Text = "Token Time  ";
            // 
            // lblTokenNo
            // 
            this.lblTokenNo.AutoSize = true;
            this.lblTokenNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTokenNo.Location = new System.Drawing.Point(9, 50);
            this.lblTokenNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTokenNo.Name = "lblTokenNo";
            this.san_form1.Setrequiered(this.lblTokenNo, false);
            this.san_form1.Setserial(this.lblTokenNo, 0);
            this.lblTokenNo.Size = new System.Drawing.Size(98, 15);
            this.lblTokenNo.TabIndex = 70;
            this.lblTokenNo.Text = "Challan Number ";
            // 
            // lblTokenDate
            // 
            this.lblTokenDate.AutoSize = true;
            this.lblTokenDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTokenDate.Location = new System.Drawing.Point(256, 50);
            this.lblTokenDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTokenDate.Name = "lblTokenDate";
            this.san_form1.Setrequiered(this.lblTokenDate, false);
            this.san_form1.Setserial(this.lblTokenDate, 0);
            this.lblTokenDate.Size = new System.Drawing.Size(77, 15);
            this.lblTokenDate.TabIndex = 71;
            this.lblTokenDate.Text = "Token Date   ";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(49, 208);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(63, 15);
            this.label15.TabIndex = 63;
            this.label15.Text = "GatePass :";
            // 
            // txtCentreName
            // 
            this.txtCentreName.BackColor = System.Drawing.SystemColors.Window;
            this.txtCentreName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreName.Enabled = false;
            this.txtCentreName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtCentreName.Location = new System.Drawing.Point(188, 72);
            this.txtCentreName.MaxLength = 25;
            this.txtCentreName.Name = "txtCentreName";
            this.txtCentreName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtCentreName, false);
            this.san_form1.Setserial(this.txtCentreName, 0);
            this.txtCentreName.Size = new System.Drawing.Size(192, 23);
            this.txtCentreName.TabIndex = 13;
            // 
            // txtTransName
            // 
            this.txtTransName.BackColor = System.Drawing.SystemColors.Window;
            this.txtTransName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransName.Enabled = false;
            this.txtTransName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTransName.Location = new System.Drawing.Point(169, 150);
            this.txtTransName.MaxLength = 25;
            this.txtTransName.Name = "txtTransName";
            this.txtTransName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtTransName, false);
            this.san_form1.Setserial(this.txtTransName, 0);
            this.txtTransName.Size = new System.Drawing.Size(192, 23);
            this.txtTransName.TabIndex = 11;
            // 
            // lblSrno
            // 
            this.lblSrno.AutoSize = true;
            this.lblSrno.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSrno.Location = new System.Drawing.Point(494, 102);
            this.lblSrno.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSrno.Name = "lblSrno";
            this.san_form1.Setrequiered(this.lblSrno, false);
            this.san_form1.Setserial(this.lblSrno, 0);
            this.lblSrno.Size = new System.Drawing.Size(64, 15);
            this.lblSrno.TabIndex = 38;
            this.lblSrno.Text = "Centre Bal";
            // 
            // lblCalender
            // 
            this.lblCalender.AutoSize = true;
            this.lblCalender.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCalender.Location = new System.Drawing.Point(509, 76);
            this.lblCalender.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCalender.Name = "lblCalender";
            this.san_form1.Setrequiered(this.lblCalender, false);
            this.san_form1.Setserial(this.lblCalender, 0);
            this.lblCalender.Size = new System.Drawing.Size(48, 15);
            this.lblCalender.TabIndex = 35;
            this.lblCalender.Text = "Nill Trip";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnExit.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(337, 276);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnExit, false);
            this.san_form1.Setserial(this.btnExit, 0);
            this.btnExit.Size = new System.Drawing.Size(96, 32);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblPurchyType
            // 
            this.lblPurchyType.AutoSize = true;
            this.lblPurchyType.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPurchyType.Location = new System.Drawing.Point(48, 154);
            this.lblPurchyType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPurchyType.Name = "lblPurchyType";
            this.san_form1.Setrequiered(this.lblPurchyType, false);
            this.san_form1.Setserial(this.lblPurchyType, 0);
            this.lblPurchyType.Size = new System.Drawing.Size(71, 15);
            this.lblPurchyType.TabIndex = 15;
            this.lblPurchyType.Text = "Transporter";
            // 
            // lblCentre
            // 
            this.lblCentre.AutoSize = true;
            this.lblCentre.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCentre.Location = new System.Drawing.Point(44, 76);
            this.lblCentre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCentre.Name = "lblCentre";
            this.san_form1.Setrequiered(this.lblCentre, false);
            this.san_form1.Setserial(this.lblCentre, 0);
            this.lblCentre.Size = new System.Drawing.Size(76, 15);
            this.lblCentre.TabIndex = 13;
            this.lblCentre.Text = "Centre Code";
            // 
            // lblFTNCOL
            // 
            this.lblFTNCOL.AutoSize = true;
            this.lblFTNCOL.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFTNCOL.Location = new System.Drawing.Point(9, 128);
            this.lblFTNCOL.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFTNCOL.Name = "lblFTNCOL";
            this.san_form1.Setrequiered(this.lblFTNCOL, false);
            this.san_form1.Setserial(this.lblFTNCOL, 0);
            this.lblFTNCOL.Size = new System.Drawing.Size(112, 15);
            this.lblFTNCOL.TabIndex = 12;
            this.lblFTNCOL.Text = "Arr Cnt Date/Time ";
            // 
            // lblVariety
            // 
            this.lblVariety.AutoSize = true;
            this.lblVariety.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblVariety.Location = new System.Drawing.Point(35, 102);
            this.lblVariety.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVariety.Name = "lblVariety";
            this.san_form1.Setrequiered(this.lblVariety, false);
            this.san_form1.Setserial(this.lblVariety, 0);
            this.lblVariety.Size = new System.Drawing.Size(84, 15);
            this.lblVariety.TabIndex = 11;
            this.lblVariety.Text = "Truck Number";
            // 
            // lblPurchyMode
            // 
            this.lblPurchyMode.AutoSize = true;
            this.lblPurchyMode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPurchyMode.Location = new System.Drawing.Point(396, 128);
            this.lblPurchyMode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPurchyMode.Name = "lblPurchyMode";
            this.san_form1.Setrequiered(this.lblPurchyMode, false);
            this.san_form1.Setserial(this.lblPurchyMode, 0);
            this.lblPurchyMode.Size = new System.Drawing.Size(116, 15);
            this.lblPurchyMode.TabIndex = 10;
            this.lblPurchyMode.Text = "Dep Cnt Date/Time ";
            // 
            // txtArrDate
            // 
            this.txtArrDate.BackColor = System.Drawing.SystemColors.Window;
            this.txtArrDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtArrDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtArrDate.Location = new System.Drawing.Point(121, 124);
            this.txtArrDate.MaxLength = 10;
            this.txtArrDate.Name = "txtArrDate";
            this.txtArrDate.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtArrDate, false);
            this.san_form1.Setserial(this.txtArrDate, 0);
            this.txtArrDate.Size = new System.Drawing.Size(98, 23);
            this.txtArrDate.TabIndex = 8;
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
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtChallanNo;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // txtGatess
            // 
            this.txtGatess.BackColor = System.Drawing.SystemColors.Window;
            this.txtGatess.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGatess.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtGatess.Location = new System.Drawing.Point(121, 205);
            this.txtGatess.MaxLength = 9;
            this.txtGatess.Name = "txtGatess";
            this.txtGatess.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtGatess, false);
            this.san_form1.Setserial(this.txtGatess, 0);
            this.txtGatess.Size = new System.Drawing.Size(133, 23);
            this.txtGatess.TabIndex = 133;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(495, 181);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(58, 15);
            this.label2.TabIndex = 134;
            this.label2.Text = "GrossWT:";
            // 
            // txtGrosswt
            // 
            this.txtGrosswt.BackColor = System.Drawing.SystemColors.Window;
            this.txtGrosswt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrosswt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtGrosswt.Location = new System.Drawing.Point(559, 177);
            this.txtGrosswt.MaxLength = 9;
            this.txtGrosswt.Name = "txtGrosswt";
            this.txtGrosswt.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtGrosswt, false);
            this.san_form1.Setserial(this.txtGrosswt, 0);
            this.txtGrosswt.Size = new System.Drawing.Size(100, 23);
            this.txtGrosswt.TabIndex = 133;
            // 
            // CentreLock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(756, 455);
            this.Controls.Add(this.p_main);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "CentreLock";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Centre Lock";
            this.Load += new System.EventHandler(this.CentreLock_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.txtlockstatus.ResumeLayout(false);
            this.txtlockstatus.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.GroupBox txtlockstatus;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtCentreBal;
        private System.Windows.Forms.TextBox txtNill;
        private System.Windows.Forms.TextBox txtCentreName;
        private System.Windows.Forms.TextBox txtCentreCode;
        private System.Windows.Forms.TextBox txtTransName;
        private System.Windows.Forms.TextBox txtTransCode;
        private System.Windows.Forms.Label lblSrno;
        private System.Windows.Forms.Label lblCalender;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TextBox txtArrTime;
        private System.Windows.Forms.TextBox txtTruckNo;
        private System.Windows.Forms.Label lblPurchyType;
        private System.Windows.Forms.Label lblCentre;
        private System.Windows.Forms.Label lblFTNCOL;
        private System.Windows.Forms.Label lblVariety;
        private System.Windows.Forms.Label lblPurchyMode;
        private System.Windows.Forms.TextBox txtArrDate;
        private System.Windows.Forms.TextBox txtTokenTime;
        private System.Windows.Forms.TextBox txtTokenDate;
        private System.Windows.Forms.Label lblTokenTime;
        private System.Windows.Forms.Label lblTokenNo;
        private System.Windows.Forms.Label lblTokenDate;
        private System.Windows.Forms.TextBox txtChallanNo;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtCentreClerkCode;
        private System.Windows.Forms.TextBox txtCentreClerkName;
        private System.Windows.Forms.TextBox txtDepTime;
        private System.Windows.Forms.TextBox txtDepDate;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.Label lblDateFormat;
        private System.Windows.Forms.TextBox txtCardNo;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox txtGatess;
        private System.Windows.Forms.TextBox txtGrosswt;
        private System.Windows.Forms.Label label2;
    }
}