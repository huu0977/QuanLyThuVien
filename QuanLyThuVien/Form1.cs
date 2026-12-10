using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            Flash flash = new Flash();
            flash.ShowDialog();
            InitializeComponent();
        }

        AboutBox aboutBox = null;
        private void mnuThongTin_Click(object sender, EventArgs e)
        {
            if (aboutBox == null || aboutBox.IsDisposed)
            {
                aboutBox = new AboutBox();
                aboutBox.MdiParent = this;
                aboutBox.Show();    
            }
        }

        ThongKe thongke = null;
        private void báoCáoThốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (thongke == null || thongke.IsDisposed)
            {
                thongke = new ThongKe();
                thongke.MdiParent = this;
                thongke.Show();
            }
           
        }
    }
}
