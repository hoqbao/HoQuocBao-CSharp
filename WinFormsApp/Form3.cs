using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WinFormsApp
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Hàm này chạy khi Form bắt đầu mở lên
        }

        // Sự kiện khi nhấn phím (KeyLogger)
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                StreamWriter sw = new StreamWriter(@"D:\Key_Logger.txt", true);
                sw.Write(e.KeyCode + " ");
                sw.Close();
            }
            catch (Exception ex)
            {
                // Bỏ qua hoặc hiện lỗi nếu cần
            }
        }

        // --- XỬ LÝ NÚT OK (Đã sửa logic Trạng thái vào đây) ---
        private void bt_OK_Click_1(object sender, EventArgs e)
        {
            // 1. Lấy Tên
            string ten = textBox1.Text;

            // 2. Lấy Số
            string so = numericUpDown1.Value.ToString();

            // 3. XỬ LÝ TRẠNG THÁI (Gộp logic CheckBox và RadioButton)
            string trangThai = "";
            if (checkBox1.Checked && radioButton1.Checked)
            {
                trangThai = "Đã chọn cả CheckBox và RadioButton";
            }
            else if (checkBox1.Checked)
            {
                trangThai = "Chỉ chọn CheckBox";
            }
            else if (radioButton1.Checked)
            {
                trangThai = "Chỉ chọn RadioButton";
            }
            else
            {
                trangThai = "Chưa chọn gì cả";
            }

            // 4. Lấy mục trong ComboBox
            string combo = comboBox1.Text;

            // 5. Lấy Ngày tháng
            string ngay = dateTimePicker1.Value.ToString("dd/MM/yyyy");

            // 6. Lấy mục trong ListBox
            string listChon = "";
            if (listBox1.SelectedItem != null)
            {
                listChon = listBox1.SelectedItem.ToString();
            }
            else
            {
                listChon = "Chưa chọn mục nào";
            }

            // --- TỔNG HỢP CHUỖI THÔNG BÁO ---
            string thongBao = "";
            thongBao += "Họ tên: " + ten + "\n";
            thongBao += "Số lượng: " + so + "\n";
            thongBao += "Trạng thái: " + trangThai + "\n";
            //thongBao += "ComboBox: " + combo + "\n";
            thongBao += "Ngày chọn: " + ngay + "\n";
            thongBao += "Mục đã chọn: " + listChon;

            // --- HIỆN THÔNG BÁO ---
            MessageBox.Show(thongBao, "Kết quả nhập liệu");
        }

        // --- XỬ LÝ NÚT CANCEL (Thoát) ---
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Các hàm rác (để lại để tránh lỗi Designer nếu bạn lỡ click nhầm)
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void bt_OK_Click(object sender, EventArgs e) { }
    }
}