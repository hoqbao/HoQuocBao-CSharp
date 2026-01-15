using System;
using System.Linq; // Cần cái này để kiểm tra trùng
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class FormDangKy : Form
    {
        public FormDangKy()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra rỗng
            if (string.IsNullOrEmpty(txtUserDK.Text) || string.IsNullOrEmpty(txtPassDK.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // 2. Kiểm tra mật khẩu xác nhận có khớp không
            if (txtPassDK.Text != txtConfirmDK.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Kiểm tra tên tài khoản đã tồn tại chưa
            bool daTonTai = KhoDuLieu.DanhSachTaiKhoan.Any(x => x.TenDangNhap == txtUserDK.Text);
            if (daTonTai)
            {
                MessageBox.Show("Tên tài khoản này đã có người dùng!", "Lỗi");
                return;
            }

            // 4. Nếu ổn hết -> Tạo tài khoản mới và lưu vào KhoDuLieu
            TaiKhoan tkMoi = new TaiKhoan();
            tkMoi.TenDangNhap = txtUserDK.Text;
            tkMoi.MatKhau = txtPassDK.Text;

            KhoDuLieu.DanhSachTaiKhoan.Add(tkMoi);

            MessageBox.Show("Đăng ký thành công! Mời bạn đăng nhập.");
            this.Close(); // Đóng form đăng ký để quay lại form đăng nhập
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void FormDangKy_Load(object sender, EventArgs e)
        {

        }
    }
}