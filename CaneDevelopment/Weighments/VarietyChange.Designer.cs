namespace CaneDevelopment.Weighments.Enquiry
{
    partial class VarietyChange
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
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            sql_san.numberfields numberfields5 = new sql_san.numberfields();
            sql_san.numberfields numberfields6 = new sql_san.numberfields();
            sql_san.numberfields numberfields7 = new sql_san.numberfields();
            sql_san.numberfields numberfields8 = new sql_san.numberfields();
            sql_san.numberfields numberfields9 = new sql_san.numberfields();
            this.txtVillageCode = new System.Windows.Forms.TextBox();
            this.txtGrowerCode = new System.Windows.Forms.TextBox();
            this.txtIndentNo = new System.Windows.Forms.TextBox();
            this.txtVariety = new System.Windows.Forms.TextBox();
            this.txtCateg = new System.Windows.Forms.TextBox();
            this.lblpretoken = new System.Windows.Forms.Label();
            this.txttokenNo = new System.Windows.Forms.TextBox();
            this.txtgrossweight = new System.Windows.Forms.TextBox();
            this.txtGrossNo = new System.Windows.Forms.TextBox();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.gboxToken = new System.Windows.Forms.GroupBox();
            this.lbltokenno = new System.Windows.Forms.Label();
            this.txtpretokenNo = new System.Windows.Forms.TextBox();
            this.lblgrossweight = new System.Windows.Forms.Label();
            this.lblGrossNo = new System.Windows.Forms.Label();
            this.txtindatetime = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtVarName = new System.Windows.Forms.TextBox();
            this.txtFatherName = new System.Windows.Forms.TextBox();
            this.txtIndentDate = new System.Windows.Forms.TextBox();
            this.txtGrowerName = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.txtVillageName = new System.Windows.Forms.TextBox();
            this.lblFTNCOL = new System.Windows.Forms.Label();
            this.lblIndent = new System.Windows.Forms.Label();
            this.lblIndentDate = new System.Windows.Forms.Label();
            this.lblVillage = new System.Windows.Forms.Label();
            this.lblGrower = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main.SuspendLayout();
            this.gboxToken.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtVillageCode
            // 
            this.txtVillageCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillageCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtVillageCode.Location = new System.Drawing.Point(102, 77);
            this.txtVillageCode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVillageCode.MaxLength = 6;
            this.txtVillageCode.Name = "txtVillageCode";
            this.san_form1.Setrequiered(this.txtVillageCode, false);
            this.san_form1.Setserial(this.txtVillageCode, 0);
            this.txtVillageCode.Size = new System.Drawing.Size(47, 23);
            this.txtVillageCode.TabIndex = 3;
            this.txtVillageCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVillageCode_KeyDown);
            // 
            // txtGrowerCode
            // 
            this.txtGrowerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtGrowerCode.Location = new System.Drawing.Point(102, 103);
            this.txtGrowerCode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtGrowerCode.MaxLength = 5;
            this.txtGrowerCode.Name = "txtGrowerCode";
            this.san_form1.Setrequiered(this.txtGrowerCode, false);
            this.san_form1.Setserial(this.txtGrowerCode, 0);
            this.txtGrowerCode.Size = new System.Drawing.Size(47, 23);
            this.txtGrowerCode.TabIndex = 5;
            // 
            // txtIndentNo
            // 
            this.txtIndentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndentNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtIndentNo.Location = new System.Drawing.Point(102, 51);
            this.txtIndentNo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtIndentNo.MaxLength = 13;
            this.txtIndentNo.Name = "txtIndentNo";
            this.san_form1.Setrequiered(this.txtIndentNo, false);
            this.san_form1.Setserial(this.txtIndentNo, 0);
            this.txtIndentNo.Size = new System.Drawing.Size(125, 23);
            this.txtIndentNo.TabIndex = 7;
            this.txtIndentNo.Leave += new System.EventHandler(this.txtIndentNo_Leave);
            // 
            // txtVariety
            // 
            this.txtVariety.BackColor = System.Drawing.Color.PapayaWhip;
            this.txtVariety.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVariety.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtVariety.Location = new System.Drawing.Point(102, 130);
            this.txtVariety.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVariety.MaxLength = 5;
            this.txtVariety.Name = "txtVariety";
            this.san_form1.Setrequiered(this.txtVariety, false);
            this.san_form1.Setserial(this.txtVariety, 0);
            this.txtVariety.Size = new System.Drawing.Size(47, 23);
            this.txtVariety.TabIndex = 10;
            this.txtVariety.TextChanged += new System.EventHandler(this.txtVariety_TextChanged);
            this.txtVariety.DoubleClick += new System.EventHandler(this.txtVariety_DoubleClick);
            this.txtVariety.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVariety_KeyDown);
            // 
            // txtCateg
            // 
            this.txtCateg.BackColor = System.Drawing.SystemColors.Window;
            this.txtCateg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCateg.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtCateg.Location = new System.Drawing.Point(102, 158);
            this.txtCateg.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtCateg.MaxLength = 2;
            this.txtCateg.Name = "txtCateg";
            this.san_form1.Setrequiered(this.txtCateg, false);
            this.san_form1.Setserial(this.txtCateg, 0);
            this.txtCateg.Size = new System.Drawing.Size(47, 23);
            this.txtCateg.TabIndex = 13;
            // 
            // lblpretoken
            // 
            this.lblpretoken.AutoSize = true;
            this.lblpretoken.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblpretoken.Location = new System.Drawing.Point(260, 162);
            this.lblpretoken.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblpretoken.Name = "lblpretoken";
            this.san_form1.Setrequiered(this.lblpretoken, false);
            this.san_form1.Setserial(this.lblpretoken, 0);
            this.lblpretoken.Size = new System.Drawing.Size(80, 15);
            this.lblpretoken.TabIndex = 89;
            this.lblpretoken.Text = "Pre Token No";
            // 
            // txttokenNo
            // 
            this.txttokenNo.BackColor = System.Drawing.SystemColors.Window;
            this.txttokenNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttokenNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txttokenNo.Location = new System.Drawing.Point(549, 158);
            this.txttokenNo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txttokenNo.MaxLength = 5;
            this.txttokenNo.Name = "txttokenNo";
            this.san_form1.Setrequiered(this.txttokenNo, false);
            this.san_form1.Setserial(this.txttokenNo, 0);
            this.txttokenNo.Size = new System.Drawing.Size(99, 23);
            this.txttokenNo.TabIndex = 92;
            // 
            // txtgrossweight
            // 
            this.txtgrossweight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrossweight.Enabled = false;
            this.txtgrossweight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtgrossweight.Location = new System.Drawing.Point(549, 130);
            this.txtgrossweight.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtgrossweight.MaxLength = 25;
            this.txtgrossweight.Name = "txtgrossweight";
            this.san_form1.Setrequiered(this.txtgrossweight, false);
            this.san_form1.Setserial(this.txtgrossweight, 0);
            this.txtgrossweight.Size = new System.Drawing.Size(99, 23);
            this.txtgrossweight.TabIndex = 88;
            // 
            // txtGrossNo
            // 
            this.txtGrossNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtGrossNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtGrossNo.Location = new System.Drawing.Point(345, 130);
            this.txtGrossNo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtGrossNo.MaxLength = 5;
            this.txtGrossNo.Name = "txtGrossNo";
            this.san_form1.Setrequiered(this.txtGrossNo, false);
            this.san_form1.Setserial(this.txtGrossNo, 0);
            this.txtGrossNo.Size = new System.Drawing.Size(97, 23);
            this.txtGrossNo.TabIndex = 86;
            // 
            // txtMobile
            // 
            this.txtMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMobile.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtMobile.Location = new System.Drawing.Point(549, 103);
            this.txtMobile.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtMobile.MaxLength = 10;
            this.txtMobile.Name = "txtMobile";
            this.san_form1.Setrequiered(this.txtMobile, false);
            this.san_form1.Setserial(this.txtMobile, 0);
            this.txtMobile.Size = new System.Drawing.Size(99, 23);
            this.txtMobile.TabIndex = 6;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.gboxToken);
            this.p_main.Location = new System.Drawing.Point(13, 44);
            this.p_main.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(669, 376);
            this.p_main.TabIndex = 3;
            // 
            // gboxToken
            // 
            this.gboxToken.BackColor = System.Drawing.SystemColors.Control;
            this.gboxToken.Controls.Add(this.txttokenNo);
            this.gboxToken.Controls.Add(this.lbltokenno);
            this.gboxToken.Controls.Add(this.txtpretokenNo);
            this.gboxToken.Controls.Add(this.lblpretoken);
            this.gboxToken.Controls.Add(this.txtgrossweight);
            this.gboxToken.Controls.Add(this.lblgrossweight);
            this.gboxToken.Controls.Add(this.txtGrossNo);
            this.gboxToken.Controls.Add(this.lblGrossNo);
            this.gboxToken.Controls.Add(this.txtindatetime);
            this.gboxToken.Controls.Add(this.label2);
            this.gboxToken.Controls.Add(this.btnUpdate);
            this.gboxToken.Controls.Add(this.txtCateg);
            this.gboxToken.Controls.Add(this.label3);
            this.gboxToken.Controls.Add(this.txtVarName);
            this.gboxToken.Controls.Add(this.txtMobile);
            this.gboxToken.Controls.Add(this.txtFatherName);
            this.gboxToken.Controls.Add(this.txtIndentDate);
            this.gboxToken.Controls.Add(this.txtGrowerName);
            this.gboxToken.Controls.Add(this.txtGrowerCode);
            this.gboxToken.Controls.Add(this.btnExit);
            this.gboxToken.Controls.Add(this.txtVillageName);
            this.gboxToken.Controls.Add(this.txtIndentNo);
            this.gboxToken.Controls.Add(this.txtVillageCode);
            this.gboxToken.Controls.Add(this.lblFTNCOL);
            this.gboxToken.Controls.Add(this.lblIndent);
            this.gboxToken.Controls.Add(this.lblIndentDate);
            this.gboxToken.Controls.Add(this.lblVillage);
            this.gboxToken.Controls.Add(this.txtVariety);
            this.gboxToken.Controls.Add(this.lblGrower);
            this.gboxToken.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.gboxToken.Location = new System.Drawing.Point(1, 3);
            this.gboxToken.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.gboxToken.Name = "gboxToken";
            this.gboxToken.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.san_form1.Setrequiered(this.gboxToken, false);
            this.san_form1.Setserial(this.gboxToken, 0);
            this.gboxToken.Size = new System.Drawing.Size(665, 370);
            this.gboxToken.TabIndex = 0;
            this.gboxToken.TabStop = false;
            this.gboxToken.Text = "Variety Change ";
            // 
            // lbltokenno
            // 
            this.lbltokenno.AutoSize = true;
            this.lbltokenno.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbltokenno.Location = new System.Drawing.Point(469, 162);
            this.lbltokenno.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lbltokenno.Name = "lbltokenno";
            this.san_form1.Setrequiered(this.lbltokenno, false);
            this.san_form1.Setserial(this.lbltokenno, 0);
            this.lbltokenno.Size = new System.Drawing.Size(58, 15);
            this.lbltokenno.TabIndex = 91;
            this.lbltokenno.Text = "Token No";
            // 
            // txtpretokenNo
            // 
            this.txtpretokenNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtpretokenNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpretokenNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtpretokenNo.Location = new System.Drawing.Point(345, 158);
            this.txtpretokenNo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtpretokenNo.MaxLength = 5;
            this.txtpretokenNo.Name = "txtpretokenNo";
            this.san_form1.Setrequiered(this.txtpretokenNo, false);
            this.san_form1.Setserial(this.txtpretokenNo, 0);
            this.txtpretokenNo.Size = new System.Drawing.Size(97, 23);
            this.txtpretokenNo.TabIndex = 90;
            // 
            // lblgrossweight
            // 
            this.lblgrossweight.AutoSize = true;
            this.lblgrossweight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblgrossweight.Location = new System.Drawing.Point(447, 134);
            this.lblgrossweight.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblgrossweight.Name = "lblgrossweight";
            this.san_form1.Setrequiered(this.lblgrossweight, false);
            this.san_form1.Setserial(this.lblgrossweight, 0);
            this.lblgrossweight.Size = new System.Drawing.Size(80, 15);
            this.lblgrossweight.TabIndex = 87;
            this.lblgrossweight.Text = "Gross Weight";
            // 
            // lblGrossNo
            // 
            this.lblGrossNo.AutoSize = true;
            this.lblGrossNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblGrossNo.Location = new System.Drawing.Point(282, 134);
            this.lblGrossNo.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblGrossNo.Name = "lblGrossNo";
            this.san_form1.Setrequiered(this.lblGrossNo, false);
            this.san_form1.Setserial(this.lblGrossNo, 0);
            this.lblGrossNo.Size = new System.Drawing.Size(56, 15);
            this.lblGrossNo.TabIndex = 85;
            this.lblGrossNo.Text = "Gross No";
            // 
            // txtindatetime
            // 
            this.txtindatetime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtindatetime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtindatetime.Location = new System.Drawing.Point(538, 51);
            this.txtindatetime.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtindatetime.MaxLength = 10;
            this.txtindatetime.Name = "txtindatetime";
            this.san_form1.Setrequiered(this.txtindatetime, false);
            this.san_form1.Setserial(this.txtindatetime, 0);
            this.txtindatetime.Size = new System.Drawing.Size(99, 23);
            this.txtindatetime.TabIndex = 81;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(457, 55);
            this.label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(76, 15);
            this.label2.TabIndex = 82;
            this.label2.Text = "Indent Time ";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUpdate.Location = new System.Drawing.Point(242, 221);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Padding = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.san_form1.Setrequiered(this.btnUpdate, false);
            this.san_form1.Setserial(this.btnUpdate, 0);
            this.btnUpdate.Size = new System.Drawing.Size(95, 31);
            this.btnUpdate.TabIndex = 80;
            this.btnUpdate.Text = "&Update";
            this.btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(13, 162);
            this.label3.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(87, 15);
            this.label3.TabIndex = 74;
            this.label3.Text = "Category Code";
            // 
            // txtVarName
            // 
            this.txtVarName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarName.Enabled = false;
            this.txtVarName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtVarName.Location = new System.Drawing.Point(150, 130);
            this.txtVarName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVarName.MaxLength = 25;
            this.txtVarName.Name = "txtVarName";
            this.san_form1.Setrequiered(this.txtVarName, false);
            this.san_form1.Setserial(this.txtVarName, 0);
            this.txtVarName.Size = new System.Drawing.Size(124, 23);
            this.txtVarName.TabIndex = 72;
            // 
            // txtFatherName
            // 
            this.txtFatherName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFatherName.Enabled = false;
            this.txtFatherName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtFatherName.Location = new System.Drawing.Point(343, 103);
            this.txtFatherName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtFatherName.MaxLength = 50;
            this.txtFatherName.Name = "txtFatherName";
            this.san_form1.Setrequiered(this.txtFatherName, false);
            this.san_form1.Setserial(this.txtFatherName, 0);
            this.txtFatherName.Size = new System.Drawing.Size(203, 23);
            this.txtFatherName.TabIndex = 13;
            // 
            // txtIndentDate
            // 
            this.txtIndentDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndentDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtIndentDate.Location = new System.Drawing.Point(343, 51);
            this.txtIndentDate.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtIndentDate.MaxLength = 10;
            this.txtIndentDate.Name = "txtIndentDate";
            this.san_form1.Setrequiered(this.txtIndentDate, false);
            this.san_form1.Setserial(this.txtIndentDate, 0);
            this.txtIndentDate.Size = new System.Drawing.Size(99, 23);
            this.txtIndentDate.TabIndex = 8;
            // 
            // txtGrowerName
            // 
            this.txtGrowerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerName.Enabled = false;
            this.txtGrowerName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtGrowerName.Location = new System.Drawing.Point(150, 103);
            this.txtGrowerName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtGrowerName.MaxLength = 50;
            this.txtGrowerName.Name = "txtGrowerName";
            this.san_form1.Setrequiered(this.txtGrowerName, false);
            this.san_form1.Setserial(this.txtGrowerName, 0);
            this.txtGrowerName.Size = new System.Drawing.Size(191, 23);
            this.txtGrowerName.TabIndex = 6;
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnExit.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(345, 221);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(9, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnExit, false);
            this.san_form1.Setserial(this.btnExit, 0);
            this.btnExit.Size = new System.Drawing.Size(95, 31);
            this.btnExit.TabIndex = 18;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // txtVillageName
            // 
            this.txtVillageName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillageName.Enabled = false;
            this.txtVillageName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtVillageName.Location = new System.Drawing.Point(150, 77);
            this.txtVillageName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVillageName.MaxLength = 25;
            this.txtVillageName.Name = "txtVillageName";
            this.san_form1.Setrequiered(this.txtVillageName, false);
            this.san_form1.Setserial(this.txtVillageName, 0);
            this.txtVillageName.Size = new System.Drawing.Size(191, 23);
            this.txtVillageName.TabIndex = 4;
            // 
            // lblFTNCOL
            // 
            this.lblFTNCOL.AutoSize = true;
            this.lblFTNCOL.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFTNCOL.Location = new System.Drawing.Point(23, 134);
            this.lblFTNCOL.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblFTNCOL.Name = "lblFTNCOL";
            this.san_form1.Setrequiered(this.lblFTNCOL, false);
            this.san_form1.Setserial(this.lblFTNCOL, 0);
            this.lblFTNCOL.Size = new System.Drawing.Size(77, 15);
            this.lblFTNCOL.TabIndex = 12;
            this.lblFTNCOL.Text = "Variety Code";
            // 
            // lblIndent
            // 
            this.lblIndent.AutoSize = true;
            this.lblIndent.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblIndent.Location = new System.Drawing.Point(23, 55);
            this.lblIndent.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblIndent.Name = "lblIndent";
            this.san_form1.Setrequiered(this.lblIndent, false);
            this.san_form1.Setserial(this.lblIndent, 0);
            this.lblIndent.Size = new System.Drawing.Size(65, 15);
            this.lblIndent.TabIndex = 11;
            this.lblIndent.Text = "Indent No ";
            // 
            // lblIndentDate
            // 
            this.lblIndentDate.AutoSize = true;
            this.lblIndentDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblIndentDate.Location = new System.Drawing.Point(262, 55);
            this.lblIndentDate.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblIndentDate.Name = "lblIndentDate";
            this.san_form1.Setrequiered(this.lblIndentDate, false);
            this.san_form1.Setserial(this.lblIndentDate, 0);
            this.lblIndentDate.Size = new System.Drawing.Size(75, 15);
            this.lblIndentDate.TabIndex = 10;
            this.lblIndentDate.Text = "Indent Date ";
            // 
            // lblVillage
            // 
            this.lblVillage.AutoSize = true;
            this.lblVillage.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblVillage.Location = new System.Drawing.Point(19, 81);
            this.lblVillage.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVillage.Name = "lblVillage";
            this.san_form1.Setrequiered(this.lblVillage, false);
            this.san_form1.Setserial(this.lblVillage, 0);
            this.lblVillage.Size = new System.Drawing.Size(80, 15);
            this.lblVillage.TabIndex = 6;
            this.lblVillage.Text = "Village Code  ";
            // 
            // lblGrower
            // 
            this.lblGrower.AutoSize = true;
            this.lblGrower.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblGrower.Location = new System.Drawing.Point(17, 107);
            this.lblGrower.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGrower.Name = "lblGrower";
            this.san_form1.Setrequiered(this.lblGrower, false);
            this.san_form1.Setserial(this.lblGrower, 0);
            this.lblGrower.Size = new System.Drawing.Size(83, 15);
            this.lblGrower.TabIndex = 0;
            this.lblGrower.Text = "Grower Code ";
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
            numberfields1.num_control = this.txtVillageCode;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtGrowerCode;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtIndentNo;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtVariety;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            numberfields5.num_control = this.txtCateg;
            numberfields5.num_type = sql_san.san_form.numbertype.number;
            numberfields6.num_control = this.lblpretoken;
            numberfields6.num_type = sql_san.san_form.numbertype.number;
            numberfields7.num_control = this.txttokenNo;
            numberfields7.num_type = sql_san.san_form.numbertype.number;
            numberfields8.num_control = this.txtgrossweight;
            numberfields8.num_type = sql_san.san_form.numbertype.number;
            numberfields9.num_control = this.txtGrossNo;
            numberfields9.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3,
        numberfields4,
        numberfields5,
        numberfields6,
        numberfields7,
        numberfields8,
        numberfields9};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = new sql_san.StringField[0];
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // VarietyChange
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(694, 447);
            this.Controls.Add(this.p_main);
            this.Margin = new System.Windows.Forms.Padding(1);
            this.Name = "VarietyChange";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Variety Change";
            this.Load += new System.EventHandler(this.Varietychange_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.gboxToken.ResumeLayout(false);
            this.gboxToken.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.GroupBox gboxToken;
        private System.Windows.Forms.TextBox txtFatherName;
        private System.Windows.Forms.TextBox txtIndentDate;
        private System.Windows.Forms.TextBox txtGrowerName;
        private System.Windows.Forms.TextBox txtGrowerCode;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TextBox txtVillageName;
        private System.Windows.Forms.TextBox txtIndentNo;
        private System.Windows.Forms.TextBox txtVillageCode;
        private System.Windows.Forms.Label lblFTNCOL;
        private System.Windows.Forms.Label lblIndent;
        private System.Windows.Forms.Label lblIndentDate;
        private System.Windows.Forms.Label lblVillage;
        private System.Windows.Forms.TextBox txtVariety;
        private System.Windows.Forms.Label lblGrower;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.TextBox txtVarName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCateg;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TextBox txtindatetime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txttokenNo;
        private System.Windows.Forms.Label lbltokenno;
        private System.Windows.Forms.TextBox txtpretokenNo;
        private System.Windows.Forms.Label lblpretoken;
        private System.Windows.Forms.TextBox txtgrossweight;
        private System.Windows.Forms.Label lblgrossweight;
        private System.Windows.Forms.TextBox txtGrossNo;
        private System.Windows.Forms.Label lblGrossNo;
    }
}