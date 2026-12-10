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
            FLASH flash = new FLASH();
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        QLMS qlms = null;
        private void mnuMuon_Click(object sender, EventArgs e)
        {
            if (qlms == null || qlms.IsDisposed)
            {
                qlms = new QLMS();
                qlms.MdiParent = this;
                qlms.Show();
            }
        }
        QLSACH qlsach = null;
        private void mnuSach_Click(object sender, EventArgs e)
        {
            if (qlsach == null || qlsach.IsDisposed)
            {
                qlsach = new QLSACH();
                qlsach.MdiParent = this;
                qlsach.Show();
            }
        }
        QLTS qlts = null;
        private void mnuTra_Click(object sender, EventArgs e)
        {
            if (qlts == null || qlts.IsDisposed)
            {
                qlts = new QLTS();
                qlts.MdiParent = this;
                qlts.Show();
            }
        }
    }
}
