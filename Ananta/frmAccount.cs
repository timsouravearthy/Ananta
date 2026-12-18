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
    public partial class frmAccount : Form
    {
        public frmAccount()
        {
            InitializeComponent();
        }

        private void frmAccount_Load(object sender, EventArgs e)
        {
            AccountModel res = new AccountModel();
            res = Account.GetAccount();
            if (res != null)
            {
                lblName.Text = res.Name;
                lblUserName.Text = res.UserName;
                lblPassword.Text = res.Password;
                lblGender.Text = res.Gender;
                lblDOB.Text = "";
                if (res.DOB != null)
                {
                    lblDOB.Text = (res.DOB);
                }
                lblEmpCode.Text = res.EmpCode;
                lblDes.Text = res.Designation;
            }
        }
    }
}
