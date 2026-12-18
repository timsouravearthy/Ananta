using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class CronModel
    {
        public int Id { get; set; }
        public string URL { get; set; }
        public string Frequency { get; set; }
        public string Time { get; set; }
        [Required]
        public string StartDate { get; set; }
        public string EndDate { get; set; }
    }
}