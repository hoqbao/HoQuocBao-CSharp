using System;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form17 : Form
    {
        public Form17()
        {
            InitializeComponent();
        }

        // --- 1. CHỌN 1 BÀI (Nút >) ---
        private void btSelect_Click(object sender, EventArgs e)
        {
            if (lbSong.SelectedIndex != -1) // Kiểm tra xem có đang chọn bài nào không
            {
                lbFavorite.Items.Add(lbSong.SelectedItem); // Thêm vào danh sách yêu thích
                lbSong.Items.RemoveAt(lbSong.SelectedIndex); // Xóa khỏi danh sách gốc
            }
        }

        // --- 2. BỎ CHỌN 1 BÀI (Nút <) ---
        private void btDeselect_Click(object sender, EventArgs e)
        {
            if (lbFavorite.SelectedIndex != -1)
            {
                lbSong.Items.Add(lbFavorite.SelectedItem);
                lbFavorite.Items.RemoveAt(lbFavorite.SelectedIndex);
            }
        }

        // --- 3. CHỌN TẤT CẢ (Nút >>) ---
        private void btSelectAll_Click(object sender, EventArgs e)
        {
            // LƯU Ý: Phải duyệt ngược từ cuối về đầu (Count - 1 về 0)
            // Vì nếu duyệt xuôi, khi xóa 1 mục, các mục sau sẽ bị đôn lên làm sai Index
            for (int i = lbSong.Items.Count - 1; i >= 0; i--)
            {
                lbFavorite.Items.Add(lbSong.Items[i]);
                lbSong.Items.RemoveAt(i);
            }
        }

        // --- 4. BỎ CHỌN TẤT CẢ (Nút <<) ---
        private void btDeselectAll_Click(object sender, EventArgs e)
        {
            for (int i = lbFavorite.Items.Count - 1; i >= 0; i--)
            {
                lbSong.Items.Add(lbFavorite.Items[i]);
                lbFavorite.Items.RemoveAt(i);
            }
        }

        // --- 5. DOUBLE CLICK ĐỂ CHỌN NHANH ---
        private void lbSong_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // Tận dụng lại hàm Click của nút Select
            btSelect_Click(sender, e);
        }

        private void lbFavorite_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // Tận dụng lại hàm Click của nút Deselect
            btDeselect_Click(sender, e);
        }

        private void Form17_Load(object sender, EventArgs e)
        {
            // Xóa trắng danh sách trước khi thêm để tránh bị lặp
            lbSong.Items.Clear();

            // Thêm từng bài vào ListBox
            lbSong.Items.Add("Giấc mơ Chapi");
            lbSong.Items.Add("Đôi mắt Pleiku");
            lbSong.Items.Add("Em muốn sống bên anh trọn đời");
            lbSong.Items.Add("H'Zen Lên Rẫy");
            lbSong.Items.Add("Còn thương nhau thì về Buôn Mê Thuột");
            lbSong.Items.Add("Ly cà phê Ban Mê");
            lbSong.Items.Add("Đi tìm lời ru mặt trời");
        }
    }
}