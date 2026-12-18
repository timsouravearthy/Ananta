using Ananta.Models;
using Anantaa.Utils.Classes;
using Anantaa.Utils.Constants;
using RBSCore;
using RBSCore.Classes;
using RBSCore.Extensions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;

namespace Anantaa.Utils
{
    public class EmailUtility
    {
        public static bool SendEmail(string hostname, int? port, string username, string password, string sendTo, string bcc, string subject, string body, string cc, string reply = null, List<string> attachments = null)
        {
            try
            {
                if (hostname == "smtp.gmail.com")
                {
                    EmailSettings settings = new EmailSettings()
                    {
                        Username = username,
                        Password = password,
                        SendFromUserName = username,
                        CC = cc == null ? "" : cc,
                        BCC = bcc == null ? "" : bcc,
                        ReplyTo = "",
                        Subject = subject,
                        MailBody = body,
                        EnableSsl = true,
                        SendVia = EnumSendEmailVia.GMAIL
                    };
                    settings.ReplyTo = settings.Username;
                    if (attachments != null)
                    {
                        settings.Attachments = new List<string>();
                        settings.Attachments.AddRange(attachments);
                    }
                    settings.SendTo = sendTo;
                    if (ConfigurationManager.AppSettings["Environment"].ToString() == "LIVE")
                    {
                        return EmailHandler.SendEmail(settings);
                    }
                    return true;
                }
                else
                {
                    EmailSettings settings = new EmailSettings()
                    {
                        Host = hostname,
                        Port = port == null ? 0 : Convert.ToInt32(port),
                        Username = username,
                        Password = password,
                        SendFromUserName = username,
                        CC = cc == null ? "" : cc,
                        BCC = bcc == null ? "" : bcc,
                        ReplyTo = "",
                        Subject = subject,
                        MailBody = body,
                        EnableSsl = true,
                        SendVia = EnumSendEmailVia.PRIVATE
                    };
                    settings.ReplyTo = settings.Username;
                    if (attachments != null)
                    {
                        settings.Attachments = new List<string>();
                        settings.Attachments.AddRange(attachments);
                    }
                    settings.SendTo = sendTo;

                    if (ConfigurationManager.AppSettings["Environment"].ToString() == "LIVE")
                    {
                        return EmailHandler.SendEmail(settings);
                    }
                    return true;
                }
            }
            catch (Exception)
            {
                //Utility.HandleException(ex, "Email");
            }
            return false;
        }

        public static bool SendNotificationsEmail(string subject, string body, string sendTo, string cc = null, string reply = null, List<string> attachments = null)
        {
            try
            {
                var EMAIL_USERNAME = "notifications@helpsales.in";
                var EMAIL_PASSWORD = "mq_b78V1";
                var EMAIL_PORT = "587";
                var password = EMAIL_PASSWORD;
                EmailSettings settings = new EmailSettings()
                {
                    Host = "mail.helpsales.in",
                    Port = EMAIL_PORT == null ? 0 : Convert.ToInt32(EMAIL_PORT),
                    Username = EMAIL_USERNAME,
                    Password = password,
                    SendFromUserName = "HelpSales CRM Notifications",
                    CC = "",
                    BCC = "",
                    ReplyTo = "",
                    Subject = subject,
                    MailBody = body,
                    EnableSsl = false,
                    SendVia = EnumSendEmailVia.PRIVATE
                };

                if (cc != null)
                {
                    if (cc.Length > 0)
                        settings.CC = cc;
                }
                if (reply != null)
                {
                    settings.ReplyTo = reply;
                }
                else
                    settings.ReplyTo = settings.Username;
                if (attachments != null)
                {

                    settings.Attachments = new List<string>();
                    settings.Attachments.AddRange(attachments);
                }
                settings.SendTo = sendTo;
                if (ConfigurationManager.AppSettings["Environment"].ToString() == "LIVE")
                {
                    return EmailHandler.SendEmail(settings);
                }
                return true;
            }
            catch (Exception)
            {
                //Utility.HandleException(ex, "Email");
            }
            return false;
        }

        public static bool SendTestEmail(string hostname, string port, string username, string password, string sendTo, string servertype)
        {
            try
            {
                if (servertype == "Google")
                {
                    EmailSettings settings = new EmailSettings()
                    {
                        //Host = hostname,
                        //Port = port == null ? 0 : Convert.ToInt32(port),
                        Username = username,
                        Password = password,
                        SendFromUserName = username,
                        CC = "",
                        BCC = "",
                        ReplyTo = username,
                        Subject = EmailConstants.TEST_SUBJECT,
                        MailBody = EmailConstants.TEST_BODY,
                        EnableSsl = true,
                        SendVia = EnumSendEmailVia.GMAIL
                    };
                    settings.ReplyTo = settings.Username;
                    settings.SendTo = sendTo;

                    if (ConfigurationManager.AppSettings["Environment"].ToString() == "LIVE")
                    {
                        return EmailHandler.SendEmail(settings);
                    }
                    return true;
                }
                else
                {
                    EmailSettings settings = new EmailSettings()
                    {
                        Host = hostname,
                        Port = port == null ? 0 : Convert.ToInt32(port),
                        Username = username,
                        Password = password,
                        SendFromUserName = username,
                        CC = "",
                        BCC = "",
                        ReplyTo = username,
                        Subject = EmailConstants.TEST_SUBJECT,
                        MailBody = EmailConstants.TEST_BODY,
                        EnableSsl = false,
                        SendVia = EnumSendEmailVia.PRIVATE
                    };
                    settings.ReplyTo = settings.Username;
                    settings.SendTo = sendTo;
                    if (ConfigurationManager.AppSettings["Environment"].ToString() == "LIVE")
                    {
                        return EmailHandler.SendEmail(settings);
                    }
                    return true;
                }


            }
            catch (Exception)
            {
                throw;
                //Utility.HandleException(ex, "Email");
            }
        }

        public static string EmailHeader(string headertext = "<br/>")
        {
            string emaliheader = "";


            emaliheader = "<table width = '750' align = 'center' cellpadding = '10' style = 'border:1px dashed #017896; font-family:Arial; box-shadow:2px 2px 4px 0px #d0d0d0'>" +
           "<tr>" +
               "<td style = 'background:#017896;color:#fff; font-size:25px; text-align:center; font-weight:bold' >" + headertext + "</td>" +
           "</tr>" +
                "<tr><td align = 'center'><br/><img src = 'http://theindianchai.com/Images/logo.png' height = '100' /><br/><br/></td></tr>" +
                "<tr><td>";
            return emaliheader;
        }

        public static string EmailFooter()
        {
            string ef = "<br/><br/></td></tr></table><br><br><br><br><div style='text-align: center;color:grey;'><a style='text-align: center;color:grey;text-decoration:none' href='theindianchai.com'>Home</a>   <a style='text-align: center;color:grey;text-decoration:none' href='theindianchai.com/home/AboutUs'>About</a>   <a style='text-align: center;color:grey;text-decoration:none' href='theindianchai.com/home/TermsAndCondition'>Terms & Condition</a>   <a style='text-align: center;color:grey;text-decoration:none' href='theindianchai.com/home/PrivacyPolicy'>Privacy Policy</a>   <a style='text-align: center;color:grey;text-decoration:none' href='javascript:void(0)'>Pricing</a>   <a style='text-align: center;color:grey;text-decoration:none' href='javascript:void(0)'>Contact</a><br></div> <p style='text-align: center;color:grey;'>© 2018 - RebinInfotech Private Limited. All Rights Reserved.</p>";
            return ef;
        }

        public static bool AddEmailFollowUp(int? projectID, string emailID, string emailSubject, int personID)
        {
           /* using (AnantaEntities db = new AnantaEntities())
            {
                ProjectFollowUp followUp = new ProjectFollowUp();
                followUp.ProjectID = projectID;
                followUp.Date = DateTime.Now.ToIndianDateTime();
                followUp.FollowUpDate = DateTime.Now.ToIndianDateTime();
                followUp.Remarks = "Email Sent : " + emailID + ", Subject : " + emailSubject;
                followUp.PersonID = personID;
                followUp.FollowUpTypeID = 4;//Default for Email FollowUpType with clientid=-1
                followUp.CreatedOn = DateTime.Now.ToIndianDateTime();
                followUp.CreatedBy = CurrentUser.ID;
                db.ProjectFollowUps.Add(followUp);
                db.SaveChanges();
            }*/
            return true;
        }
    }
}