using System;
using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class EmailTemplateModel
    {
        public int ID { get; set; }
        [Required]
        public string Key { get; set; }
        [Required]
        public string EmailSubject { get; set; }
        [Required]
        public string EmailBody { get; set; }
        public string AttachmentFile { get; set; }
        public int ClientID { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public DocumentUpload DocumentUpload { get; set; }
        public string CreateDocumentUpload { get; set; }
    }
}