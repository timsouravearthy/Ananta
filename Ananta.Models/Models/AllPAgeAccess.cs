namespace Ananta.Models
{
    public class AllPAgeAccess
    {
        public int ID { get; set; }
        public string PageName { get; set; }
        public string PageUrl { get; set; }
        public bool ToValidate { get; set; }
        public string PageAction { get; set; }
        public int? ParentPageID { get; set; }
        public bool IsChecked { get; set; }
    }
}