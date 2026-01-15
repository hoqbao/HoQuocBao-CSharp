using System;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        // --- 1. HÀM DÙNG CHUNG: CHẶN NHẬP CHỮ ---
        private void ChiNhapSo(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép số và phím xóa
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Sự kiện KeyPress của ô Năm Sinh (Kết nối cái này bên giao diện)
        private void txtNamSinh_KeyPress(object sender, KeyPressEventArgs e)
        {
            ChiNhapSo(sender, e);
        }

        // Sự kiện KeyPress của ô SĐT (Kết nối cái này bên giao diện)
        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            ChiNhapSo(sender, e);
        }

        // --- 2. SỰ KIỆN NÚT ĐỒNG Ý (Đã sửa lỗi Label -> TextBox) ---
        private void txtdongy_Click(object sender, EventArgs e)
        {
            // === A. KIỂM TRA NĂM SINH ===
            // SỬA: Dùng txtNamSinh thay vì label1
            if (string.IsNullOrEmpty(txtNamSinh.Text))
            {
                MessageBox.Show("Vui lòng nhập năm sinh!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNamSinh.Focus();
                return;
            }

            int namSinh;
            // SỬA: Lấy dữ liệu từ txtNamSinh
            if (!int.TryParse(txtNamSinh.Text, out namSinh))
            {
                MessageBox.Show("Năm sinh không hợp lệ (Phải là số)!", "Lỗi");
                return;
            }

            int namHienTai = DateTime.Now.Year;

            if (namSinh < 1900 || namSinh > namHienTai)
            {
                MessageBox.Show($"Năm sinh phải từ 1900 đến {namHienTai}!", "Sai năm sinh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNamSinh.Focus();
                return;
            }

            // === B. KIỂM TRA SỐ ĐIỆN THOẠI ===
            // SỬA: Dùng txtSDT thay vì label2
            string sdt = txtSDT.Text;

            if (string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            // Quy định: SĐT phải bắt đầu bằng 0 và đủ 10 số
            if (!sdt.StartsWith("0") || sdt.Length != 10)
            {
                MessageBox.Show("Số điện thoại không đúng!\n(Phải bắt đầu bằng số 0 và có đúng 10 chữ số)", "Sai SĐT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDT.Focus();
                return;
            }

            // === C. THÀNH CÔNG ===
            MessageBox.Show("Dữ liệu hợp lệ!\n- Năm sinh: " + namSinh + "\n- SĐT: " + sdt, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- 3. SỰ KIỆN NÚT THOÁT ---
        private void txtthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- CÁC HÀM RÁC (Giữ lại để không lỗi giao diện, nhưng để trống) ---
        private void Form5_Load(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void btnKiemTra_Click(object sender, EventArgs e) { }
        private void txtNamSinh_KeyPress_1(object sender, KeyPressEventArgs e) { ChiNhapSo(sender, e); } // Đề phòng bạn nối nhầm vào hàm này
        private void txtSDT_KeyPress_1(object sender, KeyPressEventArgs e) { ChiNhapSo(sender, e); }     // Đề phòng bạn nối nhầm vào hàm này
    }
}