using System;
using System.ComponentModel.DataAnnotations;
namespace Ananta.Models
{

    public class PeopleModel
    {
        public int? Leadid { get; set; }
        [Required]
        public int ID { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public string ProfileImage { get; set; }
        [Required]
        public int? OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        [Required]
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
        //[Required]
        [DataType(DataType.EmailAddress)]
        public string WorkEmail { get; set; }
        [DataType(DataType.EmailAddress)]
        public string PersonalEmail { get; set; }
        public string Designation { get; set; }
        public Nullable<int> ReferralSourceId { get; set; }
        public string ReferredBy { get; set; }
        public string BNIRegion { get; set; }
        public string Remarks { get; set; }
        public bool IsProspect { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public string AnniversaryDate { get; set; }
        public string BirthDate { get; set; }
        public DocumentUpload DocumentUpload { get; set; }
        public string CreateDocumentUpload { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public Nullable<int> DepartmentID { get; set; }
        public string ProjectName { get; set; }
    }
}