using RBSCore.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anantaa.Utils.Classes
{
    public class Formats
    {
        public static string Header(string value)
        {
            return String.Format("<b style='text-decoration:underline;'>{0}</b><br/>", value);
        }

        public static string FormatProject(string projectName, int projectID)
        {
            if (String.IsNullOrEmpty(projectName))
                return String.Empty;
            return String.Format("<a href='https://app.helpsales.in/Project/Details/{1}'>{0}</a>", projectName, projectID);
        }

        public static string FormatEmail(string emailAddress)
        {
            return String.Format("<a href='mailto:{0}'>{1}</a>", emailAddress, emailAddress);
        }

        public static string FormatMobile(string mobileNumber)
        {
            return String.Format("<a href='tel:{0}'>{1}</a>", mobileNumber, mobileNumber);
        }

        public static string GetHeaderCell(string value)
        {
            return String.Format("<th>{0}</th>", value);
        }
        public static string GetCell(string value)
        {
            return String.Format("<td>{0}</td>", value);
        }

        public static string EmailFooter(string email, string name)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<br/><br/><hr/>HelpSales - Making Sales Easy.<br/>");
            sb.Append("<small>Do not reply back to this email. In case of any discrepancy, contact our support at " + FormatEmail("support@helpsales.in") + ".</small>");
            sb.AppendFormat("<br/><br/><center>Copyright © {0} Rebin Infotech, All rights reserved.<br/>", DateTime.Now.Year);
            sb.Append("This email was sent to " + FormatEmail(email) + " for user " + name);
            sb.Append("</center>");
            return sb.ToString();
        }

        public static string EmailHeader(string name)
        {
            string style = "<head><style type='text/css'>td, th {border:1px solid #CCC;padding:5px;}</style></head>";
            return String.Format(@"{0}Hi {1},<br/><br/>", style, name);
        }

        public static string FormatEmailHeader(string subject, string firstName)
        {
            return subject.Replace("[FIRST_NAME]", firstName)
                            .Replace("[TODAYS_DATE]", DateTime.Now.ToIndianDateTime().ToString("dd/MM/yy"))
                            .Replace("[YESTERDAY_DATE]", DateTime.Now.ToIndianDateTime().AddDays(-1).ToString("dd/MM/yy"));
        }
    }
}
