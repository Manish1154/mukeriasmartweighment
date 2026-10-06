using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace sql_san
{
	public class s_panel : Panel
	{
		private IContainer components = null;

		private Button btn_close;

		public s_panel()
		{
			this.InitializeComponent();
			Point point = new Point(4, 4);
		}

		private void btn_close_Click(object sender, EventArgs e)
		{
			base.Hide();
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
			this.btn_close = new Button();
			base.SuspendLayout();
			this.btn_close.Location = new Point(0, 0);
			this.btn_close.Name = "btn_close";
			this.btn_close.Size = new System.Drawing.Size(75, 23);
			this.btn_close.TabIndex = 0;
			this.btn_close.Text = "[X]";
			this.btn_close.UseVisualStyleBackColor = true;
			this.btn_close.Click += new EventHandler(this.btn_close_Click);
			base.ResumeLayout(false);
		}

		protected override void OnPaint(PaintEventArgs pe)
		{
			base.OnPaint(pe);
		}
	}
}