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
            CapNhatMenu(false);
            MoFormDangNhap();
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            MoFormDangNhap();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có muốn đăng xuất không?", "Đăng xuất",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                foreach (Form f in this.MdiChildren)   // đóng các form con đang mở
                {
                    f.Close();
                }
                aboutBox = null;
                thongke = null;

                DangNhap.TenDangNhap = "";
                DangNhap.VaiTro = "";
                CapNhatMenu(false);
                MoFormDangNhap();
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có muốn thoát không?", "Thoát",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void MoFormDangNhap()
        {
            DangNhap f = new DangNhap();
            if (f.ShowDialog() == DialogResult.OK)
            {
                CapNhatMenu(true);
            }
        }

        private void CapNhatMenu(bool daDangNhap)
        {
            mnuDangNhap.Enabled = !daDangNhap;
            mnuDangXuat.Enabled = daDangNhap;
            quảnLýToolStripMenuItem.Enabled = daDangNhap;
            báoCáoThốngKêToolStripMenuItem.Enabled = daDangNhap;

            if (daDangNhap)
                this.Text = "Quản lý thư viện - " + DangNhap.TenDangNhap + " (" + DangNhap.VaiTro + ")";
            else
                this.Text = "Quản lý thư viện";
        }
    }
}
