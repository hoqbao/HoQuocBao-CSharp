using System;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        // 1. Nút "Tính x và Y"
        private void btnXY_Click(object sender, EventArgs e)
        {
            TinhXvaY frm = new TinhXvaY();
            frm.ShowDialog();
        }

        // 2. Nút "Máy tính"
        private void button2_Click(object sender, EventArgs e)
        {
            MayTinh frm = new MayTinh();
            frm.ShowDialog();
        }

        // 3. Nút "QL Sinh Viên"
        private void button3_Click(object sender, EventArgs e)
        {
            QLSV frm = new QLSV();
            frm.ShowDialog();
        }


        // 5. Nút "Nhật Ký"

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            frm.ShowDialog();
        }

        //// 6. Nút "Bài 4"

        private void button6_Click(object sender, EventArgs e)
        {
            Form4 frm = new Form4();
            frm.ShowDialog();

        }

        private void Menu_Load(object sender, EventArgs e)
        {
            // Để trống cũng được, chủ yếu để giao diện tìm thấy hàm này là hết lỗi
        }


        private void button7_Click_1(object sender, EventArgs e)
        {
            Form5 frm = new Form5();
            frm.ShowDialog();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.ShowDialog();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.ShowDialog();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form9 frm = new Form9();
            frm.ShowDialog();

        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form10 frm = new Form10();
            frm.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form12 frm = new Form12();
            frm.ShowDialog();

        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form13 frm = new Form13();
            frm.ShowDialog();

        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form14 frm = new Form14();
            frm.ShowDialog();

        }

        private void button13_Click(object sender, EventArgs e)
        {
            Form15 frm = new Form15();
            frm.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Form17 frm = new Form17();
            frm.ShowDialog();
        }
    }
}