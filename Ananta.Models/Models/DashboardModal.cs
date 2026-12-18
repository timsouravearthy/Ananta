using System.Collections.Generic;

namespace Ananta.Models
{
    public class DashboardModal
    {
        public Calendar Calendar { get; set; }
        public ICollection<ProjectTypeCount_Result> ProjectCount { get; set; }
    }
}