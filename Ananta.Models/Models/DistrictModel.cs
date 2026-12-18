using System;
using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class DistrictModel
    {
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        public Nullable<int> Code { get; set; }
        [Required]
        public int StateID { get; set; }
        [Required]
        public int CountryID { get; set; }
        public bool IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
    }
}