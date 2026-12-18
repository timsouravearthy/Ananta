using System;
using System.Collections.Generic;

namespace Ananta.Models
{
    public class TaskModal
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Remark { get; set; }
        public string TaskDateTime { get; set; }
        public string ProjectName { get; set; }
        public string Prioty { get; set; }
        public Nullable<int> ProjectID { get; set; }
        public Nullable<int> UserID { get; set; }
        public Nullable<int> PriorityID { get; set; }

        public List<GetTaskDetails_Result> getTaskDetails_Results { get; set; }
    }
}