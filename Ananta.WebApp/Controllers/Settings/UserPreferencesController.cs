using System;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Ananta.Models;

using Anantaa.Utils;
using Anantaa.Utils.Constants;
using Anantaa.Utils.Classes;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class UserPreferencesController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: UserPreferences
        public ActionResult Index(int? id)
        {
            //Get all Records Via ClientID
            var data = db.UserPreferences.Where(z => z.ClientID == CurrentUser.ClientID).ToList();

            //GetQuotationData
            var quotationcover = data.Where(m => m.Key == UserPreferenceConstants.QuotationCoverletter).FirstOrDefault();
            var quotationTnC = data.Where(m => m.Key == UserPreferenceConstants.QuotationTnC).FirstOrDefault();

            //GetEmailSettingsData
            var hostname = data.Where(m => m.Key == UserPreferenceConstants.HostName).FirstOrDefault();
            var port = data.Where(m => m.Key == UserPreferenceConstants.Port).FirstOrDefault();
            var userName = data.Where(m => m.Key == UserPreferenceConstants.Username).FirstOrDefault();
            var password = data.Where(m => m.Key == UserPreferenceConstants.Password).FirstOrDefault();

            UserPreferenceModal upm = new UserPreferenceModal();
            if (quotationcover != null)
            {
                upm.QuotationCoverletter = quotationcover.Val;
            }
            if (quotationTnC != null)
            {
                upm.QuotationTnC = quotationTnC.Val;
            }
            if (hostname != null && port != null && userName != null && password != null)
            {
                upm.HostName = hostname.Val;
                upm.Port = port.Val;
                upm.UserName = userName.Val;
                //Decode Password
                if (password.Val != "" && password.Val != null)
                    upm.Password = RBSCore.Security.Encryption.Decrypt(password.Val);
            }
            return View("/Views/Settings/UserPreferences/Index.cshtml", upm);
        }
        #region notusablefunction
        // GET: UserPreferences/Details/5
        //public ActionResult Details(int? id)
        //{
        //    if (id == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }
        //    UserPreference userPreference = db.UserPreferences.Find(id);
        //    if (userPreference == null)
        //    {
        //        return HttpNotFound();
        //    }
        //    return View(userPreference);
        //}

        //// GET: UserPreferences/Create
        //public ActionResult Create()
        //{
        //    return View();
        //}

        //// POST: UserPreferences/Create
        //// To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        //// more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create([Bind(Include = "ID,Key,Val,ClientID,FrontEndLabel")] UserPreference userPreference)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        db.UserPreferences.Add(userPreference);
        //        db.SaveChanges();
        //        return RedirectToAction("Index");
        //    }

        //    return View(userPreference);
        //}

        // GET: UserPreferences/Edit/5
        //public ActionResult Quotation(int? id)
        //{
        //    var clientID = CurrentUser.ClientID;
        //    var quotationcover = db.UserPreferences.Where(m => m.Key == UserPreferenceUtility.QuotationCoverletter && m.ClientID == clientID).FirstOrDefault();

        //    var quotationTnC = db.UserPreferences.Where(m => m.Key == UserPreferenceUtility.QuotationTnC && m.ClientID == clientID).FirstOrDefault();

        //    UserPreferenceModal upm = new UserPreferenceModal();
        //    if (quotationcover != null)
        //    {
        //        upm.QuotationCoverletter = quotationcover.Val;
        //    }
        //    if (quotationTnC != null)
        //    {

        //        upm.QuotationTnC = quotationTnC.Val;
        //    }

        //    return View(upm);

        //}

        // POST: UserPreferences/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.

        //// GET: UserPreferences/Delete/5
        //public ActionResult Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }
        //    UserPreference userPreference = db.UserPreferences.Find(id);
        //    if (userPreference == null)
        //    {
        //        return HttpNotFound();
        //    }
        //    return View(userPreference);
        //}

        //// POST: UserPreferences/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public ActionResult DeleteConfirmed(int id)
        //{
        //    UserPreference userPreference = db.UserPreferences.Find(id);
        //    db.UserPreferences.Remove(userPreference);
        //    db.SaveChanges();
        //    return RedirectToAction("Index");
        //}
        #endregion

        //For Quotation
        [HttpPost, ValidateInput(false)]
        public ActionResult Quotation(UserPreferenceModal upm, HttpPostedFileBase file)
        {
            //Get all Records Via ClientID
            var data = db.UserPreferences.Where(z => z.ClientID == CurrentUser.ClientID).ToList();

            if (file != null)
            {
                if (file.ContentLength > 0)
                {
                    string ID = Convert.ToString(CurrentUser.ID);
                    var quotationdoc = data.Where(m => m.Key == UserPreferenceConstants.QuotationHeader).FirstOrDefault();
                    /*if (quotationdoc != null)
                    {
                        quotationdoc.Key = UserPreferenceConstants.QuotationHeader;
                        Document doc = DocumentUploadUtility.UploadDocument(file, "3", ID, db);
                        quotationdoc.Val = Convert.ToString(doc.ID);
                        quotationdoc.ClientID = CurrentUser.ClientID;
                        quotationdoc.FrontEndLabel = "Header";
                        db.SaveChanges();
                    }
                    else
                    {
                        UserPreference up = new UserPreference();
                        up.Key = UserPreferenceConstants.QuotationHeader;
                        Document doc = DocumentUploadUtility.UploadDocument(file, "3", ID, db);
                        up.Val = Convert.ToString(doc.ID);
                        up.ClientID = CurrentUser.ClientID;
                        up.FrontEndLabel = "Header";
                        db.UserPreferences.Add(up);
                        db.SaveChanges();
                    }*/
                }
            }
            var quotationcover = data.Where(m => m.Key == UserPreferenceConstants.QuotationCoverletter).FirstOrDefault();
            if (quotationcover != null)
            {
                quotationcover.Val = upm.QuotationCoverletter;
                quotationcover.ClientID = CurrentUser.ClientID;
                db.SaveChanges();
            }
            var quotationTnC = db.UserPreferences.Where(m => m.Key == UserPreferenceConstants.QuotationTnC).FirstOrDefault();
            if (quotationTnC != null)
            {
                quotationTnC.Val = upm.QuotationTnC;
                quotationTnC.ClientID = CurrentUser.ClientID;
                db.SaveChanges();
            }
            else
            {
                UserPreference up = new UserPreference();
                up.Key = UserPreferenceConstants.QuotationCoverletter;
                up.Val = upm.QuotationCoverletter;
                up.ClientID = CurrentUser.ClientID;
                up.FrontEndLabel = "Cover Letter";
                db.UserPreferences.Add(up);
                db.SaveChanges();

                up.Key = UserPreferenceConstants.QuotationTnC;
                up.Val = upm.QuotationTnC;
                up.ClientID = CurrentUser.ClientID;
                up.FrontEndLabel = "Terms and Conditions";
                db.UserPreferences.Add(up);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        //For Emailsettings
        [HttpPost, ValidateInput(false)]
        public ActionResult EmailSettings(UserPreferenceModal upm)
        {
            int clientID = CurrentUser.ClientID;
            var data = db.UserPreferences.Where(z => z.ClientID == CurrentUser.ClientID).ToList();

            var hostname = data.Where(m => m.Key == UserPreferenceConstants.HostName).FirstOrDefault();
            if (hostname != null)
            {
                hostname.Val = upm.HostName;
                hostname.ClientID = CurrentUser.ClientID;
                db.SaveChanges();
            }
            var port = data.Where(m => m.Key == UserPreferenceConstants.Port).FirstOrDefault();
            if (port != null)
            {
                port.Val = upm.Port;
                port.ClientID = CurrentUser.ClientID;
                db.SaveChanges();
            }

            var userName = data.Where(m => m.Key == UserPreferenceConstants.Username).FirstOrDefault();
            if (userName != null)
            {
                userName.Val = upm.UserName;
                userName.ClientID = CurrentUser.ClientID;
                db.SaveChanges();
            }
            var password = data.Where(m => m.Key == UserPreferenceConstants.Password).FirstOrDefault();
            if (password != null)
            {
                if (password != null && upm.Password != "")
                    password.Val = RBSCore.Security.Encryption.Encrypt(upm.Password);
                password.ClientID = CurrentUser.ClientID;
                db.SaveChanges();
            }
            else
            {

                UserPreference up = new UserPreference();
                up.Key = UserPreferenceConstants.HostName;
                up.Val = upm.HostName;
                up.ClientID = CurrentUser.ClientID;
                up.FrontEndLabel = "Host Name";
                db.UserPreferences.Add(up);

                UserPreference up1 = new UserPreference();
                up1.Key = UserPreferenceConstants.Port;
                up1.Val = upm.Port;
                up1.ClientID = CurrentUser.ClientID;
                up1.FrontEndLabel = "Port";
                db.UserPreferences.Add(up1);

                UserPreference up2 = new UserPreference();
                up2.Key = UserPreferenceConstants.Username;
                up2.Val = upm.UserName;
                up2.ClientID = CurrentUser.ClientID;
                up2.FrontEndLabel = "User Name";
                db.UserPreferences.Add(up2);

                UserPreference up3 = new UserPreference();
                up3.Key = UserPreferenceConstants.Password;
                if (upm.Password != "" && upm.Password != null)
                    up3.Val = RBSCore.Security.Encryption.Encrypt(upm.Password);
                up3.ClientID = CurrentUser.ClientID;
                up3.FrontEndLabel = "Password";
                db.UserPreferences.Add(up3);
                db.SaveChanges();
            }
            CurrentUser.EmailSettings = new CurrentUser.EmailSetting()
            {
                HostName = upm.HostName,
                Port = upm.Port == null ? 0 : Convert.ToInt32(upm.Port),
                UserName = upm.UserName,
                Password = upm.Password
            };
            return RedirectToAction("Index");
        }

        public JsonResult SendTestEmail(string hostname, string port, string userName, string password, string servertype)
        {
            try
            {
                EmailUtility.SendTestEmail(hostname, port, userName, password, CurrentUser.Profile.Email, servertype);
                return Json("Success", JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
