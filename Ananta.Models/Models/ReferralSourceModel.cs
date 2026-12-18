using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class ReferralSourceModel
    {
        [Required]
        public long ID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}