using System.Drawing;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace WeightB
{
    public sealed class frmMain : Form
    {
        private readonly ToolStripStatusLabel statusLabel;

        public frmMain()
        {
            Text = "WeightB";
            IsMdiContainer = true;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem checklistItem = new ToolStripMenuItem("Check List");
            checklistItem.Click += delegate { OpenChecklist(); };
            ToolStripMenuItem paymentItem = new ToolStripMenuItem("Payment");
            paymentItem.Click += delegate { OpenPayments(); };
            menu.Items.Add(checklistItem);
            menu.Items.Add(paymentItem);

            StatusStrip status = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            status.Items.Add(statusLabel);
            statusLabel.Text = "Welcome, " + Constr.UserName;

            Controls.Add(status);
            Controls.Add(menu);
            MainMenuStrip = menu;
        }

        private void OpenChecklist()
        {
            OpenMdiChild<frmCheckList>();
        }

        private void OpenPayments()
        {
            OpenMdiChild<frmPayments>();
        }

        private void OpenMdiChild<T>() where T : Form, new()
        {
            foreach (Form child in MdiChildren)
            {
                if (child is T)
                {
                    child.WindowState = FormWindowState.Maximized;
                    child.Activate();
                    return;
                }
            }

            T form = new T();
            form.MdiParent = this;
            form.Show();
            form.WindowState = FormWindowState.Maximized;
            form.Activate();
        }
    }
}
