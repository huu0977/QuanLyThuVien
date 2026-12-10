namespace QuanLyThuVien
{
    partial class QLMS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSLMuon = new System.Windows.Forms.MaskedTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtpHanTraQLMS = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayMuonQLMS = new System.Windows.Forms.DateTimePicker();
            this.cboDocGiaQLMS = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtGhiChuQLMS = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnHuyQLMS = new System.Windows.Forms.Button();
            this.btnThemQLMS = new System.Windows.Forms.Button();
            this.cboSachQLMS = new System.Windows.Forms.ComboBox();
            this.txtTonKho = new System.Windows.Forms.MaskedTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuongMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HanTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTaoMoiQLMS = new System.Windows.Forms.Button();
            this.btnLuuQLMS = new System.Windows.Forms.Button();
            this.btnThoatQLMS = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(209, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(331, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "QUẢN LÝ MƯỢN SÁCH";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Tên Độc Giả";
            this.label4.Click += new System.EventHandler(this.label2_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 57);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 16);
            this.label5.TabIndex = 3;
            this.label5.Text = "Ngày Mượn:";
            this.label5.Click += new System.EventHandler(this.label2_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 116);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 16);
            this.label6.TabIndex = 3;
            this.label6.Text = "Ghi chú:";
            this.label6.Click += new System.EventHandler(this.label2_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 16);
            this.label7.TabIndex = 3;
            this.label7.Text = "Sách:";
            this.label7.Click += new System.EventHandler(this.label2_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 57);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 16);
            this.label8.TabIndex = 3;
            this.label8.Text = "Số Lượng Mượn";
            this.label8.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtSLMuon
            // 
            this.txtSLMuon.Location = new System.Drawing.Point(116, 54);
            this.txtSLMuon.Name = "txtSLMuon";
            this.txtSLMuon.Size = new System.Drawing.Size(219, 22);
            this.txtSLMuon.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtpHanTraQLMS);
            this.groupBox1.Controls.Add(this.dtpNgayMuonQLMS);
            this.groupBox1.Controls.Add(this.cboDocGiaQLMS);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtGhiChuQLMS);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(4, 56);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(376, 146);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin phiếu nhập";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // dtpHanTraQLMS
            // 
            this.dtpHanTraQLMS.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHanTraQLMS.Location = new System.Drawing.Point(115, 84);
            this.dtpHanTraQLMS.Name = "dtpHanTraQLMS";
            this.dtpHanTraQLMS.Size = new System.Drawing.Size(116, 22);
            this.dtpHanTraQLMS.TabIndex = 5;
            // 
            // dtpNgayMuonQLMS
            // 
            this.dtpNgayMuonQLMS.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayMuonQLMS.Location = new System.Drawing.Point(115, 52);
            this.dtpNgayMuonQLMS.Name = "dtpNgayMuonQLMS";
            this.dtpNgayMuonQLMS.Size = new System.Drawing.Size(116, 22);
            this.dtpNgayMuonQLMS.TabIndex = 5;
            // 
            // cboDocGiaQLMS
            // 
            this.cboDocGiaQLMS.FormattingEnabled = true;
            this.cboDocGiaQLMS.Location = new System.Drawing.Point(111, 22);
            this.cboDocGiaQLMS.Name = "cboDocGiaQLMS";
            this.cboDocGiaQLMS.Size = new System.Drawing.Size(257, 24);
            this.cboDocGiaQLMS.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Hạn Trả:";
            this.label3.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtGhiChuQLMS
            // 
            this.txtGhiChuQLMS.Location = new System.Drawing.Point(111, 113);
            this.txtGhiChuQLMS.Name = "txtGhiChuQLMS";
            this.txtGhiChuQLMS.Size = new System.Drawing.Size(257, 22);
            this.txtGhiChuQLMS.TabIndex = 0;
            this.txtGhiChuQLMS.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnHuyQLMS);
            this.groupBox2.Controls.Add(this.btnThemQLMS);
            this.groupBox2.Controls.Add(this.cboSachQLMS);
            this.groupBox2.Controls.Add(this.txtTonKho);
            this.groupBox2.Controls.Add(this.txtSLMuon);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Location = new System.Drawing.Point(386, 56);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(360, 146);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Chọn sách mượn";
            // 
            // btnHuyQLMS
            // 
            this.btnHuyQLMS.Location = new System.Drawing.Point(260, 113);
            this.btnHuyQLMS.Name = "btnHuyQLMS";
            this.btnHuyQLMS.Size = new System.Drawing.Size(75, 23);
            this.btnHuyQLMS.TabIndex = 6;
            this.btnHuyQLMS.Text = "Hủy";
            this.btnHuyQLMS.UseVisualStyleBackColor = true;
            this.btnHuyQLMS.Click += new System.EventHandler(this.btnHuyQLMS_Click);
            // 
            // btnThemQLMS
            // 
            this.btnThemQLMS.Location = new System.Drawing.Point(169, 113);
            this.btnThemQLMS.Name = "btnThemQLMS";
            this.btnThemQLMS.Size = new System.Drawing.Size(75, 23);
            this.btnThemQLMS.TabIndex = 6;
            this.btnThemQLMS.Text = "Thêm";
            this.btnThemQLMS.UseVisualStyleBackColor = true;
            this.btnThemQLMS.Click += new System.EventHandler(this.btnThemQLMS_Click);
            // 
            // cboSachQLMS
            // 
            this.cboSachQLMS.FormattingEnabled = true;
            this.cboSachQLMS.Location = new System.Drawing.Point(116, 22);
            this.cboSachQLMS.Name = "cboSachQLMS";
            this.cboSachQLMS.Size = new System.Drawing.Size(220, 24);
            this.cboSachQLMS.TabIndex = 6;
            // 
            // txtTonKho
            // 
            this.txtTonKho.Location = new System.Drawing.Point(116, 86);
            this.txtTonKho.Name = "txtTonKho";
            this.txtTonKho.Size = new System.Drawing.Size(220, 22);
            this.txtTonKho.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 89);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 16);
            this.label9.TabIndex = 3;
            this.label9.Text = "Tồn kho:";
            this.label9.Click += new System.EventHandler(this.label2_Click);
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.HoTen,
            this.Sach,
            this.SoLuongMuon,
            this.NgayMuon,
            this.HanTra,
            this.GhiChu});
            this.dgvChiTiet.Location = new System.Drawing.Point(4, 222);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.RowHeadersWidth = 51;
            this.dgvChiTiet.RowTemplate.Height = 24;
            this.dgvChiTiet.Size = new System.Drawing.Size(742, 340);
            this.dgvChiTiet.TabIndex = 6;
            // 
            // HoTen
            // 
            this.HoTen.DataPropertyName = "HoTen";
            this.HoTen.HeaderText = "Tên Độc Giả";
            this.HoTen.MinimumWidth = 6;
            this.HoTen.Name = "HoTen";
            this.HoTen.Width = 125;
            // 
            // Sach
            // 
            this.Sach.DataPropertyName = "TenSach";
            this.Sach.HeaderText = "Sách";
            this.Sach.MinimumWidth = 6;
            this.Sach.Name = "Sach";
            this.Sach.Width = 125;
            // 
            // SoLuongMuon
            // 
            this.SoLuongMuon.DataPropertyName = "SoLuong";
            this.SoLuongMuon.HeaderText = "SL Mượn";
            this.SoLuongMuon.MinimumWidth = 6;
            this.SoLuongMuon.Name = "SoLuongMuon";
            this.SoLuongMuon.Width = 125;
            // 
            // NgayMuon
            // 
            this.NgayMuon.DataPropertyName = "NgayMuon";
            this.NgayMuon.HeaderText = "Ngày Mượn";
            this.NgayMuon.MinimumWidth = 6;
            this.NgayMuon.Name = "NgayMuon";
            this.NgayMuon.Width = 125;
            // 
            // HanTra
            // 
            this.HanTra.DataPropertyName = "HanTra";
            this.HanTra.HeaderText = "Hạn Trả";
            this.HanTra.MinimumWidth = 6;
            this.HanTra.Name = "HanTra";
            this.HanTra.Width = 125;
            // 
            // GhiChu
            // 
            this.GhiChu.DataPropertyName = "GhiChu";
            this.GhiChu.HeaderText = "Ghi chú";
            this.GhiChu.MinimumWidth = 6;
            this.GhiChu.Name = "GhiChu";
            this.GhiChu.Width = 125;
            // 
            // btnTaoMoiQLMS
            // 
            this.btnTaoMoiQLMS.Location = new System.Drawing.Point(48, 568);
            this.btnTaoMoiQLMS.Name = "btnTaoMoiQLMS";
            this.btnTaoMoiQLMS.Size = new System.Drawing.Size(156, 51);
            this.btnTaoMoiQLMS.TabIndex = 0;
            this.btnTaoMoiQLMS.Text = "Tạo mới";
            this.btnTaoMoiQLMS.UseVisualStyleBackColor = true;
            this.btnTaoMoiQLMS.Click += new System.EventHandler(this.btnTaoMoiQLMS_Click);
            // 
            // btnLuuQLMS
            // 
            this.btnLuuQLMS.Location = new System.Drawing.Point(216, 568);
            this.btnLuuQLMS.Name = "btnLuuQLMS";
            this.btnLuuQLMS.Size = new System.Drawing.Size(156, 51);
            this.btnLuuQLMS.TabIndex = 1;
            this.btnLuuQLMS.Text = "Lưu Phiếu Mượn";
            this.btnLuuQLMS.UseVisualStyleBackColor = true;
            // 
            // btnThoatQLMS
            // 
            this.btnThoatQLMS.Location = new System.Drawing.Point(555, 568);
            this.btnThoatQLMS.Name = "btnThoatQLMS";
            this.btnThoatQLMS.Size = new System.Drawing.Size(156, 51);
            this.btnThoatQLMS.TabIndex = 2;
            this.btnThoatQLMS.Text = "Thoát";
            this.btnThoatQLMS.UseVisualStyleBackColor = true;
            this.btnThoatQLMS.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(384, 568);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(156, 51);
            this.btnXoa.TabIndex = 1;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            // 
            // QLMS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(754, 631);
            this.Controls.Add(this.dgvChiTiet);
            this.Controls.Add(this.btnThoatQLMS);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLuuQLMS);
            this.Controls.Add(this.btnTaoMoiQLMS);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "QLMS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QLMS";
            this.Load += new System.EventHandler(this.QLMS_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.MaskedTextBox txtSLMuon;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpHanTraQLMS;
        private System.Windows.Forms.DateTimePicker dtpNgayMuonQLMS;
        private System.Windows.Forms.TextBox txtGhiChuQLMS;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.MaskedTextBox textbox2;
        private System.Windows.Forms.Button btnThemQLMS;
        private System.Windows.Forms.ComboBox cboSachQLMS;
        private System.Windows.Forms.Button btnHuyQLMS;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Button btnTaoMoiQLMS;
        private System.Windows.Forms.Button btnLuuQLMS;
        private System.Windows.Forms.Button btnThoatQLMS;
        private System.Windows.Forms.ComboBox cboDocGiaQLMS;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.MaskedTextBox txtTonKho;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sach;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuongMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn HanTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChu;
        private System.Windows.Forms.Button btnXoa;
    }
}