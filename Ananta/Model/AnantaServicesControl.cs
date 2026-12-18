using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Ananta.Model
{
    public class AnantaServicesControl
    {
        public static bool IsServiceRunning(string serviceName)
        {
            using (ServiceController sc = new ServiceController(serviceName))
            {
                return sc.Status == ServiceControllerStatus.Running;
            }
        }

        public static void StartService(string serviceName)
        {
            using (ServiceController sc = new ServiceController(serviceName))
            {
                sc.Start();
                sc.WaitForStatus(ServiceControllerStatus.Running);
            }
        }

        public static void StopService(string serviceName)
        {
            using (ServiceController sc = new ServiceController(serviceName))
            {
                sc.Stop();
                sc.WaitForStatus(ServiceControllerStatus.Stopped);
            }
        }
    }
}
