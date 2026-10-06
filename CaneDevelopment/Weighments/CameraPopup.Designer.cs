namespace CaneDevelopment.Weighments
{
    partial class CameraPopup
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
            this.RealPlayWnd1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.RealPlayWnd1)).BeginInit();
            this.SuspendLayout();
            // 
            // RealPlayWnd1
            // 
            this.RealPlayWnd1.BackColor = System.Drawing.Color.Black;
            this.RealPlayWnd1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.RealPlayWnd1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RealPlayWnd1.Location = new System.Drawing.Point(0, 0);
            this.RealPlayWnd1.Name = "RealPlayWnd1";
            this.RealPlayWnd1.Size = new System.Drawing.Size(800, 450);
            this.RealPlayWnd1.TabIndex = 161;
            this.RealPlayWnd1.TabStop = false;
            this.RealPlayWnd1.Tag = "11";
            // 
            // CameraPopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.RealPlayWnd1);
            this.Name = "CameraPopup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CameraPopup";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CameraPopup_FormClosing);
            this.Load += new System.EventHandler(this.CameraPopup_Load);
            ((System.ComponentModel.ISupportInitialize)(this.RealPlayWnd1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox RealPlayWnd1;
    }
}