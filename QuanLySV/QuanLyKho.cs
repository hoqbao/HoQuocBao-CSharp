using QuanLyKho;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class QuanLyKho : Form
    {
        public QuanLyKho()
        {
            InitializeComponent();
        }

        // =========================
        // FORM LOAD
        // =========================
        private void QuanLyKho_Load(object sender, EventArgs e)
        {
            // --- CẤU HÌNH GRID (RẤT QUAN TRỌNG) ---
            dgvHangHoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHangHoa.MultiSelect = false;
            dgvHangHoa.ReadOnly = true;
            dgvHangHoa.AllowUserToAddRows = false;

            // --- KIỂM TRA ĐĂNG NHẬP ---
            if (KhoDuLieu.TaiKhoanDangNhap == null)
            {
                MessageBox.Show("Bạn chưa đăng nhập!");
                new FormDangNhap().Show();
                this.Hide();
                return;
            }

            lblUser.Text = $"Xin chào: {KhoDuLieu.TaiKhoanDangNhap.TenDangNhap} ({KhoDuLieu.TaiKhoanDangNhap.VaiTro})";

            // --- PHÂN QUYỀN ---
            if (KhoDuLieu.TaiKhoanDangNhap.VaiTro == "User")
            {
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnLamMoi.Enabled = false;

                txtMa.Enabled = false;
                txtTen.Enabled = false;
                txtSoLuong.Enabled = false;
                txtGia.Enabled = false;
            }

            HienThiDuLieu();
        }

        // =========================
        // LOAD DATA
        // =========================
        void HienThiDuLieu()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT MaHang, TenHang, SoLuong, DonGia FROM HangHoa", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHangHoa.DataSource = dt;
            }

            // 👉 tự chọn dòng đầu tiên
            if (dgvHangHoa.Rows.Count > 0)
                dgvHangHoa.Rows[0].Selected = true;
        }

        // =========================
        // KIỂM TRA INPUT
        // =========================
        bool KiemTraNhap(out int soLuong, out decimal donGia)
        {
            soLuong = 0;
            donGia = 0;

            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Tên hàng không được để trống");
                return false;
            }

            if (!int.TryParse(txtSoLuong.Text, out soLuong))
            {
                MessageBox.Show("Số lượng phải là số nguyên");
                return false;
            }

            if (!decimal.TryParse(txtGia.Text, out donGia))
            {
                MessageBox.Show("Đơn giá phải là số");
                return false;
            }

            return true;
        }

        // =========================
        // THÊM
        // =========================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap(out int soLuong, out decimal donGia)) return;

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO HangHoa(TenHang, SoLuong, DonGia)
                               VALUES (@TenHang, @SoLuong, @DonGia)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenHang", txtTen.Text);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                cmd.Parameters.AddWithValue("@DonGia", donGia);

                cmd.ExecuteNonQuery();
            }

            HienThiDuLieu();
            LamMoi();
            MessageBox.Show("Thêm thành công!");
        }

        // =========================
        // SỬA
        // =========================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text))
            {
                MessageBox.Show("Chưa chọn hàng để sửa");
                return;
            }

            if (!KiemTraNhap(out int soLuong, out decimal donGia)) return;

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE HangHoa
                               SET TenHang=@TenHang,
                                   SoLuong=@SoLuong,
                                   DonGia=@DonGia
                               WHERE MaHang=@MaHang";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHang", txtMa.Text);
                cmd.Parameters.AddWithValue("@TenHang", txtTen.Text);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                cmd.Parameters.AddWithValue("@DonGia", donGia);

                cmd.ExecuteNonQuery();
            }

            HienThiDuLieu();
            MessageBox.Show("Cập nhật thành công!");
        }

        // =========================
        // XOÁ
        // =========================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;

            if (MessageBox.Show("Xóa hàng này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM HangHoa WHERE MaHang=@MaHang", conn);
                cmd.Parameters.AddWithValue("@MaHang", txtMa.Text);
                cmd.ExecuteNonQuery();
            }

            HienThiDuLieu();
            LamMoi();
        }

        // =========================
        // CHỌN DÒNG (CHUẨN – SỬA LỖI MŨI TÊN)
        // =========================
        private void dgvHangHoa_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHangHoa.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvHangHoa.SelectedRows[0];

            txtMa.Text = row.Cells["MaHang"].Value?.ToString();
            txtTen.Text = row.Cells["TenHang"].Value?.ToString();
            txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
            txtGia.Text = row.Cells["DonGia"].Value?.ToString();

            txtMa.Enabled = false;
        }

        // =========================
        // LÀM MỚI
        // =========================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        void LamMoi()
        {
            txtMa.Clear();
            txtTen.Clear();
            txtSoLuong.Clear();
            txtGia.Clear();

            if (KhoDuLieu.TaiKhoanDangNhap.VaiTro == "Admin")
                txtMa.Enabled = true;
        }

        // =========================
        // ĐĂNG XUẤT
        // =========================
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            KhoDuLieu.TaiKhoanDangNhap = null;
            new FormDangNhap().Show();
            this.Hide();
        }

        private void QuanLyKho_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
