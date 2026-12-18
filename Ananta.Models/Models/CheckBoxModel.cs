namespace Ananta.Models
{
    public class CheckBoxModel
    {
        // [Required(false)]
        public int? ID
        {
            get;
            set;
        }



        public int PageID
        {
            get;
            set;
        }
        public string RoleID
        {
            get;
            set;
        }
        public string PageAccess_URL
        {
            get;
            set;
        }
        public string GroupName
        {
            get;
            set;
        }
        public string AccessName
        {
            get;
            set;
        }


        public bool Checked
        {
            get;
            set;
        }
        public bool ToValidate
        {
            get;
            set;
        }
    }
}