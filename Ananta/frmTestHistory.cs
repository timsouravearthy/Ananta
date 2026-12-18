using Ananta.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace Ananta
{
    public partial class frmTestHistory : Form
    {
        public frmTestHistory()
        {
            InitializeComponent();
        }

        private void frmTestHistory_Load(object sender, EventArgs e)
        {
            StartDate.CustomFormat = "dd-MM-yyyy";
            EndDate.CustomFormat = "dd-MM-yyyy";
            StartDate.Text = System.DateTime.Now.ToString("dd-MM-yyyy");
            EndDate.Text = System.DateTime.Now.ToString("dd-MM-yyyy");
            DateTime Toady = DateTime.Now.Date;
            GridView_PatientList.DataSource = TestHistory.TestList("", Toady, Toady);
            GridView_PatientList.Columns[0].Visible = false;
            GridView_PatientList.Columns[1].Visible = false;
            GridView_PatientList.Columns[2].Visible = false;
            GridView_PatientList.Columns[5].Width = 120;

            // Check if there are at least two columns
            if (GridView_PatientList.Columns.Count >= 2)
            {
                DataGridViewButtonColumn buttonColumn1 = new DataGridViewButtonColumn();
                buttonColumn1.HeaderText = "Button1";
                buttonColumn1.Text = "Button1";
                buttonColumn1.Name = "ButtonColumn1";

                // Add the new button column at the penultimate position
                GridView_PatientList.Columns.Insert(GridView_PatientList.Columns.Count - 1, buttonColumn1);

                // Create a new button column for the last column
                DataGridViewButtonColumn buttonColumn2 = new DataGridViewButtonColumn();
                buttonColumn2.HeaderText = "Button2";
                buttonColumn2.Text = "Button2";
                buttonColumn2.Name = "ButtonColumn2";

                // Add the new button column at the last position
                GridView_PatientList.Columns.Insert(GridView_PatientList.Columns.Count - 1, buttonColumn2);

                // Remove the original penultimate and last columns
                GridView_PatientList.Columns.RemoveAt(GridView_PatientList.Columns.Count - 3);
                GridView_PatientList.Columns.RemoveAt(GridView_PatientList.Columns.Count - 2);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            GridView_PatientList.DataSource = TestHistory.TestList(txtSeach.Text, StartDate.Value, EndDate.Value);
        }

        private void txtSeach_TextChanged(object sender, EventArgs e)
        {
            GridView_PatientList.DataSource = TestHistory.TestList(txtSeach.Text, StartDate.Value, EndDate.Value);
        }
        static void DownloadFile(string url, string path)
        {

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            try
            {
                string fileName = Path.GetFileName(url);

                // Combine the local folder path with the file name
                string localFilePath = Path.Combine(path, fileName);

                // Download the image from URL
                WebClient webClient = new WebClient();
                webClient.DownloadFile(url, localFilePath);

                Console.WriteLine("File copied successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

        }

        private void GridView_PatientList_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string cellValue1 = GridView_PatientList.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

            if (cellValue1 == "Download Excel")
            {
                string path = APIModel.APIURL() + "uploads/Excel/" + (GridView_PatientList.Rows[e.RowIndex].Cells[1].Value.ToString());
                string dwnpath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads";
                DownloadFile(path, dwnpath);
                MessageBox.Show("Download Completed");
                //Process.Start("explorer.exe", dwnpath);

            }
            if (cellValue1 == "View Report")
            {
                string path = APIModel.APIURL() + "uploads/Report/" + (GridView_PatientList.Rows[e.RowIndex].Cells[2].Value.ToString());
                string dwnpath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads";

                frmOpenReportFile frmOpenReportFile = new frmOpenReportFile(path);
                frmOpenReportFile.ShowDialog();
                //DownloadFile(path, dwnpath);
                //MessageBox.Show("Download Completed");
                //Process.Start("explorer.exe", dwnpath);
            }
        }
    }
}
