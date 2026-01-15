using System;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
        }

        // --- 1. XỬ LÝ NÚT TÍNH TIỀN (btRun) ---
        private void btRun_Click(object sender, EventArgs e)
        {
            string msg = ""; // Lưu tiền tố Ông/Bà
            int disc = 0;    // Lưu giá trị giảm giá

            // Kiểm tra giới tính
            if (rbMale.Checked) msg = "Ông ";
            else if (rbFemale.Checked) msg = "Bà ";

            // Kiểm tra giảm giá
            if (ckDiscount.Checked)
            {
                // Lấy giá trị từ ô nhập tbDiscount, nếu trống thì mặc định là 0
                int.TryParse(tbDiscount.Text, out disc);
            }

            // Hiển thị kết quả (Dùng += để cộng dồn dòng mới nếu muốn)
            tbResult.Text = msg + tbName.Text + " được giảm " + disc.ToString() + "%" + "\r\n";
        }

        // --- 2. XỬ LÝ CHECKBOX GIẢM GIÁ (ckDiscount) ---
        // Sự kiện: CheckedChanged (Bấm đúp vào Checkbox để tạo)
        private void ckDiscount_CheckedChanged(object sender, EventArgs e)
        {
            // Nếu tích chọn thì cho phép nhập số vào ô tbDiscount, ngược lại thì khóa
            if (ckDiscount.Checked)
            {
                tbDiscount.Enabled = true;
            }
            else
            {
                tbDiscount.Enabled = false;
                tbDiscount.Text = "0"; // Reset về 0 khi bỏ chọn
            }
        }

        // --- 3. NÚT THOÁT ---
        private void btExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}