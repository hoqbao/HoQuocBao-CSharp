namespace WinFormsApp
{
    partial class FrmQuanLyKho
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblUser = new Label();
            btnDangXuat = new Label();
            groupBox1 = new GroupBox();
            lblMa = new Label();
            txtMa = new TextBox();
            lblTen = new Label();
            txtTen = new TextBox();
            lblGia = new Label();
            txtGia = new TextBox();
            lblSoLuong = new Label();
            txtSoLuong = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvHangHoa = new DataGridView();
            btnTrangXuat = new Button();
            btnTrangTao = new Button();
            panel1 = new Panel();
            label1 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHangHoa).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.Location = new Point(26, 55);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(66, 19);
            lblUser.TabIndex = 0;
            lblUser.Text = "Xin chào";
            // 
            // btnDangXuat
            // 
            btnDangXuat.AutoSize = true;
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            btnDangXuat.ForeColor = Color.Blue;
            btnDangXuat.Location = new Point(714, 387);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(72, 17);
            btnDangXuat.TabIndex = 1;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblMa);
            groupBox1.Controls.Add(txtMa);
            groupBox1.Controls.Add(lblTen);
            groupBox1.Controls.Add(txtTen);
            groupBox1.Controls.Add(lblGia);
            groupBox1.Controls.Add(txtGia);
            groupBox1.Controls.Add(lblSoLuong);
            groupBox1.Controls.Add(txtSoLuong);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox1.Location = new Point(26, 97);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(300, 260);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hàng hóa";
            // 
            // lblMa
            // 
            lblMa.Location = new Point(20, 30);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(74, 23);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã hàng";
            // 
            // txtMa
            // 
            txtMa.Font = new Font("Segoe UI", 9F);
            txtMa.Location = new Point(100, 27);
            txtMa.Name = "txtMa";
            txtMa.Size = new Size(170, 23);
            txtMa.TabIndex = 1;
            // 
            // lblTen
            // 
            lblTen.Location = new Point(20, 70);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(74, 23);
            lblTen.TabIndex = 2;
            lblTen.Text = "Tên hàng";
            // 
            // txtTen
            // 
            txtTen.Font = new Font("Segoe UI", 9F);
            txtTen.Location = new Point(100, 67);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(170, 23);
            txtTen.TabIndex = 3;
            // 
            // lblGia
            // 
            lblGia.Location = new Point(20, 110);
            lblGia.Name = "lblGia";
            lblGia.Size = new Size(74, 23);
            lblGia.TabIndex = 4;
            lblGia.Text = "Đơn giá";
            // 
            // txtGia
            // 
            txtGia.Font = new Font("Segoe UI", 9F);
            txtGia.Location = new Point(100, 107);
            txtGia.Name = "txtGia";
            txtGia.Size = new Size(170, 23);
            txtGia.TabIndex = 5;
            // 
            // lblSoLuong
            // 
            lblSoLuong.Location = new Point(20, 150);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(74, 23);
            lblSoLuong.TabIndex = 6;
            lblSoLuong.Text = "Số lượng";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 9F);
            txtSoLuong.Location = new Point(100, 147);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(170, 23);
            txtSoLuong.TabIndex = 7;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LimeGreen;
            btnThem.ForeColor = Color.Transparent;
            btnThem.Location = new Point(20, 195);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(60, 28);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.ForeColor = Color.Transparent;
            btnSua.Location = new Point(90, 195);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(60, 28);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LightCoral;
            btnXoa.ForeColor = Color.Transparent;
            btnXoa.Location = new Point(160, 195);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(60, 28);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DodgerBlue;
            btnLamMoi.ForeColor = Color.Transparent;
            btnLamMoi.Location = new Point(230, 195);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(50, 28);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvHangHoa
            // 
            dgvHangHoa.AllowUserToAddRows = false;
            dgvHangHoa.Location = new Point(346, 97);
            dgvHangHoa.Name = "dgvHangHoa";
            dgvHangHoa.ReadOnly = true;
            dgvHangHoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHangHoa.Size = new Size(440, 260);
            dgvHangHoa.TabIndex = 3;
            dgvHangHoa.SelectionChanged += dgvHangHoa_SelectionChanged;
            // 
            // btnTrangXuat
            // 
            btnTrangXuat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTrangXuat.Location = new Point(20, 376);
            btnTrangXuat.Name = "btnTrangXuat";
            btnTrangXuat.Size = new Size(106, 28);
            btnTrangXuat.TabIndex = 12;
            btnTrangXuat.Text = "Xuất Hóa Đơn";
            btnTrangXuat.Click += btnTrangHoaDon_Click;
            // 
            // btnTrangTao
            // 
            btnTrangTao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTrangTao.Location = new Point(180, 376);
            btnTrangTao.Name = "btnTrangTao";
            btnTrangTao.Size = new Size(106, 28);
            btnTrangTao.TabIndex = 13;
            btnTrangTao.Text = "Tạo Hóa Đơn";
            btnTrangTao.Click += btnTrangTao_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DodgerBlue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(820, 40);
            panel1.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(324, 9);
            label1.Name = "label1";
            label1.Size = new Size(140, 25);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ KHO";
            // 
            // FrmQuanLyKho
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(820, 450);
            Controls.Add(panel1);
            Controls.Add(btnTrangTao);
            Controls.Add(btnTrangXuat);
            Controls.Add(lblUser);
            Controls.Add(btnDangXuat);
            Controls.Add(groupBox1);
            Controls.Add(dgvHangHoa);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmQuanLyKho";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý kho";
            Load += QuanLyKho_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHangHoa).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUser;
        private Label btnDangXuat;
        private GroupBox groupBox1;
        private Label lblMa;
        private Label lblTen;
        private Label lblGia;
        private Label lblSoLuong;
        private TextBox txtMa;
        private TextBox txtTen;
        private TextBox txtGia;
        private TextBox txtSoLuong;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvHangHoa;
        private Button btnTrangXuat;
        private Button btnTrangTao;
        private Panel panel1;
        private Label label1;
    }
}
