using System;
using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class SystemUserModel
    {
        public int? ID { get; set; }
        [Required]
        public string Name { get; set; }
        
        public string UserName { get; set; }
        [Required]
        public string Mobile { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public string Address { get; set; }
        public string Type { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string EmpCode { get; set; }
        public Nullable<int> DistrictID { get; set; }
        public Nullable<int> StateID { get; set; }
        public Nullable<int> CountryID { get; set; }
        public int? RoleID { get; set; }
        public int? MachineID { get; set; }
        public bool Active { get; set; }        
    }
    public class AadhaarValidation : ValidationAttribute
    {
        private readonly string _aadhar;
        public AadhaarValidation(string aadhar)
            : base("{0} has to many words.")
        {
            _aadhar = aadhar;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;
           
            string textValue = value.ToString();
            if (textValue.Length == 12)
            {
                if (System.Text.RegularExpressions.Regex.IsMatch(textValue.Trim(), @"^(\d{12}|\d{16})$"))
                {
                    return ValidationResult.Success;
                }
            }
            var errorMessage = FormatErrorMessage((validationContext.DisplayName));
            return new ValidationResult(errorMessage);
        }
    }

}