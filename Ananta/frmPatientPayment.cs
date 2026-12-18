using Ananta.Model;
using Anantaa.Utils.logs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Anantaa.Utils;

namespace Ananta
{
    public partial class frmPatientPayment : Form
    {
        public static string ID = "";
        public static bool ReLoginStatus = false;
        PaymentModel pydata;
        public frmPatientPayment(PaymentModel data)
        {
            try
            {
                pydata = data;
                string Address = "";
                InitializeComponent();
                lblID.Text = data.PatientNo;
                if (data.Country != null)
                {
                    Address = data.Country + ", ";
                }
                if (data.State != null)
                {
                    Address = data.State + ", ";
                }
                if (data.Dist != null)
                {
                    Address = data.Dist + ", ";
                }
                if (data.Id > 0)
                {
                    MDIParentDashboard.PaymentID = data.Id;
                }
                else
                {
                    pydata.Id = MDIParentDashboard.PaymentID;
                }
                int id = MDIParentDashboard.PaymentID;
                lblAddress.Text = Address + data.Address;
                lblName.Text = data.Name;
                lblMobileNo.Text = data.Mobile;
                //txtAmount.Text = data.amount.ToString();
                lblUHID.Text = data.UHId;
                Clipboard.SetText(data.PatientNo);
                if (Clipboard.ContainsText())
                {
                    lblCopy.Text = "Patient ID is auto-copied!";
                    lblCopy.ForeColor = Color.Green;
                }
                else
                {
                    lblCopy.Text = "Patient ID Not Copy !";
                    lblCopy.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
               ExceptionLog.Save(ex); WriteToFile.Error(ex.ToString());
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
             
            try
            {
                if (cmbTestType.SelectedItem == null)
                {
                    MessageBox.Show("Select Test Type !"); return;
                }
                if (txtPayType.SelectedItem == null)
                {
                    MessageBox.Show("Choose Payment Type"); return;
                }
                if (txtPayType.SelectedItem.ToString() == "Cash")
                {
                    if (ReLoginStatus == false)
                    {
                        MessageBox.Show("ReLogin Now");
                        frmReLogin frmReLogin = new frmReLogin();
                        frmReLogin.ShowDialog();
                        return;
                    }

                }
                string paytype = "";
                if (txtAmount.Text.Trim() == null || txtAmount.Text.Trim() == "")
                {
                    MessageBox.Show("Select Test Type !"); return;
                }
                if (txtPayType.Text.Trim() == null || txtPayType.Text.Trim() == "")
                {
                    MessageBox.Show("Choose Payment Type"); return;
                }
                else
                {
                    paytype = txtPayType.SelectedItem.ToString();
                }
                string directoryPath = AppDomain.CurrentDomain.BaseDirectory + "SHARE";
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }
                pydata.amount = Convert.ToDecimal(txtAmount.Text);
                if (MDIParentDashboard.NewPatient)
                {
                    Payment.UpdatePaymentAmount(pydata.Id, pydata.amount, paytype);
                    UtilsControl.MoveExcelFile();
                    DirectoryInfo directory = new DirectoryInfo(directoryPath);
                    FileInfo[] files = directory.GetFiles("*.xls");
                    MDIParentDashboard.FileCount = files.Length;
                    WriteToFile.Write(lblName.Text + " this Payment completed  -----" + DateTime.Now);
                    if ("Cash" == paytype)
                    {
                        MDIParentDashboard.FileStatus = true;
                        Anantaa.Utils.UtilsControl.ReAccessToOpen(true);                        
                        UtilsControl.ApplicationOpen();
                        this.Close();
                    }
                    else
                    {

                        frmTransaction tr = new frmTransaction(pydata);
                        tr.ShowDialog();
                        this.Close();
                    }

                }
                else
                {
                    UtilsControl.MoveExcelFile();
                    UtilsControl.MoveReportFile();
                    PatientModel data = new PatientModel();
                    data.Id = ID;
                    bool res = Patient.CheckID(data);
                    if (res)
                    {
                        Patient.Updae(ID);
                    }
                    Payment.RePayment(pydata, paytype);
                    DirectoryInfo directory = new DirectoryInfo(directoryPath);
                    FileInfo[] files = directory.GetFiles("*.xls");
                    MDIParentDashboard.FileCount = files.Length;
                    WriteToFile.Write(lblName.Text + " this Payment completed  -----" + DateTime.Now);
                    if ("Cash" == paytype)
                    {
                        MDIParentDashboard.FileStatus = true;
                        Anantaa.Utils.UtilsControl.ReAccessToOpen(true);
                        UtilsControl.ApplicationOpen();
                        this.Close();
                    }
                    else
                    {
                        pydata.Id = MDIParentDashboard.PaymentID;
                        frmTransaction tr = new frmTransaction(pydata);
                        tr.ShowDialog();
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                
               ExceptionLog.Save(ex); WriteToFile.Error(ex.ToString());
            }

        }

        private void frmPatientPayment_Load(object sender, EventArgs e)
        {
            //Utils.Control.ApplicationClose();
        }
        private void cmbTestType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //  APG Test  HRV Test
            var data = cmbTestType.Text;
            if (data == "APG Test")
            {
                txtAmount.Text = MDIParentDashboard.APGAmount.ToString();
            }
            if (data == "HRV Test")
            {
                txtAmount.Text = MDIParentDashboard.HRVAmount.ToString();

            }
        }

        private void txtPayType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtPayType.SelectedItem.ToString() == "Cash")
            {
                btnSubmit.Text = "Login Now";
                frmReLogin frmReLogin = new frmReLogin();
                frmReLogin.ShowDialog();
            }
            else
            {
                btnSubmit.Text = "Payment Now";
                lblReLoginMsg.Text = "";
            }
        }
    }
}
