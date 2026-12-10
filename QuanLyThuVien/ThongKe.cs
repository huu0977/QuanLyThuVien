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
            if (con.State == ConnectionState.Closed)
            {
                con.ConnectionString = @"Data Source=LAPTOP-NI0S7IB6\SQL2017EXPRESS;Initial Catalog=QuanLyThuVien;Integrated Security=True";
                con.Open();
            }
            LoadTongQuan();
            LoadDataGrid();
        }
        private void LoadTongQuan()
        {
            try
            {

                // Sách còn lại
                SqlCommand cmdConLai = new SqlCommand("SELECT ISNULL(SUM(SoLuongConLai), 0) FROM Sach", con);
                lblSachConLai.Text = cmdConLai.ExecuteScalar().ToString();

                // Sách đang mượn
                SqlCommand cmdDangMuon = new SqlCommand("SELECT ISNULL(SUM(SoLuong), 0) FROM ChiTietPhieuMuon WHERE NgayTraThucTe IS NULL", con);
                lblSachDangMuon.Text = cmdDangMuon.ExecuteScalar().ToString();

                // Sách quá hạn
                string sqlQuaHan = @"SELECT ISNULL(SUM(ct.SoLuong), 0) 
                                     FROM ChiTietPhieuMuon ct 
                                     JOIN PhieuMuon pm ON ct.MaPhieuMuon = pm.MaPhieuMuon 
                                     WHERE ct.NgayTraThucTe IS NULL AND pm.HanTra < CAST(GETDATE() AS DATE)";
                SqlCommand cmdQuaHan = new SqlCommand(sqlQuaHan, con);
                lblSachQuaHan.Text = cmdQuaHan.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message);
            }
        }

        // 2. Đổ dữ liệu chi tiết xuống DataGridView
        private void LoadDataGrid()
        {
            try
            {

                //lấy danh sách sách còn lại trong kho
                string query = @"SELECT MaSach, TenSach, TheLoai, SoLuong, SoLuongConLai FROM Sach";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView.DataSource = dt;
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView.ReadOnly = true;
                dataGridView.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải bảng: " + ex.Message);
            }

        }


    }
}
