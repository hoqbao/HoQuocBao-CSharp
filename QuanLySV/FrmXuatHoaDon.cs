using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using ClosedXML.Excel;
using WinFormsApp;
namespace QuanLyKho
{
    public partial class FrmXuatHoaDon : Form
    {
        SqlConnection conn;

        public FrmXuatHoaDon()
        {
            InitializeComponent();

            dgvHoaDon.AutoGenerateColumns = true;   // ✅ OK
            this.Load += FrmXuatHoaDon_Load;         // ✅ EVENT LOAD ĐÃ GẮN
            conn = DBHelper.GetConnection();         // ✅ DÙNG DBHelper – CHUẨN
        }

        // ================= LOAD FORM =================
        private void FrmXuatHoaDon_Load(object sender, EventArgs e)
        {
            try
            {
                string sql = "SELECT MaHD FROM HoaDonXuat";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboHoaDon.DataSource = dt;
                cboHoaDon.DisplayMember = "MaHD";
                cboHoaDon.ValueMember = "MaHD";
                cboHoaDon.SelectedIndex = -1; // chưa chọn gì
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load hóa đơn: " + ex.Message);
            }
        }

        // ================= CHỌN HÓA ĐƠN =================
        private void cboHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHoaDon.SelectedValue == null) return;
            if (cboHoaDon.SelectedValue is DataRowView) return;

            if (!int.TryParse(cboHoaDon.SelectedValue.ToString(), out int maHD))
                return;

            string sql = @"
                SELECT 
                    hh.TenHang AS [Tên hàng],
                    ct.SoLuong AS [Số lượng],
                    ct.DonGia AS [Đơn giá],
                    ct.ThanhTien AS [Thành tiền]
                FROM ChiTietHoaDonXuat ct
                JOIN HangHoa hh ON ct.MaHang = hh.MaHang
                WHERE ct.MaHD = @MaHD";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHD);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvHoaDon.DataSource = dt;
        }

        // ================= XUẤT EXCEL =================
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel file (*.xlsx)|*.xlsx";
            sfd.FileName = "HoaDon.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    DataTable dt = new DataTable();

                    foreach (DataGridViewColumn col in dgvHoaDon.Columns)
                        dt.Columns.Add(col.HeaderText);

                    foreach (DataGridViewRow row in dgvHoaDon.Rows)
                    {
                        if (row.IsNewRow) continue;

                        DataRow dr = dt.NewRow();
                        for (int i = 0; i < dgvHoaDon.Columns.Count; i++)
                            dr[i] = row.Cells[i].Value;
                        dt.Rows.Add(dr);
                    }

                    wb.Worksheets.Add(dt, "HoaDon");
                    wb.SaveAs(sfd.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // ================= THOÁT =================

    }
}
