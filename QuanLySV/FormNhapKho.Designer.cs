namespace QuanLyKho
{
    partial class FormNhapKho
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
            cbHang = new ComboBox();
            txtSoLuongNhap = new TextBox();
            btnNhap = new Button();
            SuspendLayout();
            // 
            // cbHang
            // 
            cbHang.FormattingEnabled = true;
            cbHang.Location = new Point(262, 114);
            cbHang.Name = "cbHang";
            cbHang.Size = new Size(121, 23);
            cbHang.TabIndex = 0;
            // 
            // txtSoLuongNhap
            // 
            txtSoLuongNhap.Location = new Point(285, 202);
            txtSoLuongNhap.Name = "txtSoLuongNhap";
            txtSoLuongNhap.Size = new Size(100, 23);
            txtSoLuongNhap.TabIndex = 1;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(297, 282);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(75, 23);
            btnNhap.TabIndex = 2;
            btnNhap.Text = "Nhập kho";
            btnNhap.UseVisualStyleBackColor = true;
            // 
            // FormNhapKho
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNhap);
            Controls.Add(txtSoLuongNhap);
            Controls.Add(cbHang);
            Name = "FormNhapKho";
            Text = "FormNhapKho";
            DoubleClick += FormNhapKho_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbHang;
        private TextBox txtSoLuongNhap;
        private Button btnNhap;
    }
}