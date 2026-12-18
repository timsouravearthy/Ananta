using Ananta.Models;
using Anantaa.Utils.Classes;
using RBSCore.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Anantaa.Utils
{
    public sealed class CronJob
    {
        private static AnantaEntities db = new AnantaEntities();
         
        public static void SendEmails()
        {
            /*
             * CAUTION : BEWARE
             * BEFORE TESTING: ENSURE YOU HAVE CHANGED EMAIL ADDRESSES IN YOUR DATABASE AS THIS SENDS EMAILS
             */

            //Send Emails to all registered users based on Software 
            SendEmails(db.Email_GetEmailsForSending().ToList());
        }

        private static void SendEmails(List<Email_GetEmailsForSending_Result> emails)
        {
            /*if (emails.Count == 0)
                return;

            DateTime currentDate = DateTime.Now.ToIndianDateTime();

            //Get Active & Registered Clients
            var registeredUsers = dbMaster.GetActiveRegisteredUsers_HS();
            string clientIDs = String.Join(",", registeredUsers.Select(z => z.ClientID).ToList());

            foreach (var emailMasterName in emails)
            {
                int emailCounter = 0;
                //Get Users based on the clients & IserType
                var users = db.Email_GetUsersListForSending(clientIDs, emailMasterName.EmailUserTypeID).ToList();
                List<Email_SentEmails> sentEmails = new List<Email_SentEmails>();

                foreach (var user in users)
                {
                    bool sendEmail = false;
                    string emailBody = emailMasterName.EmailBody;
                    string subject = emailMasterName.EmailSubject;

                    string email = String.Empty;
                    string emailCc = String.Empty;

                    if (!String.IsNullOrEmpty(user.Email))
                        email = user.Email;
                    //if (!String.IsNullOrEmpty(user.Email2))
                    //    emailCc = user.Email2;

                    subject = Formats.FormatEmailHeader(subject, user.FirstName);

                    if (!RBSCore.Validators.ValidateEmail(email))
                    {
                        email = users.Where(z => z.ClientID == user.ClientID && z.MainUser == true).First().Email;
                    }
                    //if (!RBSCore.Validators.ValidateEmail(emailCc))
                    //{
                    //    emailCc = users.Where(z => z.ClientID == user.ClientID && z.MainUser == 1).First().Email2;
                    //}

                    emailBody = FormatEmailBody(emailMasterName.Name, emailBody, currentDate, user, ref sendEmail);
                    emailBody = emailBody + Formats.EmailFooter(email, user.FirstName);

                    //email = "rbsoft.sol@gmail.com";
                    emailCc = "";
                    //DID YOU CHANGE EMAIL ADDRESSES???

                    if (sendEmail)
                    {
                        EmailUtility.SendNotificationsEmail(subject, emailBody, email);

                        Email_SentEmails se = new Email_SentEmails()
                        {
                            EmailMasterID = emailMasterName.ID,
                            To = email,
                            Subject = subject,
                            Body = emailBody,
                            SentOn = currentDate,
                            //PersonID = user.ID,
                            ActionTaken = "Automated Email"
                        };
                        sentEmails.Add(se);

                        emailCounter++;
                    }
                }

                db.Email_SentEmails.AddRange(sentEmails);
                db.SaveChanges();

                //Save Send Email Status
                SaveSentEmailStatus(emailMasterName.ID, emailCounter);
            }*/
        }

        private static string FormatEmailBody(string emailMasterName, string emailBody, DateTime currentDate, Email_GetUsersListForSending_Result user, ref bool sendEmail)
        {
            sendEmail = false;
            DateTime yesterday = DateTime.Now.ToIndianDateTime().AddDays(-1);
            StringBuilder sb = new StringBuilder();

            emailBody = emailBody.Replace("[FIRST_NAME]", user.FirstName);
            emailBody = emailBody.Replace("[TODAYS_DATE]", DateTime.Now.ToIndianDateTime().ToString("dd/MM/yy"));
            emailBody = emailBody.Replace("[YESTERDAY_DATE]", yesterday.ToString("dd/MM/yy"));

            switch (emailMasterName.Trim().ToLower())
            {
                case "daily followups":
                    var followups = db.Email_DailyFollowUps_1_Projects(currentDate, user.ClientID, user.ID).ToList();
                    int followupCount = followups.Count;

                    if (followupCount > 0)
                    {
                        if (followupCount == 1)
                            sb.AppendFormat("{0} project is marked for followup today. Details below - <br/><br/>", followupCount);
                        else
                            sb.AppendFormat("{0} projects are marked for followups today. Details below - <br/><br/>", followupCount);

                        sb.Append("<table style='width:100%;border:1px solid #CCC;' cellpadding='0' cellspacing='0'><tr>");
                        sb.Append(Formats.GetHeaderCell("Project Name"));
                        sb.Append(Formats.GetHeaderCell("Person Name"));
                        sb.Append(Formats.GetHeaderCell("Organization"));
                        sb.Append(Formats.GetHeaderCell("Project Type"));
                        sb.Append(Formats.GetHeaderCell("Status"));
                        sb.Append(Formats.GetHeaderCell("Last Follow Up"));
                        sb.Append(Formats.GetHeaderCell("Follow Up Mode"));
                        sb.Append(Formats.GetHeaderCell("Remarks"));
                        sb.Append("</tr>");

                        foreach (var d in followups)
                        {
                            sb.AppendFormat("<tr>");
                            sb.AppendFormat(Formats.GetCell(Formats.FormatProject(d.ProjectName, d.ProjectID)));
                            sb.AppendFormat(Formats.GetCell(d.PersonName));
                            sb.AppendFormat(Formats.GetCell(d.CompanyName));
                            sb.AppendFormat(Formats.GetCell(d.ProjectType));
                            sb.AppendFormat(Formats.GetCell(d.Status));
                            sb.AppendFormat(Formats.GetCell(d.LastFollowUp.Value.ToString("dd/MM/yy")));
                            sb.AppendFormat(Formats.GetCell(d.FollowUpType));
                            sb.AppendFormat(Formats.GetCell(d.Remarks));
                            sb.AppendFormat("</tr>");
                        }
                        sb.Append("</table>");

                        emailBody = emailBody.Replace("[NO_FOLLOWUPS]", String.Empty);
                        emailBody = emailBody.Replace("[FOLLOWUPS_TABLE]", sb.ToString());
                    }
                    else
                    {
                        emailBody = emailBody.Replace("[NO_FOLLOWUPS]", "There are no follow ups for your today.");
                        emailBody = emailBody.Replace("[FOLLOWUPS_TABLE]", String.Empty);
                    }

                    //Tasks
                    var tasks = db.Email_DailyFollowUps_1_Tasks(currentDate, user.ID).ToList();
                    int taskCount = tasks.Count;

                    if (taskCount > 0)
                    {
                        sb = new StringBuilder();
                        sb.Append("<table style='width:100%;border:1px solid #CCC;' cellpadding='0' cellspacing='0'><tr>");
                        sb.Append(Formats.GetHeaderCell("Title"));
                        sb.Append(Formats.GetHeaderCell("Description"));
                        sb.Append(Formats.GetHeaderCell("Priority"));
                        sb.Append(Formats.GetHeaderCell("Project"));
                        sb.Append("</tr>");

                        foreach (var d in tasks)
                        {
                            sb.AppendFormat("<tr>");
                            sb.AppendFormat(Formats.GetCell(d.Title));
                            sb.AppendFormat(Formats.GetCell(d.Description));
                            sb.AppendFormat(Formats.GetCell(d.Priority));
                            sb.AppendFormat(Formats.GetCell(Formats.FormatProject(d.ProjectName, d.ProjectID)));
                            sb.AppendFormat("</tr>");
                        }
                        sb.Append("</table>");

                        emailBody = emailBody.Replace("[NO_TASKS]", String.Empty);
                        emailBody = emailBody.Replace("[TASKS_TABLE]", sb.ToString());
                    }
                    else
                    {
                        emailBody = emailBody.Replace("[NO_TASKS]", "There are no tasks assigned to you for today.");
                        emailBody = emailBody.Replace("[TASKS_TABLE]", String.Empty);
                    }

                    if (followupCount > 0 || taskCount > 0)
                        sendEmail = true;
                    break;
                case "weekly summary":
                    var teamSummary = db.Email_WeeklySummary_2(yesterday, user.ClientID).ToList();

                    sb = new StringBuilder();
                    sb.Append("<table style='width:100%;border:1px solid #CCC;' cellpadding='0' cellspacing='0'><tr>");
                    sb.Append(Formats.GetHeaderCell("Member Name"));
                    sb.Append(Formats.GetHeaderCell("# Leads Added"));
                    sb.Append(Formats.GetHeaderCell("# Projects Added"));
                    sb.Append(Formats.GetHeaderCell("# Followups Added"));
                    sb.Append("</tr>");

                    foreach (var d in teamSummary)
                    {
                        sb.AppendFormat("<tr>");
                        sb.AppendFormat(Formats.GetCell(d.Name));
                        sb.AppendFormat(Formats.GetCell(d.PersonsAdded.ToString()));
                        sb.AppendFormat(Formats.GetCell(d.ProjectsAdded.ToString()));
                        sb.AppendFormat(Formats.GetCell(d.FollowupsAdded.ToString()));
                        sb.AppendFormat("</tr>");
                    }
                    sb.Append("</table>");

                    emailBody = emailBody.Replace("[TEAM_SUMMARY_TABLE]", sb.ToString());

                    sendEmail = true;
                    break;
                default:
                    break;
            }
            return emailBody;
        }

        private static void SaveSentEmailStatus(int typeID, int numofEmails)
        {
            /*Email_CronDetails obj = new Email_CronDetails();
            obj.EmailTypeID = typeID;
            obj.EmailMasterID = null;
            obj.SentDate = DateTime.Now.ToIndianDateTime();
            obj.NumEmailsSent = numofEmails;

            db.Email_CronDetails.Add(obj);
            db.SaveChanges();*/
        }
    }
}
