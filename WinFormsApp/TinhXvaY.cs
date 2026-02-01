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
    public partial class TinhXvaY : Form
    {
        public TinhXvaY()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy giá trị từ TextBox và chuyển sang kiểu số (double)
                double x = double.Parse(txtSoX.Text);
                double y = double.Parse(txtSoY.Text);

                // 2. Tính toán
                double tong = x + y;

                // 3. Hiển thị kết quả ra ô TextBox kết quả
                txtKetQua.Text = tong.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ vào ô x và y!");
            }
        }


        private void btnNhan_Click(object sender, EventArgs e)
        {
            try
            {
                double x = double.Parse(txtSoX.Text);
                double y = double.Parse(txtSoY.Text);
                double tich = x * y;
                txtKetQua.Text = tich.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ!");
            }
        }

        private void TinhXvaY_Load(object sender, EventArgs e)
        {

        }
    }
}
