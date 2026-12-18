using System;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using System.Threading.Tasks;
using Anantaa.Utils.logs;

namespace Ananta
{
    public partial class frmHome : Form
    {




        public frmHome()
        {
            InitializeComponent();

        }


        private void btnSubmit_Click(object sender, EventArgs e)
        {

            this.WindowState = FormWindowState.Minimized;
            frmAddPatient pp = new frmAddPatient();
            pp.Show();
        }

        private void frmHome_Load(object sender, EventArgs e)
        {

            /*string directoryPath = @"C:\\MEDICORE\\MaxPulse_General\\DATA";

            DirectoryInfo directory = new DirectoryInfo(directoryPath);
            FileInfo[] files = directory.GetFiles("*.ptg");
            frmHome.FileCount = files.Length;
            frmHome.FileStatus = true;*/
        }


        private void btnExistingPatient_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            frmPatientList pp = new frmPatientList();
            pp.Show();
        }
    }
}