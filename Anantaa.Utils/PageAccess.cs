using Ananta.Models;
using Anantaa.Utils.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ananta.Utils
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