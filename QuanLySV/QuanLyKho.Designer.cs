namespace WinFormsApp
{
    partial class QuanLyKho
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
            btnNhapKho = new Button();
            btnQuanLyUser = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHangHoa).BeginInit();
            SuspendLayout();
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.Location = new Point(20, 15);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(66, 19);
            lblUser.TabIndex = 0;
            lblUser.Text = "Xin chào";
            // 
            // btnDangXuat
            // 
            btnDangXuat.AutoSize = true;
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            btnDangXuat.ForeColor = Color.Blue;
            btnDangXuat.Location = new Point(700, 17);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(60, 15);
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
            groupBox1.Location = new Point(20, 50);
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
            txtSoLuong.Location = new Point(100, 147);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(170, 23);
            txtSoLuong.TabIndex = 7;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(20, 195);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(60, 28);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(90, 195);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(60, 28);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(160, 195);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(60, 28);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(230, 195);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(50, 28);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Mới";
            // 
            // dgvHangHoa
            // 
            dgvHangHoa.AllowUserToAddRows = false;
            dgvHangHoa.Location = new Point(340, 50);
            dgvHangHoa.Name = "dgvHangHoa";
            dgvHangHoa.ReadOnly = true;
            dgvHangHoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHangHoa.Size = new Size(440, 260);
            dgvHangHoa.TabIndex = 3;
            dgvHangHoa.SelectionChanged += dgvHangHoa_SelectionChanged;
            // 
            // btnNhapKho
            // 
            btnNhapKho.Location = new Point(340, 330);
            btnNhapKho.Name = "btnNhapKho";
            btnNhapKho.Size = new Size(150, 30);
            btnNhapKho.TabIndex = 4;
            btnNhapKho.Text = "Nhập kho";
            // 
            // btnQuanLyUser
            // 
            btnQuanLyUser.Location = new Point(500, 330);
            btnQuanLyUser.Name = "btnQuanLyUser";
            btnQuanLyUser.Size = new Size(180, 30);
            btnQuanLyUser.TabIndex = 5;
            btnQuanLyUser.Text = "Quản lý người dùng";
            // 
            // QuanLyKho
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 450);
            Controls.Add(lblUser);
            Controls.Add(btnDangXuat);
            Controls.Add(groupBox1);
            Controls.Add(dgvHangHoa);
            Controls.Add(btnNhapKho);
            Controls.Add(btnQuanLyUser);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "QuanLyKho";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý kho";
            Load += QuanLyKho_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHangHoa).EndInit();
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
        private Button btnNhapKho;
        private Button btnQuanLyUser;
    }
}
