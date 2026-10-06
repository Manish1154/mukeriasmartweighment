namespace CaneDevelopment.Master
{
    partial class ModeGroupMaster
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed;   otherwise, false.</param>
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
            sql_san.helpwork helpwork1 = new sql_san.helpwork();
            sql_san.columns columns1 = new sql_san.columns();
            sql_san.columns columns2 = new sql_san.columns();
            sql_san.tables tables1 = new sql_san.tables();
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            sql_san.numberfields numberfields5 = new sql_san.numberfields();
            sql_san.numberfields numberfields6 = new sql_san.numberfields();
            sql_san.numberfields numberfields7 = new sql_san.numberfields();
            sql_san.numberfields numberfields8 = new sql_san.numberfields();
            sql_san.numberfields numberfields9 = new sql_san.numberfields();
            sql_san.numberfields numberfields10 = new sql_san.numberfields();
            sql_san.numberfields numberfields11 = new sql_san.numberfields();
            sql_san.numberfields numberfields12 = new sql_san.numberfields();
            sql_san.numberfields numberfields13 = new sql_san.numberfields();
            sql_san.numberfields numberfields14 = new sql_san.numberfields();
            this.txtModegroupCode = new System.Windows.Forms.TextBox();
            this.txtyardtoken = new System.Windows.Forms.TextBox();
            this.txtlinefrom = new System.Windows.Forms.TextBox();
            this.txtlineto = new System.Windows.Forms.TextBox();
            this.txtmaxvehicel = new System.Windows.Forms.TextBox();
            this.txtlastyard = new System.Windows.Forms.TextBox();
            this.txtjumpnext = new System.Windows.Forms.TextBox();
            this.txtjumpback = new System.Windows.Forms.TextBox();
            this.txttokenno = new System.Windows.Forms.TextBox();
            this.txtgrossno = new System.Windows.Forms.TextBox();
            this.txtmillpurno = new System.Windows.Forms.TextBox();
            this.txtlasttoken = new System.Windows.Forms.TextBox();
            this.txtjumpnexttoken = new System.Windows.Forms.TextBox();
            this.txtjumpbacktoken = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtModegroupName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtModegroupCode
            // 
            this.txtModegroupCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModegroupCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtModegroupCode.Location = new System.Drawing.Point(189, 54);
            this.txtModegroupCode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtModegroupCode.MaxLength = 4;
            this.txtModegroupCode.Name = "txtModegroupCode";
            this.san_form1.Setrequiered(this.txtModegroupCode, false);
            this.san_form1.Setserial(this.txtModegroupCode, 0);
            this.txtModegroupCode.Size = new System.Drawing.Size(66, 23);
            this.txtModegroupCode.TabIndex = 0;
            this.txtModegroupCode.TextChanged += new System.EventHandler(this.txtModeCode_TextChanged);
            this.txtModegroupCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtModeCode_KeyDown);
            this.txtModegroupCode.Leave += new System.EventHandler(this.txtModeCode_Leave);
            // 
            // txtyardtoken
            // 
            this.txtyardtoken.BackColor = System.Drawing.Color.Khaki;
            this.txtyardtoken.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtyardtoken.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtyardtoken.Location = new System.Drawing.Point(112, 47);
            this.txtyardtoken.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtyardtoken.MaxLength = 9;
            this.txtyardtoken.Name = "txtyardtoken";
            this.san_form1.Setrequiered(this.txtyardtoken, false);
            this.san_form1.Setserial(this.txtyardtoken, 0);
            this.txtyardtoken.Size = new System.Drawing.Size(106, 23);
            this.txtyardtoken.TabIndex = 2;
            // 
            // txtlinefrom
            // 
            this.txtlinefrom.BackColor = System.Drawing.Color.Khaki;
            this.txtlinefrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtlinefrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtlinefrom.Location = new System.Drawing.Point(112, 21);
            this.txtlinefrom.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtlinefrom.MaxLength = 2;
            this.txtlinefrom.Name = "txtlinefrom";
            this.san_form1.Setrequiered(this.txtlinefrom, false);
            this.san_form1.Setserial(this.txtlinefrom, 0);
            this.txtlinefrom.Size = new System.Drawing.Size(106, 23);
            this.txtlinefrom.TabIndex = 0;
            // 
            // txtlineto
            // 
            this.txtlineto.BackColor = System.Drawing.Color.Khaki;
            this.txtlineto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtlineto.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtlineto.Location = new System.Drawing.Point(339, 21);
            this.txtlineto.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtlineto.MaxLength = 2;
            this.txtlineto.Name = "txtlineto";
            this.san_form1.Setrequiered(this.txtlineto, false);
            this.san_form1.Setserial(this.txtlineto, 0);
            this.txtlineto.Size = new System.Drawing.Size(106, 23);
            this.txtlineto.TabIndex = 1;
            // 
            // txtmaxvehicel
            // 
            this.txtmaxvehicel.BackColor = System.Drawing.Color.Khaki;
            this.txtmaxvehicel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmaxvehicel.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtmaxvehicel.Location = new System.Drawing.Point(339, 47);
            this.txtmaxvehicel.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtmaxvehicel.MaxLength = 2;
            this.txtmaxvehicel.Name = "txtmaxvehicel";
            this.san_form1.Setrequiered(this.txtmaxvehicel, false);
            this.san_form1.Setserial(this.txtmaxvehicel, 0);
            this.txtmaxvehicel.Size = new System.Drawing.Size(106, 23);
            this.txtmaxvehicel.TabIndex = 3;
            // 
            // txtlastyard
            // 
            this.txtlastyard.BackColor = System.Drawing.Color.Khaki;
            this.txtlastyard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtlastyard.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtlastyard.Location = new System.Drawing.Point(112, 99);
            this.txtlastyard.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtlastyard.MaxLength = 9;
            this.txtlastyard.Name = "txtlastyard";
            this.san_form1.Setrequiered(this.txtlastyard, false);
            this.san_form1.Setserial(this.txtlastyard, 0);
            this.txtlastyard.Size = new System.Drawing.Size(106, 23);
            this.txtlastyard.TabIndex = 6;
            // 
            // txtjumpnext
            // 
            this.txtjumpnext.BackColor = System.Drawing.Color.Khaki;
            this.txtjumpnext.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtjumpnext.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtjumpnext.Location = new System.Drawing.Point(112, 73);
            this.txtjumpnext.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtjumpnext.MaxLength = 3;
            this.txtjumpnext.Name = "txtjumpnext";
            this.san_form1.Setrequiered(this.txtjumpnext, false);
            this.san_form1.Setserial(this.txtjumpnext, 0);
            this.txtjumpnext.Size = new System.Drawing.Size(106, 23);
            this.txtjumpnext.TabIndex = 4;
            // 
            // txtjumpback
            // 
            this.txtjumpback.BackColor = System.Drawing.Color.Khaki;
            this.txtjumpback.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtjumpback.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtjumpback.Location = new System.Drawing.Point(339, 73);
            this.txtjumpback.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtjumpback.MaxLength = 3;
            this.txtjumpback.Name = "txtjumpback";
            this.san_form1.Setrequiered(this.txtjumpback, false);
            this.san_form1.Setserial(this.txtjumpback, 0);
            this.txtjumpback.Size = new System.Drawing.Size(106, 23);
            this.txtjumpback.TabIndex = 5;
            // 
            // txttokenno
            // 
            this.txttokenno.BackColor = System.Drawing.Color.Khaki;
            this.txttokenno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttokenno.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txttokenno.Location = new System.Drawing.Point(112, 22);
            this.txttokenno.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txttokenno.MaxLength = 9;
            this.txttokenno.Name = "txttokenno";
            this.san_form1.Setrequiered(this.txttokenno, false);
            this.san_form1.Setserial(this.txttokenno, 0);
            this.txttokenno.Size = new System.Drawing.Size(106, 23);
            this.txttokenno.TabIndex = 0;
            // 
            // txtgrossno
            // 
            this.txtgrossno.BackColor = System.Drawing.Color.Khaki;
            this.txtgrossno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrossno.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtgrossno.Location = new System.Drawing.Point(339, 22);
            this.txtgrossno.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtgrossno.MaxLength = 9;
            this.txtgrossno.Name = "txtgrossno";
            this.san_form1.Setrequiered(this.txtgrossno, false);
            this.san_form1.Setserial(this.txtgrossno, 0);
            this.txtgrossno.Size = new System.Drawing.Size(101, 23);
            this.txtgrossno.TabIndex = 1;
            // 
            // txtmillpurno
            // 
            this.txtmillpurno.BackColor = System.Drawing.Color.Khaki;
            this.txtmillpurno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmillpurno.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtmillpurno.Location = new System.Drawing.Point(112, 48);
            this.txtmillpurno.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtmillpurno.MaxLength = 9;
            this.txtmillpurno.Name = "txtmillpurno";
            this.san_form1.Setrequiered(this.txtmillpurno, false);
            this.san_form1.Setserial(this.txtmillpurno, 0);
            this.txtmillpurno.Size = new System.Drawing.Size(106, 23);
            this.txtmillpurno.TabIndex = 2;
            // 
            // txtlasttoken
            // 
            this.txtlasttoken.BackColor = System.Drawing.Color.Khaki;
            this.txtlasttoken.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtlasttoken.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtlasttoken.Location = new System.Drawing.Point(112, 102);
            this.txtlasttoken.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtlasttoken.MaxLength = 9;
            this.txtlasttoken.Name = "txtlasttoken";
            this.san_form1.Setrequiered(this.txtlasttoken, false);
            this.san_form1.Setserial(this.txtlasttoken, 0);
            this.txtlasttoken.Size = new System.Drawing.Size(106, 23);
            this.txtlasttoken.TabIndex = 5;
            // 
            // txtjumpnexttoken
            // 
            this.txtjumpnexttoken.BackColor = System.Drawing.Color.Khaki;
            this.txtjumpnexttoken.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtjumpnexttoken.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtjumpnexttoken.Location = new System.Drawing.Point(112, 75);
            this.txtjumpnexttoken.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtjumpnexttoken.MaxLength = 3;
            this.txtjumpnexttoken.Name = "txtjumpnexttoken";
            this.san_form1.Setrequiered(this.txtjumpnexttoken, false);
            this.san_form1.Setserial(this.txtjumpnexttoken, 0);
            this.txtjumpnexttoken.Size = new System.Drawing.Size(106, 23);
            this.txtjumpnexttoken.TabIndex = 3;
            // 
            // txtjumpbacktoken
            // 
            this.txtjumpbacktoken.BackColor = System.Drawing.Color.Khaki;
            this.txtjumpbacktoken.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtjumpbacktoken.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtjumpbacktoken.Location = new System.Drawing.Point(339, 75);
            this.txtjumpbacktoken.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtjumpbacktoken.MaxLength = 3;
            this.txtjumpbacktoken.Name = "txtjumpbacktoken";
            this.san_form1.Setrequiered(this.txtjumpbacktoken, false);
            this.san_form1.Setserial(this.txtjumpbacktoken, 0);
            this.txtjumpbacktoken.Size = new System.Drawing.Size(101, 23);
            this.txtjumpbacktoken.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 18F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(157, 27);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(153, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mode Group Master ";
            // 
            // san_form1
            // 
            this.san_form1.check_exist = null;
            this.san_form1.current_form = this;
            this.san_form1.delete_work = null;
            this.san_form1.DirectFormFill = null;
            this.san_form1.fill_formgrid = null;
            this.san_form1.form_validation = null;
            helpwork1.Click_On_Control = null;
            helpwork1.col_text = null;
            helpwork1.column_index = 0;
            columns1.alias_name = null;
            columns1.column_as = null;
            columns1.column_name = "Md_Code";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "Md_Name";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtModegroupCode;
            helpwork1.custom_list = null;
            helpwork1.Default_key = false;
            helpwork1.fill_control = null;
            helpwork1.group_by = null;
            helpwork1.Help_Show_On = sql_san.helpwork.HelpShowOn.none;
            helpwork1.Next_control = null;
            helpwork1.On_key = System.Windows.Forms.Keys.F1;
            helpwork1.order_by = null;
            helpwork1.search_on_index = 0;
            helpwork1.sql_con = 0;
            tables1.alias_name = null;
            tables1.on_column = null;
            tables1.on_palias = null;
            tables1.on_pcolumn = null;
            tables1.table_name = "modegroup";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtModegroupCode;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtyardtoken;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtlinefrom;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtlineto;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            numberfields5.num_control = this.txtmaxvehicel;
            numberfields5.num_type = sql_san.san_form.numbertype.number;
            numberfields6.num_control = this.txtlastyard;
            numberfields6.num_type = sql_san.san_form.numbertype.number;
            numberfields7.num_control = this.txtjumpnext;
            numberfields7.num_type = sql_san.san_form.numbertype.number;
            numberfields8.num_control = this.txtjumpback;
            numberfields8.num_type = sql_san.san_form.numbertype.number;
            numberfields9.num_control = this.txttokenno;
            numberfields9.num_type = sql_san.san_form.numbertype.number;
            numberfields10.num_control = this.txtgrossno;
            numberfields10.num_type = sql_san.san_form.numbertype.number;
            numberfields11.num_control = this.txtmillpurno;
            numberfields11.num_type = sql_san.san_form.numbertype.number;
            numberfields12.num_control = this.txtlasttoken;
            numberfields12.num_type = sql_san.san_form.numbertype.number;
            numberfields13.num_control = this.txtjumpnexttoken;
            numberfields13.num_type = sql_san.san_form.numbertype.number;
            numberfields14.num_control = this.txtjumpbacktoken;
            numberfields14.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3,
        numberfields4,
        numberfields5,
        numberfields6,
        numberfields7,
        numberfields8,
        numberfields9,
        numberfields10,
        numberfields11,
        numberfields12,
        numberfields13,
        numberfields14};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(230, 103);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(537, 458);
            this.p_main.TabIndex = 40;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(531, 452);
            this.panel2.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.txtModegroupName);
            this.groupBox2.Controls.Add(this.txtModegroupCode);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(525, 446);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Mode Group Master";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(229, 79);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(105, 15);
            this.label15.TabIndex = 85;
            this.label15.Text = "Jump Back Token :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(10, 106);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(101, 15);
            this.label14.TabIndex = 84;
            this.label14.Text = "Last Gross Token:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(268, 26);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(66, 15);
            this.label13.TabIndex = 83;
            this.label13.Text = " Gross No :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(9, 79);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(102, 15);
            this.label12.TabIndex = 82;
            this.label12.Text = "JumpNextToken :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(39, 52);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(72, 15);
            this.label11.TabIndex = 81;
            this.label11.Text = "Millpur No :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(46, 26);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(65, 15);
            this.label10.TabIndex = 80;
            this.label10.Text = "Token No :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(262, 77);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(70, 15);
            this.label5.TabIndex = 72;
            this.label5.Text = "Jump Back :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 77);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(73, 15);
            this.label4.TabIndex = 71;
            this.label4.Text = "Jump Next :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 103);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(98, 15);
            this.label3.TabIndex = 69;
            this.label3.Text = "Last Yard Token :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(262, 51);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(72, 15);
            this.label9.TabIndex = 67;
            this.label9.Text = "Max Vehicle";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 51);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(92, 15);
            this.label8.TabIndex = 66;
            this.label8.Text = "Yard Token No :";
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(344, 403);
            this.button2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(8, 0, 1, 0);
            this.san_form1.Setrequiered(this.button2, false);
            this.san_form1.Setserial(this.button2, 0);
            this.button2.Size = new System.Drawing.Size(60, 35);
            this.button2.TabIndex = 3;
            this.button2.Text = "&Exit";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(234, 403);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(86, 35);
            this.button1.TabIndex = 2;
            this.button1.Text = "&Update";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtModegroupName
            // 
            this.txtModegroupName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModegroupName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtModegroupName.Location = new System.Drawing.Point(259, 54);
            this.txtModegroupName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtModegroupName.MaxLength = 50;
            this.txtModegroupName.Name = "txtModegroupName";
            this.txtModegroupName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtModegroupName, false);
            this.san_form1.Setserial(this.txtModegroupName, 0);
            this.txtModegroupName.Size = new System.Drawing.Size(258, 23);
            this.txtModegroupName.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(279, 25);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(55, 15);
            this.label7.TabIndex = 63;
            this.label7.Text = " Line To :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(36, 25);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(69, 15);
            this.label6.TabIndex = 62;
            this.label6.Text = "Line From :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(68, 58);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(114, 15);
            this.label2.TabIndex = 64;
            this.label2.Text = "Mode Group Code :";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtlinefrom);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtyardtoken);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtlineto);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txtmaxvehicel);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtjumpnext);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtjumpback);
            this.groupBox1.Controls.Add(this.txtlastyard);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(70, 83);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(455, 139);
            this.groupBox1.TabIndex = 41;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "YardToken";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txttokenno);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.txtlasttoken);
            this.groupBox3.Controls.Add(this.txtjumpbacktoken);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.txtgrossno);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.txtjumpnexttoken);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.txtmillpurno);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Location = new System.Drawing.Point(70, 229);
            this.groupBox3.Name = "groupBox3";
            this.san_form1.Setrequiered(this.groupBox3, false);
            this.san_form1.Setserial(this.groupBox3, 0);
            this.groupBox3.Size = new System.Drawing.Size(449, 139);
            this.groupBox3.TabIndex = 66;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Purchase";
            // 
            // ModeGroupMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1191, 607);
            this.Controls.Add(this.p_main);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModeGroupMaster";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mode Group Master";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ModeOfSupply_FormClosed);
            this.Load += new System.EventHandler(this.ModeMaster_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtlastyard;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtmaxvehicel;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtyardtoken;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtModegroupName;
        private System.Windows.Forms.TextBox txtlineto;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtlinefrom;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtModegroupCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtjumpnext;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtjumpback;
        private System.Windows.Forms.TextBox txtjumpbacktoken;
        private System.Windows.Forms.TextBox txtlasttoken;
        private System.Windows.Forms.TextBox txtgrossno;
        private System.Windows.Forms.TextBox txtjumpnexttoken;
        private System.Windows.Forms.TextBox txtmillpurno;
        private System.Windows.Forms.TextBox txttokenno;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}