using Ananta.Model;
using Anantaa.Utils;
using Anantaa.Utils.logs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Ananta
{
    public partial class frmTransaction : Form
    {
        PaymentModel pydata;
        public frmTransaction(PaymentModel data)
        {
            pydata = data;
            InitializeComponent();
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if(txtName.Text =="" || txtName.Text == null)
            {
                MessageBox.Show("Enter Transaction ID ");return;
            }
            if (Payment.CheckTransaction(txtName.Text))
            {
                Payment.AddPaymentTransaction(pydata.Id, txtName.Text);
                MDIParentDashboard.FileStatus = true;
                Anantaa.Utils.UtilsControl.ReAccessToOpen(true);
                WriteToFile.Write(txtName.Text + " this Transaction completed  -----" + DateTime.Now);
                UtilsControl.ApplicationOpen();
                this.Close();
                frmPatientPayment pp = new frmPatientPayment(pydata);
                pp.Close();
            }
            else
            {
                MessageBox.Show("Your Transaction ID Already Exists !");
            }
        }

        private void frmTransaction_Load(object sender, EventArgs e)
        {
        }
    }
}
