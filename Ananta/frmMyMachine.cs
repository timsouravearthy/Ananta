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
    public partial class frmMyMachine : Form
    {
        public frmMyMachine()
        {
            InitializeComponent();
        }

        private void frmMyMachine_Load(object sender, EventArgs e)
        {
            MachineModel res = new MachineModel();
            res = Machine.GetInfo();
            if (res != null)
            {
                lblMachineName.Text = res.Name;
                lblMachineNo.Text = res.MachineNo;
                lblMake.Text = Convert.ToDateTime(res.Make).ToString("dd/MM/yyyy");
                lblModel.Text = res.Model;
                lblHospital.Text = res.Hostipal;
                lblDescription.Text = res.Discription;
                lblAddress.Text = res.Address;
            }
        }
    }
}
