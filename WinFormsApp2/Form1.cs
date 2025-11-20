using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoadImages_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    LoadImages(dlg.SelectedPath);
                }
            }
        }

        private void LoadImages(string folder)
        {
            flowLayoutPanel1.Controls.Clear();

            string[] images = Directory.GetFiles(folder)
                .Where(f =>
                    f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            foreach (string imgPath in images)
            {
                PictureBox pb = new PictureBox();
                pb.Width = 150;
                pb.Height = 150;
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.Image = Image.FromFile(imgPath);
                pb.Margin = new Padding(10);
                pb.Cursor = Cursors.Hand;
                pb.Tag = imgPath;

                pb.Click += Pb_Click;

                flowLayoutPanel1.Controls.Add(pb);
            }
        }

        private void Pb_Click(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            string path = pb.Tag.ToString();

            Form view = new Form();
            view.Text = Path.GetFileName(path);
            view.Width = 800;
            view.Height = 600;

            PictureBox big = new PictureBox();
            big.Dock = DockStyle.Fill;
            big.Image = Image.FromFile(path);
            big.SizeMode = PictureBoxSizeMode.Zoom;

            view.Controls.Add(big);
            view.Show();
        }
    }

}
