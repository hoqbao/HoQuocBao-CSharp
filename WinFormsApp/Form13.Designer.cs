namespace WinFormsApp
{
    partial class Form13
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
            btClear = new Button();
            btOK = new Button();
            tbDisplay = new TextBox();
            cb_Faculty = new ComboBox();
            SuspendLayout();
            // 
            // btClear
            // 
            btClear.Location = new Point(391, 307);
            btClear.Name = "btClear";
            btClear.Size = new Size(75, 23);
            btClear.TabIndex = 7;
            btClear.Text = "Hủy";
            btClear.UseVisualStyleBackColor = true;
            btClear.Click += btClear_Click;
            // 
            // btOK
            // 
            btOK.Location = new Point(485, 307);
            btOK.Name = "btOK";
            btOK.Size = new Size(75, 23);
            btOK.TabIndex = 6;
            btOK.Text = "Đồng ý";
            btOK.UseVisualStyleBackColor = true;
            btOK.Click += btOK_Click;
            // 
            // tbDisplay
            // 
            tbDisplay.Location = new Point(224, 134);
            tbDisplay.Multiline = true;
            tbDisplay.Name = "tbDisplay";
            tbDisplay.Size = new Size(213, 114);
            tbDisplay.TabIndex = 5;
            // 
            // cb_Faculty
            // 
            cb_Faculty.FormattingEnabled = true;
            cb_Faculty.Location = new Point(224, 73);
            cb_Faculty.Name = "cb_Faculty";
            cb_Faculty.Size = new Size(213, 23);
            cb_Faculty.TabIndex = 4;
            cb_Faculty.SelectionChangeCommitted += cb_Faculty_SelectedValueChanged;
            // 
            // Form13
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btClear);
            Controls.Add(btOK);
            Controls.Add(tbDisplay);
            Controls.Add(cb_Faculty);
            Name = "Form13";
            Text = "Form13";
            Load += Form13_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btClear;
        private Button btOK;
        private TextBox tbDisplay;
        private ComboBox cb_Faculty;
    }
}