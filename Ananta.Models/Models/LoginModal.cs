namespace CRM.API.Models
{
    public class LoginModal
    {
        public string EmailORMobile { get; set; }
        public string Password { get; set;}
        public string FcmToken { get; set;}
    }
}