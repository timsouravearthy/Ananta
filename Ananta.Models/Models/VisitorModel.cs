using System;
using System.ComponentModel.DataAnnotations;
namespace Ananta.Models
{

    public class VisitorModel
    {
        public int ID { get; set; }
        [Required]
        public string VisitorName { get; set; }
        [Required]
        public string ContactNumber { get; set; }
        public string VisitorEmail { get; set; }
        public string CompanyName { get; set; }
        public string Designation { get; set; }
        public string PurposeOfVisit { get; set; }
        public string Remarks { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }

    }
}