namespace CRM.API.Models
{
    public class FollowUpModal
    {
        public int? ID { get; set; }
        public string lastFollowUp { get; set; }
        public string nextFollowUp { get; set; }
        public int followUpTypeID { get; set; }
        public int projectID { get; set; }
        public int personID { get; set; }
        public string remarks { get; set; }
    }
}