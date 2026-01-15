using System;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }

        // --- CÁC HÀM CŨ (Cứ để nguyên để tránh lỗi Designer) ---
        private void txtTaiKhoan_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form đăng ký lên
            FormDangKy f = new FormDangKy();
            f.ShowDialog(); // ShowDialog giúp chặn không cho bấm vào form cũ khi chưa xong form mới
        }
        private void FormLogin_Load(object sender, EventArgs e) { }

        // --- PHẦN CODE QUAN TRỌNG CẦN THÊM VÀO DƯỚI ĐÂY ---

        // 1. Code cho nút Đăng Nhập
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // Tìm trong danh sách xem có tài khoản nào khớp Tên và Mật khẩu không
            // Dùng hàm FirstOrDefault của LINQ
            var taiKhoanTimThay = KhoDuLieu.DanhSachTaiKhoan
                                  .FirstOrDefault(x => x.TenDangNhap == txtTaiKhoan.Text && x.MatKhau == txtMatKhau.Text);

            if (taiKhoanTimThay != null)
            {
                MessageBox.Show("Đăng nhập thành công!");

                QuanLyKho frmKho = new QuanLyKho();
                frmKho.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. Code cho nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}