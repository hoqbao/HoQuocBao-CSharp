using System;
using System.Windows.Forms; // Thêm cái này nếu báo lỗi Form
using System.IO;
using System.Xml.Serialization;

namespace WinFormsApp02
{
    public partial class Form1 : Form
    {
        // Mình khuyên dùng đường dẫn tương đối (cạnh file exe) để đỡ lỗi nếu máy không có ổ D
        // string path = @"D:\form_config.xml"; 
        string path = "form_config.xml";

        public Form1()
        {
            InitializeComponent();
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
            catch (Exception) { }
        }

        public InfoWindows Read()
        {
            try
            {
                if (!File.Exists(path)) return null;

                XmlSerializer reader = new XmlSerializer(typeof(InfoWindows));
                using (StreamReader file = new StreamReader(path))
                {
                    return (InfoWindows)reader.Deserialize(file);
                }
            }
            catch (Exception) { return null; }
        }

        private void Form1_ResizeEnd(object sender, EventArgs e)
        {
            InfoWindows iw = new InfoWindows();
            iw.Width = this.Width;
            iw.Height = this.Height;
            Write(iw);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InfoWindows iw = Read();
            if (iw != null)
            {
                this.Width = iw.Width;
                this.Height = iw.Height;
            }
        }
    }
}