namespace QuanLyKho
{
    partial class FrmXuatHoaDon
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
            cboHoaDon = new ComboBox();
            btnXuatExcel = new Button();
            btnQuayLai = new Button();
            dgvHoaDon = new DataGridView();
            btnThoat = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(315, 9);
            label1.Name = "label1";
            label1.Size = new Size(158, 25);
            label1.TabIndex = 0;
            label1.Text = "XUẤT HÓA ĐƠN";
            label1.Click += label1_Click;
            // 
            // cboHoaDon
            // 
            cboHoaDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cboHoaDon.FormattingEnabled = true;
            cboHoaDon.Location = new Point(29, 59);
            cboHoaDon.Name = "cboHoaDon";
            cboHoaDon.Size = new Size(121, 23);
            cboHoaDon.TabIndex = 1;
            cboHoaDon.Text = "Chọn hóa đơn";
            cboHoaDon.SelectedIndexChanged += cboHoaDon_SelectedIndexChanged;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = Color.Lime;
            btnXuatExcel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXuatExcel.Location = new Point(29, 402);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(93, 23);
            btnXuatExcel.TabIndex = 2;
            btnXuatExcel.Text = "Xuất file";
            btnXuatExcel.UseVisualStyleBackColor = false;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnQuayLai
            // 
            btnQuayLai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuayLai.Location = new Point(552, 402);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.Size = new Size(93, 23);
            btnQuayLai.TabIndex = 3;
            btnQuayLai.Text = "Quay lại";
            btnQuayLai.UseVisualStyleBackColor = true;
            btnQuayLai.Click += btnQuayLai_Click;
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDon.Location = new Point(29, 101);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.Size = new Size(729, 280);
            dgvHoaDon.TabIndex = 4;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThoat.Location = new Point(665, 402);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(93, 23);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DodgerBlue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 40);
            panel1.TabIndex = 6;
            // 
            // FrmXuatHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnQuayLai);
            Controls.Add(btnXuatExcel);
            Controls.Add(cboHoaDon);
            Controls.Add(dgvHoaDon);
            Controls.Add(panel1);
            Name = "FrmXuatHoaDon";
            Text = "FrmXuatHoaDon";
            Load += FrmXuatHoaDon_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private ComboBox cboHoaDon;
        private Button btnXuatExcel;
        private Button btnQuayLai;
        private DataGridView dgvHoaDon;
        private Button btnThoat;
        private Panel panel1;
    }
}