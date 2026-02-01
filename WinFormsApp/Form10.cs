using System;
using System.Windows.Forms;
using System.Globalization; 

namespace WinFormsApp
{
    public partial class Form10 : Form
    {
        decimal workingMemory = 0;
        string opr = "";
        bool isCalculated = false;

        public Form10()
        {
            InitializeComponent();
        }

        private void EnterNumber(string number)
        {
            if (isCalculated)
            {
                tbDisplay.Text = number;
                isCalculated = false;
            }
            else
            {
                tbDisplay.Text += number;
            }
        }

        private void bt0_Click(object sender, EventArgs e) => EnterNumber("0");
        private void bt1_Click(object sender, EventArgs e) => EnterNumber("1");
        private void bt2_Click(object sender, EventArgs e) => EnterNumber("2");
        private void bt3_Click(object sender, EventArgs e) => EnterNumber("3");

        private void btDot_Click(object sender, EventArgs e)
        {
            if (isCalculated)
            {
                tbDisplay.Text = "0.";
                isCalculated = false;
                return;
            }
            if (!tbDisplay.Text.Contains("."))
            {
                tbDisplay.Text += ".";
            }
        }

        // --- SỬA LẠI PHẦN PARSE SỐ Ở CÁC NÚT PHÉP TÍNH ---
        private void btPlus_Click(object sender, EventArgs e)
        {
            // Thêm NumberStyles và CultureInfo.InvariantCulture để đọc đúng dấu chấm
            if (decimal.TryParse(tbDisplay.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
            {
                opr = "+";
                workingMemory = val;
                tbDisplay.Clear();
                isCalculated = false;
            }
        }

        private void btMul_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(tbDisplay.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
            {
                opr = "*";
                workingMemory = val;
                tbDisplay.Clear();
                isCalculated = false;
            }
        }

        // --- SỬA LẠI NÚT BẰNG ĐỂ HIỂN THỊ ĐÚNG DẤU CHẤM ---
        private void btEquals_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(tbDisplay.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal secondValue))
            {
                decimal result = 0;

                if (opr == "+")
                {
                    result = workingMemory + secondValue;
                }
                else if (opr == "*")
                {
                    result = workingMemory * secondValue;
                }

                // Hiển thị kết quả dùng InvariantCulture để luôn hiện dấu chấm thay vì dấu phẩy
                tbDisplay.Text = result.ToString(CultureInfo.InvariantCulture);

                isCalculated = true;
                opr = "";
            }
        }
    }
}