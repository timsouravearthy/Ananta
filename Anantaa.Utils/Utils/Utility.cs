using Ananta.Models;
using Anantaa.Utils.Classes;
using iText.StyledXmlParser.Jsoup.Nodes;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using RBSCore.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace Anantaa.Utils
{
    public class Utility
    {
        public static bool CheckDuplicate(string tableName, string columnName, string data, int ID)
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                //data = data.Replace("'", "\"");
                data = data.Replace("'", "''");
                if (ID == 0)
                {
                    string chk = "'";
                    chk += data;
                    chk += "'";

                    var check = db.DuplicateCheck(tableName, columnName, chk).FirstOrDefault();
                    if (check > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    string chk = "'";
                    chk += data;
                    chk += "'";

                    var check = db.DuplicateCheckEdit(tableName, columnName, chk, Convert.ToString(ID)).FirstOrDefault();
                    if (check > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }

            }
        }
        public static SystemUser CurrentUser()
        {
            if (HttpContext.Current.Session["User"] != null)
                return HttpContext.Current.Session["User"] as SystemUser;

            return null;

        }
        public static string AddSpacesToSentence(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";
            StringBuilder newText = new StringBuilder(text.Length * 2);
            newText.Append(text[0]);
            for (int i = 1; i < text.Length; i++)
            {
                if (char.IsUpper(text[i]) && text[i - 1] != ' ' && char.IsLower(text[i - 1]))
                    newText.Append(' ');
                newText.Append(text[i]);
            }
            return newText.ToString();
        }
        public static string CurrentURL
        {
            get
            {
                string controllerName = HtmlRequestHelper.Controller();
                string actionName = HtmlRequestHelper.Action();
                //string currentUrl = controllerName.First().ToString().ToUpper()+controllerName.Substring(1) + "/" + actionName.First().ToString().ToUpper()+ actionName.Substring(1);
                string currentUrl = controllerName + "/" + actionName;
                return currentUrl;
            }
        }

        public static string GetIP
        {
            get
            {
                return HttpContext.Current.Request.GetIPAddress();
            }
        }

        public static int UserId
        {
            get
            {
                return int.TryParse(Convert.ToString(HttpContext.Current.Session["LoginUserID"]), out int userid) ? userid : 0;
            }
        }

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public static UserExist UserExist(string Mobile, string Email, int rollid, int id = 0)
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                bool mobile = !string.IsNullOrWhiteSpace(Mobile);

                return new UserExist { Mobile = db.SystemUsers.Where(m => m.Mobile == Mobile && mobile && m.ID != id && m.RoleID == rollid).Count() > 0, Email = db.SystemUsers.Where(m => m.Email == Email && m.ID != id && m.RoleID == rollid).Count() > 0 };
            }
        }

        public static string FixURL(string text)
        {
            if (text != null)
            {
                return text.Trim().Replace("/", "").Replace("&", "").Replace(" ", "-").Replace("--", "-").ToLower();
            }

            return string.Empty;
        }

        public static string FixURLorName(string text, string name)
        {
            if (text != null)
            {
                return text.Trim().Replace("/", "").Replace("&", "").Replace(" ", "-").Replace("--", "-").ToLower();
            }
            else if (name != null)
            {
                return name.Trim().Replace("/", "").Replace("&", "").Replace(" ", "-").Replace("--", "-").ToLower();
            }
            return string.Empty;
        }

        public static bool SendSMS(string mobileNO, string message)
        {
            try
            {
                string urlLink = "";
                //string urlLink = ConfigurationManager.AppSettings["SMSServer"].ToString();
                //urlLink += "userId=" + ConfigurationManager.AppSettings["SMSUsername"].ToString();
                //urlLink += "&password=" + ConfigurationManager.AppSettings["SMSPassword"].ToString();
                //urlLink += "&senderId=CUREMA";
                //urlLink += "&sendMethod=simpleMsg";
                //urlLink += "&msgType=TEXT";
                //urlLink += "&mobile=" + mobileNO;
                //urlLink += "&msg=" + HttpUtility.UrlEncode(message);
                //urlLink += "&duplicateCheck=true&format=json";


                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(urlLink);
                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                string responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();


                return true;
            }
            catch (Exception ex)
            {
                ExceptionUtility.HandleException(ex, "SMSSender");
            }
            return false;
        }

        public static string RandomString()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[8];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new String(stringChars);
            return finalString;
        }

        public static DateTime ParseDate(object value)
        {

            if (value == DBNull.Value)
                return DateTime.MinValue;

            string dt = value.ToString().Trim().Replace(" -", "-").Replace(" /", "-").ToUpper();
            string[] formats = new string[] { "dd/MM/yyyy","d/MM/yyyy","d/M/yyyy","dd/MM/yy hh:mm:ss tt", "dd-MM-yyyy", "dd-MM-yy", "dd-M-yy","dd-M-yyyy",
            "dd/MM/yyyy hh:mm:ss tt","dd/MM/yyyy hh:mm:ss",
            "dd-MM-yyyy hh:mm:ss","dd-MM-yyyy HH:mm:ss",
            "dd-MM-yyyy h:mm:ss","dd-MM-yyyy hh:mm:ss tt",
            "dd-MM-yyyy HH:mm:ss tt","d-M-yyyy HH:mm:ss tt",
            "MM-dd-yyyy hh:mm:ss tt", "MM-dd-yyyy HH:mm:ss tt",
            "MM-dd-yyyy h:mm:ss tt" ,"dd-MM-yyyy hh:mm tt","dd-MM-yyyy hh:mm","dd/MM/yyyy hh:mm"};
            if (!String.IsNullOrWhiteSpace(dt))
                return DateTime.ParseExact(dt, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
            else
                return DateTime.MinValue;
        }

        public static string GetSetting(string key)
        {
            if (key.Trim().Length > 0)
            {
                var settings = HttpContext.Current.Session["Settings"] as List<Setting>;
                if (settings == null)
                {
                    using (AnantaEntities db = new AnantaEntities())
                    {
                        settings = db.Settings.ToList();
                        HttpContext.Current.Session["Settings"] = settings;
                    }
                }
                var setting = settings.Where(z => z.Key == key).FirstOrDefault();
                if (setting != null)
                    return setting.Val;
            }
            return String.Empty;
        }

        public static DateTime ParseDateFromExcelValue(object value)
        {
            try
            {
                if (value == DBNull.Value)
                    return DateTime.MinValue;
                if (value == null)
                {
                    return DateTime.MinValue;
                }


                string dt = value.ToString().Trim().Replace(" -", "-").Replace(" /", "-").ToUpper();
                string[] formats = new string[] { "dd-M-yy",
                                              "dd-M-yyyy",

                    "dd-MM-yyyy", "dd-MM-yy",
                                              "dd-MM-yyyy hh:mm:ss","dd-MM-yyyy HH:mm:ss",
                                              "dd-MM-yyyy h:mm:ss","dd-MM-yyyy hh:mm:ss tt",
                                              "dd-MM-yyyy HH:mm:ss tt","d-M-yyyy HH:mm:ss tt",
                                              "dd-MM-yyyy hh:mm tt","dd-MM-yyyy HH:mm tt","dd-MM-yyyy HH:mm","dd-MM-yyyy hh:mm",

                                              "dd/MM/yyyy","d/M/yyyy","dd/MM/yy","d/M/yy","d/MM/yyyy","dd/M/yyyy",

                    "dd.MM.yyyy", "dd.MM.yy", "dd.M.yyyy", "dd.M.yy", "d.M.yy",
                                              "dd/MM/yy hh:mm:ss tt","d/MM/yyyy hh:mm:ss tt", "d/M/yy", "dd/M/yy","d/M/yyyy", "dd/M/yyyy",
                                              "dd/MM/yyyy hh:mm:ss tt","dd/MM/yyyy hh:mm:ss","dd/MM/yyyy hh:mm",

					"MM-dd-yyyy hh:mm:ss tt", "MM-dd-yyyy HH:mm:ss tt",
                                              "MM-dd-yyyy h:mm:ss tt","dd-MMM-yy hh:mm:ss tt","dd-MMM-yy HH:mm:ss tt",

                    "M-dd-yy", "M-dd-yyyy", "M-dd-yy hh:mm:ss tt", "M-dd-yy HH:mm:ss tt","d/m/Y H:i","'DD/MM/YYYY hh:mm'",

                    "M/dd/yy", "M/dd/yyyy", "M/dd/yy hh:mm:ss tt", "M/dd/yy HH:mm:ss tt","M/dd/yyyy hh:mm:ss tt",

                    "M/d/yyyy hh:mm:ss tt","dd/MM/yyyy hh:mm tt","MM/dd/yyyy hh:mm tt"};

                //Check if the value returned from Excel is a double
                Double.TryParse(value.ToString(), out double dbl);
                DateTime conv = DateTime.FromOADate(dbl);
                if (dbl == 0)
                    conv = DateTime.MinValue;

                if (conv.Equals(DateTime.MinValue))
                {
                    if (!String.IsNullOrWhiteSpace(dt))
                        return DateTime.ParseExact(dt, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
                    else
                        return DateTime.MinValue;
                }
                else
                    return conv;
            }
            catch (Exception ex)
            {

                string errorDate = Convert.ToString(value);
                //  Utility.HandleException1(ex, "GuestList Upload", errorDate);
                throw ex;
            }
        }
		public static DateTime ParseDateValue(object value)
		{
			try
			{
				if (value == DBNull.Value)
					return DateTime.MinValue;
				if (value == null)
				{
					return DateTime.MinValue;
				}


				string dt = value.ToString().Trim().Replace(" -", "-").Replace(" /", "-").ToUpper();
				string[] formats = new string[] { "dd-M-yy",
											  "dd-M-yyyy",

					"dd-MM-yyyy", "dd-MM-yy",
											  "dd-MM-yyyy hh:mm:ss","dd-MM-yyyy HH:mm:ss",
											  "dd-MM-yyyy h:mm:ss","dd-MM-yyyy hh:mm:ss tt",
											  "dd-MM-yyyy HH:mm:ss tt","d-M-yyyy HH:mm:ss tt",
											  "dd-MM-yyyy hh:mm tt","dd-MM-yyyy HH:mm tt","dd-MM-yyyy HH:mm","dd-MM-yyyy hh:mm",

											  "dd/MM/yyyy","d/M/yyyy","dd/MM/yy","d/M/yy","d/MM/yyyy","dd/M/yyyy",

					"dd.MM.yyyy", "dd.MM.yy", "dd.M.yyyy", "dd.M.yy", "d.M.yy",
											  "dd/MM/yy hh:mm:ss tt","d/MM/yyyy hh:mm:ss tt", "d/M/yy", "dd/M/yy","d/M/yyyy", "dd/M/yyyy",
											  "dd/MM/yyyy hh:mm:ss tt","dd/MM/yyyy hh:mm:ss","dd/MM/yyyy hh:mm",

					"MM-dd-yyyy hh:mm:ss tt", "MM-dd-yyyy HH:mm:ss tt",
											  "MM-dd-yyyy h:mm:ss tt","dd-MMM-yy hh:mm:ss tt","dd-MMM-yy HH:mm:ss tt",

					"M-dd-yy", "M-dd-yyyy", "M-dd-yy hh:mm:ss tt", "M-dd-yy HH:mm:ss tt","d/m/Y H:i","'DD/MM/YYYY hh:mm'",

					"M/dd/yy", "M/dd/yyyy", "M/dd/yy hh:mm:ss tt", "M/dd/yy HH:mm:ss tt","M/dd/yyyy hh:mm:ss tt",

					"M/d/yyyy hh:mm:ss tt","dd/MM/yyyy hh:mm tt","MM/dd/yyyy hh:mm tt"};

				//Check if the value returned from Excel is a double
				Double.TryParse(value.ToString(), out double dbl);
				DateTime conv = DateTime.FromOADate(dbl);
				if (dbl == 0)
					conv = DateTime.MinValue;

				if (conv.Equals(DateTime.MinValue))
                {
                    if (!String.IsNullOrWhiteSpace(dt))
						return DateTime.ParseExact(dt, formats, CultureInfo.InvariantCulture, DateTimeStyles.None);
					else
						return DateTime.MinValue;
				}
				else
					return conv;
			}
			catch (Exception ex)
			{

				string errorDate = Convert.ToString(value);
				//  Utility.HandleException1(ex, "GuestList Upload", errorDate);
				throw ex;
			}
		}

		public static DateTime ParseTimeFromExcelValue(object value)
		{
			try
			{
				if (value == DBNull.Value)
					return DateTime.MinValue;

				string dt = value.ToString();
				dt = dt.Replace(".", ":"); // Convert 14.05 to 14:05 format

				string[] formats = new string[] { "dd/MM/yy hh:mm:ss tt","d/m/Y H:i","DD/MM/YYYY hh:mm",
											  "dd/MM/yy h:mm:ss tt",
											  "dd/MM/yyyy hh:mm:ss tt",
											  "MM/dd/yy hh:mm:ss tt", "MM/dd/yyyy hh:mm:ss tt",
											  "MM/dd/yy h:mm:ss tt", "MM/dd/yyyy h:mm:ss tt",
				"dd/MM/yyyy hh:mm:ss","dd/MM/yy hh:mm:ss","dd-MM-yyyy hh:mm",
				"dd/MM/yyyy h:mm:ss","dd-MM-yyyy hh:mm:ss","dd-MM-yy hh:mm:ss",
				"dd-MM-yyyy h:mm:ss","dd-MM-yyyy HH:mm:ss",
			"hh:mm", "hh:mm tt","hh:mm:ss tt", "h:mm:ss tt", "h:mm tt", "hh:mm tt", "hh:mm tt","dd/MM/yyyy hh:mm tt" };

				if (!String.IsNullOrWhiteSpace(dt))
				{
					DateTime finalDate;

					// Attempt to parse as DateTime
					if (DateTime.TryParseExact(dt, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out finalDate))
					{
						return finalDate; // Return if successfully parsed as DateTime
					}
					else
					{
						TimeSpan time;

						// Attempt to parse as TimeSpan
						if (TimeSpan.TryParse(dt, out time))
						{
							// If successfully parsed as TimeSpan, create a DateTime with today's date and the parsed time
							return DateTime.Today.Add(time);
						}
						else
						{
							// If parsing as TimeSpan also fails, handle the error or return DateTime.MinValue
							return DateTime.MinValue; // or handle the error accordingly
						}
					}
				}

				return DateTime.MinValue;
			}
			catch (Exception ex)
			{
				// Handle the exception or rethrow it as needed
				throw ex;
			}
		}


		//public static DateTime ParseTimeFromExcelValue(object value)
  //      {
  //          try
  //          {
  //              if (value == DBNull.Value)
  //                  return DateTime.MinValue;

  //              string dt = value.ToString();
  //              dt = dt.Replace(".", ":"); // COnvert 14.05 to 14:05 format

  //              string[] formats = new string[] { "dd/MM/yy hh:mm:ss tt","d/m/Y H:i","'DD/MM/YYYY hh:mm'",
  //                                            "dd/MM/yy h:mm:ss tt",
  //                                            "dd/MM/yyyy hh:mm:ss tt",
  //                                            "MM/dd/yy hh:mm:ss tt", "MM/dd/yyyy hh:mm:ss tt",
  //                                            "MM/dd/yy h:mm:ss tt", "MM/dd/yyyy h:mm:ss tt",
  //              "dd/MM/yyyy hh:mm:ss","dd/MM/yy hh:mm:ss","dd-MM-yyyy hh:mm",
  //              "dd/MM/yyyy h:mm:ss","dd-MM-yyyy hh:mm:ss","dd-MM-yy hh:mm:ss",
  //              "dd-MM-yyyy h:mm:ss","dd-MM-yyyy HH:mm:ss",
  //          "hh:mm", "hh:mm tt","hh:mm:ss tt", "h:mm:ss tt", "h:mm tt", "hh:mm tt", "hh:mm tt","dd/MM/yyyy hh:mm tt"};

  //              if (!String.IsNullOrWhiteSpace(dt))
  //              {
  //                  DateTime.TryParseExact(dt, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime finalDate);
  //                  if (finalDate.Equals(DateTime.MinValue))//Check if we couldn't parse the time format specifically, has the user entered it in a string format
  //                  {
  //                      var time = TimeSpan.Parse(dt);
  //                      //finalDate = DateTime.Today.Add;
  //                  }
  //                  return finalDate;
  //              }

  //              return DateTime.MinValue;
  //          }
  //          catch (Exception ex)
  //          {
  //              string errormsg = value.ToString();
  //              //ExceptionUtility.HandleException(ex, "Date time Problem", out errormsg);
  //              throw ex;
  //          }
  //      }

    }

    public class UserExist
    {
        public bool Mobile { get; set; }
        public bool Email { get; set; }
    }

    public class CheckModel
    {
        public int Id
        {
            get;
            set;
        }
        public string Name
        {
            get;
            set;
        }
        public bool Checked
        {
            get;
            set;
        }
    }
}