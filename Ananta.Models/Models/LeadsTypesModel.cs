using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class LeadsTypesModel
    {
        public int ID { get; set; }
        [Required]
        public string LeasdType { get; set; }
    }
}