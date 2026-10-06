using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace sql_san
{
	public class reportgrid : DataGridView
	{
		private List<reportgrid.cellindex> flist = new List<reportgrid.cellindex>();

		private int currnt_index = 0;

		private IContainer components = null;

		private TextBox txt_find;

		private information_panel information_panel1;

		private PictureBox p_find;

		private PictureBox n_find;

		public reportgrid()
		{
			this.InitializeComponent();
			this.information_panel1.Height = this.txt_find.Height + this.information_panel1.head_height;
			Control.ControlCollection controls = this.information_panel1.panel_heading.Controls;
			Control[] pFind = new Control[] { this.p_find, this.n_find };
			controls.AddRange(pFind);
			this.p_find.Dock = DockStyle.Right;
			this.n_find.Dock = DockStyle.Right;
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
			DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
			this.p_find = new PictureBox();
			this.n_find = new PictureBox();
			this.information_panel1 = new information_panel();
			this.txt_find = new TextBox();
			((ISupportInitialize)this.p_find).BeginInit();
			((ISupportInitialize)this.n_find).BeginInit();
			this.information_panel1.SuspendLayout();
			((ISupportInitialize)this).BeginInit();
			base.SuspendLayout();
			this.p_find.Cursor = Cursors.Hand;
			this.p_find.Location = new Point(0, 0);
			this.p_find.Name = "p_find";
			this.p_find.Size = new System.Drawing.Size(50, 50);
			this.p_find.TabIndex = 0;
			this.p_find.TabStop = false;
			this.p_find.Click += new EventHandler(this.p_find_Click);
			this.n_find.Cursor = Cursors.Hand;
			this.n_find.Location = new Point(0, 0);
			this.n_find.Name = "n_find";
			this.n_find.Size = new System.Drawing.Size(50, 50);
			this.n_find.TabIndex = 0;
			this.n_find.TabStop = false;
			this.n_find.Click += new EventHandler(this.n_find_Click);
			this.information_panel1.AutoScroll = true;
			this.information_panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.information_panel1.Controls.Add(this.txt_find);
			this.information_panel1.Dock = DockStyle.Bottom;
			this.information_panel1.head_background = Color.Gray;
			this.information_panel1.head_font = null;
			this.information_panel1.head_forecolor = Color.White;
			this.information_panel1.head_height = 30;
			this.information_panel1.head_text = "Value Find";
			this.information_panel1.Location = new Point(0, 433);
			this.information_panel1.Name = "information_panel1";
			this.information_panel1.Size = new System.Drawing.Size(975, 20);
			this.information_panel1.TabIndex = 0;
			this.information_panel1.Visible = false;
			this.txt_find.Dock = DockStyle.Fill;
			this.txt_find.Location = new Point(0, 0);
			this.txt_find.Name = "txt_find";
			this.txt_find.Size = new System.Drawing.Size(956, 20);
			this.txt_find.TabIndex = 0;
			this.txt_find.TextChanged += new EventHandler(this.txt_find_TextChanged);
			this.txt_find.KeyDown += new KeyEventHandler(this.txt_find_KeyDown);
			base.AllowUserToAddRows = false;
			base.AllowUserToDeleteRows = false;
			base.AllowUserToOrderColumns = true;
			base.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			base.BackgroundColor = Color.White;
			base.BorderStyle = System.Windows.Forms.BorderStyle.None;
			base.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Arial", 12.25f, FontStyle.Bold);
			dataGridViewCellStyle.ForeColor = SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = DataGridViewTriState.True;
			base.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			base.ColumnHeadersHeight = 200;
			this.Dock = DockStyle.Fill;
			base.EditMode = DataGridViewEditMode.EditProgrammatically;
			base.EnableHeadersVisualStyles = false;
			base.Location = new Point(0, 38);
			base.Name = "dataGridView1";
			base.Size = new System.Drawing.Size(975, 453);
			base.TabIndex = 3;
			base.KeyDown += new KeyEventHandler(this.reportgrid_KeyDown);
			((ISupportInitialize)this.p_find).EndInit();
			((ISupportInitialize)this.n_find).EndInit();
			this.information_panel1.ResumeLayout(false);
			this.information_panel1.PerformLayout();
			((ISupportInitialize)this).EndInit();
			base.ResumeLayout(false);
		}

		private void n_find_Click(object sender, EventArgs e)
		{
			this.n_find.Enabled = false;
			if (this.currnt_index < this.flist.Count - 1)
			{
				this.currnt_index++;
				reportgrid.cellindex item = this.flist[this.currnt_index];
				base.CurrentCell = base[item.colindex, item.rowindex];
			}
			if (this.currnt_index == this.flist.Count - 1)
			{
				this.n_find.Enabled = false;
			}
		}

		protected override void OnPaint(PaintEventArgs pe)
		{
			base.OnPaint(pe);
		}

		private void p_find_Click(object sender, EventArgs e)
		{
			this.n_find.Enabled = true;
			if (this.currnt_index > 0)
			{
				this.currnt_index--;
				reportgrid.cellindex item = this.flist[this.currnt_index];
				base.CurrentCell = base[item.colindex, item.rowindex];
			}
			if (this.currnt_index == this.flist.Count - 1)
			{
				this.p_find.Enabled = false;
			}
		}

		private void reportgrid_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				e.Handled = true;
			}
			if ((!e.Control ? false : e.KeyCode == Keys.F))
			{
				base.Parent.Controls.Add(this.information_panel1);
				this.information_panel1.Dock = DockStyle.Bottom;
				this.information_panel1.Visible = true;
				this.txt_find.BringToFront();
				this.txt_find.Focus();
			}
		}

		private void txt_find_KeyDown(object sender, KeyEventArgs e)
		{
			if ((!e.Control ? false : e.KeyCode == Keys.G))
			{
				this.information_panel1.Visible = false;
				base.Focus();
			}
			if ((!e.Control ? false : e.KeyCode == Keys.Left))
			{
				this.p_find_Click(this.p_find, new EventArgs());
			}
			if ((!e.Control ? false : e.KeyCode == Keys.Right))
			{
				this.n_find_Click(this.n_find, new EventArgs());
			}
		}

		private void txt_find_TextChanged(object sender, EventArgs e)
		{
			if (this.txt_find.Text != "")
			{
				this.flist.Clear();
				base.ClearSelection();
				for (int i = 0; i < base.Rows.Count; i++)
				{
					for (int j = 0; j < base.Columns.Count; j++)
					{
						if (base[j, i].Value.ToString().ToLower().Contains(this.txt_find.Text.ToLower()))
						{
							reportgrid.cellindex _cellindex = new reportgrid.cellindex()
							{
								colindex = j,
								rowindex = i
							};
							this.flist.Add(_cellindex);
							base[j, i].Selected = true;
							this.currnt_index = this.flist.Count - 1;
							base.CurrentCell = base[j, i];
						}
					}
				}
				this.n_find.Enabled = false;
			}
		}

		private class cellindex
		{
			public int rowindex;

			public int colindex;

			public cellindex()
			{
			}
		}
	}
}