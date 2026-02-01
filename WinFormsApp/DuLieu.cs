using System.Collections.Generic;

namespace WinFormsApp 
{
    // Class đại diện cho 1 tài khoản
    public class TaiKhoan
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
    }

    // Class chứa danh sách tài khoản dùng chung cho toàn bộ ứng dụng
    public static class KhoDuLieu
    {
        // Tạo sẵn danh sách và thêm luôn nick admin
        public static List<TaiKhoan> DanhSachTaiKhoan = new List<TaiKhoan>()
        {
            new TaiKhoan { TenDangNhap = "admin", MatKhau = "12345" }
        };
    }
}