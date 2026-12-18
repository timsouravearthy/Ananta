using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class QuoteModel
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "The email address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
        [Required]
        public string ProjectDetails { get; set; }
        [Required]
        public string ExpectedTimeFrame { get; set; }
    }
}