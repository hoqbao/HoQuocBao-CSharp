using Microsoft.Data.SqlClient;
using System.Data;
using WinFormsApp;

namespace QuanLyKho
{
    public partial class FrmTaoHoaDonXuat : Form
    {
        private int _maHD;
        private bool _dangChonDong = false;

        public FrmTaoHoaDonXuat()
        {
            InitializeComponent();
        }

        // ================= LOAD FORM =================
        private void FrmTaoHoaDonXuat_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            TaoHoaDonMoi(); 

            LoadTatCaHoaDonXuat(); 

            dgvTaoHDX.ReadOnly = true;
            dgvTaoHDX.AllowUserToAddRows = false;
            dgvTaoHDX.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // ================= TẠO HÓA ĐƠN MỚI (CHỈ 1 LẦN) =================
        private void TaoHoaDonMoi()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
            INSERT INTO HoaDonXuat (NgayXuat, NhanVien)
            OUTPUT INSERTED.MaHD
            VALUES (@NgayXuat, @NhanVien)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@NgayXuat", dtpNgayXuat.Value);
                cmd.Parameters.AddWithValue("@NhanVien", txtNhanVien.Text);

                _maHD = (int)cmd.ExecuteScalar();
                txtMaHD.Text = _maHD.ToString();
            }
        }

        // ================= LOAD SẢN PHẨM =================
        private void LoadSanPham()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                string sql = "SELECT MaHang, TenHang, DonGia FROM HangHoa";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboSanPham.DataSource = dt;
                cboSanPham.DisplayMember = "TenHang";
                cboSanPham.ValueMember = "MaHang";
                cboSanPham.SelectedIndex = -1;
            }
        }

        // ================= CHỌN SẢN PHẨM =================
        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangChonDong) return;
            if (cboSanPham.SelectedIndex == -1) return;

            DataRowView row = (DataRowView)cboSanPham.SelectedItem;
            txtDonGia.Text = row["DonGia"].ToString();
            nudSoLuong.Value = 1;
        }

        // ================= THÊM VÀO HÓA ĐƠN =================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedIndex == -1) return;
            if (nudSoLuong.Value <= 0) return;

            int maHang = (int)cboSanPham.SelectedValue;
            int soLuong = (int)nudSoLuong.Value;
            decimal donGia = decimal.Parse(txtDonGia.Text);

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
            INSERT INTO ChiTietHoaDonXuat (MaHD, MaHang, SoLuong, DonGia)
            VALUES (@MaHD, @MaHang, @SoLuong, @DonGia)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", _maHD);
                cmd.Parameters.AddWithValue("@MaHang", maHang);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                cmd.Parameters.AddWithValue("@DonGia", donGia);

                cmd.ExecuteNonQuery();
            }

            LoadTatCaHoaDonXuat();
        }

        // ================= LOAD CHI TIẾT HÓA ĐƠN =================
        private void LoadChiTietHoaDon()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
                                SELECT
                                    ct.MaHD,
                                    ct.MaHang,
                                    h.TenHang   AS [Tên sản phẩm],
                                    ct.SoLuong  AS [Số lượng],
                                    ct.DonGia   AS [Đơn giá],
                                    (ct.SoLuong * ct.DonGia) AS [Thành tiền]
                                FROM ChiTietHoaDonXuat ct
                                JOIN HangHoa h ON ct.MaHang = h.MaHang";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaHD", _maHD);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTaoHDX.DataSource = dt;
            }
        }

        private void LoadTatCaHoaDonXuat()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
                                SELECT
                                    ct.MaHD,
                                    ct.MaHang,
                                    h.TenHang   AS [Tên sản phẩm],
                                    ct.SoLuong  AS [Số lượng],
                                    ct.DonGia   AS [Đơn giá],
                                    (ct.SoLuong * ct.DonGia) AS [Thành tiền]
                                FROM ChiTietHoaDonXuat ct
                                JOIN HangHoa h ON ct.MaHang = h.MaHang";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTaoHDX.DataSource = dt;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvTaoHDX.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa");
                return;
            }

            if (nudSoLuong.Value <= 0)
            {
                MessageBox.Show("Số lượng phải > 0");
                nudSoLuong.Focus();
                return;
            }

            DataGridViewRow row = dgvTaoHDX.SelectedRows[0];

            int maHD = Convert.ToInt32(row.Cells["MaHD"].Value);
            int maHang = Convert.ToInt32(row.Cells["MaHang"].Value);
            int soLuong = (int)nudSoLuong.Value;
            decimal donGia = decimal.Parse(txtDonGia.Text);

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
UPDATE ChiTietHoaDonXuat
SET SoLuong = @SoLuong,
    DonGia = @DonGia
WHERE MaHD = @MaHD
  AND MaHang = @MaHang";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                cmd.Parameters.AddWithValue("@DonGia", donGia);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaHang", maHang);

                cmd.ExecuteNonQuery();
            }

            LoadTatCaHoaDonXuat();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTaoHDX.SelectedRows.Count == 0) return;

            int maHD = Convert.ToInt32(dgvTaoHDX.SelectedRows[0].Cells["MaHD"].Value);
            int maHang = Convert.ToInt32(dgvTaoHDX.SelectedRows[0].Cells["MaHang"].Value);

            if (MessageBox.Show("Xóa sản phẩm này khỏi hóa đơn?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
            DELETE FROM ChiTietHoaDonXuat
            WHERE MaHD = @MaHD AND MaHang = @MaHang";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaHang", maHang);
                cmd.ExecuteNonQuery();
            }

            LoadChiTietHoaDon(); 
        }


        private void dgvTaoHDX_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTaoHDX.CurrentRow == null) return;

            _dangChonDong = true;

            DataGridViewRow row = dgvTaoHDX.CurrentRow;

            // set đúng SelectedValue
            cboSanPham.SelectedValue = Convert.ToInt32(row.Cells["MaHang"].Value);

            nudSoLuong.Value = Convert.ToInt32(row.Cells["Số lượng"].Value);
            txtDonGia.Text = row.Cells["Đơn giá"].Value.ToString();

            _dangChonDong = false;
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            FrmQuanLyKho frm = new FrmQuanLyKho();
            frm.Show();
            frm.Show();
            this.Hide();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }
}

