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
using Anantaa.Utils.logs;
namespace Ananta
{
    public partial class frmControl : Form
    {
        public frmControl()
        {
            InitializeComponent();
        }

        private void CloseNotepad_Click(object sender, EventArgs e)
        {
            Process[] notepads = Process.GetProcessesByName("MaxPulse");
            if (notepads.Length > 0)
            {
                foreach (Process notepad in notepads)
                {
                    // Close each instance of Notepad
                    notepad.Kill();
                }
            }
            else
            {
                MessageBox.Show("MaxPulse is not running.");
            }
        }

        private void btnOpenNotepad_Click(object sender, EventArgs e)
        {
            /*if (Process.GetProcessesByName("MaxPulse").Length == 0)
            {
                // Start Notepad if it's not already running
                Process.Start(@"C:\MEDICORE\MaxPulse_General\MaxPulse.exe");
            }
            else
            {
                MessageBox.Show("MaxPulse is already running.");
            }*/
           /* var access = Utils.Control.AccessToOpen;
            WriteToFile.Write("Service is recall at " + access.ToString());
            if (access == false)
            {
                Utils.Control.ApplicationClose();
            }
            else
            {
                Utils.Control.ApplicationOpen();
            }*/

            
        }
    }
}
