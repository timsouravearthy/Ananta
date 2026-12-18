using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ananta.Models
{
    public class OrganizationModel
    {
        [Required]
        public int ID { get; set; }
        [Required]
        public int? IndustryID { get; set; }
        public Nullable<int> LeadOwnerID { get; set; }
        public Nullable<int> LeadOwnerID2 { get; set; }
        public string BrandName { get; set; }
        [Required]
        public string CompanyName { get; set; }
        public string IndustryName { get; set; }
        public string Potential { get; set; }
        public string Logo { get; set; }
        public string Profession { get; set; }

        public string Phone { get; set; }
        public string Mobile2 { get; set; }
        public string Fax { get; set; }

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
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public string Phone2 { get; set; }

        public string ParentGroup { get; set; }
        public string ShippingAddress { get; set; }
        public string ShippingCode { get; set; }
    }
}
