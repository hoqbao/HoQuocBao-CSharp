namespace WinFormsApp
{
    partial class Form5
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
            label2 = new Label();
            txtNamSinh = new TextBox();
            txtSDT = new TextBox();
            txtdongy = new Button();
            txtthoat = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(284, 64);
            label1.Name = "label1";
            label1.Size = new Size(44, 21);
            label1.TabIndex = 0;
            label1.Text = "Năm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(284, 137);
            label2.Name = "label2";
            label2.Size = new Size(101, 21);
            label2.TabIndex = 1;
            label2.Text = "Số điện thoại";
            // 
            // txtNamSinh
            // 
            txtNamSinh.Location = new Point(284, 88);
            txtNamSinh.MaxLength = 4;
            txtNamSinh.Name = "txtNamSinh";
            txtNamSinh.Size = new Size(176, 23);
            txtNamSinh.TabIndex = 2;
            txtNamSinh.TextChanged += textBox1_TextChanged;
            txtNamSinh.KeyPress += txtNamSinh_KeyPress_1;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(284, 161);
            txtSDT.MaxLength = 10;
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(176, 23);
            txtSDT.TabIndex = 3;
            txtSDT.KeyPress += txtSDT_KeyPress_1;
            // 
            // txtdongy
            // 
            txtdongy.Location = new Point(654, 390);
            txtdongy.Name = "txtdongy";
            txtdongy.Size = new Size(75, 23);
            txtdongy.TabIndex = 4;
            txtdongy.Text = "Đồng ý";
            txtdongy.UseVisualStyleBackColor = true;
            txtdongy.Click += txtdongy_Click;
            // 
            // txtthoat
            // 
            txtthoat.Location = new Point(548, 390);
            txtthoat.Name = "txtthoat";
            txtthoat.Size = new Size(75, 23);
            txtthoat.TabIndex = 5;
            txtthoat.Text = "Thoát";
            txtthoat.UseVisualStyleBackColor = true;
            txtthoat.Click += txtthoat_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtthoat);
            Controls.Add(txtdongy);
            Controls.Add(txtSDT);
            Controls.Add(txtNamSinh);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form5";
            Text = "Form5";
            Load += Form5_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNamSinh;
        private TextBox txtSDT;
        private Button txtdongy;
        private Button txtthoat;
    }
}