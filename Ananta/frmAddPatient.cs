using Ananta.Model;
using Anantaa.Utils.logs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ananta
{
    public partial class frmAddPatient : Form
    {
        public frmAddPatient()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                PaymentModel data = new PaymentModel();
                if (txtUHID.Text.Trim() == null || txtUHID.Text.Trim() == "")
                {
                    MessageBox.Show("Enter UHID");
                    return;
                }
                else
                {
                    data.UHId = txtUHID.Text;
                }
                if (txtPatientID.Text.Trim() == null || txtPatientID.Text.Trim() == "")
                {
                    MessageBox.Show("Enter ID");
                    return;
                }
                else
                {
                    data.PatientNo = txtPatientID.Text;
                }
                if (txtName.Text.Trim() == null || txtName.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Name"); return;
                }
                else
                {
                    data.Name = txtName.Text;
                }
                string mobileNumber = txtMobileNo.Text.Trim();

                // Regular expression pattern for a typical mobile number format
                string pattern = @"^[1-9]\d{9}$";

                if (Regex.IsMatch(mobileNumber, pattern))
                {
                    ///MessageBox.Show("Valid mobile number!");
                }
                else
                {
                    MessageBox.Show("Invalid mobile number! Please enter a valid 10-digit mobile number."); return;
                }
                if (txtMobileNo.Text.Trim() == null || txtMobileNo.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Mobile No."); return;
                }
                else
                {
                    data.Mobile = txtMobileNo.Text;
                }

                /*if (txtAmount.Text.Trim() == null || txtAmount.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Amount"); return;
                }
                else
                {
                    data.amount = Convert.ToDecimal(txtAmount.Text);
                }*/
                /*if (txtPayType.Text.Trim() == null || txtPayType.Text.Trim() == "")
                {
                    MessageBox.Show("Choose Payment Type"); return;
                }
                else
                {
                    data.paytype = txtPayType.SelectedItem.ToString();
                }*/
                if (txtAddress.Text.Trim() == null || txtAddress.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Address"); return;
                }
                else
                {
                    data.Address = txtAddress.Text;
                }
                if (txtCountry.SelectedItem == "" || txtCountry.SelectedItem == null)
                {
                    MessageBox.Show("Choose Country"); return;
                }
                else
                {
                    data.Country = txtCountry.Text;
                }
                if (txtState.SelectedItem == "" || txtState.SelectedItem == null)
                {
                    MessageBox.Show("Choose State"); return;
                }
                else
                {
                    data.State = txtState.Text;
                }
                if (txtDistrict.SelectedItem == "" || txtDistrict.SelectedItem == null)
                {
                    MessageBox.Show("Choose District"); return;
                }
                else
                {
                    data.Dist = txtDistrict.Text;
                    data.DistID = Convert.ToInt32(txtDistrict.SelectedValue.ToString());
                }
                data.amount = 0;

                bool res = false;

                res = Payment.Save(data);

                if (res)
                {
                    Clipboard.SetText(data.PatientNo);
                    WriteToFile.Write(data.Name + " New patient Add -----" + DateTime.Now);

                    txtPatientID.Text = ""; txtName.Text = ""; txtAddress.Text = ""; //txtPayType.SelectedItem = null;
                    //txtAmount.Text = "";
                    txtMobileNo.Text = "";
                    frmPatientPayment payment = new frmPatientPayment(data);
                    this.Hide();
                    payment.ShowDialog();

                }
            }
            catch (Exception ex)
            {
               ExceptionLog.Save(ex); WriteToFile.Error(ex.ToString());
            }
        }

        private void frmAddPatient_Load(object sender, EventArgs e)
        {
            txtPatientID.Text = Patient.PatientID();
            var Country = Master.CountryList();
            txtCountry.DataSource = Country;
            txtCountry.DisplayMember = "Name";
            txtCountry.ValueMember = "ID";
            txtCountry.SelectedItem = "India";
        }



        private void txtID_Leave(object sender, EventArgs e)
        {
            PatientModel data = new PatientModel();
            if (txtPatientID.Text.Trim() == null || txtPatientID.Text.Trim() == "")
            {
                //MessageBox.Show("Enter ID");
                return;
            }
            else
            {
                data.Id = txtPatientID.Text;
            }
            if (Patient.CheckID(data))
            {
                MessageBox.Show(txtPatientID.Text + " - this ID already used !");
                txtPatientID.Text = "";
                return;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        public bool checkInt(string input)
        {
            int result;
            return int.TryParse(input, out result);
        }
        private void txtCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var id = txtCountry.SelectedValue.ToString();
                if (checkInt(id))
                {
                    var data = txtState.Items.Count;
                    if (data > 0)
                    {
                        txtState.DataSource = null;
                        txtState.Items.Clear();
                        //txtState.Items.RemoveAt(data);
                    }
                    var State = Master.StateList(Convert.ToInt32(id));
                    txtState.DataSource = State;
                    txtState.DisplayMember = "Name";
                    txtState.ValueMember = "ID";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.Save(ex); WriteToFile.Error(ex.ToString());
            }
        }

        private void txtState_SelectedIndexChanged(object sender, EventArgs e)
        {
            var id = txtState.SelectedValue;
            string ids = "";
            if (id != null)
            {
                ids = id.ToString();
            }
            if (checkInt(ids))
            {
                var data = txtDistrict.Items.Count;
                if (data > 0)
                {
                    txtDistrict.DataSource = null;
                    txtDistrict.Items.Clear();
                    // txtDistrict.Items.RemoveAt(data);
                }
                var State = Master.DistList(Convert.ToInt32(id));
                txtDistrict.DataSource = State;
                txtDistrict.DisplayMember = "Name";
                txtDistrict.ValueMember = "ID";
            }
        }



        private void txtMobileNo_TextChanged(object sender, EventArgs e)
        {
            string mobileNumber = txtMobileNo.Text.Trim();

            // Regular expression pattern for a typical mobile number format
            string pattern = @"^[1-9]\d{9}$";

            if (Regex.IsMatch(mobileNumber, pattern))
            {
                // MessageBox.Show("Valid mobile number!");
            }
            else
            {
                MessageBox.Show("Invalid mobile number! Please enter a valid 10-digit mobile number.");
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // Allow only one decimal point
            if ((e.KeyChar == '.') && ((sender as System.Windows.Forms.TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtMobileNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // Allow only one decimal point
            if ((e.KeyChar == '.') && ((sender as System.Windows.Forms.TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
            var no=txtMobileNo.Text;
        }

        private void cmbTestType_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
