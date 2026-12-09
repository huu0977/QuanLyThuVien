using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class ThongKe : Form
    {

        string connectionString = @"Data Source=LAPTOP-NI0S7IB6\SQL2017EXPRESS;Initial Catalog=QuanLyThuVien;Integrated Security=True";

        public ThongKe()
        {
            InitializeComponent();
        }

        private void ThongKe_Load(object sender, EventArgs e)
        {

            LoadSoLieuTongQuan();
        }
        private void LoadSoLieuTongQuan()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Sách còn lại trong kho
                    SqlCommand cmdConLai = new SqlCommand("SELECT ISNULL(SUM(SoLuongConLai), 0) FROM Sach", conn);
                    lblSachConLai.Text = cmdConLai.ExecuteScalar().ToString() + " cuốn";

                    // Sách đang mượn (chưa có ngày trả thực tế)
                    SqlCommand cmdDangMuon = new SqlCommand("SELECT ISNULL(SUM(SoLuong), 0) FROM ChiTietPhieuMuon WHERE NgayTraThucTe IS NULL", conn);
                    lblSachDangMuon.Text = cmdDangMuon.ExecuteScalar().ToString() + " cuốn";

                    // Sách quá hạn (chưa trả và ngày hạn trả nhỏ hơn ngày hiện tại)
                    string sqlQuaHan = @"SELECT ISNULL(SUM(ct.SoLuong), 0) 
                                         FROM ChiTietPhieuMuon ct 
                                         JOIN PhieuMuon pm ON ct.MaPhieuMuon = pm.MaPhieuMuon 
                                         WHERE ct.NgayTraThucTe IS NULL AND pm.HanTra < CAST(GETDATE() AS DATE)";
                    SqlCommand cmdQuaHan = new SqlCommand(sqlQuaHan, conn);
                    lblSachQuaHan.Text = cmdQuaHan.ExecuteScalar().ToString() + " cuốn";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải số liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
