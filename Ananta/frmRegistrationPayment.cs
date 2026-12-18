using Ananta.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ananta
{
    public partial class frmRegistrationPayment : Form
    {
        public frmRegistrationPayment()
        {
            InitializeComponent();
        }

        private void frmRegistrationPayment_Load(object sender, EventArgs e)
        {
            DataTable respose = new DataTable();
            respose = Payment.RegisterPaymentList("");
            GridView_PatientList.DataSource = respose;
        }

        private void txtSeach_TextChanged(object sender, EventArgs e)
        {
            DataTable respose = new DataTable();
            respose = Payment.RegisterPaymentList(txtSeach.Text);
            GridView_PatientList.DataSource = respose;
        }
    }
}
