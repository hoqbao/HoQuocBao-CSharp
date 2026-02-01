using System;
using System.Collections.Generic;

namespace WinFormsApp
{
    // 1. Định nghĩa khuôn mẫu cho một Tài Khoản
    public class TaiKhoan
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; } // Admin | User
    }

    // 2. Định nghĩa Kho Dữ Liệu (Lưu trữ chung cho toàn bộ ứng dụng)
    public static class KhoDuLieu
    {
        public static List<TaiKhoan> DanhSachTaiKhoan = new List<TaiKhoan>()
    {
        new TaiKhoan
        {
            TenDangNhap = "admin",
            MatKhau = "123",
            VaiTro = "Admin"
        },
        new TaiKhoan
        {
            TenDangNhap = "user",
            MatKhau = "123",
            VaiTro = "User"
        }
    };

        public static TaiKhoan TaiKhoanDangNhap;
}

}
