namespace WinFormsApp
{
    partial class FormDangKy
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
            linkLabel1 = new LinkLabel();
            btnDangKy = new Button();
            btnHuy = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtPassDK = new TextBox();
            txtUserDK = new TextBox();
            label4 = new Label();
            txtConfirmDK = new TextBox();
            SuspendLayout();
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(333, 335);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(115, 15);
            linkLabel1.TabIndex = 15;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Tôi đã có tài khoản ?";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // btnDangKy
            // 
            btnDangKy.Location = new Point(400, 306);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(75, 23);
            btnDangKy.TabIndex = 14;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = true;
            btnDangKy.Click += btnDangKy_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(319, 306);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(75, 23);
            btnHuy.TabIndex = 13;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(307, 74);
            label3.Name = "label3";
            label3.Size = new Size(174, 25);
            label3.TabIndex = 12;
            label3.Text = "Đăng ký tài khoản";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(315, 190);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 11;
            label2.Text = "Mật khẩu";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(315, 132);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 10;
            label1.Text = "Tài khoản";
            // 
            // txtPassDK
            // 
            txtPassDK.Location = new Point(315, 208);
            txtPassDK.Name = "txtPassDK";
            txtPassDK.Size = new Size(160, 23);
            txtPassDK.TabIndex = 9;
            // 
            // txtUserDK
            // 
            txtUserDK.Location = new Point(315, 150);
            txtUserDK.Name = "txtUserDK";
            txtUserDK.Size = new Size(160, 23);
            txtUserDK.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(315, 246);
            label4.Name = "label4";
            label4.Size = new Size(109, 15);
            label4.TabIndex = 17;
            label4.Text = "Xác nhận mật khẩu";
            // 
            // txtConfirmDK
            // 
            txtConfirmDK.Location = new Point(315, 264);
            txtConfirmDK.Name = "txtConfirmDK";
            txtConfirmDK.Size = new Size(160, 23);
            txtConfirmDK.TabIndex = 16;
            // 
            // FormDangKy
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(txtConfirmDK);
            Controls.Add(linkLabel1);
            Controls.Add(btnDangKy);
            Controls.Add(btnHuy);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPassDK);
            Controls.Add(txtUserDK);
            Name = "FormDangKy";
            Text = "FormDangKy";
            Load += FormDangKy_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkLabel1;
        private Button btnDangKy;
        private Button btnHuy;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtPassDK;
        private TextBox txtUserDK;
        private Label label4;
        private TextBox txtConfirmDK;
    }
}