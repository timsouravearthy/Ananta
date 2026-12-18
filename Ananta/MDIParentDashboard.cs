using Ananta.Model;
using Anantaa.Utils;
using Anantaa.Utils.logs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using static Ananta.Model.ExcelReader;

namespace Ananta
{
    public partial class MDIParentDashboard : Form
    {
        private int childFormNumber = 0;
        public static int FileCount = 0;
        public static int FileExcelCount = 0;
        public static bool FileStatus = false;
        public static bool CloseStatus = false;

        public static int UserID = 0;
        public static bool Islogin = false;
        public static string UserName = "";
        public static string Name_U = "";
        public static string MachineNo = "";
        public static string HospitalCode = "";
        public static string HospitalName = "";
        public static decimal? APGAmount = 0;
        public static decimal? HRVAmount = 0;

        public static string PatientID = "";
        public static int NewPatientID = 0;
        public static bool NewPatient = false;
        public static int PaymentID = 0;
        public static int RePaymentID = 0;
        private const string serviceName = "AnantaServices";
        //Live
        public static string SQLConnection = "Data Source=103.21.58.192;Initial Catalog=agskiakb_webapp;Persist Security Info=True;User ID=ag_usr;Password=8R97!qbm2";
        //Staing
        //public static string SQLConnection = "Data Source=174.138.186.50;Initial Catalog=reb_emb_ananta;Persist Security Info=True;User ID=reb_emb_ananta_usr;Password=7p5Lf6_8r";
        //Local
        //public static string SQLConnection = ConfigurationManager.ConnectionStrings["MyConn"].ToString();

        System.Timers.Timer timer = new System.Timers.Timer();
        System.Timers.Timer timerClose = new System.Timers.Timer();
        public MDIParentDashboard()
        {
            InitializeComponent();
            timer.Elapsed += new ElapsedEventHandler(OnElapsedTime);
            timer.Interval = 1000; //number in milisecinds
            timer.Enabled = true;
            loadTodayList();
            timerClose.Elapsed += new ElapsedEventHandler(CloseMaxPuls_30s);
            timerClose.Interval = 25000; //number in milisecinds
            timerClose.Enabled = false;
            lblName.Text = Name_U;
        }

        private void MDIParentDashboard_Load(object sender, EventArgs e)
        {
            GVTodayTestReport.DefaultCellStyle.ForeColor = Color.Black;
            try
            {
                WriteToFile.Write("Application is started at " + DateTime.Now);
                count();
            }
            catch (Exception ex)
            {
                ExceptionLog.Save(ex); WriteToFile.Error(ex.ToString());
            }
        }
        public void count()
        {
            TodayAndTotalCount data = TestHistory.GetTotalAndTodayCount();
            if (btnTotalPatient.InvokeRequired)
            {
                btnTotalPatient.Invoke(new MethodInvoker(delegate
                {
                    btnTotalPatient.Text = "Total Patient\n " + data.TotalPatient.ToString();
                }));
            }
            else
            {
                btnTotalPatient.Text = "Total Patient\n " + data.TotalPatient.ToString();
            }
            //btnTotalPatient.Text = "Total Patient\n " + data.TotalPatient.ToString();
            if (btnTotalHospital.InvokeRequired)
            {
                btnTotalHospital.Invoke(new MethodInvoker(delegate
                {
                    btnTotalHospital.Text = "Total Payment\n " + data.TotalPayment.ToString();
                }));
            }
            else
            {
                btnTotalHospital.Text = "Total Payment\n " + data.TotalPayment.ToString();
            }
            // btnTotalHospital.Text = "Total Payment\n " + data.TotalPayment.ToString();
            if (btnTotalTest.InvokeRequired)
            {
                btnTotalTest.Invoke(new MethodInvoker(delegate
                {
                    btnTotalTest.Text = "Total Test\n " + data.TotalTest.ToString();
                }));
            }
            else
            {
                btnTotalTest.Text = "Total Test\n " + data.TotalTest.ToString();
            }



            if (btnTodayPatient.InvokeRequired)
            {
                btnTodayPatient.Invoke(new MethodInvoker(delegate
                {
                    btnTodayPatient.Text = "Today Patient\n " + data.TodayPatient.ToString();
                }));
            }
            else
            {
                btnTodayPatient.Text = "Today Patient\n " + data.TodayPatient.ToString();
            }
            if (btnTodayPayment.InvokeRequired)
            {
                btnTodayPayment.Invoke(new MethodInvoker(delegate
                {
                    btnTodayPayment.Text = "Today Payment\n " + data.TodayPayment.ToString();
                }));
            }
            else
            {
                btnTodayPayment.Text = "Today Payment\n " + data.TodayPayment.ToString();
            }
            if (btnTodayTest.InvokeRequired)
            {
                btnTodayTest.Invoke(new MethodInvoker(delegate
                {
                    btnTodayTest.Text = "Today Test\n " + data.TodayTest.ToString();
                }));
            }
            else
            {
                btnTodayTest.Text = "Today Test\n " + data.TodayTest.ToString();
            }


        }
        public void loadTodayList()
        {

            DataTable response = Payment.TodayList();

            // Check if the DataGridView is already disposed
            if (GVTodayTestReport.InvokeRequired)
            {
                // If so, invoke this method on the UI thread
                GVTodayTestReport.Invoke(new MethodInvoker(delegate { LoadDataToGridView(response); }));
            }
            else
            {
                // Otherwise, execute directly on the UI thread
                LoadDataToGridView(response);
            }
        }
        private void LoadDataToGridView(DataTable data)
        {
            if (data.Rows.Count > 0)
            {
                GVTodayTestReport.DataSource = null;
                GVTodayTestReport.DataSource = data;
            }
            else
            {
                GVTodayTestReport.DataSource = null;
            }
        }
        private void panel2_Click(object sender, EventArgs e)
        {
            frmAddPatient frmAddPatient = new frmAddPatient();
            frmAddPatient.ShowDialog();
        }
        private int _isProcessing = 0;

        private void OnElapsedTime(object source, ElapsedEventArgs e)
        {
            // Prevent multiple timer executions simultaneously
            if (Interlocked.Exchange(ref _isProcessing, 1) == 1)
                return;

            try
            {
                count();

                // Check whether Windows Service is running
                if (!AnantaServicesControl.IsServiceRunning(serviceName))
                {
                    WriteToFile.Write(
                        "Service is not running. " + DateTime.Now);

                    AnantaServicesControl.StartService(serviceName);

                    WriteToFile.Write(
                        "Service started. " + DateTime.Now);
                }

                if (FileStatus)
                {
                    string directoryPath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory, "SHARE");

                    if (!Directory.Exists(directoryPath))
                        Directory.CreateDirectory(directoryPath);

                    DirectoryInfo directory = new DirectoryInfo(directoryPath);

                    FileInfo[] files = directory.GetFiles("*.xls");

                    if (files.Length > FileCount)
                    {
                        FileCount = files.Length;

                        CloseStatus = true;
                        timerClose.Enabled = true;

                        List<ExcelPatient> res = ExcelReader.GetExcelData();

                        if (res != null && res.Count > 0)
                        {
                            Patient.SqlSave(res.FirstOrDefault());

                            APIModel.ExcelSendServer(files.FirstOrDefault().FullName);

                            UtilsControl.MoveExcelFile();
                        }

                        loadTodayList();

                        count();
                    }
                }
                else
                {
                    UtilsControl.ReAccessToOpen(false);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.Save(ex);
                WriteToFile.Error(ex.ToString());
            }
            finally
            {
                // Allow the next timer execution
                Interlocked.Exchange(ref _isProcessing, 0);
            }
        }

        private void CloseMaxPuls_30s(object source, ElapsedEventArgs e)
        {
            try
            {
                if (!CloseStatus)
                    return;

                CloseStatus = false;

                timerClose.Stop();
                FileStatus = false;

                string reportPath = GetReportPath();

                if (!string.IsNullOrEmpty(reportPath))
                {
                    APIModel.ReportSendServer(reportPath);

                    if (NewPatientID > 0)
                    {
                        string fileName = Path.GetFileName(reportPath);
                        Patient.UpdateReport(NewPatientID, fileName);
                    }
                }

                loadTodayList();

                // Update application access
                UtilsControl.ReAccessToOpen(false);

                // Close MaxPulse application
                UtilsControl.ApplicationClose();

                // Update Desktop UI
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() =>
                    {
                        this.WindowState = FormWindowState.Maximized;
                    }));
                }
                else
                {
                    this.WindowState = FormWindowState.Maximized;
                }

                WriteToFile.Write(
                    "MaxPulse closed successfully: " + DateTime.Now);
            }
            catch (Exception ex)
            {
                ExceptionLog.Save(ex);
                WriteToFile.Error(ex.ToString());
            }
        }


        private void panel1_Click(object sender, EventArgs e)
        {
            frmPatientList frmPatientList = new frmPatientList();
            frmPatientList.ShowDialog();
        }

        private void panel7_Click(object sender, EventArgs e)
        {
            frmMyMachine frmMyMachine = new frmMyMachine();
            frmMyMachine.ShowDialog();
        }

        private void panel5_Click(object sender, EventArgs e)
        {
            frmAccount frmAccount = new frmAccount();
            frmAccount.ShowDialog();
        }

        private void panel4_Click(object sender, EventArgs e)
        {
            frmTestHistory frmTestHistory = new frmTestHistory();
            frmTestHistory.ShowDialog();
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Click_1(object sender, EventArgs e)
        {
            frmRegistrationPayment frmRegistrationPayment = new frmRegistrationPayment();
            frmRegistrationPayment.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void addNewPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddPatient frmAddPatient = new frmAddPatient();
            frmAddPatient.ShowDialog();
        }

        private void selectExistingPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPatientList frmPatientList = new frmPatientList();
            frmPatientList.ShowDialog();
        }

        private void toolsMenu_Click(object sender, EventArgs e)
        {
            frmAccount account = new frmAccount();
            account.ShowDialog();
        }

        private void helpMenu_Click(object sender, EventArgs e)
        {
            frmMyMachine frmMyMachine = new frmMyMachine();
            frmMyMachine.ShowDialog();
        }

        private void testHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestHistory frmTestHistory = new frmTestHistory();
            frmTestHistory.ShowDialog();
        }

        private void registerPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegistrationPayment frmRegistrationPayment = new frmRegistrationPayment();
            frmRegistrationPayment.ShowDialog();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to LogOut?", "Logout Alert", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                WriteToFile.Write(Name_U + "- Logout Application  -------- " + DateTime.Now.ToString());
                CallFunction();
            }

        }
        private void CallFunction()
        {
            UserID = 0;
            Islogin = false;
            UserName = "";
            Name_U = "";
            MachineNo = "";
            HospitalCode = "";

            PatientID = "";
            NewPatientID = 0;
            NewPatient = false;
            PaymentID = 0;
            RePaymentID = 0;
            this.Hide();
            frmLogin login = new frmLogin();
            login.Show();
        }
    }
}
