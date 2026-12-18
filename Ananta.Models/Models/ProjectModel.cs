using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class ProjectModel
    {
        [Required]
        public int ID { get; set; }
        [Required]
        public int PeopleID { get; set; }
        [Required]
        public string ProjectName { get; set; }
        [Required]
        public Nullable<int> ProjectTypeID { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public Nullable<decimal> Amount { get; set; }
        [Required]
        public Nullable<int> Status { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string PeopleName { get; set; }
        public string ProjectType { get; set; }
        public int PersonID { get; set; }
        public string Remarks { get; set; }
        public string Description { get; set; }
        public string StatusName { get; set; }
        public string WorkEmail { get; set; }
        public string Mobile { get; set; }
        public List<GetStatus_Result> StatusDDL { get; set; }
        public DocumentUpload DocumentUpload { get; set; }
        public string CreateDocumentUpload { get; set; }
        public string OrgName { get; set; }
        public int? OrgID { get; set; }
        public string OrgAddress { get; set; }
        public string OrgPhone { get; set; }
        public string OrgEmail { get; set; }
        public string MultPeople { get; set; }
        public Nullable<int> StatusID { get; set; }
        public List<GetEmails_Result> EmailDetails{ get; set; }
    }
}