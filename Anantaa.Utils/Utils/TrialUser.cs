using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anantaa.Utils
{
    public class TrialUser
    {
        public static void SendEmail(string email, string firstname, string lastname, string mobile)
        {
            EmailUtility.SendNotificationsEmail("Trial Period has Expired", "<html>Dear User, <br/>Thanks For signing Up For Help Sales. We Hope You had enjoyed free trial. We'd love to keep you as a customer. Your Free trial has Expired now for complete subscription. Please click on below link <br/>https://www.rebininfotech.com/products/customer-relationship-management</html>", email);
            EmailUtility.SendNotificationsEmail("Trial Period has Expired", "<html>Dear Admin,<br/> Trial Period has Expired for this Customer : Name " + firstname + " " + lastname + " <br/>Email ID:" + email + " <br/>Contact No." + mobile + "</html>", "nitesh@rebininfotech.com");
        }
    }
}
