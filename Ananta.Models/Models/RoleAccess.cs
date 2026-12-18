using System;
using System.Collections.Generic;

namespace Ananta.Models
{
    public class RoleAccess
    {
        
        public Nullable<int> roleid { get; set; }
        public List<CheckBoxModel> PageList { get; set; }
        public List<GetAccessFor_Result> access { get; set; }
        public List<GetGroupName_Result> groupaccess { get; set; }
        //public int RoleID { get; set; }
        public bool Checked { get; internal set; }
    }
}