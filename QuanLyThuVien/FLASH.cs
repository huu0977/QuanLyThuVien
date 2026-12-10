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
    public partial class FLASH : Form
    {
        public FLASH()
        {
            InitializeComponent();
        }

        private void FLASH_Load(object sender, EventArgs e)
        {
            timer1.Interval = 5000; // Mở form trong 5 giây
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            this.Close();

        }
    }
}
