using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ananta
{
    public partial class frmOpenReportFile : Form
    {
        public static string imagePath = "";
        public frmOpenReportFile(string path)
        {
            imagePath = path;
            InitializeComponent();
        }
        static void DownloadFile(string imageUrl, string localFolderPath)
        {

            if (!Directory.Exists(localFolderPath))
            {
                Directory.CreateDirectory(localFolderPath);
            }
            try
            {
                string fileName = Path.GetFileName(imageUrl);

                // Combine the local folder path with the file name
                string localFilePath = Path.Combine(localFolderPath, fileName);

                // Download the image from URL
                WebClient webClient = new WebClient();
                webClient.DownloadFile(imageUrl, localFilePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

        }
        private void frmOpenReportFile_Load(object sender, EventArgs e)
        {
            try
            {
                WebClient webClient = new WebClient();
                byte[] data = webClient.DownloadData(imagePath);
                using (MemoryStream stream = new MemoryStream(data))
                {
                    Image image = Image.FromStream(stream);
                    pictureBox1.Image = image;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message);
            }
            /*try
            {
                // Load the image from file
                Image image = Image.FromFile(imagePath);
                pictureBox1.Image = image;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message);
            }*/
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string dwnpath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads";
            DownloadFile(imagePath, dwnpath);
            MessageBox.Show("Download Completed");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
