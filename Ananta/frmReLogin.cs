using Ananta.Model;
using Anantaa.Utils.logs;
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
    public partial class frmReLogin : Form
    {
        public frmReLogin()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            LoginModel data = new LoginModel();

            if (txtUserName.Text.Trim() == null || txtUserName.Text.Trim() == "")
            {
                MessageBox.Show("Enter UserName !");
                return;
            }
            else
            {
                data.UserName = txtUserName.Text;
            }
            if (txtPassword.Text.Trim() == null || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Enter Password !");
                return;
            }
            else
            {

                data.Passwaod = txtPassword.Text;
            }
            if (Login.loginCheck(data, false))
            {
                frmPatientPayment.ReLoginStatus = true;
                //  WriteToFile.Write(SystemUser.Name() + "- Login Application  -------- " + DateTime.Now.ToString());

                this.Hide();
            }
            else
            {
                frmPatientPayment.ReLoginStatus = false;
                MessageBox.Show("Your username and password don't match !");
                return;
            }
        }

        private void frmReLogin_Load(object sender, EventArgs e)
        {
            frmPatientPayment.ReLoginStatus = false;
        }
    }
}
