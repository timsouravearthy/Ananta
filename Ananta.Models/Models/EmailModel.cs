using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ananta.Models
{
    public class EmailModel
    {
        public Nullable<int> ID { get; set; }
        public Nullable<int> EmailUserTypeID { get; set; }
        public int FrequencyID { get; set; }
        public string Name { get; set; }
        public string DefaultStartDate { get; set; }
        public string DefaultStarttime { get; set; }
        public string Description { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
        public Nullable<int> ClientID { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }
}
