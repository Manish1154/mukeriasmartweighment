namespace CaneDevelopment.Weighments
{
    partial class Abnormal_Image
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.PBImg2 = new System.Windows.Forms.PictureBox();
            this.PBImg1 = new System.Windows.Forms.PictureBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.PBImg4 = new System.Windows.Forms.PictureBox();
            this.PBImg3 = new System.Windows.Forms.PictureBox();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnExit = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBImg2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBImg1)).BeginInit();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBImg4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBImg3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnExit);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.groupBox5);
            this.groupBox1.Location = new System.Drawing.Point(4, 28);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(1361, 693);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.PBImg2);
            this.groupBox2.Controls.Add(this.PBImg1);
            this.groupBox2.Location = new System.Drawing.Point(8, 18);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(1160, 303);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Main Image";
            // 
            // PBImg2
            // 
            this.PBImg2.ImageLocation = "";
            this.PBImg2.InitialImage = null;
            this.PBImg2.Location = new System.Drawing.Point(580, 19);
            this.PBImg2.Name = "PBImg2";
            this.san_form1.Setrequiered(this.PBImg2, false);
            this.san_form1.Setserial(this.PBImg2, 0);
            this.PBImg2.Size = new System.Drawing.Size(570, 272);
            this.PBImg2.TabIndex = 8;
            this.PBImg2.TabStop = false;
            this.PBImg2.DoubleClick += new System.EventHandler(this.pictureFTare_DoubleClick);
            // 
            // PBImg1
            // 
            this.PBImg1.ImageLocation = "";
            this.PBImg1.InitialImage = null;
            this.PBImg1.Location = new System.Drawing.Point(4, 16);
            this.PBImg1.Name = "PBImg1";
            this.san_form1.Setrequiered(this.PBImg1, false);
            this.san_form1.Setserial(this.PBImg1, 0);
            this.PBImg1.Size = new System.Drawing.Size(570, 272);
            this.PBImg1.TabIndex = 6;
            this.PBImg1.TabStop = false;
            this.PBImg1.DoubleClick += new System.EventHandler(this.pictureFTare_DoubleClick);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.PBImg4);
            this.groupBox5.Controls.Add(this.PBImg3);
            this.groupBox5.Location = new System.Drawing.Point(5, 327);
            this.groupBox5.Name = "groupBox5";
            this.san_form1.Setrequiered(this.groupBox5, false);
            this.san_form1.Setserial(this.groupBox5, 0);
            this.groupBox5.Size = new System.Drawing.Size(1160, 303);
            this.groupBox5.TabIndex = 13;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Reference Image";
            // 
            // PBImg4
            // 
            this.PBImg4.ImageLocation = "";
            this.PBImg4.InitialImage = null;
            this.PBImg4.Location = new System.Drawing.Point(580, 13);
            this.PBImg4.Name = "PBImg4";
            this.san_form1.Setrequiered(this.PBImg4, false);
            this.san_form1.Setserial(this.PBImg4, 0);
            this.PBImg4.Size = new System.Drawing.Size(570, 272);
            this.PBImg4.TabIndex = 8;
            this.PBImg4.TabStop = false;
            this.PBImg4.DoubleClick += new System.EventHandler(this.pictureFTare_DoubleClick);
            // 
            // PBImg3
            // 
            this.PBImg3.ImageLocation = "";
            this.PBImg3.InitialImage = null;
            this.PBImg3.Location = new System.Drawing.Point(4, 16);
            this.PBImg3.Name = "PBImg3";
            this.san_form1.Setrequiered(this.PBImg3, false);
            this.san_form1.Setserial(this.PBImg3, 0);
            this.PBImg3.Size = new System.Drawing.Size(570, 272);
            this.PBImg3.TabIndex = 6;
            this.PBImg3.TabStop = false;
            this.PBImg3.DoubleClick += new System.EventHandler(this.pictureFTare_DoubleClick);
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(486, 636);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnExit, false);
            this.san_form1.Setserial(this.btnExit, 0);
            this.btnExit.Size = new System.Drawing.Size(96, 32);
            this.btnExit.TabIndex = 28;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click_1);
            // 
            // Abnormal_Image
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1215, 749);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Abnormal_Image";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Image";
            this.Load += new System.EventHandler(this.OtherTokenEnquiry_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PBImg2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBImg1)).EndInit();
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PBImg4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBImg3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.PictureBox PBImg4;
        private System.Windows.Forms.PictureBox PBImg3;
        private System.Windows.Forms.PictureBox PBImg2;
        private System.Windows.Forms.PictureBox PBImg1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnExit;
    }
}