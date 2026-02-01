using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }

        // --- CÁC HÀM CŨ (GIỮ NGUYÊN) ---
        private void txtTaiKhoan_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormDangKy f = new FormDangKy();
            f.ShowDialog();
        }

        private void FormLogin_Load(object sender, EventArgs e) { }

        // ===============================
        // NÚT ĐĂNG NHẬP
        // ===============================
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            var taiKhoanTimThay = KhoDuLieu.DanhSachTaiKhoan
                .FirstOrDefault(x =>
                    x.TenDangNhap == txtTaiKhoan.Text &&
                    x.MatKhau == txtMatKhau.Text);

            if (taiKhoanTimThay != null)
            {
                // ⭐ QUAN TRỌNG: GÁN TÀI KHOẢN ĐĂNG NHẬP
                KhoDuLieu.TaiKhoanDangNhap = taiKhoanTimThay;

                MessageBox.Show("Đăng nhập thành công!");

                this.Hide(); // Ẩn form đăng nhập

                FrmQuanLyKho frmKho = new FrmQuanLyKho();
                frmKho.Show();
            }
            else
            {
                MessageBox.Show(
                    "Sai tài khoản hoặc mật khẩu!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ===============================
        // NÚT THOÁT
        // ===============================
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
