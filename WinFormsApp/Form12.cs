using System;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        // 1. Khi Form load lên, tự động chọn mục thứ 3 (Index = 2)
        private void Form12_Load(object sender, EventArgs e)
        {
            // Kiểm tra xem combo đã có dữ liệu chưa để tránh lỗi
            if (cb_Faculty.Items.Count > 2)
            {
                cb_Faculty.SelectedIndex = 2;
            }
        }

        // 2. Sự kiện khi nhấn nút OK (Trong code cũ của bạn là button1_Click)
        private void btOK_Click(object sender, EventArgs e)
        {
            if (cb_Faculty.SelectedItem != null)
            {
                string item = cb_Faculty.SelectedItem.ToString();
                tbDisplay.Text = "Bạn là sinh viên khoa : " + item;
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một khoa!");
            }
        }

        // 3. Sự kiện khi thay đổi lựa chọn trong ComboBox
        private void cb_Faculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = cb_Faculty.SelectedIndex;
            tbDisplay.Text = "Bạn đã chọn khoa thứ: " + index.ToString();
        }

        // 4. Sự kiện nút Clear (Sửa lại từ this.Close thành xóa nội dung)
        private void btClear_Click(object sender, EventArgs e)
        {
            tbDisplay.Clear();           // Xóa chữ trong TextBox
            cb_Faculty.SelectedIndex = -1; // Bỏ chọn trong ComboBox
        }
    }
}