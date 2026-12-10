using QuanLyThuVien.QuanLyThuVien;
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
    public partial class QLMS : Form
    {
        MyDataTable dataTable = new MyDataTable();
        DataTable dtChiTietTam = new DataTable();
        public QLMS()
        {
            InitializeComponent();
            dataTable.OpenConnection();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void QLMS_Load(object sender, EventArgs e)
        {
            LoadDocGia();
            LoadSach();
            LayDuLieu();

           

        }

        private void LayDuLieu()
        {
            string sql = @"
            SELECT
                PM.MaPhieuMuon,
                PM.MaDocGia,
                DG.HoTen AS HoTen,
                PM.NgayMuon,
                PM.HanTra,
                PM.GhiChu,
                CT.MaSach,
                S.TenSach,
                CT.SoLuong AS SoLuong,
                S.SoLuongConLai
            FROM PhieuMuon PM
            LEFT JOIN DocGia DG
                ON PM.MaDocGia = DG.MaDocGia
            LEFT JOIN ChiTietPhieuMuon CT
                ON PM.MaPhieuMuon = CT.MaPhieuMuon
            LEFT JOIN Sach S
                ON CT.MaSach = S.MaSach";

            SqlCommand cmd = new SqlCommand(sql);

            dataTable.Fill(cmd);
            BindingSource binding = new BindingSource();

            binding.DataSource = dataTable;

            dgvChiTiet.DataSource = binding;

            cboDocGiaQLMS.DataBindings.Clear();
            dtpNgayMuonQLMS.DataBindings.Clear();
            dtpHanTraQLMS.DataBindings.Clear();
            txtGhiChuQLMS.DataBindings.Clear();
            cboSachQLMS.DataBindings.Clear();
            txtSLMuon.DataBindings.Clear();
            txtTonKho.DataBindings.Clear();


            cboDocGiaQLMS.DataBindings.Add("SelectedValue", binding, "MaDocGia");
            dtpNgayMuonQLMS.DataBindings.Add("Text", binding, "NgayMuon");
            dtpHanTraQLMS.DataBindings.Add("Text", binding, "HanTra");
            txtGhiChuQLMS.DataBindings.Add("Text", binding, "GhiChu");
            cboSachQLMS.DataBindings.Add("Text", binding, "TenSach");
            txtSLMuon.DataBindings.Add("Text", binding, "SoLuong");
            txtTonKho.DataBindings.Add("Text", binding, "SoLuongConLai");
            

        }

        private void LoadSach()
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT MaSach, TenSach FROM Sach");

            DataTable dt = new DataTable();

            // Nếu bạn sử dụng MyDataTable.Fill()
            MyDataTable temp = new MyDataTable();
            temp.Fill(cmd);
            

            cboSachQLMS.DataSource = temp;
            cboSachQLMS.DisplayMember = "TenSach";
            cboSachQLMS.ValueMember = "MaSach";
        }
        private void LoadDocGia()
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT MaDocGia, HoTen FROM DocGia");

            MyDataTable temp = new MyDataTable();
            temp.Fill(cmd);

            cboDocGiaQLMS.DataSource = temp;
            cboDocGiaQLMS.DisplayMember = "HoTen";
            cboDocGiaQLMS.ValueMember = "MaDocGia";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnTaoMoiQLMS_Click(object sender, EventArgs e)
        {

            cboDocGiaQLMS.Enabled = true;
            dtpHanTraQLMS.Enabled = true;
            dtpNgayMuonQLMS.Enabled = true;
            txtGhiChuQLMS.Enabled = true;

            cboSachQLMS.Enabled = true;
            txtSLMuon.Enabled = true;
            txtTonKho.Enabled = true;

            btnThemQLMS.Enabled = true;
            btnHuyQLMS.Enabled = true;

            btnTaoMoiQLMS.Enabled = true;
            btnLuuQLMS.Enabled = true;
            btnThoatQLMS.Enabled = true;
            dtChiTietTam = new DataTable();

            dtChiTietTam.Columns.Add("MaDocGia");
            dtChiTietTam.Columns.Add("HoTen");
            dtChiTietTam.Columns.Add("MaSach");
            dtChiTietTam.Columns.Add("TenSach");
            dtChiTietTam.Columns.Add("SoLuong", typeof(int));
            dtChiTietTam.Columns.Add("SoLuongConLai", typeof(int));

            dgvChiTiet.DataSource = dtChiTietTam;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnHuyQLMS_Click(object sender, EventArgs e)
        {
            QLMS_Load(sender, e);
        }

        private void btnThemQLMS_Click(object sender, EventArgs e)
        {
            if (cboDocGiaQLMS.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả!");
                return;
            }

            // Kiểm tra danh sách sách
            if (dtChiTietTam.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một sách!");
                return;
            }

            // Kiểm tra ngày mượn và hạn trả
            if (dtpHanTraQLMS.Value.Date < dtpNgayMuonQLMS.Value.Date)
            {
                MessageBox.Show("Hạn trả không được trước ngày mượn!");
                return;
            }

            string connectionString =
                @"Data Source=.\SQL2017EXPRESS;Initial Catalog=QuanLyThuVien;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Thêm phiếu mượn
                    string sqlPhieuMuon = @"
                INSERT INTO PhieuMuon
                (MaDocGia, NgayMuon, HanTra, GhiChu)
                OUTPUT INSERTED.MaPhieuMuon
                VALUES
                (@MaDocGia, @NgayMuon, @HanTra, @GhiChu)";

                    int maPhieuMuon;

                    using (SqlCommand cmd = new SqlCommand(
                        sqlPhieuMuon, conn, transaction))
                    {
                        cmd.Parameters.Add("@MaDocGia", SqlDbType.Int).Value =
                            Convert.ToInt32(cboDocGiaQLMS.SelectedValue);

                        cmd.Parameters.Add("@NgayMuon", SqlDbType.DateTime).Value =
                            dtpNgayMuonQLMS.Value;

                        cmd.Parameters.Add("@HanTra", SqlDbType.DateTime).Value =
                            dtpHanTraQLMS.Value;

                        cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(txtGhiChuQLMS.Text)
                            ? (object)DBNull.Value
                            : txtGhiChuQLMS.Text.Trim();

                        maPhieuMuon = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 2. Thêm các sách vào ChiTietPhieuMuon
                    foreach (DataRow row in dtChiTietTam.Rows)
                    {
                        string sqlChiTiet = @"
                    INSERT INTO ChiTietPhieuMuon
                    (MaPhieuMuon, MaSach, SoLuong)
                    VALUES
                    (@MaPhieuMuon, @MaSach, @SoLuong)";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlChiTiet, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaPhieuMuon", SqlDbType.Int).Value =
                                maPhieuMuon;

                            cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value =
                                Convert.ToInt32(row["MaSach"]);

                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value =
                                Convert.ToInt32(row["SoLuong"]);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    // 3. Hoàn tất giao dịch
                    transaction.Commit();

                    MessageBox.Show("Lưu phiếu mượn thành công!");

                    // 4. Tải lại dữ liệu
                    dtChiTietTam.Clear();
                    LayDuLieu();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show(
                        "Lỗi khi lưu phiếu mượn: " + ex.Message
                    );
                }
            }
        }
    }
}
