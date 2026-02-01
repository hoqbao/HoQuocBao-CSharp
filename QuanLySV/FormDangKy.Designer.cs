namespace WinFormsApp
{
    partial class FormDangKy
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelMain = new Panel();
            linkLabel1 = new LinkLabel();
            btnDangKy = new Button();
            btnHuy = new Button();
            labelTitle = new Label();
            labelUser = new Label();
            labelPass = new Label();
            labelConfirm = new Label();
            txtUserDK = new TextBox();
            txtPassDK = new TextBox();
            txtConfirmDK = new TextBox();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(linkLabel1);
            panelMain.Controls.Add(btnDangKy);
            panelMain.Controls.Add(btnHuy);
            panelMain.Controls.Add(labelTitle);
            panelMain.Controls.Add(labelUser);
            panelMain.Controls.Add(labelPass);
            panelMain.Controls.Add(labelConfirm);
            panelMain.Controls.Add(txtUserDK);
            panelMain.Controls.Add(txtPassDK);
            panelMain.Controls.Add(txtConfirmDK);
            panelMain.Location = new Point(250, 60);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(300, 330);
            panelMain.TabIndex = 0;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLabel1.Location = new Point(85, 285);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(118, 15);
            linkLabel1.TabIndex = 0;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Tôi đã có tài khoản ?";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // btnDangKy
            // 
            btnDangKy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDangKy.Location = new Point(155, 240);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(115, 30);
            btnDangKy.TabIndex = 1;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.Click += btnDangKy_Click;
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.Location = new Point(30, 240);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(115, 30);
            btnHuy.TabIndex = 2;
            btnHuy.Text = "Hủy";
            btnHuy.Click += btnHuy_Click;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(0, 120, 215);
            labelTitle.Location = new Point(50, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(205, 25);
            labelTitle.TabIndex = 3;
            labelTitle.Text = "ĐĂNG KÝ TÀI KHOẢN";
            // 
            // labelUser
            // 
            labelUser.AutoSize = true;
            labelUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelUser.Location = new Point(30, 70);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(59, 15);
            labelUser.TabIndex = 4;
            labelUser.Text = "Tài khoản";
            // 
            // labelPass
            // 
            labelPass.AutoSize = true;
            labelPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelPass.Location = new Point(30, 125);
            labelPass.Name = "labelPass";
            labelPass.Size = new Size(59, 15);
            labelPass.TabIndex = 5;
            labelPass.Text = "Mật khẩu";
            // 
            // labelConfirm
            // 
            labelConfirm.AutoSize = true;
            labelConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelConfirm.Location = new Point(30, 180);
            labelConfirm.Name = "labelConfirm";
            labelConfirm.Size = new Size(112, 15);
            labelConfirm.TabIndex = 6;
            labelConfirm.Text = "Xác nhận mật khẩu";
            // 
            // txtUserDK
            // 
            txtUserDK.Font = new Font("Segoe UI", 9F);
            txtUserDK.Location = new Point(30, 90);
            txtUserDK.Name = "txtUserDK";
            txtUserDK.Size = new Size(240, 23);
            txtUserDK.TabIndex = 7;
            // 
            // txtPassDK
            // 
            txtPassDK.Font = new Font("Segoe UI", 9F);
            txtPassDK.Location = new Point(30, 145);
            txtPassDK.Name = "txtPassDK";
            txtPassDK.Size = new Size(240, 23);
            txtPassDK.TabIndex = 8;
            txtPassDK.UseSystemPasswordChar = true;
            // 
            // txtConfirmDK
            // 
            txtConfirmDK.Font = new Font("Segoe UI", 9F);
            txtConfirmDK.Location = new Point(30, 200);
            txtConfirmDK.Name = "txtConfirmDK";
            txtConfirmDK.Size = new Size(240, 23);
            txtConfirmDK.TabIndex = 9;
            txtConfirmDK.UseSystemPasswordChar = true;
            // 
            // FormDangKy
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormDangKy";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng ký";
            Load += FormDangKy_Load;
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private LinkLabel linkLabel1;
        private Button btnDangKy;
        private Button btnHuy;
        private Label labelTitle;
        private Label labelUser;
        private Label labelPass;
        private Label labelConfirm;
        private TextBox txtUserDK;
        private TextBox txtPassDK;
        private TextBox txtConfirmDK;
    }
}
