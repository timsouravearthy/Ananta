
using Ananta.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CRMMantra.Classes
{
    public class CurrentUser
    {
        public static SystemUser Profile
        {
            get
            {
                if (HttpContext.Current.Session["User"] != null)
                    return HttpContext.Current.Session["User"] as SystemUser;

                return null;
            }
        }

        public static int ID
        {
            get
            {
                return Profile != null ? Profile.ID : -1;
            }
        }

        public static int RoleID
        {
            get
            {
                if (Profile != null)
                    return (int)Profile.RoleID;

                return -1;
            }
        }

        public static int ClientID
        {
            get
            {
                if (Profile != null)
                    return Profile.ID;

                return -1;
            }
        }

        public static string FirstName
        {
            get
            {
                return Profile != null ? Profile.Name : String.Empty;
            }
        }
        public static string FullName
        {
            get
            {
                return Profile != null ? String.Format("{0}", Profile.Name) : String.Empty;
            }
        }

        //public static string GetUserFullName(int? id)
        //{
        //    using (NiceERPDBContext db = new NiceERPDBContext())
        //    {
        //        var user = db.SystemUser.Where(m => m.ID == id).FirstOrDefault();
        //        if (user != null)
        //        {
        //            return user.FirstName + " " + user.LastName;
        //        }


        //        return string.Empty;
        //    }
        //}

        public static EmailSetting EmailSettings { get; set; }

        public class EmailSetting
        {
            public string HostName { get; set; }

            public int Port { get; set; }

            public string UserName { get; set; }

            public string Password { get; set; }

        }
    }
}