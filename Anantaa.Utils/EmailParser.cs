using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace Ananta.Utils
{
    public class EmailParser
    {
        public const string BASE_TEMPLATE_PATH = "~/Content/EmailTemplates/";
        public const string TEMPLATE_PATH_ASSETS = BASE_TEMPLATE_PATH + "Assets/";
        public const string TEMPLATE_PATH_GENERAL = BASE_TEMPLATE_PATH + "General/";

        public const string EMAIL_NAME = "{{NAME}}";
        public const string URL = "{{URL}}";
        public const string USER_NAME = "{{USERNAME}}";
        public const string PASSWORD = "{{PASSWORD}}";

        public string GetRegistrationEmail(string name, string url, string username, string password)
        {
            string content = File.ReadAllText(HttpContext.Current.Server.MapPath(TEMPLATE_PATH_ASSETS + "Registration.tmpl"));

            content = content.Replace(EMAIL_NAME, name);
            content = content.Replace(URL, url);
            content = content.Replace(USER_NAME, username);
            content = content.Replace(PASSWORD, password);

            return content;
        }
    }
}