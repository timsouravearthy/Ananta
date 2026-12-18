using Ananta.Models;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Anantaa.Utils;
using RBSCore.Extensions;
using Anantaa.Utils.Classes;
using Anantaa.Utils.Constants;
using System.Data;
using System.Net;
using System.Web.Configuration;
using System.IO;
using System.Text;
using System.Threading;
using System.Configuration;
using System.Collections.Generic;

namespace Ananta.WebApp.Controllers
{
    //[RoutePrefix("Login")]
    public class AccountController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();
        //[Route("Index")]
        public ActionResult Index()
        {
            //for show error on page
            var ss = TempData["ErrorMessage"];
            if (ss != null)
            {
                ViewBag.res = TempData["ErrorMessage"];
            }
            if (Request.Cookies != null)
            {
                if (Request.Cookies["HS"] != null)
                {
                    //Int32.TryParse(Encryption.Decrypt(Request.Cookies["HS"].Value.ToString()), out int id);
                    int id = Request.Cookies["HS"]["id"] == null ? 0 : Convert.ToInt32(Request.Cookies["HS"]["id"]);
                    var users = db.Login_WebApp(null, null, id).FirstOrDefault();
                    if (users != null)
                    {
                        if (users.Active == false)
                        {
                            Logger.LogAudit(AuditLogMessage.TryLogin, new string[] { Convert.ToString(users.ID), Convert.ToString(DateTime.Now.ToIndianDateTime()), Anantaa.Utils.Utility.GetIP });
                            return RedirectToAction("logout", "Account");
                        }
                        if (users.IsLogin == false)
                        {
                            if (ConfigurationManager.AppSettings["Environment"].ToString() == "LIVE")
                            {
                                TrialUser.SendEmail(users.Email, users.Name, "", users.Mobile);
                            }
                            TempData["ErrorMessage"] = "Trial Period has expired!";
                            Logger.LogAudit(AuditLogMessage.Login, new string[] { users.Email, Convert.ToString(DateTime.Now.ToIndianDateTime()), Anantaa.Utils.Utility.GetIP });
                            return RedirectToAction("Index", "Account");
                        }
                        InitLogin(users);
                        if (Session["refURL"] != null)
                        {
                            return Redirect(Session["refURL"].ToString());
                        }
                        else
                        {
                            return RedirectToAction("Index", "Dashboard");
                        }
                    }
                }
            }
            Login login = new Login();
            return View(login);

        }
        [HttpPost]
        public ActionResult login(Login user)
        {
            if (ModelState.IsValid)
            {
                var userData = db.Login_WebApp(user.Email, user.Password, null).FirstOrDefault();
                
                if (userData != null)
                {
                    if (userData.Type== "User")
                    {
                        user.Email = string.Empty;
                        user.Password = string.Empty;
                        TempData["ErrorMessage"] = "Invalid Login Access!";
                        ViewBag.res = "Invalid Login Access!";
                        return RedirectToAction("Index", "Account");
                    }
                    if (userData.Active == false)
                    {
                        Logger.LogAudit(AuditLogMessage.TryLogin, new string[] { Convert.ToString(userData.ID), Convert.ToString(DateTime.Now.ToIndianDateTime()), Anantaa.Utils.Utility.GetIP });
                        return RedirectToAction("Index", "Account");
                    }
                    if (userData.IsLogin == false)
                    {
                        if (ConfigurationManager.AppSettings["Environment"].ToString() == "LIVE")
                        {
                            TrialUser.SendEmail(userData.Email, userData.Name,"", userData.Mobile);
                        }
                        TempData["ErrorMessage"] = "Trial Period has expired!";
                        ViewBag.res = "Trial Period has expired!";
                        Logger.LogAudit(AuditLogMessage.Login, new string[] { user.Email, Convert.ToString(DateTime.Now.ToIndianDateTime()), Anantaa.Utils.Utility.GetIP });

                    }
                    if (user.Remember == true)
                    {
                        /*HttpCookie cookie = new HttpCookie("HS", Encryption.Encrypt(userData.ID.ToString().Trim()));
                        cookie.Expires = DateTime.Now.ToIndianDateTime().AddYears(50);
                        Response.Cookies.Add(cookie);*/
                        HttpCookie cookie = new HttpCookie("HS");

                        // Set the cookie value.
                        cookie.Values.Add("mail", user.Email.Trim());
                        cookie.Values.Add("id", userData.ID.ToString().Trim());

                        // Set the cookie expiration date.
                        cookie.Expires = DateTime.Now.AddYears(50); // For a cookie to effectively never expire

                        // Add the cookie.
                        Response.Cookies.Add(cookie);
                    }
                    InitLogin(userData);
                    Logger.LogAudit(AuditLogMessage.Login, new string[] { userData.Email, Convert.ToString(DateTime.Now.ToIndianDateTime()), Anantaa.Utils.Utility.GetIP });
                    if (Session["refURL"] != null)
                    {
                        return Redirect(Session["refURL"].ToString());
                    }
                    else
                    {
                        return RedirectToAction("Index", "Dashboard");
                    }
                }
                else
                {
                    user.Email = string.Empty;
                    user.Password = string.Empty;
                    TempData["ErrorMessage"] = "Invalid Login credentials!";
                    ViewBag.res = "Invalid Login credentials!";
                    return RedirectToAction("Index", "Account");
                }
            }
            return RedirectToAction("Index", "Account");

        }

        private void InitLogin(Login_WebApp_Result user)
        {
            var systemUserdata = db.SystemUsers.Where(m => m.ID == user.ID).FirstOrDefault();
            Session["User"] = systemUserdata;
            Session["LoginUserID"] = systemUserdata.ID;
            Session["ClientID"] = systemUserdata.ID;

            //Assign Email Settings data from User preferences
            var emaildata = db.UserPreferences.Where(z => z.ClientID == CurrentUser.ClientID).ToList();
            var hostname = emaildata.Where(m => m.Key == UserPreferenceConstants.HostName).FirstOrDefault();
            var port = emaildata.Where(m => m.Key == UserPreferenceConstants.Port).FirstOrDefault();
            var userName = emaildata.Where(m => m.Key == UserPreferenceConstants.Username).FirstOrDefault();
            var password = emaildata.Where(m => m.Key == UserPreferenceConstants.Password).FirstOrDefault();
            //if (password != null)
            //    password.Val = RBSCore.Security.Encryption.Decrypt(password.Val);

            CurrentUser.EmailSettings = new CurrentUser.EmailSetting();
            if (hostname != null)
                CurrentUser.EmailSettings.HostName = hostname.Val;
            if (port != null)
                CurrentUser.EmailSettings.Port = port.Val == null ? 0 : Convert.ToInt32(port.Val);
            if (userName != null)
                CurrentUser.EmailSettings.UserName = userName.Val;
            if (password != null)
                CurrentUser.EmailSettings.Password = RBSCore.Security.Encryption.Decrypt(password.Val);

        }

        public ActionResult logout()
        {
            if (Anantaa.Utils.Utility.UserId != -1)
            {
                //Logger.LogAudit(AuditLogMessage.Logout,"","");
            }
            Session.Abandon();
            Session.Clear();
            Response.Cookies["HS"].Expires = DateTime.Now.ToIndianDateTime().AddDays(-1);
            Response.Cookies["HS"].Value = null;
            if (Request.Cookies["HS"] != null)
            {
                Response.Cookies["HS"].Expires = DateTime.Now.ToIndianDateTime().AddDays(-1);
            }
            return RedirectToAction("Index", "Account");

        }
        [HttpPost]
        [System.Web.Mvc.Route("File/Save/Excel")]
        public ActionResult Excel(ApiModel data)
        {
            try
            {
                byte[] fileBytes = Convert.FromBase64String(data.File);

                string filePath = Server.MapPath("~/Uploads/Excel");
                string fileName = data.FileName;
                string fullPath = Path.Combine(filePath, fileName);

                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }

                System.IO.File.WriteAllBytes(fullPath, fileBytes);

                return Json(new { Response = true}, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., log the error)
                return new HttpStatusCodeResult(500, "Internal Server Error: " + ex.Message);
            }
        }
        [HttpPost]
        [System.Web.Mvc.Route("File/Save/Report")]
        public ActionResult Report(ApiModel data)
        {
            try
            {
                byte[] fileBytes = Convert.FromBase64String(data.File);

                string filePath = Server.MapPath("~/Uploads/Report");
                string fileName = data.FileName;
                string fullPath = Path.Combine(filePath, fileName);

                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }

                System.IO.File.WriteAllBytes(fullPath, fileBytes);

                return Json(new { Response = true }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., log the error)
                return new HttpStatusCodeResult(500, "Internal Server Error: " + ex.Message);
            }
        }

    }
}