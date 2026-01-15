using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class QuanLyKho : Form
    {
        // Tạo một danh sách để chứa dữ liệu
        List<HangHoa> khoHang = new List<HangHoa>();

        public QuanLyKho()
        {
            InitializeComponent();
        }

        // Hàm chạy khi Form bắt đầu hiện lên
        private void Form1_Load(object sender, EventArgs e)
        {
            // Tạo vài dữ liệu mẫu
            khoHang.Add(new HangHoa { MaHang = "HH01", TenHang = "Bánh quy", DonGia = 50000, SoLuong = 100 });
            khoHang.Add(new HangHoa { MaHang = "HH02", TenHang = "Nước ngọt", DonGia = 10000, SoLuong = 200 });

            HienThiDuLieu();
        }

        // Hàm dùng chung để load lại bảng DataGridView
        private void HienThiDuLieu()
        {
            dgvHangHoa.DataSource = null;
            dgvHangHoa.DataSource = khoHang;
            dgvHangHoa.Columns["MaHang"].HeaderText = "Mã hàng";
            dgvHangHoa.Columns["TenHang"].HeaderText = "Tên hàng hóa";
            dgvHangHoa.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvHangHoa.Columns["SoLuong"].HeaderText = "Số lượng";

            // --- THÊM DÒNG NÀY ĐỂ CỘT TÊN TỰ GIÃN RA ---
            dgvHangHoa.Columns["TenHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }



        // 1. CHỨC NĂNG THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMa.Text) || string.IsNullOrEmpty(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin!");
                return;
            }

            if (khoHang.Any(x => x.MaHang == txtMa.Text))
            {
                MessageBox.Show("Mã hàng này đã tồn tại!");
                return;
            }

            try
            {
                HangHoa hh = new HangHoa();
                hh.MaHang = txtMa.Text;
                hh.TenHang = txtTen.Text;
                hh.DonGia = decimal.Parse(txtGia.Text);
                hh.SoLuong = int.Parse(txtSoLuong.Text);

                khoHang.Add(hh);
                HienThiDuLieu();
                LamMoiOInput();
                MessageBox.Show("Thêm thành công!");
            }
            catch
            {
                MessageBox.Show("Đơn giá hoặc số lượng phải là số!");
            }
        }

        // 2. CHỨC NĂNG SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            var item = khoHang.FirstOrDefault(x => x.MaHang == txtMa.Text);

            if (item != null)
            {
                item.TenHang = txtTen.Text;
                item.DonGia = decimal.Parse(txtGia.Text);
                item.SoLuong = int.Parse(txtSoLuong.Text);

                HienThiDuLieu();
                MessageBox.Show("Cập nhật thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy mã hàng để sửa!");
            }
        }

        // 3. CHỨC NĂNG XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            var item = khoHang.FirstOrDefault(x => x.MaHang == txtMa.Text);

            if (item != null)
            {
                DialogResult hoi = MessageBox.Show("Bạn có chắc muốn xóa?", "Cảnh báo", MessageBoxButtons.YesNo);
                if (hoi == DialogResult.Yes)
                {
                    khoHang.Remove(item);
                    HienThiDuLieu();
                    LamMoiOInput();
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy mã hàng để xóa!");
            }
        }

        // 4. SỰ KIỆN CLICK VÀO BẢNG
        private void dgvHangHoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHangHoa.Rows[e.RowIndex];
                txtMa.Text = row.Cells["MaHang"].Value.ToString();
                txtTen.Text = row.Cells["TenHang"].Value.ToString();
                txtGia.Text = row.Cells["DonGia"].Value.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();

                txtMa.Enabled = false;
            }
        }

        // Nút làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiOInput();
        }

        void LamMoiOInput()
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtGia.Text = "";
            txtSoLuong.Text = "";
            txtMa.Enabled = true;
            txtMa.Focus();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }

    // Class Hàng Hóa nằm ở dưới cùng
    public class HangHoa
    {
        public string MaHang { get; set; } = string.Empty;
        public string TenHang { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
    }
}