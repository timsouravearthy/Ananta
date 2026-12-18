using System;
using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class UserDocumentModel
    {
        public int ID { get; set; }
        public int UID { get; set; }
        [Required(ErrorMessage ="DocumentType Field Is require")]
        public Nullable<int> TypeID { get; set; }
       
        public string Name { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public string CreatedBy { get; set; }

    }
}