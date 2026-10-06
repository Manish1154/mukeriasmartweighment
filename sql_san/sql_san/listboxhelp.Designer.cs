using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace sql_san
{
	public class listboxhelp : ListBox
	{
		private string tablename;

		private string columnname;

		private string condition;

		private bool focus;

		private bool textchange;

		private Control control;

		private Control ncontrol;

		private IContainer components = null;

		public bool on_focuse
		{
			get
			{
				return this.focus;
			}
			set
			{
				this.focus = value;
			}
		}

		public bool on_text_change
		{
			get
			{
				return this.textchange;
			}
			set
			{
				this.textchange = value;
			}
		}

		public string set_column
		{
			get
			{
				return this.columnname;
			}
			set
			{
				this.columnname = value;
			}
		}

		public string set_condition
		{
			get
			{
				return this.condition;
			}
			set
			{
				this.condition = value;
			}
		}

		public Control set_control
		{
			get
			{
				return this.control;
			}
			set
			{
				this.control = value;
				this.showhelp();
			}
		}

		public Control set_next_control
		{
			get
			{
				return this.ncontrol;
			}
			set
			{
				this.ncontrol = value;
			}
		}

		public string set_table
		{
			get
			{
				return this.tablename;
			}
			set
			{
				this.tablename = value;
			}
		}

		public listboxhelp()
		{
			this.InitializeComponent();
			base.Visible = false;
			base.KeyDown += new KeyEventHandler(this.listboxhelp_KeyDown);
			base.DoubleClick += new EventHandler(this.listboxhelp_Click);
		}

		private void control_Enter(object sender, EventArgs e)
		{
			base.Visible = true;
			base.Focus();
			if ((this.columnname == null ? true : this.tablename == null))
			{
				base.Items.Add("New");
			}
			else
			{
				if ((this.columnname.Length <= 1 ? false : this.tablename.Length > 1))
				{
					this.getdata();
				}
				if (this.condition != null)
				{
					if (this.condition.Length > 1)
					{
						this.getdata(1);
					}
				}
			}
		}

		private void control_TextChanged(object sender, EventArgs e)
		{
			base.Visible = true;
			base.Items.Clear();
			base.Focus();
			if ((this.columnname == null ? false : this.tablename != null))
			{
				if ((this.columnname.Length <= 1 ? false : this.tablename.Length > 1))
				{
					this.getdata();
				}
				if (this.condition != null)
				{
					if (this.condition.Length > 1)
					{
						this.getdata(1);
					}
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			if ((!disposing ? false : this.components != null))
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void getdata()
		{
			string[] strArrays = (new DataWork()).getdataarray(this.columnname, this.tablename);
			base.Items.Clear();
			base.Items.AddRange(strArrays);
			base.Items.Add("New");
		}

		private void getdata(int withcondition)
		{
			string[] strArrays = (new DataWork()).getdataarray(this.columnname, this.tablename, this.condition);
			base.Items.Clear();
			base.Items.AddRange(strArrays);
			base.Items.Add("New");
		}

		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		private void listboxhelp_Click(object sender, EventArgs e)
		{
			this.control.Text = base.SelectedItem.ToString();
			base.Visible = false;
		}

		private void listboxhelp_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.control.Text = base.SelectedItem.ToString();
				if (!(this.control.Text.ToLower() == "new"))
				{
					this.ncontrol.Focus();
				}
				base.Visible = false;
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
		}

		private void showhelp()
		{
			if (this.focus)
			{
				this.control.Enter += new EventHandler(this.control_Enter);
			}
			if (this.textchange)
			{
				this.control.TextChanged += new EventHandler(this.control_TextChanged);
			}
		}
	}
}