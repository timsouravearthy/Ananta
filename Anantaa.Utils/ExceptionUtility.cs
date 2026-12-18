using Ananta.Models;
using Anantaa.Utils.Classes;
using RBSCore;
using RBSCore.Classes;
using RBSCore.Extensions;
using System;
using System.Linq;
using System.Web;

namespace Anantaa.Utils
{
    public class ExceptionUtility
    {
        public static void HandleException(Exception ex, string filename, string url, string siteName, string userName, int userID,string formdataAPI)
        {
            if (ex.StackTrace != null && ex.Message != null)
            {
                if (ex.Message.Contains("Thread was being aborted."))
                {
                    return;
                }
                System.Data.Entity.Validation.DbEntityValidationException ef = ex as System.Data.Entity.Validation.DbEntityValidationException;

                ExceptionLog clsdbo_ExceptionLog = new ExceptionLog();
                clsdbo_ExceptionLog.CreatedDateTime = DateTime.Now.ToIndianDateTime();
                clsdbo_ExceptionLog.Exception = "Exception occurred in " + Environment.MachineName + Environment.NewLine;

                if (ef == null)
                    clsdbo_ExceptionLog.Exception += ex.Message + Environment.NewLine + ex.StackTrace + " " + filename;
                else
                    clsdbo_ExceptionLog.Exception += String.Format("{0}{1}Validation errors:{1}{2}", ef, Environment.NewLine, String.Join(Environment.NewLine, ef.EntityValidationErrors.Select(e => string.Join(Environment.NewLine, e.ValidationErrors.Select(v => string.Format("{0} - {1}", v.PropertyName, v.ErrorMessage)))).ToList())) + " in file - " + filename;

                if (ex.InnerException != null)
                    clsdbo_ExceptionLog.Exception += " Inner Exception Message: " + GetInnerExceptionMessage(ex.InnerException);

                clsdbo_ExceptionLog.LoggedBy = userName;

                using (AnantaEntities db = new AnantaEntities())
                {
                    db.ExceptionLogs.Add(clsdbo_ExceptionLog);
                    db.SaveChanges();
                    SendExceptionEmail(url, siteName, userName, userID, clsdbo_ExceptionLog.Exception, ex,formdataAPI);
                }
            }
        }

        public static string GetInnerExceptionMessage(Exception ex)
        {
            if (ex.InnerException == null)
                return ex.Message;

            return ex.Message + Environment.NewLine + "Inner Exception Message: " + GetInnerExceptionMessage(ex.InnerException);
        }

        public static void SendExceptionEmail(string url, string siteName, string userName, int userID, string message, Exception ex,string formData)
        {
            ExceptionEmailSettings settings = new ExceptionEmailSettings();

            settings.ErrorURL = url;
            settings.ErrorSource = ex.Source;
            settings.ErrorMethod = ex.TargetSite.ToString();
            settings.SiteName = siteName;
            settings.ApplicationUsername = userName;
            settings.UserID = userID;
            settings.MailBody = message+"\n"+formData;
            
            EmailHandler.SendExceptionEmail(settings);
        }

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
                                                        userName, userID, "");
        }
    }
}