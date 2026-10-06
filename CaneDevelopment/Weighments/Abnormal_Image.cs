using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class Abnormal_Image : Form
    {
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        string AW_type = "";
        string aw_doc_no = "";
        string AwWb = "";
        string aw_reason = "";
        public Abnormal_Image(string AW_type, string aw_doc_no, string AwWb, string aw_reason)
        {
            InitializeComponent();
            this.AW_type = AW_type;
            this.aw_doc_no = aw_doc_no;
            this.AwWb = AwWb;
            this.aw_reason = aw_reason;
        }



        private void OtherTokenEnquiry_Load(object sender, EventArgs e)
        {
            san_form1.start();
            PBImg2.Image = null;
            PBImg1.Image = null;
            PBImg4.Image = null;
            PBImg3.Image = null;
            string IMAGE1 = "";
            string IMAGE2 = "";
            string IMAGE3 = "";
            string IMAGE4 = "";
            string RefNo = "";
            string Query = "Select * from ABNORMAL_WMNT where AW_type='" + AW_type + "' and aw_doc_no='" + aw_doc_no + "' and  aw_reason='" + aw_reason + "'";
            DataRow dr = VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (dr != null)
            {
                IMAGE1 = dr["AW_IMG1"].ToString();
                IMAGE2 = dr["AW_IMG2"].ToString();
                RefNo= dr["AW_REF_DOC_NO"].ToString();
            }
            if (aw_reason == "21")
            {
                Query = "Select GR_FIMG,GR_BIMG from VIB_GROSS where GR_TOKEN=" + RefNo;
                dr = VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query, Constr.constr);
                if (dr != null)
                {
                    IMAGE3 = dr["GR_FIMG"].ToString();
                    IMAGE4 = dr["GR_BIMG"].ToString();
                }
                else
                {
                    Query = "Select M_GR_FIMG,M_GR_BIMG from VIB_MILL_PUR where M_TOK_NO=" + RefNo;
                    dr = VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query, Constr.constr);
                    if (dr != null)
                    {
                        IMAGE3 = dr["M_GR_FIMG"].ToString();
                        IMAGE4 = dr["M_GR_BIMG"].ToString();
                    }
                }
            }
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (IMAGE1.Trim().Length > 5)
                {
                    PBImg1.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, IMAGE1.Trim()));
                    PBImg1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                if (IMAGE2.Trim().Length > 5)
                {
                    PBImg2.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, IMAGE2.Trim()));
                    PBImg2.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                if (IMAGE3.Trim().Length > 5)
                {
                    PBImg3.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, IMAGE3.Trim()));
                    PBImg3.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                if (IMAGE4.Trim().Length > 5)
                {
                    PBImg4.Image = Image.FromStream(cmd.CopyServerToLocal(GWControl.FTPIP, IMAGE4.Trim()));
                    PBImg4.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }

        }
        private void pictureFTare_DoubleClick(object sender, EventArgs e)
        {
            PictureBox p = (PictureBox)sender;
            if (p.Image != null)
            {
                ShowImage(p);
            }
        }
        void ShowImage(PictureBox pbP)
        {
            using (Form form = new Form())
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.Size = pbP.Image.Size;
                PictureBox pb = new PictureBox();
                pb.Dock = DockStyle.Fill;
                pb.Image = pbP.Image;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                form.Controls.Add(pb);
                form.ShowDialog();
            }
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
