using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class DangNhap : Form
    {
        // Lưu người đăng nhập để Form1 dùng
        public static string TenDangNhap = "";
        public static string VaiTro = "";

        string chuoiKetNoi = @"Data Source=.;Initial Catalog=QuanLyThuVien;Integrated Security=True";

        public DangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text == "" || txtMatKhau.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đủ tên đăng nhập và mật khẩu!");
                return;
            }

            SqlConnection conn = new SqlConnection(chuoiKetNoi);
            string sql = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @user AND MatKhau = @pass AND TrangThai = N'Hoạt động'";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", txtTenDangNhap.Text);
            cmd.Parameters.AddWithValue("@pass", txtMatKhau.Text);

            try
            {
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    TenDangNhap = dr["TenDangNhap"].ToString();
                    VaiTro = dr["VaiTro"].ToString();
                    this.DialogResult = DialogResult.OK;   // đăng nhập thành công
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập, mật khẩu hoặc tài khoản bị khóa!");
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}