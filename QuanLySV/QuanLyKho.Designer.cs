namespace WinFormsApp
{
    partial class QuanLyKho
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMa = new Label();
            lblTen = new Label();
            lblGia = new Label();
            lblSoLuong = new Label();
            txtMa = new TextBox();
            txtTen = new TextBox();
            txtGia = new TextBox();
            txtSoLuong = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvHangHoa = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHangHoa).BeginInit();
            SuspendLayout();
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Location = new Point(37, 20);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(54, 15);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã hàng";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(36, 65);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(56, 15);
            lblTen.TabIndex = 1;
            lblTen.Text = "Tên hàng";
            // 
            // lblGia
            // 
            lblGia.AutoSize = true;
            lblGia.Location = new Point(40, 110);
            lblGia.Name = "lblGia";
            lblGia.Size = new Size(48, 15);
            lblGia.TabIndex = 2;
            lblGia.Text = "Đơn giá";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(37, 155);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(54, 15);
            lblSoLuong.TabIndex = 3;
            lblSoLuong.Text = "Số lượng";
            // 
            // txtMa
            // 
            txtMa.Location = new Point(107, 12);
            txtMa.Name = "txtMa";
            txtMa.Size = new Size(177, 23);
            txtMa.TabIndex = 4;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(107, 57);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(177, 23);
            txtTen.TabIndex = 5;
            // 
            // txtGia
            // 
            txtGia.Location = new Point(107, 102);
            txtGia.Name = "txtGia";
            txtGia.Size = new Size(177, 23);
            txtGia.TabIndex = 6;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(107, 147);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(177, 23);
            txtSoLuong.TabIndex = 7;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(340, 32);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(340, 65);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(340, 98);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(340, 131);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(75, 23);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvHangHoa
            // 
            dgvHangHoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHangHoa.Location = new Point(22, 210);
            dgvHangHoa.Name = "dgvHangHoa";
            dgvHangHoa.Size = new Size(750, 228);
            dgvHangHoa.TabIndex = 12;
            dgvHangHoa.CellClick += dgvHangHoa_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvHangHoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtSoLuong);
            Controls.Add(txtGia);
            Controls.Add(txtTen);
            Controls.Add(txtMa);
            Controls.Add(lblSoLuong);
            Controls.Add(lblGia);
            Controls.Add(lblTen);
            Controls.Add(lblMa);
            Name = "Form1";
            Text = "Form1";
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHangHoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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
    }
}
