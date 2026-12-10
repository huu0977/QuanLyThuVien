
using QuanLyThuVien.QuanLyThuVien;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class QLMS : Form
    {

        MyDataTable dataTable = new MyDataTable();

        private int? maPhieuMuonHienTai = null;
        private int? maDocGiaHienTai = null;
        private int? maCTPMHienTai = null;
        public QLMS()
        {
            InitializeComponent();
            dataTable.OpenConnection();
            cboSach.Leave += txtSach_Leave; 
            cboTen.TextUpdate += cboTen_TextUpdate;
            cboSach.TextUpdate += cboSach_TextUpdate;

        }

        private string str = @"Data Source=.;
                               Initial Catalog=QuanLyThuVien;
                               Integrated Security=True;
                               TrustServerCertificate=True";

        private void QLMS_Load(object sender, EventArgs e)
        {
            LayDuLieu();
            KhoaNhapLieu();

            LoadDocGia();
            LoadSach();

            dgvChiTiet.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.AllowUserToAddRows = false;
        }

        private void KhoaNhapLieu()
        {
            cboTen.Enabled = false;
            cboSach.Enabled = false;
            txtSLMuon.Enabled = false;
            txtTonKho.Enabled = false;
            dtpNgayMuonQLMS.Enabled = false;
            dtpHanTraQLMS.Enabled = false;
            txtGhiChuQLMS.Enabled = false;
        }

        private void MoKhoaNhapLieu()
        {
            cboTen.Enabled = true;
            cboSach.Enabled = true;
            txtSLMuon.Enabled = true;
            dtpNgayMuonQLMS.Enabled = true;
            dtpHanTraQLMS.Enabled = true;
            txtGhiChuQLMS.Enabled = true;

            txtTonKho.Enabled = false;
        }

        private void LamMoiNhapLieu()
        {
            cboTen.Text = "";
            cboSach.Text = "";

            cboTen.SelectedIndex = -1;
            cboSach.SelectedIndex = -1;
            txtSLMuon.Clear();
            txtTonKho.Clear();
            txtGhiChuQLMS.Clear();

            dtpNgayMuonQLMS.Value = DateTime.Today;
            dtpHanTraQLMS.Value = DateTime.Today.AddDays(14);
        }

        private void LayDuLieu()
        {
            using (SqlConnection conn = new SqlConnection(str))
            {
                string sql = @"
                    SELECT
                        CT.MaCTPM,
                        PM.MaPhieuMuon,
                        CT.MaSach,
                        DG.HoTen,
                        S.TenSach,
                        CT.SoLuong,
                        PM.NgayMuon,
                        PM.HanTra,
                        PM.GhiChu,
                        S.SoLuongConLai AS TonKho
                    FROM PhieuMuon PM
                    INNER JOIN DocGia DG
                        ON PM.MaDocGia = DG.MaDocGia
                    INNER JOIN ChiTietPhieuMuon CT
                        ON PM.MaPhieuMuon = CT.MaPhieuMuon
                    INNER JOIN Sach S
                        ON CT.MaSach = S.MaSach
                    ORDER BY PM.MaPhieuMuon DESC, CT.MaCTPM DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvChiTiet.DataSource = null;
                dgvChiTiet.Columns.Clear();
                dgvChiTiet.AutoGenerateColumns = true;
                dgvChiTiet.DataSource = dt;

                // Ẩn các mã dùng nội bộ
                dgvChiTiet.Columns["MaCTPM"].Visible = false;
                dgvChiTiet.Columns["MaPhieuMuon"].Visible = false;
                dgvChiTiet.Columns["MaSach"].Visible = false;

                // Đặt tên cột hiển thị
                dgvChiTiet.Columns["HoTen"].HeaderText = "Tên Độc Giả";
                dgvChiTiet.Columns["TenSach"].HeaderText = "Sách";
                dgvChiTiet.Columns["SoLuong"].HeaderText = "SL Mượn";
                dgvChiTiet.Columns["NgayMuon"].HeaderText = "Ngày Mượn";
                dgvChiTiet.Columns["HanTra"].HeaderText = "Hạn Trả";
                dgvChiTiet.Columns["GhiChu"].HeaderText = "Ghi chú";
                dgvChiTiet.Columns["TonKho"].HeaderText = "Tồn kho";
            }

        }

        private int TimMaDocGia(string hoTen, SqlConnection conn,
                                SqlTransaction tran)
        {
            string sql = @"
                SELECT COUNT(*) FROM DocGia
                WHERE HoTen = @HoTen";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100)
                    .Value = hoTen;

                int soLuong = Convert.ToInt32(cmd.ExecuteScalar());

                if (soLuong == 0)
                    throw new Exception("Không tìm thấy độc giả!");

                if (soLuong > 1)
                    throw new Exception(
                        "Có nhiều độc giả trùng tên. Vui lòng kiểm tra lại!");

            }

            sql = "SELECT MaDocGia FROM DocGia WHERE HoTen = @HoTen";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100)
                    .Value = hoTen;

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int TimMaSach(string tenSach, SqlConnection conn,
                              SqlTransaction tran)
        {
            string sql = @"
                SELECT COUNT(*) FROM Sach
                WHERE TenSach = @TenSach";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@TenSach", SqlDbType.NVarChar, 200)
                    .Value = tenSach;

                int soLuong = Convert.ToInt32(cmd.ExecuteScalar());

                if (soLuong == 0)
                    throw new Exception("Không tìm thấy sách!");

                if (soLuong > 1)
                    throw new Exception(
                        "Có nhiều sách trùng tên. Vui lòng kiểm tra lại!");
            }

            sql = "SELECT MaSach FROM Sach WHERE TenSach = @TenSach";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@TenSach", SqlDbType.NVarChar, 200)
                    .Value = tenSach;

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void txtSach_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboSach.Text))
            {
                txtTonKho.Clear();
                return;
            }

            using (SqlConnection conn = new SqlConnection(str))
            {
                try
                {
                    conn.Open();

                    string sql = @"
                        SELECT COUNT(*) FROM Sach
                        WHERE TenSach = @TenSach";

                    int dem;

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TenSach",
                            SqlDbType.NVarChar, 200).Value =
                            cboSach.Text.Trim();

                        dem = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    if (dem == 0)
                    {
                        txtTonKho.Clear();
                        MessageBox.Show("Không tìm thấy sách!");
                        return;
                    }

                    if (dem > 1)
                    {
                        txtTonKho.Clear();
                        MessageBox.Show("Tên sách bị trùng!");
                        return;
                    }

                    sql = @"
                        SELECT SoLuongConLai FROM Sach
                        WHERE TenSach = @TenSach";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TenSach",
                            SqlDbType.NVarChar, 200).Value =
                            cboSach.Text.Trim();

                        txtTonKho.Text =
                            cmd.ExecuteScalar().ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        DataTable dtDocGia = new DataTable();
        private void LoadDocGia()
        {
            using (SqlConnection conn = new SqlConnection(str))
            {
                string sql = "SELECT MaDocGia, HoTen FROM DocGia";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dtDocGia);

                cboTen.DataSource = dtDocGia;
                cboTen.DisplayMember = "HoTen";
                cboTen.ValueMember = "MaDocGia";

                cboTen.DropDownStyle = ComboBoxStyle.DropDown;
            }
        }

        private void cboTen_TextUpdate(object sender, EventArgs e)
        {
            string tuKhoa = cboTen.Text;

            DataView dv = dtDocGia.DefaultView;

            string tuKhoaLoc = tuKhoa.Replace("'", "''")
                                     .Replace("[", "[[]")
                                     .Replace("%", "[%]")
                                     .Replace("*", "[*]");

            dv.RowFilter = "HoTen LIKE '%" + tuKhoaLoc + "%'";

            cboTen.DataSource = dv;
            cboTen.DisplayMember = "HoTen";
            cboTen.ValueMember = "MaDocGia";

            cboTen.DroppedDown = true;
            cboTen.Text = tuKhoa;
            cboTen.SelectionStart = tuKhoa.Length;
            cboTen.SelectionLength = 0;
        }

        DataTable dtSach = new DataTable();

        private void LoadSach()
        {
            using (SqlConnection conn = new SqlConnection(str))
            {
                string sql = "SELECT MaSach, TenSach FROM Sach";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dtSach);

                cboSach.DataSource = dtSach;
                cboSach.DisplayMember = "TenSach";
                cboSach.ValueMember = "MaSach";

                cboSach.DropDownStyle = ComboBoxStyle.DropDown;
            }
        }
        private void cboSach_TextUpdate(object sender, EventArgs e)
        {
            string tuKhoa = cboSach.Text;

            DataView dv = dtSach.DefaultView;

            string tuKhoaLoc = tuKhoa.Replace("'", "''")
                                     .Replace("[", "[[]")
                                     .Replace("%", "[%]")
                                     .Replace("*", "[*]");

            dv.RowFilter = "TenSach LIKE '%" + tuKhoaLoc + "%'";

            cboSach.DataSource = dv;
            cboSach.DisplayMember = "TenSach";
            cboSach.ValueMember = "MaSach";

            cboSach.DroppedDown = true;
            cboSach.Text = tuKhoa;
            cboSach.SelectionStart = tuKhoa.Length;
            cboSach.SelectionLength = 0;
        }


        private void btnTaoMoiQLMS_Click(object sender, EventArgs e)
        {

            maPhieuMuonHienTai = null;
            maDocGiaHienTai = null;
            maCTPMHienTai = null;
            LamMoiNhapLieu();
            MoKhoaNhapLieu();

            cboTen.Focus();
        }

        private void CapNhatChiTietPhieuMuon()
        {
            if (string.IsNullOrWhiteSpace(cboTen.Text) ||
                string.IsNullOrWhiteSpace(cboSach.Text) ||
                string.IsNullOrWhiteSpace(txtSLMuon.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            int soLuongMoi;

            if (!int.TryParse(txtSLMuon.Text.Trim(), out soLuongMoi) ||
                soLuongMoi <= 0)
            {
                MessageBox.Show("Số lượng mượn phải lớn hơn 0!");
                return;
            }

            if (dtpHanTraQLMS.Value.Date < dtpNgayMuonQLMS.Value.Date)
            {
                MessageBox.Show("Hạn trả không được trước ngày mượn!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(str))
            {
                SqlTransaction tran = null;

                try
                {
                    conn.Open();
                    tran = conn.BeginTransaction();

                    // Tìm độc giả mới
                    int maDocGia = TimMaDocGia(cboTen.Text.Trim(), conn, tran);

                    // Tìm sách mới
                    int maSachMoi = TimMaSach(cboSach.Text.Trim(), conn, tran);

                    // Lấy thông tin chi tiết cũ
                    string sql = @"
                SELECT MaSach, SoLuong
                FROM ChiTietPhieuMuon WITH (UPDLOCK, ROWLOCK)
                WHERE MaCTPM = @MaCTPM";

                    int maSachCu;
                    int soLuongCu;

                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.Add("@MaCTPM", SqlDbType.Int)
                            .Value = maCTPMHienTai.Value;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                throw new Exception("Không tìm thấy chi tiết phiếu mượn!");

                            maSachCu = Convert.ToInt32(reader["MaSach"]);
                            soLuongCu = Convert.ToInt32(reader["SoLuong"]);
                        }
                    }

                    // Nếu vẫn là sách cũ: chỉ cập nhật phần chênh lệch tồn kho
                    if (maSachCu == maSachMoi)
                    {
                        sql = @"
                    UPDATE Sach
                    SET SoLuongConLai = SoLuongConLai + @SoLuongCu - @SoLuongMoi
                    WHERE MaSach = @MaSach
                    AND SoLuongConLai + @SoLuongCu >= @SoLuongMoi";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@SoLuongCu", SqlDbType.Int).Value = soLuongCu;
                            cmd.Parameters.Add("@SoLuongMoi", SqlDbType.Int).Value = soLuongMoi;
                            cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = maSachMoi;

                            if (cmd.ExecuteNonQuery() != 1)
                                throw new Exception("Không đủ sách trong kho!");
                        }
                    }
                    else
                    {
                        // Hoàn trả sách cũ
                        sql = @"
                    UPDATE Sach
                    SET SoLuongConLai = SoLuongConLai + @SoLuong
                    WHERE MaSach = @MaSach";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuongCu;
                            cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = maSachCu;
                            cmd.ExecuteNonQuery();
                        }

                        // Trừ sách mới
                        sql = @"
                    UPDATE Sach
                    SET SoLuongConLai = SoLuongConLai - @SoLuong
                    WHERE MaSach = @MaSach
                    AND SoLuongConLai >= @SoLuong";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuongMoi;
                            cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = maSachMoi;

                            if (cmd.ExecuteNonQuery() != 1)
                                throw new Exception("Không đủ sách mới trong kho!");
                        }
                    }

                    // Cập nhật chi tiết phiếu mượn
                    sql = @"
                UPDATE ChiTietPhieuMuon
                SET MaSach = @MaSach,
                    SoLuong = @SoLuong
                WHERE MaCTPM = @MaCTPM";

                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = maSachMoi;
                        cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuongMoi;
                        cmd.Parameters.Add("@MaCTPM", SqlDbType.Int).Value = maCTPMHienTai.Value;

                        cmd.ExecuteNonQuery();
                    }

                    // Cập nhật thông tin phiếu mượn
                    sql = @"
                UPDATE PhieuMuon
                SET MaDocGia = @MaDocGia,
                    NgayMuon = @NgayMuon,
                    HanTra = @HanTra,
                    GhiChu = @GhiChu
                WHERE MaPhieuMuon = @MaPhieuMuon";

                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.Add("@MaDocGia", SqlDbType.Int).Value = maDocGia;

                        cmd.Parameters.Add("@NgayMuon", SqlDbType.Date).Value =
                            dtpNgayMuonQLMS.Value.Date;

                        cmd.Parameters.Add("@HanTra", SqlDbType.Date).Value =
                            dtpHanTraQLMS.Value.Date;

                        cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 255).Value =
                            string.IsNullOrWhiteSpace(txtGhiChuQLMS.Text)
                            ? (object)DBNull.Value
                            : txtGhiChuQLMS.Text.Trim();

                        cmd.Parameters.Add("@MaPhieuMuon", SqlDbType.Int).Value =
                            maPhieuMuonHienTai.Value;

                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();

                    // Cập nhật lại trạng thái phiếu hiện tại
                    maDocGiaHienTai = maDocGia;

                    MessageBox.Show("Cập nhật thông tin mượn sách thành công!");

                    // Kết thúc chế độ sửa
                    maCTPMHienTai = null;

                    LayDuLieu();
                    LamMoiNhapLieu();
                    KhoaNhapLieu();
                }
                catch (Exception ex)
                {
                    if (tran != null)
                        tran.Rollback();

                    MessageBox.Show("Lỗi cập nhật: " + ex.Message);
                }
            }
        }

        private void btnThemQLMS_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboTen.Text) ||
                string.IsNullOrWhiteSpace(cboSach.Text) ||
                string.IsNullOrWhiteSpace(txtSLMuon.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            int soLuongMuon;

            if (!int.TryParse(txtSLMuon.Text.Trim(), out soLuongMuon) ||
                soLuongMuon <= 0)
            {
                MessageBox.Show("Số lượng mượn phải là số nguyên lớn hơn 0!");
                return;
            }

            if (dtpHanTraQLMS.Value.Date < dtpNgayMuonQLMS.Value.Date)
            {
                MessageBox.Show("Hạn trả không được trước ngày mượn!");
                return;
            }
            if (maCTPMHienTai.HasValue)
            {
                CapNhatChiTietPhieuMuon();
                return;
            }

            using (SqlConnection conn = new SqlConnection(str))
            {
                SqlTransaction tran = null;

                try
                {
                    conn.Open();
                    tran = conn.BeginTransaction();

                    int maDocGia = TimMaDocGia(
                        cboTen.Text.Trim(), conn, tran);

                    // Nếu đang thêm nhiều sách vào cùng phiếu,
                    // không được đổi độc giả giữa chừng.
                    int MaPhieuMuon;
                    if (maPhieuMuonHienTai.HasValue &&
                    maDocGiaHienTai.HasValue &&
                    maDocGiaHienTai.Value == maDocGia)
                    {
                        // Cùng người mượn thì thêm sách vào phiếu hiện tại
                        MaPhieuMuon = maPhieuMuonHienTai.Value;
                    }
                    else
                    {
                        // Người mượn khác thì tạo phiếu mới
                        string sqlPhieu = @"
        INSERT INTO PhieuMuon
        (MaDocGia, NgayMuon, HanTra, TrangThai, GhiChu)
        VALUES
        (@MaDocGia, @NgayMuon, @HanTra,
         N'Đang mượn', @GhiChu);

        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand cmd = new SqlCommand(sqlPhieu, conn, tran))
                        {
                            cmd.Parameters.Add("@MaDocGia", SqlDbType.Int).Value = maDocGia;

                            cmd.Parameters.Add("@NgayMuon", SqlDbType.Date).Value =
                                dtpNgayMuonQLMS.Value.Date;

                            cmd.Parameters.Add("@HanTra", SqlDbType.Date).Value =
                                dtpHanTraQLMS.Value.Date;

                            cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 255).Value =
                                string.IsNullOrWhiteSpace(txtGhiChuQLMS.Text)
                                ? (object)DBNull.Value
                                : txtGhiChuQLMS.Text.Trim();

                            MaPhieuMuon = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }

                    int maSach = TimMaSach(
                        cboSach.Text.Trim(), conn, tran);

                    // Kiểm tra tồn kho trong transaction
                    string sqlTonKho = @"
                        SELECT SoLuongConLai
                        FROM Sach WITH (UPDLOCK, ROWLOCK)
                        WHERE MaSach = @MaSach";

                    int tonKho;

                    using (SqlCommand cmd =
                        new SqlCommand(sqlTonKho, conn, tran))
                    {
                        cmd.Parameters.Add("@MaSach",
                            SqlDbType.Int).Value = maSach;

                        tonKho = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    if (soLuongMuon > tonKho)
                    {
                        throw new Exception(
                            "Số lượng mượn vượt quá số lượng sách còn lại!");
                    }

                    int maPhieuMuon;

                    if (maPhieuMuonHienTai.HasValue)
                    {
                        maPhieuMuon = maPhieuMuonHienTai.Value;
                    }
                    else
                    {
                        string sqlPhieu = @"
                            INSERT INTO PhieuMuon
                            (MaDocGia, NgayMuon, HanTra, TrangThai, GhiChu)
                            VALUES
                            (@MaDocGia, @NgayMuon, @HanTra,
                             N'Đang mượn', @GhiChu);

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand cmd =
                            new SqlCommand(sqlPhieu, conn, tran))
                        {
                            cmd.Parameters.Add("@MaDocGia",
                                SqlDbType.Int).Value = maDocGia;

                            cmd.Parameters.Add("@NgayMuon",
                                SqlDbType.Date).Value =
                                dtpNgayMuonQLMS.Value.Date;

                            cmd.Parameters.Add("@HanTra",
                                SqlDbType.Date).Value =
                                dtpHanTraQLMS.Value.Date;

                            cmd.Parameters.Add("@GhiChu",
                                SqlDbType.NVarChar, 255).Value =
                                string.IsNullOrWhiteSpace(txtGhiChuQLMS.Text)
                                ? (object)DBNull.Value
                                : txtGhiChuQLMS.Text.Trim();

                            maPhieuMuon =
                                Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }

                    // Trừ số lượng sách trong kho
                    string sqlTruKho = @"
                        UPDATE Sach
                        SET SoLuongConLai = SoLuongConLai - @SoLuong
                        WHERE MaSach = @MaSach
                        AND SoLuongConLai >= @SoLuong";

                    using (SqlCommand cmd =
                        new SqlCommand(sqlTruKho, conn, tran))
                    {
                        cmd.Parameters.Add("@SoLuong",
                            SqlDbType.Int).Value = soLuongMuon;

                        cmd.Parameters.Add("@MaSach",
                            SqlDbType.Int).Value = maSach;

                        if (cmd.ExecuteNonQuery() != 1)
                            throw new Exception(
                                "Không đủ sách trong kho!");
                    }

                    // Thêm chi tiết phiếu mượn
                    string sqlChiTiet = @"
                        INSERT INTO ChiTietPhieuMuon
                        (MaPhieuMuon, MaSach, SoLuong)
                        VALUES
                        (@MaPhieuMuon, @MaSach, @SoLuong)";

                    using (SqlCommand cmd =
                        new SqlCommand(sqlChiTiet, conn, tran))
                    {
                        cmd.Parameters.Add("@MaPhieuMuon",
                            SqlDbType.Int).Value = maPhieuMuon;

                        cmd.Parameters.Add("@MaSach",
                            SqlDbType.Int).Value = maSach;

                        cmd.Parameters.Add("@SoLuong",
                            SqlDbType.Int).Value = soLuongMuon;

                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();

                    // Chỉ cập nhật mã phiếu hiện tại sau khi lưu thành công
                    maPhieuMuonHienTai = maPhieuMuon;
                    maDocGiaHienTai = maDocGia;

                    LayDuLieu();

                    // Cập nhật tồn kho mới
                    txtTonKho.Text = (tonKho - soLuongMuon).ToString();

                    cboSach.Text = "";
                    cboSach.SelectedIndex = -1; 
                    txtSLMuon.Clear();

                    cboSach.Focus();

                    MessageBox.Show(
                        "Đã thêm sách vào phiếu mượn và lưu vào CSDL!");
                }
                catch (Exception ex)
                {
                    if (tran != null)
                        tran.Rollback();

                    MessageBox.Show("Lỗi thêm sách: " + ex.Message);
                }
            }


        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hàng cần xóa!");
                return;
            }

            int maCTPM = Convert.ToInt32(
                dgvChiTiet.CurrentRow.Cells["MaCTPM"].Value);

            int maPhieuMuon = Convert.ToInt32(
                dgvChiTiet.CurrentRow.Cells["MaPhieuMuon"].Value);

            int maSach = Convert.ToInt32(
                dgvChiTiet.CurrentRow.Cells["MaSach"].Value);

            int soLuong = Convert.ToInt32(
                dgvChiTiet.CurrentRow.Cells["SoLuong"].Value);

            string tenSach = dgvChiTiet.CurrentRow.Cells["TenSach"].Value.ToString();

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn xóa sách " + tenSach + " không?",
                "Xóa chi tiết phiếu mượn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(str))
                {
                    SqlTransaction tran = null;

                    try
                    {
                        conn.Open();
                        tran = conn.BeginTransaction();

                        // Xóa đúng một chi tiết phiếu mượn
                        string sql = @"
                    DELETE FROM ChiTietPhieuMuon
                    WHERE MaCTPM = @MaCTPM";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@MaCTPM", SqlDbType.Int).Value = maCTPM;

                            if (cmd.ExecuteNonQuery() != 1)
                                throw new Exception("Không tìm thấy hàng cần xóa!");
                        }

                        // Hoàn trả số lượng sách
                        sql = @"
                    UPDATE Sach
                    SET SoLuongConLai = SoLuongConLai + @SoLuong
                    WHERE MaSach = @MaSach";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;
                            cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = maSach;
                            cmd.ExecuteNonQuery();
                        }

                        // Kiểm tra phiếu còn chi tiết không
                        sql = @"
                    SELECT COUNT(*)
                    FROM ChiTietPhieuMuon
                    WHERE MaPhieuMuon = @MaPhieuMuon";

                        int soDong;

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@MaPhieuMuon", SqlDbType.Int).Value = maPhieuMuon;
                            soDong = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Nếu không còn chi tiết thì xóa phiếu
                        if (soDong == 0)
                        {
                            sql = @"
                        DELETE FROM PhieuMuon
                        WHERE MaPhieuMuon = @MaPhieuMuon";

                            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.Add("@MaPhieuMuon", SqlDbType.Int).Value = maPhieuMuon;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();

                        if (maPhieuMuonHienTai == maPhieuMuon && soDong == 0)
                        {
                            maPhieuMuonHienTai = null;
                            maDocGiaHienTai = null;
                        }

                        if (maCTPMHienTai == maCTPM)
                        {
                            maCTPMHienTai = null;
                            LamMoiNhapLieu();
                            KhoaNhapLieu();
                        }

                        MessageBox.Show("Xóa thành công!");

                        LayDuLieu();
                    }
                    catch (Exception ex)
                    {
                        if (tran != null)
                            tran.Rollback();

                        MessageBox.Show("Lỗi xóa: " + ex.Message);
                    }
                }
            }
        }
        string hoTen = "";

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hàng cần sửa!");
                return;
            }

            DataGridViewRow row = dgvChiTiet.CurrentRow;

            // Lưu mã chi tiết và mã phiếu
            maCTPMHienTai = Convert.ToInt32(
                row.Cells["MaCTPM"].Value);

            maPhieuMuonHienTai = Convert.ToInt32(
                row.Cells["MaPhieuMuon"].Value);

            // Lấy thông tin độc giả
            cboTen.Text = row.Cells["HoTen"].Value.ToString();

            // Lấy thông tin sách
            cboSach.Text = row.Cells["TenSach"].Value.ToString();

            // Lấy số lượng
            txtSLMuon.Text = row.Cells["SoLuong"].Value.ToString();

            // Lấy ngày mượn
            dtpNgayMuonQLMS.Value =
                Convert.ToDateTime(row.Cells["NgayMuon"].Value);

            // Lấy hạn trả
            dtpHanTraQLMS.Value =
                Convert.ToDateTime(row.Cells["HanTra"].Value);

            // Lấy ghi chú
            txtGhiChuQLMS.Text =
                row.Cells["GhiChu"].Value == DBNull.Value
                ? ""
                : row.Cells["GhiChu"].Value.ToString();

            // Lấy tồn kho
            txtTonKho.Text = row.Cells["TonKho"].Value.ToString();

            MoKhoaNhapLieu();

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            maCTPMHienTai = null;

            LamMoiNhapLieu();
            KhoaNhapLieu();

        }

        private void btnThoatQLMS_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
