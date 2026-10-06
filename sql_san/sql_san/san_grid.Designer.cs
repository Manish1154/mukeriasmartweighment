using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace sql_san
{
	public class san_grid : DataGridView
	{
		private IContainer components = null;

		public san_grid()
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
			((ISupportInitialize)this).BeginInit();
			base.SuspendLayout();
			base.CellEndEdit += new DataGridViewCellEventHandler(this.san_grid_CellEndEdit);
			base.KeyDown += new KeyEventHandler(this.san_grid_KeyDown);
			((ISupportInitialize)this).EndInit();
			base.ResumeLayout(false);
		}

		protected override void OnLeave(EventArgs e)
		{
			base.OnLeave(e);
			base.StandardTab = false;
		}

		protected override void OnPaint(PaintEventArgs pe)
		{
			base.OnPaint(pe);
		}

		private void san_grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if (base.CurrentCell.ColumnIndex != base.Columns.Count - 1)
			{
				SendKeys.Send("{UP}");
				SendKeys.Send("{RIGHT}");
			}
			else
			{
				SendKeys.Send("{HOME}");
			}
		}

		private void san_grid_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (base.CurrentCell.ColumnIndex < base.Columns.Count - 1)
				{
					e.Handled = true;
				}
				else
				{
					e.Handled = true;
					SendKeys.Send("{HOME}");
				}
			}
			else if (e.KeyCode == Keys.F3)
			{
				base.StandardTab = true;
				SendKeys.Send("{TAB}");
			}
		}
	}
}