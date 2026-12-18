using System;
using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class AddLeadModel
    {
        [Required]
        public int LeadID { get; set; }
        public Nullable<int> ID { get; set; }
        public Nullable<int> DepartmentID { get; set; }
        public string BrandName { get; set; }
        [Required]
        public string CompanyName { get; set; }
        public string Logo { get; set; }
        public string Profession { get; set; }
        public string Phone { get; set; }
        public string Mobile2 { get; set; }
        public string Fax { get; set; }
        //public int LeadOwnerID { get; set; }
        [DataType(DataType.EmailAddress)]
        public string PrimaryEmail { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email2 { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public Nullable<int> CityId { get; set; }
        public string CityName { get; set; }
        public Nullable<int> PinCode { get; set; }
        public string BillingAddress { get; set; }
        public string WebsiteAddress { get; set; }
        public string Remarks { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public string ProfileImage { get; set; }
        public Nullable<int> OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        [Required]
        public string Mobile1 { get; set; }
        [DataType(DataType.EmailAddress)]
        public string WorkEmail { get; set; }
        [DataType(DataType.EmailAddress)]
        public string PersonalEmail { get; set; }
        public string Designation { get; set; }
        public Nullable<int> ReferralSourceId { get; set; }
        public string ReferredBy { get; set; }
        public string BNIRegion { get; set; }
        public bool IsProspect { get; set; }
        public Nullable<int> PersonProjectTypeId { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CompanyID { get; set; }
        public string AnniversaryDate { get; set; }
        public string BirthDate { get; set; }
        public Nullable<int> StatusID { get; set; }
        [Required]
        public bool hasProject { get; set; }
        public string ProjectName { get; set; }
        public Nullable<int> ProjectTypeID { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<int> Status { get; set; }
    }
}