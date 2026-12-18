using Ananta.Models;
using Anantaa.Utils.Classes;
using RBSCore.Extensions;
using System;
using System.IO;

namespace Anantaa.Utils
{
    public class Logger
    {
        #region Oldlogudit
        //public static void LogAudit(string logMessage, string value, string UserName = "", string UID = "", string Designation = "", string Document = "", string FollowUpType = "", string Organization = "", string People = "", string Project = "", string ProjectType = "", string Referral = "", string Setting = "", string RoleMaster = "", string StatusMaster = "", string SystemUser = "", string ProjectFollowUp = "", string Updateemergency = "", string Salary = "", string Bank = "", string ViewData = "", string TableName = "", string FromID = "", string ToID = "", string Documentuploaded = "", string Task = "", string Priority = "", string PageAccess_URL = "", string GroupName = "", string ItemName = "", string ItemGroup = "", string Quotation = "", string Department = "")
        //{
        //    if (CurrentUser.Profile != null)
        //    {
        //        using (AnantaEntities db = new AnantaEntities())
        //        {
        //            logMessage = logMessage.Replace("<Task>", Task);
        //            logMessage = logMessage.Replace("<Department>", Department);
        //            logMessage = logMessage.Replace("<Quotation>", Quotation);
        //            logMessage = logMessage.Replace("<ItemGroup>", ItemGroup);
        //            logMessage = logMessage.Replace("<Priority>", Priority);
        //            logMessage = logMessage.Replace("<ItemName>", ItemName);
        //            logMessage = logMessage.Replace("<PageAccess_URL>", PageAccess_URL);
        //            logMessage = logMessage.Replace("<GroupName>", GroupName);
        //            logMessage = logMessage.Replace("<LeadName>", value);
        //            logMessage = logMessage.Replace("<Designation>", Designation);
        //            logMessage = logMessage.Replace("<Documentuploaded>", Documentuploaded);
        //            logMessage = logMessage.Replace("<FollowUpType>", FollowUpType);
        //            logMessage = logMessage.Replace("<TableName>", TableName);
        //            logMessage = logMessage.Replace("<FromID>", FromID);
        //            logMessage = logMessage.Replace("<ToID>", ToID);
        //            logMessage = logMessage.Replace("<Organization>", Organization);
        //            logMessage = logMessage.Replace("<People>", People);
        //            logMessage = logMessage.Replace("<Project>", Project);
        //            logMessage = logMessage.Replace("<ProjectType>", ProjectType);
        //            logMessage = logMessage.Replace("<Referral>", Referral);
        //            //logMessage = logMessage.Replace("<Report>", Setting);
        //            logMessage = logMessage.Replace("<RoleMaster>", RoleMaster);
        //            logMessage = logMessage.Replace("<StatusMaster>", StatusMaster);
        //            logMessage = logMessage.Replace("<SystemUser>", SystemUser);
        //            logMessage = logMessage.Replace("<ProjectFollowUp>", ProjectFollowUp);
        //            logMessage = logMessage.Replace("<Updateemergency>", Updateemergency);
        //            logMessage = logMessage.Replace("<Salary>", Salary);
        //            logMessage = logMessage.Replace("<Bank>", Bank);
        //            logMessage = logMessage.Replace("<User>", UserName);
        //            logMessage = logMessage.Replace("<ViewData>", ViewData);
        //            logMessage = logMessage.Replace("<Setting>", Setting);

        //            AuditTrail auditTrail = new AuditTrail();
        //            auditTrail.UID = (int)HttpContext.Current.Session["LoginUserID"];
        //            auditTrail.Description = logMessage;
        //            auditTrail.IPADDRESS = Utility.GetIP;
        //            auditTrail.RecordedDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
        //            db.AuditTrails.Add(auditTrail);
        //            db.SaveChanges();
        //        }
        //    }
        //}
        #endregion
        public static void LogAudit(string logMessage, string[] values)
        {

            for (int i = 0; i < values.Length; i++)
            {
                logMessage = logMessage.Replace("{" + i + "}", values[i]);
            }

            using (AnantaEntities db = new AnantaEntities())
            {
                AuditTrail auditTrail = new AuditTrail();
                if (CurrentUser.Profile != null)
                {
                    auditTrail.UID = CurrentUser.ID;
                }
                auditTrail.Description = logMessage;
                auditTrail.IPADDRESS = Utility.GetIP;
                auditTrail.RecordedDate = DateTime.Now.ToIndianDateTime();
                db.AuditTrails.Add(auditTrail);
                db.SaveChanges();
            }
        }

        public static void WriteToFile(string logMessage)
        {
            logMessage = String.Format("{0} : {1}", DateTime.Now.ToString("dd/MM/yy hh:mm:ss tt"), logMessage);

            string path = AppDomain.CurrentDomain.BaseDirectory + "\\Logs";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\ServiceLog_" + DateTime.Now.Date.ToShortDateString().Replace('/', '_') + ".log";
            if (!File.Exists(filepath))
            {
                // Create a file to write to.   
                using (StreamWriter sw = File.CreateText(filepath))
                {
                    sw.WriteLine(logMessage);
                }
            }
            else
            {
                using (StreamWriter sw = File.AppendText(filepath))
                {
                    sw.WriteLine(logMessage);
                }
            }
        }
    }
}