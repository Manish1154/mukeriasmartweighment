using VibrantLib.Classes;

namespace CaneDevelopment.Weighment
{
    partial class OutYardToken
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OutYardToken));
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            sql_san.numberfields numberfields5 = new sql_san.numberfields();
            sql_san.numberfields numberfields6 = new sql_san.numberfields();
            sql_san.numberfields numberfields7 = new sql_san.numberfields();
            sql_san.numberfields numberfields8 = new sql_san.numberfields();
            this.txtVillCode = new System.Windows.Forms.TextBox();
            this.txtGrowerCode = new System.Windows.Forms.TextBox();
            this.txtModeOfSupp = new System.Windows.Forms.TextBox();
            this.txtVarietyCode = new System.Windows.Forms.TextBox();
            this.txtCounterNo = new System.Windows.Forms.TextBox();
            this.txtTokenNo = new System.Windows.Forms.TextBox();
            this.txtPlantID = new System.Windows.Forms.TextBox();
            this.txtGrowerPIN = new System.Windows.Forms.TextBox();
            this.txtVarietyCheckerCode = new System.Windows.Forms.TextBox();
            this.txtct = new System.Windows.Forms.TextBox();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblwt = new System.Windows.Forms.Label();
            this.btnExit = new CaneDevelopment.Delete();
            this.btnProceed = new CaneDevelopment.Savebtn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtIndentNo = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtSuppName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblPlantRatoon = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lblGrowUnicode = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtShift = new System.Windows.Forms.TextBox();
            this.txtPlantName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTrollyNo = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.CmbCaneQuality = new System.Windows.Forms.ComboBox();
            this.dtpD = new System.Windows.Forms.DateTimePicker();
            this.txtIncharge = new System.Windows.Forms.TextBox();
            this.txtInchargeName = new System.Windows.Forms.TextBox();
            this.txtVarietyCheckerName = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.txtVarietyName = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtGrowerName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtVillName = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.panel4 = new System.Windows.Forms.Panel();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lblLastGrowerName = new System.Windows.Forms.Label();
            this.lblLastVillageName = new System.Windows.Forms.Label();
            this.lblLastIndentNo = new System.Windows.Forms.Label();
            this.lblLastGrowName = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblLastGrowercode = new System.Windows.Forms.Label();
            this.lblLastVillCode = new System.Windows.Forms.Label();
            this.lblLasttOKEN = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtACTVARCode = new System.Windows.Forms.TextBox();
            this.txtACTVarName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtVillCode
            // 
            this.txtVillCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillCode.Location = new System.Drawing.Point(112, 40);
            this.txtVillCode.MaxLength = 9;
            this.txtVillCode.Name = "txtVillCode";
            this.san_form1.Setrequiered(this.txtVillCode, false);
            this.san_form1.Setserial(this.txtVillCode, 0);
            this.txtVillCode.Size = new System.Drawing.Size(109, 23);
            this.txtVillCode.TabIndex = 4;
            this.txtVillCode.TextChanged += new System.EventHandler(this.txtVillCode_TextChanged);
            this.txtVillCode.DoubleClick += new System.EventHandler(this.txtVillCode_DoubleClick);
            this.txtVillCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVillCode_KeyDown);
            this.txtVillCode.Leave += new System.EventHandler(this.txtVillCode_Leave);
            // 
            // txtGrowerCode
            // 
            this.txtGrowerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerCode.Location = new System.Drawing.Point(112, 67);
            this.txtGrowerCode.MaxLength = 9;
            this.txtGrowerCode.Name = "txtGrowerCode";
            this.san_form1.Setrequiered(this.txtGrowerCode, false);
            this.san_form1.Setserial(this.txtGrowerCode, 0);
            this.txtGrowerCode.Size = new System.Drawing.Size(109, 23);
            this.txtGrowerCode.TabIndex = 6;
            this.txtGrowerCode.TextChanged += new System.EventHandler(this.txtGrowerCode_TextChanged);
            this.txtGrowerCode.DoubleClick += new System.EventHandler(this.txtGrowerCode_DoubleClick);
            this.txtGrowerCode.Enter += new System.EventHandler(this.txtGrowerCode_Enter);
            this.txtGrowerCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGrowerCode_KeyDown);
            this.txtGrowerCode.Leave += new System.EventHandler(this.txtGrowerCode_Leave);
            // 
            // txtModeOfSupp
            // 
            this.txtModeOfSupp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeOfSupp.Location = new System.Drawing.Point(113, 94);
            this.txtModeOfSupp.MaxLength = 6;
            this.txtModeOfSupp.Name = "txtModeOfSupp";
            this.san_form1.Setrequiered(this.txtModeOfSupp, false);
            this.san_form1.Setserial(this.txtModeOfSupp, 0);
            this.txtModeOfSupp.Size = new System.Drawing.Size(47, 23);
            this.txtModeOfSupp.TabIndex = 8;
            this.txtModeOfSupp.TextChanged += new System.EventHandler(this.txtModeOfSupp_TextChanged);
            this.txtModeOfSupp.DoubleClick += new System.EventHandler(this.txtModeOfSupp_DoubleClick);
            this.txtModeOfSupp.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtModeOfSupp_KeyDown);
            this.txtModeOfSupp.Leave += new System.EventHandler(this.txtModeOfSupp_Leave);
            // 
            // txtVarietyCode
            // 
            this.txtVarietyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyCode.Location = new System.Drawing.Point(303, 123);
            this.txtVarietyCode.MaxLength = 6;
            this.txtVarietyCode.Name = "txtVarietyCode";
            this.san_form1.Setrequiered(this.txtVarietyCode, false);
            this.san_form1.Setserial(this.txtVarietyCode, 0);
            this.txtVarietyCode.Size = new System.Drawing.Size(47, 23);
            this.txtVarietyCode.TabIndex = 11;
            this.txtVarietyCode.TextChanged += new System.EventHandler(this.txtVarietyCode_TextChanged);
            this.txtVarietyCode.DoubleClick += new System.EventHandler(this.txtVarietyCode_DoubleClick);
            this.txtVarietyCode.Enter += new System.EventHandler(this.txtVarietyCode_Enter);
            this.txtVarietyCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVarietyCode_KeyDown);
            this.txtVarietyCode.Leave += new System.EventHandler(this.txtVarietyCode_Leave);
            // 
            // txtCounterNo
            // 
            this.txtCounterNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCounterNo.Enabled = false;
            this.txtCounterNo.Location = new System.Drawing.Point(294, 14);
            this.txtCounterNo.Name = "txtCounterNo";
            this.san_form1.Setrequiered(this.txtCounterNo, false);
            this.san_form1.Setserial(this.txtCounterNo, 0);
            this.txtCounterNo.Size = new System.Drawing.Size(77, 23);
            this.txtCounterNo.TabIndex = 1;
            // 
            // txtTokenNo
            // 
            this.txtTokenNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenNo.Enabled = false;
            this.txtTokenNo.Location = new System.Drawing.Point(561, 276);
            this.txtTokenNo.MaxLength = 20;
            this.txtTokenNo.Name = "txtTokenNo";
            this.san_form1.Setrequiered(this.txtTokenNo, false);
            this.san_form1.Setserial(this.txtTokenNo, 0);
            this.txtTokenNo.Size = new System.Drawing.Size(136, 20);
            this.txtTokenNo.TabIndex = 30;
            // 
            // txtPlantID
            // 
            this.txtPlantID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlantID.Location = new System.Drawing.Point(506, 176);
            this.txtPlantID.MaxLength = 2;
            this.txtPlantID.Name = "txtPlantID";
            this.san_form1.Setrequiered(this.txtPlantID, false);
            this.san_form1.Setserial(this.txtPlantID, 0);
            this.txtPlantID.Size = new System.Drawing.Size(47, 23);
            this.txtPlantID.TabIndex = 18;
            this.txtPlantID.TextChanged += new System.EventHandler(this.txtPlantID_TextChanged);
            this.txtPlantID.DoubleClick += new System.EventHandler(this.txtPlantID_DoubleClick);
            this.txtPlantID.Enter += new System.EventHandler(this.txtPlantID_Enter);
            this.txtPlantID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPlantID_KeyDown);
            this.txtPlantID.Leave += new System.EventHandler(this.txtPlantID_Leave);
            // 
            // txtGrowerPIN
            // 
            this.txtGrowerPIN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerPIN.Location = new System.Drawing.Point(112, 123);
            this.txtGrowerPIN.MaxLength = 8;
            this.txtGrowerPIN.Name = "txtGrowerPIN";
            this.txtGrowerPIN.PasswordChar = '*';
            this.san_form1.Setrequiered(this.txtGrowerPIN, false);
            this.san_form1.Setserial(this.txtGrowerPIN, 0);
            this.txtGrowerPIN.Size = new System.Drawing.Size(119, 23);
            this.txtGrowerPIN.TabIndex = 10;
            this.txtGrowerPIN.TabStop = false;
            // 
            // txtVarietyCheckerCode
            // 
            this.txtVarietyCheckerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyCheckerCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVarietyCheckerCode.Location = new System.Drawing.Point(112, 176);
            this.txtVarietyCheckerCode.MaxLength = 9;
            this.txtVarietyCheckerCode.Name = "txtVarietyCheckerCode";
            this.san_form1.Setrequiered(this.txtVarietyCheckerCode, false);
            this.san_form1.Setserial(this.txtVarietyCheckerCode, 0);
            this.txtVarietyCheckerCode.Size = new System.Drawing.Size(47, 23);
            this.txtVarietyCheckerCode.TabIndex = 16;
            this.txtVarietyCheckerCode.TextChanged += new System.EventHandler(this.txtVarietyCheckerCode_TextChanged);
            this.txtVarietyCheckerCode.DoubleClick += new System.EventHandler(this.txtVarietyCheckerCode_DoubleClick);
            this.txtVarietyCheckerCode.Enter += new System.EventHandler(this.txtVarietyCheckerCode_Enter);
            this.txtVarietyCheckerCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVarietyCheckerCode_KeyDown);
            this.txtVarietyCheckerCode.Leave += new System.EventHandler(this.txtVarietyCheckerCode_Leave);
            // 
            // txtct
            // 
            this.txtct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtct.Location = new System.Drawing.Point(571, 123);
            this.txtct.Name = "txtct";
            this.san_form1.Setrequiered(this.txtct, false);
            this.san_form1.Setserial(this.txtct, 0);
            this.txtct.Size = new System.Drawing.Size(63, 23);
            this.txtct.TabIndex = 13;
            this.txtct.Visible = false;
            // 
            // txtDriverName
            // 
            this.txtDriverName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDriverName.Location = new System.Drawing.Point(326, 230);
            this.txtDriverName.MaxLength = 15;
            this.txtDriverName.Name = "txtDriverName";
            this.san_form1.Setrequiered(this.txtDriverName, false);
            this.san_form1.Setserial(this.txtDriverName, 0);
            this.txtDriverName.Size = new System.Drawing.Size(145, 23);
            this.txtDriverName.TabIndex = 25;
            this.txtDriverName.Leave += new System.EventHandler(this.txtDriverName_Leave);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(38, 2);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(749, 321);
            this.panel2.TabIndex = 1;
            this.panel2.Visible = false;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lblwt);
            this.panel3.Controls.Add(this.btnExit);
            this.panel3.Controls.Add(this.btnProceed);
            this.panel3.Controls.Add(this.groupBox2);
            this.panel3.Controls.Add(this.txtTokenNo);
            this.panel3.Controls.Add(this.label17);
            this.panel3.Enabled = false;
            this.panel3.Location = new System.Drawing.Point(5, 4);
            this.panel3.Name = "panel3";
            this.san_form1.Setrequiered(this.panel3, false);
            this.san_form1.Setserial(this.panel3, 0);
            this.panel3.Size = new System.Drawing.Size(741, 310);
            this.panel3.TabIndex = 0;
            // 
            // lblwt
            // 
            this.lblwt.AutoSize = true;
            this.lblwt.Location = new System.Drawing.Point(4, 442);
            this.lblwt.Name = "lblwt";
            this.san_form1.Setrequiered(this.lblwt, false);
            this.san_form1.Setserial(this.lblwt, 0);
            this.lblwt.Size = new System.Drawing.Size(0, 13);
            this.lblwt.TabIndex = 46;
            this.lblwt.Visible = false;
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(377, 275);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnExit, false);
            this.san_form1.Setserial(this.btnExit, 0);
            this.btnExit.Size = new System.Drawing.Size(100, 32);
            this.btnExit.TabIndex = 1;
            this.btnExit.TabStop = false;
            this.btnExit.Text = "&Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnProceed
            // 
            this.btnProceed.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProceed.Image = ((System.Drawing.Image)(resources.GetObject("btnProceed.Image")));
            this.btnProceed.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProceed.Location = new System.Drawing.Point(240, 275);
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnProceed, false);
            this.san_form1.Setserial(this.btnProceed, 0);
            this.btnProceed.Size = new System.Drawing.Size(100, 32);
            this.btnProceed.TabIndex = 0;
            this.btnProceed.Text = "&Proceed";
            this.btnProceed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProceed.UseVisualStyleBackColor = true;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtACTVARCode);
            this.groupBox2.Controls.Add(this.txtACTVarName);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtIndentNo);
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.txtSuppName);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.txtGrowerPIN);
            this.groupBox2.Controls.Add(this.txtModeOfSupp);
            this.groupBox2.Controls.Add(this.dtpDate);
            this.groupBox2.Controls.Add(this.lblPlantRatoon);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtCounterNo);
            this.groupBox2.Controls.Add(this.label19);
            this.groupBox2.Controls.Add(this.lblGrowUnicode);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtct);
            this.groupBox2.Controls.Add(this.txtPlantID);
            this.groupBox2.Controls.Add(this.txtShift);
            this.groupBox2.Controls.Add(this.txtPlantName);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtTrollyNo);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.CmbCaneQuality);
            this.groupBox2.Controls.Add(this.dtpD);
            this.groupBox2.Controls.Add(this.txtIncharge);
            this.groupBox2.Controls.Add(this.txtVarietyCheckerCode);
            this.groupBox2.Controls.Add(this.txtVarietyCode);
            this.groupBox2.Controls.Add(this.txtInchargeName);
            this.groupBox2.Controls.Add(this.txtDriverName);
            this.groupBox2.Controls.Add(this.txtVarietyCheckerName);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label23);
            this.groupBox2.Controls.Add(this.txtVarietyName);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.txtGrowerCode);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtGrowerName);
            this.groupBox2.Controls.Add(this.txtVillCode);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txtVillName);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(6, 2);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(732, 268);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.EnabledChanged += new System.EventHandler(this.groupBox2_EnabledChanged);
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // txtIndentNo
            // 
            this.txtIndentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndentNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtIndentNo.Location = new System.Drawing.Point(112, 150);
            this.txtIndentNo.MaxLength = 15;
            this.txtIndentNo.Name = "txtIndentNo";
            this.san_form1.Setrequiered(this.txtIndentNo, false);
            this.san_form1.Setserial(this.txtIndentNo, 0);
            this.txtIndentNo.Size = new System.Drawing.Size(153, 23);
            this.txtIndentNo.TabIndex = 14;
            this.txtIndentNo.TextChanged += new System.EventHandler(this.txtIndentNo_TextChanged);
            this.txtIndentNo.DoubleClick += new System.EventHandler(this.txtIndentNo_DoubleClick);
            this.txtIndentNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtIndentNo_KeyDown);
            this.txtIndentNo.Leave += new System.EventHandler(this.txtIndentNo_Leave);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(41, 154);
            this.label20.Name = "label20";
            this.san_form1.Setrequiered(this.label20, false);
            this.san_form1.Setserial(this.label20, 0);
            this.label20.Size = new System.Drawing.Size(66, 15);
            this.label20.TabIndex = 61;
            this.label20.Text = "Indent No:";
            // 
            // txtSuppName
            // 
            this.txtSuppName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuppName.Enabled = false;
            this.txtSuppName.Location = new System.Drawing.Point(162, 94);
            this.txtSuppName.Name = "txtSuppName";
            this.san_form1.Setrequiered(this.txtSuppName, false);
            this.san_form1.Setserial(this.txtSuppName, 0);
            this.txtSuppName.Size = new System.Drawing.Size(188, 23);
            this.txtSuppName.TabIndex = 9;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(32, 127);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(75, 15);
            this.label9.TabIndex = 61;
            this.label9.Text = "Grower PIN:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(9, 98);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(99, 15);
            this.label12.TabIndex = 35;
            this.label12.Text = "Mode of Supply :";
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDate.Enabled = false;
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(599, 14);
            this.dtpDate.Name = "dtpDate";
            this.san_form1.Setrequiered(this.dtpDate, false);
            this.san_form1.Setserial(this.dtpDate, 0);
            this.dtpDate.Size = new System.Drawing.Size(92, 23);
            this.dtpDate.TabIndex = 3;
            // 
            // lblPlantRatoon
            // 
            this.lblPlantRatoon.AutoSize = true;
            this.lblPlantRatoon.Location = new System.Drawing.Point(645, 157);
            this.lblPlantRatoon.Name = "lblPlantRatoon";
            this.san_form1.Setrequiered(this.lblPlantRatoon, false);
            this.san_form1.Setserial(this.lblPlantRatoon, 0);
            this.lblPlantRatoon.Size = new System.Drawing.Size(0, 15);
            this.lblPlantRatoon.TabIndex = 57;
            this.lblPlantRatoon.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(553, 18);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(40, 15);
            this.label4.TabIndex = 20;
            this.label4.Text = "Date :";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(414, 180);
            this.label19.Name = "label19";
            this.san_form1.Setrequiered(this.label19, false);
            this.san_form1.Setserial(this.label19, 0);
            this.label19.Size = new System.Drawing.Size(87, 15);
            this.label19.TabIndex = 52;
            this.label19.Text = "Plant/Ratoon :";
            // 
            // lblGrowUnicode
            // 
            this.lblGrowUnicode.AutoSize = true;
            this.lblGrowUnicode.Location = new System.Drawing.Point(389, 18);
            this.lblGrowUnicode.Name = "lblGrowUnicode";
            this.san_form1.Setrequiered(this.lblGrowUnicode, false);
            this.san_form1.Setserial(this.lblGrowUnicode, 0);
            this.lblGrowUnicode.Size = new System.Drawing.Size(0, 15);
            this.lblGrowUnicode.TabIndex = 18;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(210, 18);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(81, 15);
            this.label3.TabIndex = 18;
            this.label3.Text = "Counter No. :";
            // 
            // txtShift
            // 
            this.txtShift.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtShift.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtShift.Enabled = false;
            this.txtShift.Location = new System.Drawing.Point(462, 11);
            this.txtShift.Name = "txtShift";
            this.san_form1.Setrequiered(this.txtShift, false);
            this.san_form1.Setserial(this.txtShift, 0);
            this.txtShift.Size = new System.Drawing.Size(37, 23);
            this.txtShift.TabIndex = 2;
            // 
            // txtPlantName
            // 
            this.txtPlantName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlantName.Enabled = false;
            this.txtPlantName.Location = new System.Drawing.Point(555, 176);
            this.txtPlantName.Name = "txtPlantName";
            this.san_form1.Setrequiered(this.txtPlantName, false);
            this.san_form1.Setserial(this.txtPlantName, 0);
            this.txtPlantName.Size = new System.Drawing.Size(151, 23);
            this.txtPlantName.TabIndex = 19;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(419, 15);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(38, 15);
            this.label2.TabIndex = 16;
            this.label2.Text = "Shift :";
            // 
            // txtTrollyNo
            // 
            this.txtTrollyNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrollyNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTrollyNo.Location = new System.Drawing.Point(110, 230);
            this.txtTrollyNo.MaxLength = 15;
            this.txtTrollyNo.Name = "txtTrollyNo";
            this.san_form1.Setrequiered(this.txtTrollyNo, false);
            this.san_form1.Setserial(this.txtTrollyNo, 0);
            this.txtTrollyNo.Size = new System.Drawing.Size(111, 23);
            this.txtTrollyNo.TabIndex = 24;
            this.txtTrollyNo.DoubleClick += new System.EventHandler(this.txtTrollyNo_DoubleClick);
            this.txtTrollyNo.Enter += new System.EventHandler(this.txtTrollyNo_Enter);
            this.txtTrollyNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTrollyNo_KeyDown);
            this.txtTrollyNo.Leave += new System.EventHandler(this.txtTrollyNo_Leave);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(8, 234);
            this.label18.Name = "label18";
            this.san_form1.Setrequiered(this.label18, false);
            this.san_form1.Setserial(this.label18, 0);
            this.label18.Size = new System.Drawing.Size(99, 15);
            this.label18.TabIndex = 49;
            this.label18.Text = "Truck/Trolly No. :";
            // 
            // CmbCaneQuality
            // 
            this.CmbCaneQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbCaneQuality.FormattingEnabled = true;
            this.CmbCaneQuality.Location = new System.Drawing.Point(456, 149);
            this.CmbCaneQuality.Name = "CmbCaneQuality";
            this.san_form1.Setrequiered(this.CmbCaneQuality, false);
            this.san_form1.Setserial(this.CmbCaneQuality, 0);
            this.CmbCaneQuality.Size = new System.Drawing.Size(178, 23);
            this.CmbCaneQuality.TabIndex = 15;
            this.CmbCaneQuality.SelectedIndexChanged += new System.EventHandler(this.CmbCaneQuality_SelectedIndexChanged);
            this.CmbCaneQuality.Enter += new System.EventHandler(this.CmbCaneQuality_Enter);
            // 
            // dtpD
            // 
            this.dtpD.CustomFormat = "dd/MM/yyyy";
            this.dtpD.Enabled = false;
            this.dtpD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpD.Location = new System.Drawing.Point(111, 14);
            this.dtpD.Name = "dtpD";
            this.san_form1.Setrequiered(this.dtpD, false);
            this.san_form1.Setserial(this.dtpD, 0);
            this.dtpD.Size = new System.Drawing.Size(92, 23);
            this.dtpD.TabIndex = 0;
            // 
            // txtIncharge
            // 
            this.txtIncharge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIncharge.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtIncharge.Location = new System.Drawing.Point(112, 203);
            this.txtIncharge.MaxLength = 9;
            this.txtIncharge.Name = "txtIncharge";
            this.san_form1.Setrequiered(this.txtIncharge, false);
            this.san_form1.Setserial(this.txtIncharge, 0);
            this.txtIncharge.Size = new System.Drawing.Size(47, 23);
            this.txtIncharge.TabIndex = 20;
            this.txtIncharge.TextChanged += new System.EventHandler(this.txtIncharge_TextChanged);
            this.txtIncharge.DoubleClick += new System.EventHandler(this.txtIncharge_DoubleClick);
            this.txtIncharge.Enter += new System.EventHandler(this.txtIncharge_Enter);
            this.txtIncharge.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtIncharge_KeyDown);
            this.txtIncharge.Leave += new System.EventHandler(this.txtIncharge_Leave);
            // 
            // txtInchargeName
            // 
            this.txtInchargeName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInchargeName.Enabled = false;
            this.txtInchargeName.Location = new System.Drawing.Point(162, 203);
            this.txtInchargeName.Name = "txtInchargeName";
            this.san_form1.Setrequiered(this.txtInchargeName, false);
            this.san_form1.Setserial(this.txtInchargeName, 0);
            this.txtInchargeName.Size = new System.Drawing.Size(245, 23);
            this.txtInchargeName.TabIndex = 21;
            // 
            // txtVarietyCheckerName
            // 
            this.txtVarietyCheckerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyCheckerName.Enabled = false;
            this.txtVarietyCheckerName.Location = new System.Drawing.Point(162, 176);
            this.txtVarietyCheckerName.Name = "txtVarietyCheckerName";
            this.san_form1.Setrequiered(this.txtVarietyCheckerName, false);
            this.san_form1.Setserial(this.txtVarietyCheckerName, 0);
            this.txtVarietyCheckerName.Size = new System.Drawing.Size(245, 23);
            this.txtVarietyCheckerName.TabIndex = 17;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(20, 207);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(87, 15);
            this.label16.TabIndex = 40;
            this.label16.Text = "Shift Incharge :";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(246, 234);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(81, 15);
            this.label15.TabIndex = 42;
            this.label15.Text = "DriverName :";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(7, 180);
            this.label23.Name = "label23";
            this.san_form1.Setrequiered(this.label23, false);
            this.san_form1.Setserial(this.label23, 0);
            this.label23.Size = new System.Drawing.Size(100, 15);
            this.label23.TabIndex = 40;
            this.label23.Text = "Variety Checker :";
            // 
            // txtVarietyName
            // 
            this.txtVarietyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyName.Enabled = false;
            this.txtVarietyName.Location = new System.Drawing.Point(356, 123);
            this.txtVarietyName.Name = "txtVarietyName";
            this.san_form1.Setrequiered(this.txtVarietyName, false);
            this.san_form1.Setserial(this.txtVarietyName, 0);
            this.txtVarietyName.Size = new System.Drawing.Size(205, 23);
            this.txtVarietyName.TabIndex = 12;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(245, 127);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(53, 15);
            this.label14.TabIndex = 40;
            this.label14.Text = "Variety :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(366, 153);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(83, 15);
            this.label13.TabIndex = 38;
            this.label13.Text = "Cane Quality :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 71);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(87, 15);
            this.label7.TabIndex = 28;
            this.label7.Text = "Grower Code :";
            // 
            // txtGrowerName
            // 
            this.txtGrowerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerName.Enabled = false;
            this.txtGrowerName.Location = new System.Drawing.Point(224, 67);
            this.txtGrowerName.Name = "txtGrowerName";
            this.san_form1.Setrequiered(this.txtGrowerName, false);
            this.san_form1.Setserial(this.txtGrowerName, 0);
            this.txtGrowerName.Size = new System.Drawing.Size(337, 23);
            this.txtGrowerName.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(26, 44);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(81, 15);
            this.label5.TabIndex = 25;
            this.label5.Text = "Village Code :";
            // 
            // txtVillName
            // 
            this.txtVillName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillName.Enabled = false;
            this.txtVillName.Location = new System.Drawing.Point(224, 40);
            this.txtVillName.Name = "txtVillName";
            this.san_form1.Setrequiered(this.txtVillName, false);
            this.san_form1.Setserial(this.txtVillName, 0);
            this.txtVillName.Size = new System.Drawing.Size(337, 23);
            this.txtVillName.TabIndex = 5;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(60, 18);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(47, 15);
            this.label10.TabIndex = 22;
            this.label10.Text = "Dated :";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(493, 280);
            this.label17.Name = "label17";
            this.san_form1.Setrequiered(this.label17, false);
            this.san_form1.Setserial(this.label17, 0);
            this.label17.Size = new System.Drawing.Size(64, 13);
            this.label17.TabIndex = 46;
            this.label17.Text = "Token No. :";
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
            numberfields1.num_control = this.txtVillCode;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtGrowerCode;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtModeOfSupp;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtVarietyCode;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            numberfields5.num_control = this.txtCounterNo;
            numberfields5.num_type = sql_san.san_form.numbertype.number;
            numberfields6.num_control = this.txtTokenNo;
            numberfields6.num_type = sql_san.san_form.numbertype.number;
            numberfields7.num_control = this.txtPlantID;
            numberfields7.num_type = sql_san.san_form.numbertype.number;
            numberfields8.num_control = this.txtGrowerPIN;
            numberfields8.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3,
        numberfields4,
        numberfields5,
        numberfields6,
        numberfields7,
        numberfields8};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // panel4
            // 
            this.panel4.AutoScroll = true;
            this.panel4.Controls.Add(this.panel2);
            this.panel4.Controls.Add(this.groupBox5);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 28);
            this.panel4.Name = "panel4";
            this.san_form1.Setrequiered(this.panel4, false);
            this.san_form1.Setserial(this.panel4, 0);
            this.panel4.Size = new System.Drawing.Size(1104, 639);
            this.panel4.TabIndex = 4;
            this.panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lblLastGrowerName);
            this.groupBox5.Controls.Add(this.lblLastVillageName);
            this.groupBox5.Controls.Add(this.lblLastIndentNo);
            this.groupBox5.Controls.Add(this.lblLastGrowName);
            this.groupBox5.Controls.Add(this.label34);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Controls.Add(this.lblLastGrowercode);
            this.groupBox5.Controls.Add(this.lblLastVillCode);
            this.groupBox5.Controls.Add(this.lblLasttOKEN);
            this.groupBox5.Controls.Add(this.label38);
            this.groupBox5.Controls.Add(this.label31);
            this.groupBox5.Controls.Add(this.label32);
            this.groupBox5.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox5.Location = new System.Drawing.Point(40, 344);
            this.groupBox5.Name = "groupBox5";
            this.san_form1.Setrequiered(this.groupBox5, false);
            this.san_form1.Setserial(this.groupBox5, 0);
            this.groupBox5.Size = new System.Drawing.Size(739, 75);
            this.groupBox5.TabIndex = 55;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "LAST WEIGHMENT DETAILS PURCHASE";
            // 
            // lblLastGrowerName
            // 
            this.lblLastGrowerName.AutoSize = true;
            this.lblLastGrowerName.Location = new System.Drawing.Point(477, 41);
            this.lblLastGrowerName.Name = "lblLastGrowerName";
            this.san_form1.Setrequiered(this.lblLastGrowerName, false);
            this.san_form1.Setserial(this.lblLastGrowerName, 0);
            this.lblLastGrowerName.Size = new System.Drawing.Size(0, 15);
            this.lblLastGrowerName.TabIndex = 54;
            // 
            // lblLastVillageName
            // 
            this.lblLastVillageName.AutoSize = true;
            this.lblLastVillageName.Location = new System.Drawing.Point(230, 41);
            this.lblLastVillageName.Name = "lblLastVillageName";
            this.san_form1.Setrequiered(this.lblLastVillageName, false);
            this.san_form1.Setserial(this.lblLastVillageName, 0);
            this.lblLastVillageName.Size = new System.Drawing.Size(0, 15);
            this.lblLastVillageName.TabIndex = 54;
            // 
            // lblLastIndentNo
            // 
            this.lblLastIndentNo.AutoSize = true;
            this.lblLastIndentNo.Location = new System.Drawing.Point(73, 41);
            this.lblLastIndentNo.Name = "lblLastIndentNo";
            this.san_form1.Setrequiered(this.lblLastIndentNo, false);
            this.san_form1.Setserial(this.lblLastIndentNo, 0);
            this.lblLastIndentNo.Size = new System.Drawing.Size(0, 15);
            this.lblLastIndentNo.TabIndex = 54;
            // 
            // lblLastGrowName
            // 
            this.lblLastGrowName.AutoSize = true;
            this.lblLastGrowName.Location = new System.Drawing.Point(409, 41);
            this.lblLastGrowName.Name = "lblLastGrowName";
            this.san_form1.Setrequiered(this.lblLastGrowName, false);
            this.san_form1.Setserial(this.lblLastGrowName, 0);
            this.lblLastGrowName.Size = new System.Drawing.Size(63, 15);
            this.lblLastGrowName.TabIndex = 55;
            this.lblLastGrowName.Text = "GROWER :";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(168, 41);
            this.label34.Name = "label34";
            this.san_form1.Setrequiered(this.label34, false);
            this.san_form1.Setserial(this.label34, 0);
            this.label34.Size = new System.Drawing.Size(59, 15);
            this.label34.TabIndex = 55;
            this.label34.Text = "VILLAGE :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 41);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(58, 15);
            this.label8.TabIndex = 55;
            this.label8.Text = "IND. NO :";
            // 
            // lblLastGrowercode
            // 
            this.lblLastGrowercode.AutoSize = true;
            this.lblLastGrowercode.Location = new System.Drawing.Point(477, 20);
            this.lblLastGrowercode.Name = "lblLastGrowercode";
            this.san_form1.Setrequiered(this.lblLastGrowercode, false);
            this.san_form1.Setserial(this.lblLastGrowercode, 0);
            this.lblLastGrowercode.Size = new System.Drawing.Size(0, 15);
            this.lblLastGrowercode.TabIndex = 53;
            // 
            // lblLastVillCode
            // 
            this.lblLastVillCode.AutoSize = true;
            this.lblLastVillCode.Location = new System.Drawing.Point(230, 20);
            this.lblLastVillCode.Name = "lblLastVillCode";
            this.san_form1.Setrequiered(this.lblLastVillCode, false);
            this.san_form1.Setserial(this.lblLastVillCode, 0);
            this.lblLastVillCode.Size = new System.Drawing.Size(0, 15);
            this.lblLastVillCode.TabIndex = 53;
            // 
            // lblLasttOKEN
            // 
            this.lblLasttOKEN.AutoSize = true;
            this.lblLasttOKEN.Location = new System.Drawing.Point(73, 20);
            this.lblLasttOKEN.Name = "lblLasttOKEN";
            this.san_form1.Setrequiered(this.lblLasttOKEN, false);
            this.san_form1.Setserial(this.lblLasttOKEN, 0);
            this.lblLasttOKEN.Size = new System.Drawing.Size(0, 15);
            this.lblLasttOKEN.TabIndex = 53;
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(416, 20);
            this.label38.Name = "label38";
            this.san_form1.Setrequiered(this.label38, false);
            this.san_form1.Setserial(this.label38, 0);
            this.label38.Size = new System.Drawing.Size(56, 15);
            this.label38.TabIndex = 53;
            this.label38.Text = "GRWCD :";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(173, 20);
            this.label31.Name = "label31";
            this.san_form1.Setrequiered(this.label31, false);
            this.san_form1.Setserial(this.label31, 0);
            this.label31.Size = new System.Drawing.Size(52, 15);
            this.label31.TabIndex = 53;
            this.label31.Text = "VILLCD :";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(11, 20);
            this.label32.Name = "label32";
            this.san_form1.Setrequiered(this.label32, false);
            this.san_form1.Setserial(this.label32, 0);
            this.label32.Size = new System.Drawing.Size(60, 15);
            this.label32.TabIndex = 53;
            this.label32.Text = "TOK. NO :";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.BackColor = System.Drawing.Color.Black;
            this.label27.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.label27.ForeColor = System.Drawing.Color.White;
            this.label27.Location = new System.Drawing.Point(461, 3);
            this.label27.Name = "label27";
            this.san_form1.Setrequiered(this.label27, false);
            this.san_form1.Setserial(this.label27, 0);
            this.label27.Size = new System.Drawing.Size(58, 19);
            this.label27.TabIndex = 5;
            this.label27.Text = "label27";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // txtACTVARCode
            // 
            this.txtACTVARCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtACTVARCode.Location = new System.Drawing.Point(506, 203);
            this.txtACTVARCode.MaxLength = 6;
            this.txtACTVARCode.Name = "txtACTVARCode";
            this.san_form1.Setrequiered(this.txtACTVARCode, false);
            this.san_form1.Setserial(this.txtACTVARCode, 0);
            this.txtACTVARCode.Size = new System.Drawing.Size(47, 23);
            this.txtACTVARCode.TabIndex = 22;
            this.txtACTVARCode.TextChanged += new System.EventHandler(this.txtACTVARCode_TextChanged);
            this.txtACTVARCode.Leave += new System.EventHandler(this.txtACTVARCode_Leave);
            // 
            // txtACTVarName
            // 
            this.txtACTVarName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtACTVarName.Enabled = false;
            this.txtACTVarName.Location = new System.Drawing.Point(556, 203);
            this.txtACTVarName.Name = "txtACTVarName";
            this.san_form1.Setrequiered(this.txtACTVarName, false);
            this.san_form1.Setserial(this.txtACTVarName, 0);
            this.txtACTVarName.Size = new System.Drawing.Size(150, 23);
            this.txtACTVarName.TabIndex = 23;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(424, 207);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(77, 15);
            this.label6.TabIndex = 64;
            this.label6.Text = "ACT Variety :";
            // 
            // OutYardToken
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1104, 667);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.panel4);
            this.Name = "OutYardToken";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Out Yard Token";
            this.Activated += new System.EventHandler(this.PurchaseTokenCaneWeighment_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PurchaseTokenCaneWeighment_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PurchaseTokenCaneWeighment_FormClosed);
            this.Load += new System.EventHandler(this.PurchaseTokenCaneWeighment_Load);
            this.Controls.SetChildIndex(this.panel4, 0);
            this.Controls.SetChildIndex(this.label27, 0);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCounterNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtShift;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtTokenNo;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtDriverName;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtVarietyName;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtModeOfSupp;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtSuppName;
        private System.Windows.Forms.TextBox txtGrowerCode;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtGrowerName;
        private System.Windows.Forms.TextBox txtVillCode;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtVillName;
        private System.Windows.Forms.Label label10;
        private Delete btnExit;
        private Savebtn btnProceed;
        private System.Windows.Forms.TextBox txtVarietyCode;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.DateTimePicker dtpD;
        private System.Windows.Forms.ComboBox CmbCaneQuality;
        private System.Windows.Forms.TextBox txtTrollyNo;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtPlantID;
        private System.Windows.Forms.TextBox txtPlantName;
        private System.Windows.Forms.TextBox txtct;
      
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;     
        private System.Windows.Forms.TextBox txtVarietyCheckerCode;
        private System.Windows.Forms.TextBox txtVarietyCheckerName;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label lblwt;
        private System.Windows.Forms.Label lblPlantRatoon;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label lblLastGrowerName;
        private System.Windows.Forms.Label lblLastVillageName;
        private System.Windows.Forms.Label lblLastIndentNo;
        private System.Windows.Forms.Label lblLastGrowName;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblLastGrowercode;
        private System.Windows.Forms.Label lblLastVillCode;
        private System.Windows.Forms.Label lblLasttOKEN;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label lblGrowUnicode;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtGrowerPIN;
        private System.Windows.Forms.TextBox txtIndentNo;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtIncharge;
        private System.Windows.Forms.TextBox txtInchargeName;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtACTVARCode;
        private System.Windows.Forms.TextBox txtACTVarName;
        private System.Windows.Forms.Label label6;
    }
}