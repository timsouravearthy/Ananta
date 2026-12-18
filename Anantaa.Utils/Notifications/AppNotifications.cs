using Ananta.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using RBSCore.Extensions;

namespace Anantaa.Utils.Notifications
{
    public class AppNotification
    {
        public static bool Send(string type, string status, string title, string message, string fcmToken, string userId)
        {
            try
            {
                //Call AddNotification()

                var url = "https://fcm.googleapis.com/v1/{parent=projects/*}/messages:send";//firebase URL

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var serializer = new JavaScriptSerializer();
                    serializer.MaxJsonLength = Int32.MaxValue;
                    string json = serializer.Serialize(new
                    {
                        type = type,
                        status = status,
                        title = title,
                        message = message,
                        fcmToken = fcmToken,
                        userId = userId
                    });

                    streamWriter.Write(json);
                    streamWriter.Flush();
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    //dynamic obj = JsonConvert.DeserializeObject(result);
                }

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static bool AddNotification(string sender, string receiver, string message, string status, string type, string title, int notificationType, string additionalData, bool isRoot)
        {
            AnantaEntities db = new AnantaEntities();
            try
            {
                if (!string.IsNullOrEmpty(sender) && !string.IsNullOrEmpty(receiver))
                {
                   /* Notification n = new Notification();
                    n.Sender = sender;
                    n.Receiver = receiver;
                    n.Message = message;
                    n.Status = status;
                    n.Type = type;
                    n.Title = title;
                    n.IsRead = false;
                    n.IsRoot = isRoot;
                    n.AdditionalData = additionalData;
                    n.NotificationType = notificationType;
                    n.CreatedOn = DateTime.Now.ToIndianDateTime();
                    db.Notifications.Add(n);
                    db.SaveChanges();*/
                }
                //last 7 days by receiverID
                //login - id (get) usertbale - fcmtoken(add new column) , register/login
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
