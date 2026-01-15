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
    public partial class MayTinh : Form
    {
        double resultValue = 0;
        string operationPerformed = "";
        bool isOperationPerformed = false;

        public MayTinh()
        {
            InitializeComponent();
        }

        // 1. Nhập số (0-9) và dấu chấm
        private void button_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            // Nếu màn hình đang là 0 hoặc vừa ấn phép tính xong thì xóa màn hình đi để nhập số mới
            if ((txtDisplay.Text == "0") || (isOperationPerformed))
                txtDisplay.Clear();

            isOperationPerformed = false;

            // Kiểm tra dấu chấm (chỉ cho phép 1 dấu chấm)
            if (button.Text == ".")
            {
                if (!txtDisplay.Text.Contains("."))
                    txtDisplay.Text = txtDisplay.Text + button.Text;
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + button.Text;
            }
        }

        // 2. Các phép tính (+, -, *, /)
        private void operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            // Nếu ô nhập liệu khác rỗng thì mới lưu giá trị
            if (!string.IsNullOrEmpty(txtDisplay.Text))
            {
                operationPerformed = button.Text;
                // Chuyển đổi an toàn (TryParse) tránh lỗi nếu ô nhập liệu bị lỗi
                double.TryParse(txtDisplay.Text, out resultValue);
                isOperationPerformed = true;
            }
        }

        // 3. Nút Bằng (=)
        private void btnEquals_Click(object sender, EventArgs e)
        {
            double secondNum;
            // Chuyển đổi số thứ 2, nếu lỗi thì coi như là 0
            if (!double.TryParse(txtDisplay.Text, out secondNum)) return;

            switch (operationPerformed)
            {
                case "+":
                    txtDisplay.Text = (resultValue + secondNum).ToString();
                    break;
                case "-":
                    txtDisplay.Text = (resultValue - secondNum).ToString();
                    break;
                case "*":
                    txtDisplay.Text = (resultValue * secondNum).ToString();
                    break;
                case "/":
                    if (secondNum != 0)
                        txtDisplay.Text = (resultValue / secondNum).ToString();
                    else
                        MessageBox.Show("Không thể chia cho 0");
                    break;
                default:
                    break;
            }

            // Lưu lại kết quả để tính tiếp nếu cần
            double.TryParse(txtDisplay.Text, out resultValue);
            operationPerformed = "";
        }

        // 4. Nút CE (Clear Entry - Xóa số đang nhập)
        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }

        // 5. Nút C (Clear All - Xóa hết)
        private void btnC_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            resultValue = 0;
            operationPerformed = "";
            isOperationPerformed = false;
        }

        // 6. [MỚI] Nút Đổi Dấu (+/-) -> ĐỂ TẠO SỐ ÂM
        // Bạn cần tạo nút này bên giao diện và kết nối vào hàm này
        private void btnDoiDau_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDisplay.Text) && txtDisplay.Text != "0")
            {
                double val;
                if (double.TryParse(txtDisplay.Text, out val))
                {
                    // Nhân với -1 để đổi từ dương sang âm và ngược lại
                    val = val * -1;
                    txtDisplay.Text = val.ToString();
                }
            }
        }

        // Các hàm rác do click nhầm (giữ lại để không lỗi designer)
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void button29_Click(object sender, EventArgs e) { }
        private void txtDisplay_TextChanged(object sender, EventArgs e) { }
        private void MayTinh_Load(object sender, EventArgs e) { }
    }
}