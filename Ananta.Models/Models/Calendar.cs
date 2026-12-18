using System;

namespace Ananta.Models
{
    public class Calendar
    {
        
        public int ID { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public Nullable<System.DateTime> start { get; set; }
        public string userName { get; set; }
        public Nullable<int> userId { get; set; }
        public Nullable<int> projectId { get; set; }
        public string projectName { get; set; }
        public Nullable<int> PriorityID { get; set; }
        public string Priority { get; set; }
        public string ColorCode { get; set; }
        public string Createdby { get; set; }
        public bool Isclosed { get; set; }
    }
}