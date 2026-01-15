namespace WinFormsApp
{
    partial class TinhXvaY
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
            txtSoY = new TextBox();
            txtSoX = new TextBox();
            button1 = new Button();
            button2 = new Button();
            txtKetQua = new TextBox();
            label3 = new Label();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(271, 132);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 0;
            label1.Text = "Số x";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(271, 170);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 1;
            label2.Text = "Số y";
            // 
            // txtSoY
            // 
            txtSoY.Location = new Point(323, 162);
            txtSoY.Name = "txtSoY";
            txtSoY.Size = new Size(190, 23);
            txtSoY.TabIndex = 2;
            // 
            // txtSoX
            // 
            txtSoX.Location = new Point(323, 124);
            txtSoX.Name = "txtSoX";
            txtSoX.Size = new Size(190, 23);
            txtSoX.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(274, 240);
            button1.Name = "button1";
            button1.Size = new Size(62, 23);
            button1.TabIndex = 4;
            button1.Text = "Cộng";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnCong_Click;
            // 
            // button2
            // 
            button2.Location = new Point(358, 240);
            button2.Name = "button2";
            button2.Size = new Size(62, 23);
            button2.TabIndex = 5;
            button2.Text = "Nhân";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnNhan_Click;
            // 
            // txtKetQua
            // 
            txtKetQua.Location = new Point(323, 200);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.Size = new Size(190, 23);
            txtKetQua.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(271, 208);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 6;
            label3.Text = "Kết quả";
            // 
            // button3
            // 
            button3.Location = new Point(442, 240);
            button3.Name = "button3";
            button3.Size = new Size(62, 23);
            button3.TabIndex = 8;
            button3.Text = "Thoát";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // TinhXvaY
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(txtKetQua);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtSoX);
            Controls.Add(txtSoY);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "TinhXvaY";
            Text = "ARTICLE06";
            Load += TinhXvaY_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtSoY;
        private TextBox txtSoX;
        private Button button1;
        private Button button2;
        private TextBox txtKetQua;
        private Label label3;
        private Button button3;
    }
}