using System;
using System.Collections;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form13 : Form
    {
        public Form13()
        {
            InitializeComponent();
        }

        public ArrayList GetData()
        {
            ArrayList lst = new ArrayList();
            lst.Add(new Faculty { Id = "K01", Name = "Công nghệ thông tin", Quantity = 1200 });
            lst.Add(new Faculty { Id = "K02", Name = "Quản trị kinh doanh", Quantity = 4200 });
            lst.Add(new Faculty { Id = "K03", Name = "Kế toán tài chính", Quantity = 5200 });
            return lst;
        }

        // ĐỔI TÊN HÀM NÀY CHO TRÙNG VỚI FORM CỦA BẠN
        private void Form13_Load(object sender, EventArgs e)
        {
            cb_Faculty.DataSource = GetData();
            cb_Faculty.DisplayMember = "Name";
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            cb_Faculty.ValueMember = "Name";
            tbDisplay.Text = "Khoa đã chọn: " + cb_Faculty.SelectedValue.ToString();
        }

        private void cb_Faculty_SelectedValueChanged(object sender, EventArgs e)
        {
            cb_Faculty.ValueMember = "Id";
            if (cb_Faculty.SelectedValue != null)
                tbDisplay.Text = "Mã khoa: " + cb_Faculty.SelectedValue.ToString();
        }

        private void btClear_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}