using QuanLyThuVien.QuanLyThuVien;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace QuanLyThuVien
{

    
    public partial class QLSACH : Form
    {
        MyDataTable dataTable = new MyDataTable();
        string maSach = "";
   

        public QLSACH()
        {
            InitializeComponent();
            dataTable.OpenConnection();
        }


        private void QLSACH_Load(object sender, EventArgs e)
        {
            LayDuLieu();

            txtMaSach.Enabled = false;
            txtTacGia.Enabled = false;
            txtTenSach.Enabled = false;
            txtTheLoai.Enabled = false;
            txtNXB.Enabled = false;
            txtSoLuong.Enabled = false;
            txtNamXB.Enabled = false;
            txtSLCL.Enabled = false;

        }

        private void LayDuLieu()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Sach");

            dataTable.Fill(cmd);
            BindingSource binding = new BindingSource();

            binding.DataSource = dataTable;

            dgvThemSach.DataSource = binding;

            txtMaSach.DataBindings.Clear();
            txtTenSach.DataBindings.Clear();
            txtTacGia.DataBindings.Clear();
            txtTheLoai.DataBindings.Clear();
            txtNXB.DataBindings.Clear();
            txtNamXB.DataBindings.Clear();
            txtSoLuong.DataBindings.Clear();
            txtSLCL.DataBindings.Clear();


            txtMaSach.DataBindings.Add("Text", binding, "MaSach");
            txtTenSach.DataBindings.Add("Text", binding, "TenSach");
            txtTacGia.DataBindings.Add("Text", binding, "TacGia");
            txtTheLoai.DataBindings.Add("Text", binding, "TheLoai");
            txtNXB.DataBindings.Add("Text", binding, "NhaXuatBan");
            txtNamXB.DataBindings.Add("Text", binding, "NamXuatBan");
            txtSoLuong.DataBindings.Add("Text", binding, "SoLuong");
            txtSLCL.DataBindings.Add("Text", binding, "SoLuongConLai");

        }
        private void btnThem_Click(object sender, EventArgs e)
        {

            maSach = "";


            txtMaSach.Clear();
            txtTacGia.Clear();
            txtTenSach.Clear();
            txtTheLoai.Clear();
            txtNXB.Clear();
            txtSoLuong.Clear();
            txtNamXB.Clear();
            txtSLCL.Clear();

            dgvThemSach.Enabled = false;
            txtMaSach.Enabled = true;
            txtTacGia.Enabled = true;
            txtTenSach.Enabled = true;
            txtTheLoai.Enabled = true;
            txtNXB.Enabled = true;
            txtSoLuong.Enabled = true;
            txtNamXB.Enabled = true;
            txtSLCL.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtTenSach.Text.Trim() == "")
            {
                MessageBox.Show("Tên sách không được bỏ trống!");
                return;
            }

            // Kiểm tra số lượng
            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong < 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên không âm!");
                return;
            }

            // Kiểm tra số lượng còn lại
            if (!int.TryParse(txtSLCL.Text, out int soLuongConLai)
                || soLuongConLai < 0 || soLuongConLai > soLuong)
            {
                MessageBox.Show("Số lượng còn lại phải từ 0 đến số lượng sách!");
                return;
            }

            // Kiểm tra năm xuất bản
            int? namXB = null;

            if (txtNamXB.Text.Trim() != "")
            {
                if (!int.TryParse(txtNamXB.Text, out int nam))
                {
                    MessageBox.Show("Năm xuất bản không hợp lệ!");
                    return;
                }

                namXB = nam;
            }

            string sql;

            if (maSach == "")
            {
                // THÊM SÁCH
                sql = @"
            INSERT INTO Sach
            (TenSach, TacGia, TheLoai, NhaXuatBan,
             NamXuatBan, SoLuong, SoLuongConLai)
            VALUES
            (@TenSach, @TacGia, @TheLoai, @NXB,
             @NamXB, @SoLuong, @SoLuongConLai)";
            }
            else
            {
                // CẬP NHẬT SÁCH
                sql = @"
            UPDATE Sach
            SET TenSach = @TenSach,
                TacGia = @TacGia,
                TheLoai = @TheLoai,
                NhaXuatBan = @NXB,
                NamXuatBan = @NamXB,
                SoLuong = @SoLuong,
                SoLuongConLai = @SoLuongConLai
            WHERE MaSach = @MaSach";
            }

            SqlCommand cmd = new SqlCommand(sql);

            cmd.Parameters.Add("@TenSach", SqlDbType.NVarChar, 200).Value =
                txtTenSach.Text.Trim();

            cmd.Parameters.Add("@TacGia", SqlDbType.NVarChar, 100).Value =
                string.IsNullOrWhiteSpace(txtTacGia.Text)
                ? (object)DBNull.Value : txtTacGia.Text.Trim();

            cmd.Parameters.Add("@TheLoai", SqlDbType.NVarChar, 100).Value =
                string.IsNullOrWhiteSpace(txtTheLoai.Text)
                ? (object)DBNull.Value : txtTheLoai.Text.Trim();

            cmd.Parameters.Add("@NXB", SqlDbType.NVarChar, 100).Value =
                string.IsNullOrWhiteSpace(txtNXB.Text)
                ? (object)DBNull.Value : txtNXB.Text.Trim();

            cmd.Parameters.Add("@NamXB", SqlDbType.Int).Value =
                namXB.HasValue ? (object)namXB.Value : DBNull.Value;

            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;

            cmd.Parameters.Add("@SoLuongConLai", SqlDbType.Int).Value =
                soLuongConLai;

            if (maSach != "")
            {
                cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value =
                    Convert.ToInt32(maSach);
            }

            if (dataTable.Update(cmd) > 0)
            {
                MessageBox.Show(
                    maSach == "" ? "Thêm sách thành công!" : "Cập nhật sách thành công!"
                );

                maSach = "";
                LayDuLieu();

                
                txtMaSach.Enabled = false;
                txtTenSach.Enabled = false;
                txtTacGia.Enabled = false;
                txtTheLoai.Enabled = false;
                txtNXB.Enabled = false;
                txtNamXB.Enabled = false;
                txtSoLuong.Enabled = false;
                txtSLCL.Enabled = false;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaSach.Text == "")
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn xóa sách " + txtTenSach.Text + " không?",
                "Xóa sách",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                string sql = "DELETE FROM Sach WHERE MaSach = @MaSach";

                SqlCommand cmd = new SqlCommand(sql);

                cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value =
                    Convert.ToInt32(txtMaSach.Text);

                if (dataTable.Update(cmd) > 0)
                {
                    MessageBox.Show("Xóa sách thành công!");
                }

                LayDuLieu();
                txtMaSach.Enabled = false;
                txtTenSach.Enabled = false;
                txtTacGia.Enabled = false;
                txtTheLoai.Enabled = false;
                txtNXB.Enabled = false;
                txtNamXB.Enabled = false;
                txtSoLuong.Enabled = false;
                txtSLCL.Enabled = false;
            }
        }
        private void dgvThemSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            QLSACH_Load(sender, e)  ;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            maSach = txtMaSach.Text ;

            dgvThemSach.Enabled = true;
            txtMaSach.Enabled = true;
            txtTacGia.Enabled = true;
            txtTenSach.Enabled = true;
            txtTheLoai.Enabled = true;
            txtNXB.Enabled = true;
            txtSoLuong.Enabled = true;
            txtNamXB.Enabled = true;
            txtSLCL.Enabled = true;

            LayDuLieu();
        }
    }
}
