using System;
using System.Windows.Forms;
using System.IO;
using System.Xml.Serialization;

namespace WinFormsApp
{
    public partial class Form2 : Form
    {
        // 1. Đặt tên riêng của bạn ở đây
        string tenRieng = "C#";
        string path = @"D:\form.xml";

        public Form2()
        {
            InitializeComponent();
            // Gán tên ngay khi khởi tạo
            this.Text = tenRieng;
        }

        public void Write(InfoWindows iw)
        {
            try
            {
                XmlSerializer writer = new XmlSerializer(typeof(InfoWindows));
                using (StreamWriter file = new StreamWriter(path))
                {
                    writer.Serialize(file, iw);
                }
            }
            catch { /* Bỏ qua lỗi ghi file */ }
        }

        private void Form2_ResizeEnd(object sender, EventArgs e)
        {
            // Vẫn giữ tên cũ, không cộng thêm kích thước nữa
            this.Text = tenRieng;

            // Nhưng vẫn thực hiện ghi file XML kích thước mới xuống ổ đĩa
            InfoWindows iw = new InfoWindows { Width = this.Width, Height = this.Height };
            Write(iw);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.Text = tenRieng;

            InfoWindows iw = new InfoWindows { Width = this.Width, Height = this.Height };
            Write(iw);
        }
    }
}