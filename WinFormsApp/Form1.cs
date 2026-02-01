using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Sự kiện chạy khi bạn thả chuột sau khi thay đổi kích thước form
        private void Form1_ResizeEnd(object sender, EventArgs e)
        {
            // Lấy chiều rộng hiện tại
            int width = this.Size.Width;
            // Lấy chiều cao hiện tại
            int height = this.Size.Height;

            // Gán vào tiêu đề form (Text)
            this.Text = width.ToString() + " - " + height.ToString();
        }

        // Sự kiện chạy ngay khi Form vừa mở lên
        private void Form1_Load(object sender, EventArgs e)
        {
            // Code y hệt ở trên để hiển thị số ngay khi mở
            int width = this.Size.Width;
            int height = this.Size.Height;

            this.Text = width.ToString() + " - " + height.ToString();
        }
    }
}