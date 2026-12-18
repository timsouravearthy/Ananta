using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ananta.Model
{
    public class SystemUser
    {
        public static int ID()
        {
            return MDIParentDashboard.UserID;
        }
        public static string Name()
        {
            return MDIParentDashboard.Name_U;
        }
        public static string UserName()
        {
            return MDIParentDashboard.UserName;
        }
        public static string GetMachineNo()
        {
            return MDIParentDashboard.MachineNo;
        }
        public static string GetHospitalCode()
        {
            return MDIParentDashboard.HospitalCode;
        }
        public static string GetHospitalName()
        {
            return MDIParentDashboard.HospitalName;
        }
    }
}
