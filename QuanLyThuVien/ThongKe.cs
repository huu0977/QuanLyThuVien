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
        SqlConnection con = new SqlConnection();
       
        public ThongKe()
        {
            InitializeComponent();
        }

        private void ThongKe_Load(object sender, EventArgs e)
        {

            // Mở kết nối đến database QuanLyThuVien
            if (con.State == ConnectionState.Closed)
            {
                con.ConnectionString = @"Data Source=.\SQL2017EXPRESS;Initial Catalog=QuanLyThuVien;Integrated Security=True";
                con.Open();
            }

            // 1. Tính tổng số sách còn lại và hiển thị lên lblSachConLai
            string sachConLaiSql = "SELECT ISNULL(SUM(SoLuongConLai), 0) FROM Sach";
            SqlCommand cmdConLai = new SqlCommand(sachConLaiSql, con);
            lblSachConLai.Text = cmdConLai.ExecuteScalar().ToString() + " cuốn";

            // 2. Tính tổng số sách đang mượn và hiển thị lên lblSachDangMuon
            string sachDangMuonSql = "SELECT ISNULL(SUM(SoLuong), 0) FROM ChiTietPhieuMuon WHERE NgayTraThucTe IS NULL";
            SqlCommand cmdDangMuon = new SqlCommand(sachDangMuonSql, con);
            lblSachDangMuon.Text = cmdDangMuon.ExecuteScalar().ToString() + " cuốn";

            // 3. Tính tổng số sách quá hạn và hiển thị lên lblSachQuaHan
            string sachQuaHanSql = @"SELECT ISNULL(SUM(ct.SoLuong), 0) 
                                     FROM ChiTietPhieuMuon ct 
                                     JOIN PhieuMuon pm ON ct.MaPhieuMuon = pm.MaPhieuMuon 
                                     WHERE ct.NgayTraThucTe IS NULL AND pm.HanTra < CAST(GETDATE() AS DATE)";
            SqlCommand cmdQuaHan = new SqlCommand(sachQuaHanSql, con);
            lblSachQuaHan.Text = cmdQuaHan.ExecuteScalar().ToString() + " cuốn";

            // 4. Hiển thị dữ liệu của bảng Sach lên DataGridView dataGridView
            string sachSql = "SELECT MaSach, TenSach, TheLoai, SoLuong, SoLuongConLai FROM Sach";
            SqlDataAdapter sachAdapter = new SqlDataAdapter(sachSql, con);
            DataTable tableSach = new DataTable();
            sachAdapter.Fill(tableSach);

            dataGridView.AutoGenerateColumns = false;
            dataGridView.DataSource = tableSach;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
