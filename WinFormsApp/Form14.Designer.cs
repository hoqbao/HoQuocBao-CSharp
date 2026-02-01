namespace WinFormsApp
{
    partial class Form14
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
            tbName = new TextBox();
            groupBox1 = new GroupBox();
            rbFemale = new RadioButton();
            rbMale = new RadioButton();
            ckDiscount = new CheckBox();
            tbResult = new TextBox();
            btRun = new Button();
            btExit = new Button();
            tbDiscount = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tbName
            // 
            tbName.Location = new Point(137, 47);
            tbName.Name = "tbName";
            tbName.Size = new Size(220, 23);
            tbName.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbFemale);
            groupBox1.Controls.Add(rbMale);
            groupBox1.Location = new Point(137, 99);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(220, 79);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Giới tính";
            // 
            // rbFemale
            // 
            rbFemale.AutoSize = true;
            rbFemale.Location = new Point(143, 37);
            rbFemale.Name = "rbFemale";
            rbFemale.Size = new Size(41, 19);
            rbFemale.TabIndex = 1;
            rbFemale.TabStop = true;
            rbFemale.Text = "Nữ";
            rbFemale.UseVisualStyleBackColor = true;
            // 
            // rbMale
            // 
            rbMale.AutoSize = true;
            rbMale.Location = new Point(32, 37);
            rbMale.Name = "rbMale";
            rbMale.Size = new Size(51, 19);
            rbMale.TabIndex = 0;
            rbMale.TabStop = true;
            rbMale.Text = "Nam";
            rbMale.UseVisualStyleBackColor = true;
            // 
            // ckDiscount
            // 
            ckDiscount.AutoSize = true;
            ckDiscount.Location = new Point(137, 201);
            ckDiscount.Name = "ckDiscount";
            ckDiscount.Size = new Size(73, 19);
            ckDiscount.TabIndex = 2;
            ckDiscount.Text = "Giảm giá";
            ckDiscount.UseVisualStyleBackColor = true;
            // 
            // tbResult
            // 
            tbResult.Location = new Point(137, 238);
            tbResult.Multiline = true;
            tbResult.Name = "tbResult";
            tbResult.Size = new Size(220, 103);
            tbResult.TabIndex = 4;
            // 
            // btRun
            // 
            btRun.Location = new Point(282, 364);
            btRun.Name = "btRun";
            btRun.Size = new Size(75, 23);
            btRun.TabIndex = 5;
            btRun.Text = "Tính tiền";
            btRun.UseVisualStyleBackColor = true;
            btRun.Click += btRun_Click;
            // 
            // btExit
            // 
            btExit.Location = new Point(192, 364);
            btExit.Name = "btExit";
            btExit.Size = new Size(75, 23);
            btExit.TabIndex = 6;
            btExit.Text = "Thoát";
            btExit.UseVisualStyleBackColor = true;
            btExit.Click += btExit_Click;
            // 
            // tbDiscount
            // 
            tbDiscount.Location = new Point(230, 199);
            tbDiscount.Name = "tbDiscount";
            tbDiscount.Size = new Size(127, 23);
            tbDiscount.TabIndex = 7;
            // 
            // Form14
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(559, 450);
            Controls.Add(tbDiscount);
            Controls.Add(btExit);
            Controls.Add(btRun);
            Controls.Add(tbResult);
            Controls.Add(ckDiscount);
            Controls.Add(groupBox1);
            Controls.Add(tbName);
            Name = "Form14";
            Text = "Form14";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbName;
        private GroupBox groupBox1;
        private RadioButton rbFemale;
        private RadioButton rbMale;
        private CheckBox ckDiscount;
        private TextBox tbResult;
        private Button btRun;
        private Button btExit;
        private TextBox tbDiscount;
    }
}