namespace QuanLyThuVien
{
    partial class ThongKe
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSachQuaHan = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSachDangMuon = new System.Windows.Forms.Label();
            this.lblSachConLai = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sách còn lại";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblSachQuaHan);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblSachDangMuon);
            this.panel1.Controls.Add(this.lblSachConLai);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 195);
            this.panel1.TabIndex = 1;
            // 
            // lblSachQuaHan
            // 
            this.lblSachQuaHan.AutoSize = true;
            this.lblSachQuaHan.Location = new System.Drawing.Point(258, 95);
            this.lblSachQuaHan.Name = "lblSachQuaHan";
            this.lblSachQuaHan.Size = new System.Drawing.Size(14, 16);
            this.lblSachQuaHan.TabIndex = 0;
            this.lblSachQuaHan.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Sách quá hạn";
            // 
            // lblSachDangMuon
            // 
            this.lblSachDangMuon.AutoSize = true;
            this.lblSachDangMuon.Location = new System.Drawing.Point(258, 48);
            this.lblSachDangMuon.Name = "lblSachDangMuon";
            this.lblSachDangMuon.Size = new System.Drawing.Size(14, 16);
            this.lblSachDangMuon.TabIndex = 0;
            this.lblSachDangMuon.Text = "0";
            // 
            // lblSachConLai
            // 
            this.lblSachConLai.AutoSize = true;
            this.lblSachConLai.Location = new System.Drawing.Point(258, 7);
            this.lblSachConLai.Name = "lblSachConLai";
            this.lblSachConLai.Size = new System.Drawing.Size(14, 16);
            this.lblSachConLai.TabIndex = 0;
            this.lblSachConLai.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Sách đang mượn";
            // 
            // dataGridView
            // 
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(0, 195);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersWidth = 51;
            this.dataGridView.RowTemplate.Height = 24;
            this.dataGridView.Size = new System.Drawing.Size(800, 255);
            this.dataGridView.TabIndex = 2;
            // 
            // ThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.panel1);
            this.Name = "ThongKe";
            this.Text = "ThongKe";
            this.Load += new System.EventHandler(this.ThongKe_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSachQuaHan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSachDangMuon;
        private System.Windows.Forms.Label lblSachConLai;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView;
    }
}