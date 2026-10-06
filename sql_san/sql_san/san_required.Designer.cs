using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace sql_san
{
	public class san_required : Label
	{
		private IContainer components = null;

		private ToolTip toolTip1;

		public san_required()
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
			this.components = new System.ComponentModel.Container();
			this.toolTip1 = new ToolTip(this.components);
			base.SuspendLayout();
			this.toolTip1.ToolTipIcon = ToolTipIcon.Info;
			this.toolTip1.ToolTipTitle = "This is Required Field";
			this.Font = new System.Drawing.Font("Arial Black", 21.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.ForeColor = Color.Red;
			this.Text = "*";
			this.toolTip1.SetToolTip(this, "This Field can not be blank");
			base.ResumeLayout(false);
		}

		protected override void OnPaint(PaintEventArgs pe)
		{
			base.OnPaint(pe);
		}
	}
}