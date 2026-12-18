using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class HospitalModal
    {
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        [Required]
        public string MobileNo { get; set; }
        [Required]
        public Nullable<int> DistrictID { get; set; }
        [Required]
        public Nullable<int> StateID { get; set; }
        [Required]
        public Nullable<int> CountryID { get; set; }
        public string PinCode { get; set; }
        public string Address { get; set; }
        [Required]
        public string RegitrationDate { get; set; }
        public string Website { get; set; }
        public bool Active { get; set; }
        [Required]
        public Nullable<decimal> APGAmount { get; set; }
        [Required]
        public Nullable<decimal> HRVAmount { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var ValidationResult = new List<ValidationResult>();
            if(!CountryID.HasValue || CountryID == 0)
            {
                ValidationResult.Add(new ValidationResult("Country Is Required !", new[] { nameof(CountryID) }));
            }
            if(!StateID.HasValue || StateID == 0)
            {
                ValidationResult.Add(new ValidationResult("State Is Required !", new[] { nameof(StateID) }));
            }
            if(!DistrictID.HasValue || DistrictID == 0)
            {
                ValidationResult.Add(new ValidationResult("District Is Required !", new[] { nameof(DistrictID) }));
            }
            return ValidationResult;
        }
    }
}