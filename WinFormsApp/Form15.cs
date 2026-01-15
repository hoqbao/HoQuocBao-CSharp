using Microsoft.VisualBasic;
using System;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form15 : Form
    {
        public Form15()
        {
            InitializeComponent();
        }

        // 1. Sự kiện khi nhấn nút OK
        private void btOK_Click(object sender, EventArgs e)
        {
            // Hiển thị ngày dạng đầy đủ (ví dụ: Saturday, September 30, 2017)
            this.Text = dtpDate.Value.ToLongDateString();
        }

        // 2. Sự kiện khi người dùng thay đổi ngày trên lịch
        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            // Hiển thị ngày dạng ngắn gọn (ví dụ: 30/09/2017)
            this.Text = dtpDate.Value.ToShortDateString();
        }
    }
}