using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace sql_san
{
	public class Lbl_panel : Panel
	{
		private IContainer components = null;

		private Panel panel1;

		private Label lbl_heading;

		private TextBox txt_detail;

		public string panel_detail
		{
			get
			{
				return this.txt_detail.Text;
			}
			set
			{
				this.txt_detail.Text = value;
			}
		}

		public string panel_heading
		{
			get
			{
				return this.lbl_heading.Text;
			}
			set
			{
				this.lbl_heading.Text = value;
			}
		}

		public int panel_width
		{
			get
			{
				return this.panel1.Width;
			}
			set
			{
				this.panel1.Width = value;
			}
		}

		public Lbl_panel()
		{
			this.InitializeComponent();
		}

		protected override void Dispose(bool disposing)
		{
			if ((!disposing ? false : this.components != null))
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.panel1 = new Panel();
			this.txt_detail = new TextBox();
			this.lbl_heading = new Label();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.panel1.BackColor = Color.White;
			this.panel1.Controls.Add(this.txt_detail);
			this.panel1.Dock = DockStyle.Right;
			this.panel1.Location = new Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(200, 100);
			this.panel1.TabIndex = 0;
			this.txt_detail.Dock = DockStyle.Right;
			this.txt_detail.Enabled = false;
			this.txt_detail.Location = new Point(100, 0);
			this.txt_detail.Name = "txt_detail";
			this.txt_detail.Size = new System.Drawing.Size(100, 20);
			this.txt_detail.TabIndex = 0;
			this.txt_detail.TextAlign = HorizontalAlignment.Right;
			this.lbl_heading.AutoSize = true;
			this.lbl_heading.Dock = DockStyle.Fill;
			this.lbl_heading.Location = new Point(0, 0);
			this.lbl_heading.Name = "lbl_heading";
			this.lbl_heading.Size = new System.Drawing.Size(47, 13);
			this.lbl_heading.TabIndex = 0;
			this.lbl_heading.Text = "Heading";
			this.lbl_heading.TextAlign = ContentAlignment.MiddleRight;
			this.BackColor = Color.FromArgb(255, 128, 0);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.lbl_heading);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		protected override void OnPaint(PaintEventArgs pe)
		{
			base.OnPaint(pe);
		}
	}
}