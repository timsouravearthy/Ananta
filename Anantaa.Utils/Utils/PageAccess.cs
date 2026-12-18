using Ananta.Models;
using Anantaa.Utils.Classes;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Anantaa.Utils
{

    public class PageAccess
    {
        public static string HasAccess(string url)
        {
            if (CurrentUser.RoleID != 1)
            {
                if (GetPageURLs().Contains(url))
                    return "";
                else
                    return "none";
            }
            return "";
            
        }
        public static string HasExportAccess(string url)
        {
            if (CurrentUser.RoleID != 1)
            {
                if (GetPageURLs().Contains(url))
                    return "";
                else
                    return "no-export";
            }
            return "";

        }

        public static string HasImportAccess(string url)
        {
            if (CurrentUser.RoleID == 1)
            {
                return "isimport";
            }
            else
            {
                if (GetPageURLs().Contains(url))
                    return "isimport";
                else
                    return "";
            }

        }

        public static string HasShowAllAccess(string url)
        {
            if (CurrentUser.RoleID == 1)
            {
                return "allow-showall";
            }
            else
            {
                if (GetPageURLs().Contains(url))
                    return "allow-showall";
                else
                    return "";
            }

        }
        public static List<string> GetPageURLs()
        {
            if (CurrentUser.RoleID <= 0)
                return null;

            using (AnantaEntities db = new AnantaEntities())
            {
                List<string> data = db.GetPageAccessByRoleID(CurrentUser.RoleID).ToList();
                HttpContext.Current.Session["PageURLs"] = data;

                List<string> urls = (HttpContext.Current.Session["PageURLs"]) as List<string>;

                return urls;
            }

        }


        public static bool CheckAndAddPageURL(int RoleId, string url)
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                string finalURL = url.ToLower();
                //Utils.SaveURL.AddUrl(finalURL,"W"); //Add Url in Analytics_Url Table
                var data = db.GetPageDetails(RoleId, finalURL).FirstOrDefault();
                List<string> urldata = db.GetPageAccessByRoleID(RoleId).ToList();
                HttpContext.Current.Session["PageURLs"] = urldata;

                List<string> urls = (HttpContext.Current.Session["PageURLs"]) as List<string>;

                if (data == null && CurrentUser.RoleID != 1)
                    return false;

                return true;
            }

        }
    }
}