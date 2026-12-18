using Ananta.Models;
using Anantaa.Utils.Classes;
using RBSCore;
using RBSCore.Classes;
using RBSCore.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Ananta.Utils
{
    public class ExceptionUtility
    {
        public static void HandleException(Exception ex, string filename)
        {
            string userName = "Anonymous";
            int userID = -1;

            if (CurrentUser.Profile != null && CurrentUser.Profile.Email.Length > 0)
            {
                userName = CurrentUser.Profile.Email;
                userID = CurrentUser.Profile.ID;
            }

            Anantaa.Utils.ExceptionUtility.HandleException(ex, filename,
                                                        HttpContext.Current.Request.Url.ToString(),
                                                        Utility.GetSetting("SITE_NAME"),
                                                        userName, userID,"");
        }
    }
}