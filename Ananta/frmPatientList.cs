using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.OleDb;
using Ananta.Model;

namespace Ananta
{
    public partial class frmPatientList : Form
    {
        public frmPatientList()
        {
            InitializeComponent();
        }


        private void frmPatientList_Load(object sender, EventArgs e)
        {

            DataTable dataTable = new DataTable();
            dataTable = Payment.PaymentList("");
            GridView_PatientList.DataSource = dataTable;
            GridView_PatientList.Columns[0].Width = 70;
            GridView_PatientList.Columns[1].Width = 100;
            GridView_PatientList.Columns[2].Width = 120;
            GridView_PatientList.Columns[3].Width = 100;
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => this.WindowState = FormWindowState.Normal));
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void GridView_PatientList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            PaymentModel data = new PaymentModel();
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && GridView_PatientList.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                // Get the value of the selected cell
                data.Id = Convert.ToInt32(GridView_PatientList.Rows[e.RowIndex].Cells[0].Value.ToString());
                data.Name = GridView_PatientList.Rows[e.RowIndex].Cells[2].Value.ToString();
                data.Mobile = GridView_PatientList.Rows[e.RowIndex].Cells[3].Value.ToString();
                data.amount = Convert.ToDecimal(GridView_PatientList.Rows[e.RowIndex].Cells[4].Value.ToString());
                data.paytype = GridView_PatientList.Rows[e.RowIndex].Cells[5].Value.ToString();
                data.UHId = GridView_PatientList.Rows[e.RowIndex].Cells[7].Value.ToString();
                frmPatientPayment.ID = GridView_PatientList.Rows[e.RowIndex].Cells[8].Value.ToString();
                data.PatientNo = GridView_PatientList.Rows[e.RowIndex].Cells[8].Value.ToString();
                data.Address = GridView_PatientList.Rows[e.RowIndex].Cells[10].Value.ToString();
                MDIParentDashboard.NewPatient = false;

                frmPatientPayment payment = new frmPatientPayment(data);
                this.Hide();
                payment.ShowDialog();
            }

        }

        private void txtSeach_TextChanged(object sender, EventArgs e)
        {

            DataTable dataTable = new DataTable();
            dataTable = Payment.PaymentList(txtSeach.Text);
            GridView_PatientList.DataSource = dataTable;
        }
    }
}
