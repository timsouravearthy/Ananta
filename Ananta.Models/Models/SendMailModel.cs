using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class SendMailModel
    {
        public int PersonID { get; set; }
        public int? ProjectID { get; set; }

        [Required]
        public string ActionTaken { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string EmailID { get; set; }
        [Required]
        public string EmailBody { get; set; }
        [Required]
        public string EmailSubject { get; set; }
        public string Cc { get; set; }
        public string Bcc { get; set; }
    }
}