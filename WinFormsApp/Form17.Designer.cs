namespace WinFormsApp
{
    partial class Form17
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
            lbSong = new ListBox();
            lbFavorite = new ListBox();
            btSelect = new Button();
            btDeselect = new Button();
            btSelectAll = new Button();
            btDeselectAll = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // lbSong
            // 
            lbSong.FormattingEnabled = true;
            lbSong.ItemHeight = 15;
            lbSong.Items.AddRange(new object[] { "Giấc mơ Chapi", "Đôi mắt Pleiku", "Em muốn sống bên anh trọn đời", "H'Zen Lên Rẫy", "Còn thương nhau thì về Buôn Mê Thuột", "Ly cà phê Ban Mê", "Đi tìm lời ru mặt trời" });
            lbSong.Location = new Point(62, 73);
            lbSong.Name = "lbSong";
            lbSong.Size = new Size(231, 259);
            lbSong.TabIndex = 0;
            // 
            // lbFavorite
            // 
            lbFavorite.FormattingEnabled = true;
            lbFavorite.ItemHeight = 15;
            lbFavorite.Location = new Point(394, 73);
            lbFavorite.Name = "lbFavorite";
            lbFavorite.Size = new Size(231, 259);
            lbFavorite.TabIndex = 1;
            // 
            // btSelect
            // 
            btSelect.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btSelect.Location = new Point(309, 126);
            btSelect.Name = "btSelect";
            btSelect.Size = new Size(75, 23);
            btSelect.TabIndex = 2;
            btSelect.Text = ">";
            btSelect.UseVisualStyleBackColor = true;
            btSelect.Click += btSelect_Click;
            // 
            // btDeselect
            // 
            btDeselect.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btDeselect.Location = new Point(309, 165);
            btDeselect.Name = "btDeselect";
            btDeselect.Size = new Size(75, 23);
            btDeselect.TabIndex = 3;
            btDeselect.Text = "<";
            btDeselect.UseVisualStyleBackColor = true;
            btDeselect.Click += btDeselect_Click;
            // 
            // btSelectAll
            // 
            btSelectAll.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btSelectAll.Location = new Point(309, 204);
            btSelectAll.Name = "btSelectAll";
            btSelectAll.Size = new Size(75, 23);
            btSelectAll.TabIndex = 4;
            btSelectAll.Text = ">>";
            btSelectAll.UseVisualStyleBackColor = true;
            btSelectAll.Click += btSelectAll_Click;
            // 
            // btDeselectAll
            // 
            btDeselectAll.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btDeselectAll.Location = new Point(309, 250);
            btDeselectAll.Name = "btDeselectAll";
            btDeselectAll.Size = new Size(75, 23);
            btDeselectAll.TabIndex = 5;
            btDeselectAll.Text = "<<";
            btDeselectAll.UseVisualStyleBackColor = true;
            btDeselectAll.Click += btDeselectAll_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(70, 48);
            label1.Name = "label1";
            label1.Size = new Size(63, 21);
            label1.TabIndex = 6;
            label1.Text = "Bài hát";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(402, 48);
            label2.Name = "label2";
            label2.Size = new Size(130, 21);
            label2.TabIndex = 7;
            label2.Text = "Bài hát ưa thích";
            // 
            // Form17
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(702, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btDeselectAll);
            Controls.Add(btSelectAll);
            Controls.Add(btDeselect);
            Controls.Add(btSelect);
            Controls.Add(lbFavorite);
            Controls.Add(lbSong);
            Name = "Form17";
            Text = "Form17";
            Load += Form17_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lbSong;
        private ListBox lbFavorite;
        private Button btSelect;
        private Button btDeselect;
        private Button btSelectAll;
        private Button btDeselectAll;
        private Label label1;
        private Label label2;
    }
}