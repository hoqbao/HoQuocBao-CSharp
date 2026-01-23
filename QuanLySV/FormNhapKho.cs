using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WinFormsApp;

namespace QuanLyKho
{
    public partial class FormNhapKho : Form
    {
        // 1️⃣ Lưu danh sách hàng hóa dùng chung
        List<HangHoa> khoHang;

        // 2️⃣ Constructor nhận dữ liệu từ form quản lý kho
        public FormNhapKho(List<HangHoa> data)
        {
            InitializeComponent();
            khoHang = data;
        }

        // 3️⃣ Khi form load → đổ dữ liệu vào ComboBox
        private void FormNhapKho_Load(object sender, EventArgs e)
        {
            cbHang.DataSource = khoHang;
            cbHang.DisplayMember = "TenHang";
            cbHang.ValueMember = "MaHang";
        }

        // 4️⃣ Xử lý nút Nhập kho
        private void btnNhap_Click(object sender, EventArgs e)
        {
            if (cbHang.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn hàng");
                return;
            }

            if (!int.TryParse(txtSoLuongNhap.Text, out int soLuongNhap) || soLuongNhap <= 0)
            {
                MessageBox.Show("Số lượng nhập không hợp lệ");
                return;
            }

            HangHoa hang = cbHang.SelectedItem as HangHoa;
            hang.SoLuong += soLuongNhap;

            MessageBox.Show("Nhập kho thành công!");
            this.Close();
        }
    }
}
