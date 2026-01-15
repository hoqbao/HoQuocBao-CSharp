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
    public partial class QLSV : Form
    {
        // Biến toàn cục để đánh số thứ tự sinh viên (1, 2, 3...)
        int soThuTu = 1;

        public QLSV()
        {
            InitializeComponent();
        }

        private void QLSV_Load(object sender, EventArgs e)
        {
            // Thiết lập mặc định khi mở form
            rbNam.Checked = true; // Mặc định chọn Nam
            cboKhoa.SelectedIndex = 0; // Mặc định chọn khoa đầu tiên trong danh sách
        }

        // Sự kiện khi nhấn nút THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra nếu người dùng chưa nhập tên
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            // 2. Lấy dữ liệu từ các điều khiển (Controls)
            string hoTen = txtHoTen.Text.Trim();
            string ngaySinh = dtpNgaySinh.Value.ToString("dd/MM/yyyy");
            string gioiTinh = rbNam.Checked ? "Nam" : "Nữ";
            string khoa = cboKhoa.Text;

            // 3. Tạo chuỗi thông tin định dạng theo mẫu
            // \r\n là ký tự xuống dòng trong TextBox
            string thongTin = $"{soThuTu}.{hoTen}\r\n" +
                              $"  -Giới tính: {gioiTinh}\r\n" +
                              $"  -Ngày Sinh:{ngaySinh}\r\n" +
                              $"  -Khoa: {khoa}\r\n";

            // 4. Hiển thị lên ô Trạng thái (dùng AppendText để không bị mất dữ liệu cũ)
            txtKetQua.AppendText(thongTin);

            // 5. Chuẩn bị cho lượt nhập tiếp theo
            soThuTu++; // Tăng số thứ tự
            txtHoTen.Clear(); // Xóa trống ô tên
            txtHoTen.Focus(); // Đưa con trỏ về lại ô tên
        }

        // Sự kiện khi nhấn nút THOÁT
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}