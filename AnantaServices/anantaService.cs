using System;
using System.ServiceProcess;
using System.Timers;
using Ananta.Utils;
using Anantaa.Utils.logs;
using Anantaa.Utils;
namespace AnantaServices
{
    partial class anantaService : ServiceBase
    {
        Timer timer = new Timer();
        public anantaService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            // TODO: Add code here to start your service.
            WriteToFile.Write("Service is started at " + DateTime.Now);
            timer.Elapsed += new ElapsedEventHandler(OnElapsedTime);
            timer.Interval = 1000; //number in milisecinds
            timer.Enabled = true;
        }

        protected override void OnStop()
        {
            // TODO: Add code here to perform any tear-down necessary to stop your service.
            WriteToFile.Write("Service is stopped at " + DateTime.Now);
        }
        private void OnElapsedTime(object source, ElapsedEventArgs e)
        {
            UtilsControl.HiddenFolder();
            var access = UtilsControl.AccessToOpen;
            WriteToFile.Write("Service is recall at " + access.ToString());
            if (access==false)
            {
                UtilsControl.ApplicationClose();
            }
            else
            {
                UtilsControl.ApplicationOpen();
            }

           /* if (Control.ApplicationStatus)
            {
                Control.MyApplicationOpen();
            }
            else
            {
                Control.MyApplicationClose();
            }*/
        }
    }
}
