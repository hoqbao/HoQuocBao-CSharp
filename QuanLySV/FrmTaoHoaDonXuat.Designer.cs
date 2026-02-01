namespace QuanLyKho
{
    partial class FrmTaoHoaDonXuat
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
            label1 = new Label();
            dtpNgayXuat = new DateTimePicker();
            cboSanPham = new ComboBox();
            txtDonGia = new TextBox();
            nudSoLuong = new NumericUpDown();
            btnThem = new Button();
            dgvTaoHDX = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtMaHD = new TextBox();
            lbMaHD = new Label();
            label2 = new Label();
            txtNhanVien = new TextBox();
            txtSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            btnQuayLai = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTaoHDX).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(22, 100);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 0;
            label1.Text = "Ngày xuất:";
            // 
            // dtpNgayXuat
            // 
            dtpNgayXuat.Font = new Font("Segoe UI", 9F);
            dtpNgayXuat.Format = DateTimePickerFormat.Short;
            dtpNgayXuat.Location = new Point(102, 100);
            dtpNgayXuat.Name = "dtpNgayXuat";
            dtpNgayXuat.Size = new Size(197, 23);
            dtpNgayXuat.TabIndex = 1;
            // 
            // cboSanPham
            // 
            cboSanPham.Font = new Font("Segoe UI", 9F);
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(452, 59);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(131, 23);
            cboSanPham.TabIndex = 4;
            // 
            // txtDonGia
            // 
            txtDonGia.Font = new Font("Segoe UI", 9F);
            txtDonGia.Location = new Point(452, 145);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(131, 23);
            txtDonGia.TabIndex = 5;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Font = new Font("Segoe UI", 9F);
            nudSoLuong.Location = new Point(452, 102);
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(131, 23);
            nudSoLuong.TabIndex = 6;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LimeGreen;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.Transparent;
            btnThem.Location = new Point(610, 60);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(117, 23);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // dgvTaoHDX
            // 
            dgvTaoHDX.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTaoHDX.Location = new Point(22, 194);
            dgvTaoHDX.Name = "dgvTaoHDX";
            dgvTaoHDX.Size = new Size(750, 210);
            dgvTaoHDX.TabIndex = 8;
            dgvTaoHDX.SelectionChanged += dgvTaoHDX_SelectionChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(316, 9);
            label3.Name = "label3";
            label3.Size = new Size(130, 25);
            label3.TabIndex = 9;
            label3.Text = "Tạo Hóa Đơn";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(370, 64);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 12;
            label4.Text = "Sản phẩm:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(370, 103);
            label5.Name = "label5";
            label5.Size = new Size(60, 15);
            label5.TabIndex = 13;
            label5.Text = "Số lượng:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(370, 147);
            label6.Name = "label6";
            label6.Size = new Size(53, 15);
            label6.TabIndex = 14;
            label6.Text = "Đơn giá:";
            // 
            // txtMaHD
            // 
            txtMaHD.Font = new Font("Segoe UI", 9F);
            txtMaHD.Location = new Point(102, 59);
            txtMaHD.Name = "txtMaHD";
            txtMaHD.ReadOnly = true;
            txtMaHD.Size = new Size(197, 23);
            txtMaHD.TabIndex = 15;
            // 
            // lbMaHD
            // 
            lbMaHD.AutoSize = true;
            lbMaHD.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbMaHD.Location = new Point(22, 59);
            lbMaHD.Name = "lbMaHD";
            lbMaHD.Size = new Size(76, 15);
            lbMaHD.TabIndex = 16;
            lbMaHD.Text = "Mã hóa đơn:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(22, 148);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 18;
            label2.Text = "Nhân viên:";
            // 
            // txtNhanVien
            // 
            txtNhanVien.Font = new Font("Segoe UI", 9F);
            txtNhanVien.Location = new Point(102, 148);
            txtNhanVien.Name = "txtNhanVien";
            txtNhanVien.Size = new Size(197, 23);
            txtNhanVien.TabIndex = 17;
            // 
            // txtSua
            // 
            txtSua.BackColor = Color.DodgerBlue;
            txtSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtSua.ForeColor = Color.Transparent;
            txtSua.Location = new Point(610, 103);
            txtSua.Name = "txtSua";
            txtSua.Size = new Size(117, 23);
            txtSua.TabIndex = 19;
            txtSua.Text = "Sửa";
            txtSua.UseVisualStyleBackColor = false;
            txtSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LightCoral;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.Transparent;
            btnXoa.Location = new Point(610, 145);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(117, 23);
            btnXoa.TabIndex = 20;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThoat.Location = new Point(642, 415);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(117, 23);
            btnThoat.TabIndex = 21;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnQuayLai
            // 
            btnQuayLai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuayLai.Location = new Point(500, 415);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.Size = new Size(117, 23);
            btnQuayLai.TabIndex = 22;
            btnQuayLai.Text = "Quay Lại";
            btnQuayLai.UseVisualStyleBackColor = true;
            btnQuayLai.Click += btnQuayLai_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DodgerBlue;
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 40);
            panel1.TabIndex = 23;
            // 
            // FrmTaoHoaDonXuat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 450);
            Controls.Add(btnQuayLai);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(txtSua);
            Controls.Add(label2);
            Controls.Add(txtNhanVien);
            Controls.Add(lbMaHD);
            Controls.Add(txtMaHD);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(dgvTaoHDX);
            Controls.Add(btnThem);
            Controls.Add(nudSoLuong);
            Controls.Add(txtDonGia);
            Controls.Add(cboSanPham);
            Controls.Add(dtpNgayXuat);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "FrmTaoHoaDonXuat";
            Text = "FrmTaoHoaDonXuat";
            Load += FrmTaoHoaDonXuat_Load;
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTaoHDX).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpNgayXuat;
        private ComboBox cboSanPham;
        private TextBox txtDonGia;
        private NumericUpDown nudSoLuong;
        private Button btnThem;
        private DataGridView dgvTaoHDX;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtMaHD;
        private Label lbMaHD;
        private Label label2;
        private TextBox txtNhanVien;
        private Button txtSua;
        private Button btnXoa;
        private Button btnThoat;
        private Button btnQuayLai;
        private Panel panel1;
    }
}