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
    public partial class QLTS : Form
    {
        private string str = @"Data Source=.;
                      Initial Catalog=QuanLyThuVien;
                      Integrated Security=True;
                      TrustServerCertificate=True";
        public QLTS()
        {
            InitializeComponent();

            cboTimKiem.TextUpdate += cboTimKiem_TextUpdate;
            cboTinhTrang.SelectedIndexChanged += cboTinhTrang_SelectedIndexChanged;

            // Liên kết sự kiện DataGridView
            dgvChiTiet.CellClick += dgvChiTiet_CellClick;

            // Liên kết sự kiện thay đổi ngày trả
            dtpNgayTra.ValueChanged += dtpNgayTra_ValueChanged;

            btnXacNhan.Click += btnXacNhan_Click;



        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void QLTS_Load(object sender, EventArgs e)
        {
            LoadDocGia();

            LoadDuLieuTraSach();

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoadDuLieuTraSach(string tuKhoa = "")
        {
            using (SqlConnection conn = new SqlConnection(str))
            {
                try
                {
                    conn.Open();

                    string sql = @"
                SELECT
                    CT.MaCTPM,
                    PM.MaPhieuMuon,
                    CT.MaSach,
                    DG.HoTen,
                    S.TenSach,
                    CT.SoLuong,
                    CASE
                    WHEN CT.NgayTraThucTe IS NOT NULL THEN N'Đã trả'
                    WHEN CT.NgayTraThucTe IS NULL
                    AND PM.HanTra < CAST(GETDATE() AS DATE) THEN N'Quá hạn'
                    ELSE N'Chưa trả'
                    END AS TinhTrang,
                    
                    PM.NgayMuon,
                    PM.HanTra,
                    CT.NgayTraThucTe,
                    CT.TienPhat
                FROM PhieuMuon PM
                INNER JOIN DocGia DG
                    ON PM.MaDocGia = DG.MaDocGia
                INNER JOIN ChiTietPhieuMuon CT
                    ON PM.MaPhieuMuon = CT.MaPhieuMuon
                INNER JOIN Sach S
                    ON CT.MaSach = S.MaSach
                WHERE DG.HoTen LIKE @TuKhoa
                ORDER BY PM.MaPhieuMuon DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@TuKhoa", "%" + tuKhoa.Trim() + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvChiTiet.DataSource = null;
                    dgvChiTiet.Columns.Clear();
                    dgvChiTiet.AutoGenerateColumns = true;
                    dgvChiTiet.DataSource = dt;

                    // Ẩn các mã nội bộ
                    dgvChiTiet.Columns["MaCTPM"].Visible = false;
                    dgvChiTiet.Columns["MaPhieuMuon"].Visible = false;
                    dgvChiTiet.Columns["MaSach"].Visible = false;
                    dgvChiTiet.Columns["NgayTraThucTe"].Visible = false;
                    dgvChiTiet.Columns["TienPhat"].Visible = false;

                    // Đặt tên cột
                    dgvChiTiet.Columns["HoTen"].HeaderText = "Tên Độc Giả";
                    dgvChiTiet.Columns["TenSach"].HeaderText = "Sách";
                    dgvChiTiet.Columns["SoLuong"].HeaderText = "SL Mượn";
                    dgvChiTiet.Columns["TinhTrang"].HeaderText = "Tình Trạng";
                    dgvChiTiet.Columns["NgayMuon"].HeaderText = "Ngày Mượn";
                    dgvChiTiet.Columns["HanTra"].HeaderText = "Hạn Trả";

                    // Cấu hình DataGridView
                    dgvChiTiet.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;

                    dgvChiTiet.MultiSelect = false;
                    dgvChiTiet.ReadOnly = true;
                    dgvChiTiet.AllowUserToAddRows = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu trả sách: " + ex.Message);
                }
            }
        }

        DataTable dtDocGia = new DataTable();

        private void LoadDocGia()
        {
            using (SqlConnection conn = new SqlConnection(str))
            {
                string sql = "SELECT DISTINCT HoTen FROM DocGia";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                dtDocGia.Clear();
                da.Fill(dtDocGia);

                cboTimKiem.DataSource = dtDocGia;
                cboTimKiem.DisplayMember = "HoTen";

                cboTimKiem.DropDownStyle = ComboBoxStyle.DropDown;
            }
        }

        private void cboTimKiem_TextUpdate(object sender, EventArgs e)
        {
            string tuKhoa = cboTimKiem.Text;

            DataView dv = dtDocGia.DefaultView;

            string tuKhoaLoc = tuKhoa.Replace("'", "''")
                                     .Replace("[", "[[]")
                                     .Replace("%", "[%]")
                                     .Replace("*", "[*]");

            dv.RowFilter = "HoTen LIKE '%" + tuKhoaLoc + "%'";

            cboTimKiem.DataSource = dv;
            cboTimKiem.DisplayMember = "HoTen";

            cboTimKiem.DroppedDown = true;
            cboTimKiem.Text = tuKhoa;
            cboTimKiem.SelectionStart = tuKhoa.Length;
            cboTimKiem.SelectionLength = 0;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDuLieuTraSach(cboTimKiem.Text);
        }

        private void cboTinhTrang_SelectedIndexChanged(object sender, EventArgs e)
        {
            TinhTienPhat();

        }

        private void TinhSoNgayTra()
        {
            if (dgvChiTiet.CurrentRow == null)
                return;

            DateTime hanTra = Convert.ToDateTime(
                dgvChiTiet.CurrentRow.Cells["HanTra"].Value
            ).Date;

            DateTime ngayTra = dtpNgayTra.Value.Date;

            int soNgay = (ngayTra - hanTra).Days;

            if (soNgay < 0)
                txtNgayTre.Text = "Trả sớm " + Math.Abs(soNgay) + " ngày";
            else if (soNgay > 0)
                txtNgayTre.Text = "Trả trễ " + soNgay + " ngày";
            else
                txtNgayTre.Text = "Đúng hạn";

            // Tính lại phần trăm tiền phạt
            TinhTienPhat();
        }
        private void dgvChiTiet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dgvChiTiet.Rows[e.RowIndex];

                // Lấy hạn trả của dòng được chọn
                if (row.Cells["HanTra"].Value == DBNull.Value)
                    return;

                DateTime hanTra = Convert.ToDateTime(
                    row.Cells["HanTra"].Value
                ).Date;

                // Đổ hạn trả vào ngày trả thực tế
                dtpNgayTra.Value = DateTime.Today;
                // Tính số ngày sớm hoặc trễ
                TinhSoNgayTra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chọn dòng: " + ex.Message);
            }
        }
        private void dtpNgayTra_ValueChanged(object sender, EventArgs e)
        {
            TinhSoNgayTra();
        }

        private void TinhTienPhat()
        {
            int phanTramTinhTrang = 0;
            int phanTramTre = 0;

            // Phần trăm theo tình trạng sách
            if (cboTinhTrang.Text == "Bình Thường")
                phanTramTinhTrang = 0;
            else if (cboTinhTrang.Text == "Hư Hỏng")
                phanTramTinhTrang = 50;
            else if (cboTinhTrang.Text == "Mất")
                phanTramTinhTrang = 80;

            // Lấy số ngày trễ từ txtNgayTre
            string ngayTre = txtNgayTre.Text;

            if (ngayTre.Contains("Trả trễ"))
            {
                string soNgay = ngayTre.Replace("Trả trễ ", "")
                                       .Replace(" ngày", "");

                int ngay = Convert.ToInt32(soNgay);
                phanTramTre = ngay;
            }

            // Hiển thị theo dạng 50% + 3%
            txtTienPhat.Text = phanTramTinhTrang + "% + " + phanTramTre + "%";
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần trả!");
                return;
            }

            if (cboTinhTrang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn tình trạng sách!");
                return;
            }

            try
            {
                DataGridViewRow row = dgvChiTiet.CurrentRow;

                // Lấy thông tin dòng được chọn
                int maCTPM = Convert.ToInt32(row.Cells["MaCTPM"].Value);
                int maPhieuMuon = Convert.ToInt32(row.Cells["MaPhieuMuon"].Value);
                int maSach = Convert.ToInt32(row.Cells["MaSach"].Value);
                int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);

                DateTime hanTra = Convert.ToDateTime(
                    row.Cells["HanTra"].Value).Date;

                DateTime ngayTra = dtpNgayTra.Value.Date;

                // Tính số ngày trễ
                int soNgayTre = Math.Max(0, (ngayTra - hanTra).Days);

                // Tính phần trăm theo tình trạng sách
                int phanTramTinhTrang = 0;

                if (cboTinhTrang.Text == "Bình Thường")
                    phanTramTinhTrang = 0;
                else if (cboTinhTrang.Text == "Hư Hỏng")
                    phanTramTinhTrang = 50;
                else if (cboTinhTrang.Text == "Mất")
                    phanTramTinhTrang = 80;

                // Mỗi ngày trễ tăng 1%
                int tongPhanTram = phanTramTinhTrang + soNgayTre;

                using (SqlConnection conn = new SqlConnection(str))
                {
                    conn.Open();

                    SqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        // 1. Cập nhật thông tin trả sách
                        string sqlChiTiet = @"
                    UPDATE ChiTietPhieuMuon
                    SET NgayTraThucTe = @NgayTra,
                        TinhTrangTra = @TinhTrang,
                        TienPhat = @TienPhat
                    WHERE MaCTPM = @MaCTPM
                    AND NgayTraThucTe IS NULL";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlChiTiet, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@NgayTra", ngayTra);
                            cmd.Parameters.AddWithValue("@TinhTrang", cboTinhTrang.Text);
                            cmd.Parameters.AddWithValue("@TienPhat", tongPhanTram);
                            cmd.Parameters.AddWithValue("@MaCTPM", maCTPM);

                            int ketQua = cmd.ExecuteNonQuery();

                            if (ketQua == 0)
                                throw new Exception("Sách này đã được trả trước đó!");
                        }

                        // 2. Cộng lại số lượng sách trong kho
                        string sqlSach = @"
                    UPDATE Sach
                    SET SoLuongConLai = SoLuongConLai + @SoLuong
                    WHERE MaSach = @MaSach";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlSach, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmd.Parameters.AddWithValue("@MaSach", maSach);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Nếu tất cả sách trong phiếu đã trả
                        // thì cập nhật trạng thái phiếu thành Đã trả
                        string sqlPhieu = @"
                    UPDATE PhieuMuon
                    SET TrangThai = N'Đã trả'
                    WHERE MaPhieuMuon = @MaPhieuMuon
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM ChiTietPhieuMuon
                        WHERE MaPhieuMuon = @MaPhieuMuon
                        AND NgayTraThucTe IS NULL
                    )";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlPhieu, conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@MaPhieuMuon", maPhieuMuon);

                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();

                        MessageBox.Show(
                            "Xác nhận trả sách thành công!\n" +
                            "Tình trạng: " + cboTinhTrang.Text + "\n" +
                            "Tiền phạt: " + phanTramTinhTrang +
                            "% + " + soNgayTre + "%"
                        );

                        DataGridViewRow dongChon = dgvChiTiet.CurrentRow;

                        if (dongChon != null)
                        {
                            dongChon.Cells["TinhTrang"].Value = "Đã trả";
                            dongChon.Cells["NgayTraThucTe"].Value = ngayTra;
                            dongChon.Cells["TienPhat"].Value = tongPhanTram;
                        }
                        // Xóa thông tin đang chọn
                        txtNgayTre.Clear();
                        txtTienPhat.Clear();
                        cboTinhTrang.SelectedIndex = -1;
                        dtpNgayTra.Value = DateTime.Today;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xác nhận trả sách: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                return;
            }

            if (cboTT.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn trạng thái!");
                return;
            }

            int maCTPM = Convert.ToInt32(
                dgvChiTiet.CurrentRow.Cells["MaCTPM"].Value
            );

            string trangThaiMoi = cboTT.Text;

            DateTime hanTra = Convert.ToDateTime(
                dgvChiTiet.CurrentRow.Cells["HanTra"].Value
            ).Date;

            // Kiểm tra trạng thái quá hạn
            if (trangThaiMoi == "Quá hạn" && hanTra >= DateTime.Today)
            {
                MessageBox.Show("Sách chưa đến hạn trả, không thể chọn Quá hạn!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(str))
                {
                    conn.Open();

                    string sql = "";

                    if (trangThaiMoi == "Đã trả")
                    {
                        sql = @"UPDATE ChiTietPhieuMuon
                        SET NgayTraThucTe = @NgayTra
                        WHERE MaCTPM = @MaCTPM";
                    }
                    else
                    {
                        sql = @"UPDATE ChiTietPhieuMuon
                        SET NgayTraThucTe = NULL
                        WHERE MaCTPM = @MaCTPM";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaCTPM", maCTPM);

                        if (trangThaiMoi == "Đã trả")
                        {
                            cmd.Parameters.AddWithValue(
                                "@NgayTra", DateTime.Today
                            );
                        }

                        cmd.ExecuteNonQuery();
                    }
                }

                // Cập nhật trực tiếp DataGridView
                dgvChiTiet.CurrentRow.Cells["TinhTrang"].Value = trangThaiMoi;

                if (trangThaiMoi == "Đã trả")
                {
                    dgvChiTiet.CurrentRow.Cells["NgayTraThucTe"].Value =
                        DateTime.Today;
                }
                else
                {
                    dgvChiTiet.CurrentRow.Cells["NgayTraThucTe"].Value =
                        DBNull.Value;
                }

                MessageBox.Show("Sửa trạng thái thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
