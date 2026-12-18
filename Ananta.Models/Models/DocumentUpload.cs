using System.Collections.Generic;

namespace Ananta.Models
{
    public class DocumentUpload
    {
        public int ID { get; set; }
        public int UserId { get; set; }
        
        public string Tablename { get; set; }
        public string DocumentTypeId { get; set; }
        public string OriginalFileName { get; set; }
        public string Name { get; set; }
        public string Extension { get; set; }
        public string SmallThumbnail { get; set; }
        public string MediumThumbnail { get; set; }
        public string LargeThumbnail { get; set; }
        public System.DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public List<AllDocuments_Result> AllDocument { get; set; }
        public List<GetDocumentTypes_Result> AllDocumentType { get; set; }
        public string ActionURL { get; set; }
    }
}