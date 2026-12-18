using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Ananta.Models;
using Anantaa.Utils.Classes;
using Anantaa.Utils;
using RBSCore.Extensions;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using System.Reflection;
using System.Web.Security;
using iText.StyledXmlParser.Jsoup.Nodes;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class SystemUsersController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        public ActionResult Index()
        {
            int clientID = CurrentUser.ClientID;
            var systemUsers = db.GetUserDetails(clientID, "Admin");
            return View("/Views/Masters/SystemUsers/Index.cshtml", systemUsers.ToList());
        }
        public ActionResult MachineUser()
        {
            int clientID = CurrentUser.ClientID;
            var systemUsers = db.GetUserDetails(clientID, "User").OrderByDescending(m=>m.ID);
            return View("/Views/Masters/SystemUsers/MachineUser.cshtml", systemUsers.ToList());
        }
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            int clientID = CurrentUser.ClientID;
            SystemUser systemUser = db.SystemUsers.Where(a => a.ID == id && a.ID == clientID).FirstOrDefault();
            Logger.LogAudit(AuditLogMessage.SystemUserdetails, new string[] { systemUser.Name });
            if (systemUser == null)
            {
                return HttpNotFound();
            }
            return View(systemUser);
        }

        public ActionResult Create()
        {
            int clientID = Convert.ToInt32(Session["ClientID"]);
            //ViewBag.CityID = new SelectList(db.CityMasters, "CityID", "CityName");
            ViewBag.role = db.GetRoleMasters(clientID).ToList();
            //ViewBag.Designation = db.GetDesignations(clientID).ToList();
            SystemUserModel su = new SystemUserModel()
            {

                

            };

            return View("/Views/Masters/SystemUsers/Create.cshtml", su);
        }
        public ActionResult UserAddEdit(int? id)
        {
            int clientID = Convert.ToInt32(Session["ClientID"]);
            ViewBag.role = db.GetRoleMasters(clientID).ToList();
            SystemUser systemUser = db.SystemUsers.Find(id);
            SystemUserModel su = new SystemUserModel();
            su.ID = 0;
            su.Active = true;
            if (id > 0)
            {
                su.ID = systemUser.ID;
                su.Name = systemUser.Name;
                su.UserName = systemUser.UserName;
                su.Mobile = systemUser.Mobile;
                su.Email = systemUser.Email;
                su.Password = systemUser.Password;
                su.Address = systemUser.Address;
                //Type = systemUser.Type,
                su.Gender = systemUser.Gender;
                su.EmpCode = systemUser.EmpCode;
                if (systemUser.DOB != null)
                    su.DOB = systemUser.DOB.Value.ToString("dd/MM/yyyy").Replace("-", "/");
                su.DistrictID = systemUser.DistrictID;
                if (su.DistrictID != null)
                    su.StateID = (int)db.DistrictMasters.Where(x => x.ID == systemUser.DistrictID).Select(x => x.StateID).FirstOrDefault();
                if (su.StateID != null)
                    su.CountryID = (int)db.StateMasters.Where(x => x.ID == su.StateID).Select(x => x.CountryID).FirstOrDefault();
                su.Active = systemUser.Active;
            }
            
            return View("/Views/Masters/SystemUsers/UserAddEdit.cshtml", su);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(SystemUserModel systemUser)
        {
            int clientID = CurrentUser.ClientID;
            if (systemUser.RoleID == 0)
            {
                ModelState.AddModelError("RoleID", "Please Select Role");
            }
            if (Anantaa.Utils.Utility.CheckDuplicate("SystemUser", "Email", systemUser.Email, 0))
            {
                ModelState.AddModelError("Email", "Email already exists.");
                return View("/Views/Masters/SystemUsers/Create.cshtml", systemUser); ;
            }
            if (Anantaa.Utils.Utility.CheckDuplicate("SystemUser", "Mobile", systemUser.Mobile, 0))
            {
                ModelState.AddModelError("Mobile", "Mobile already exists.");
                return View("/Views/Masters/SystemUsers/Create.cshtml", systemUser); ;
            }
            if (ModelState.IsValid)
            {
                DateTime? JoiningDate = null;
                DateTime? LeavingDate = null;
                SystemUser su = new SystemUser()
                {
                    CreatedOn = DateTime.Now.ToIndianDateTime(),
                    LastUpdateDate = DateTime.Now.ToIndianDateTime(),
                    Name = systemUser.Name,
                    UserName = "",
                    Mobile = systemUser.Mobile,
                    Email = systemUser.Email,
                    Password = systemUser.Password,
                    RoleID = (int)systemUser.RoleID,
                    Active = systemUser.Active,
                    Address = systemUser.Address,
                    Type ="Admin"
                    
                };
                db.SystemUsers.Add(su);
                db.SaveChanges();
                Logger.LogAudit(AuditLogMessage.SystemUsercreate, new string[] { systemUser.Name });

                return RedirectToAction("Index");
            }
            ViewBag.role = db.RoleMasters.Where(a => a.ClientID == clientID).ToList();
            return View("/Views/Masters/SystemUsers/Create.cshtml", systemUser);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult UserAddEdit(SystemUserModel systemUser)
        {
            int clientID = CurrentUser.ClientID;
            if (systemUser.RoleID == 0)
            {
                ModelState.AddModelError("RoleID", "Please Select Role");
            }
            if (ModelState.IsValid)
            {
                if (systemUser.ID >0)
                {
                    SystemUser su = db.SystemUsers.Find(systemUser.ID);
                    su.LastUpdateDate = DateTime.Now.ToIndianDateTime();
                    su.Name = systemUser.Name;
                    //su.UserName = systemUser.UserName;
                    su.Mobile = systemUser.Mobile;
                    su.Email = systemUser.Email;
                    su.Password = systemUser.Password;
                    su.Active = systemUser.Active;
                    su.Address = systemUser.Address;
                    su.DistrictID = systemUser.DistrictID;
                    su.Gender = systemUser.Gender;
                    su.DOB = Anantaa.Utils.Utility.ParseDate(systemUser.DOB);
                    su.EmpCode = systemUser.EmpCode;
                    su.MachineID = systemUser.MachineID;
                    su.HospitalID = db.Machines.Where(x => x.ID == systemUser.MachineID).Select(x => x.HospitalID).FirstOrDefault();                    
                    db.SaveChanges();
                    Logger.LogAudit(AuditLogMessage.SystemUseredit, new string[] { systemUser.Name });
                }
                else
                {
                    if (Anantaa.Utils.Utility.CheckDuplicate("SystemUser", "UserName", systemUser.UserName, 0))
                    {
                        ModelState.AddModelError("UserName", "UserName already exists.");
                        return View("/Views/Masters/SystemUsers/UserAddEdit.cshtml", systemUser); ;
                    }
                    if (Anantaa.Utils.Utility.CheckDuplicate("SystemUser", "Email", systemUser.Email, 0))
                    {
                        ModelState.AddModelError("Email", "Email already exists.");
                        return View("/Views/Masters/SystemUsers/UserAddEdit.cshtml", systemUser); 
                    }
                    if (Anantaa.Utils.Utility.CheckDuplicate("SystemUser", "Mobile", systemUser.Mobile, 0))
                    {
                        ModelState.AddModelError("Mobile", "Mobile already exists.");
                        return View("/Views/Masters/SystemUsers/UserAddEdit.cshtml", systemUser); ;
                    }
                    SystemUser su = new SystemUser()
                    {
                        CreatedOn = DateTime.Now.ToIndianDateTime(),
                        LastUpdateDate = DateTime.Now.ToIndianDateTime(),
                        Name = systemUser.Name,
                        UserName = systemUser.UserName,
                        Mobile = systemUser.Mobile,
                        Email = systemUser.Email,
                        Password = systemUser.Password,
                        Active = systemUser.Active,
                        Address = systemUser.Address,
                        DistrictID = systemUser.DistrictID,
                        Gender = systemUser.Gender,
                        MachineID = systemUser.MachineID,
                        HospitalID=db.Machines.Where(x=>x.ID==systemUser.MachineID).Select(x=>x.HospitalID).FirstOrDefault(),
                        DOB = Anantaa.Utils.Utility.ParseDate(systemUser.DOB),
                        EmpCode = systemUser.EmpCode,
                        Type = "User",
                        CreatedBy = clientID,
                        Designation = "Machine Administrator",
                    };
                    db.SystemUsers.Add(su);
                    db.SaveChanges();
                    Logger.LogAudit(AuditLogMessage.SystemUsercreate, new string[] { systemUser.Name });
                }
              

                return RedirectToAction("MachineUser");
            }
            ViewBag.role = db.RoleMasters.Where(a => a.ClientID == clientID).ToList();
            return View("/Views/Masters/SystemUsers/UserAddEdit.cshtml", systemUser);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult UpdateBankDetails(SystemUserModel systemUser)
        {
            

            return RedirectToAction("Edit", new { id = Request.Form["ID"] });
        }
        [HttpPost]

        public JsonResult AddDocument()
        {
            
            return Json("0");
        }

        public ActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                id = CurrentUser.ID;
                (TempData["profile"]) = 1;
                int StateID = 0;
                int clientID = CurrentUser.ClientID;
                SystemUser systemUser = db.SystemUsers.Find(id);
                SystemUserModel su = new SystemUserModel()
                {
                    ID = systemUser.ID,
                    Name = systemUser.Name,
                    UserName = systemUser.UserName,
                    Mobile = systemUser.Mobile,
                    Email = systemUser.Email,
                    Password = systemUser.Password,
                    //Address = systemUser.Address,
                    //Type = systemUser.Type,
                    //Gender = systemUser.Gender,
                    //EmpCode = systemUser.EmpCode,
                    //DOB = systemUser.DOB,
                    //DistrictID = systemUser.DistrictID,
                    //StateID =(int) systemUser.DistrictMasters.Select(x=>x.StateID).FirstOrDefault(),
                    //CountryID= systemUser.DistrictMasters.Select(x => x.StateID).FirstOrDefault(),
                    RoleID =(int) systemUser.RoleID,
                    Active = systemUser.Active,
                    Address = systemUser.Address,

                };

                if (systemUser == null)
                {
                    return HttpNotFound();
                }
                ViewBag.role = db.GetRoleMasters(clientID).ToList();
                return View("/Views/Masters/SystemUsers/Edit.cshtml", su);
            }
            else
            {
                int clientID = CurrentUser.ClientID;
                SystemUser systemUser = db.SystemUsers.Where(m => m.ID == id).FirstOrDefault();

                SystemUserModel su = new SystemUserModel()
                {
                    ID = systemUser.ID,
                    Name = systemUser.Name,
                    UserName = systemUser.UserName,
                    Mobile = systemUser.Mobile,
                    Email = systemUser.Email,
                    Password = systemUser.Password,
                    RoleID = (int)systemUser.RoleID,
                    Active = systemUser.Active,
                    Address = systemUser.Address,
                };
                if (systemUser == null)
                {
                    return HttpNotFound();
                }
                ViewBag.role = db.GetRoleMasters(clientID).ToList();

                return View("/Views/Masters/SystemUsers/Edit.cshtml", su);
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(SystemUserModel systemUser)
        {
            int clientID = CurrentUser.ClientID;
            if (systemUser.RoleID == 0)
            {
                ModelState.AddModelError("RoleID", "Please Select Role");
                TempData["roleiderror"] = 1;
                return RedirectToAction("Edit", new { id = Request.Form["ID"] });
            }


            if (ModelState.IsValid)
            {
                DateTime? JoiningDate = null;
                DateTime? LeavingDate = null;

                if (systemUser.ID == 0 || systemUser.ID == CurrentUser.ID)
                {
                    systemUser.ID = CurrentUser.ID;
                    var userData = db.SystemUsers.Where(m => m.ID == systemUser.ID).FirstOrDefault();
                    Session.Clear();
                    HttpCookie cookie = new HttpCookie("HS", Encryption.Encrypt(userData.ID.ToString().Trim()));
                    cookie.Expires = DateTime.Now.ToIndianDateTime().AddYears(1);
                    Response.Cookies.Add(cookie);
                    Session["User"] = userData;
                    Session["LoginUserID"] = userData.ID;
                    Session["ClientID"] = userData.ID;
                }

                var data = db.SystemUsers.Where(m => m.ID == systemUser.ID).FirstOrDefault();

                data.Name = systemUser.Name;
                data.UserName = "";
                data.Mobile = systemUser.Mobile;
                data.Email = systemUser.Email;
                data.Password = systemUser.Password;
                data.RoleID = (int)systemUser.RoleID;
                data.Active = systemUser.Active;
                data.Address = systemUser.Address;
                db.Entry(data).State = EntityState.Modified;
                db.SaveChanges();
                Logger.LogAudit(AuditLogMessage.SystemUseredit, new string[] { systemUser.Name });

                return RedirectToAction("Index", "SystemUsers");


            }
            //  ViewBag.CityID = new SelectList(db.CityMasters, "CityID", "CityName", systemUser.CityID);
            //ViewBag.city = db.CityMasters.ToList();
            ViewBag.role = db.RoleMasters.ToList();
            //ViewBag.Designation = db.Designations.ToList();
           
            return View("/Views/Masters/SystemUsers/Edit.cshtml", systemUser);
        }
        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateEmergencyContact(SystemUserModel systemUser)
        {
            var data = db.SystemUsers.Find(systemUser.ID);
            //db.Entry(data).State = EntityState.Modified;
            db.SaveChanges();
            //Logger.LogAudit(AuditLogMessage.UpdateEmergencyContact, new string[] { systemUser.EmergencyName1 });
            return RedirectToAction("Edit", new { id = Request.Form["ID"] });
        }

        // GET: SystemUsers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            int clientID = CurrentUser.ClientID;
            SystemUser systemUser = db.SystemUsers.Where(m => m.ID == id && m.ID == clientID).FirstOrDefault();
            if (systemUser == null)
            {
                return HttpNotFound();
            }
            return View(systemUser);
        }

        // POST: SystemUsers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int clientID = CurrentUser.ClientID;
            SystemUser systemUser = db.SystemUsers.Where(m => m.ID == id && m.ID == clientID).FirstOrDefault();
            db.SystemUsers.Remove(systemUser);
            db.SaveChanges();
            Logger.LogAudit(AuditLogMessage.SystemUserdelete, new string[] { systemUser.Name });
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        public string getMemberCode()
        {
            string Membercode = "";
            int maxvalue = db.SystemUsers.Count();
            if (maxvalue.ToString().Length == 1)
            {
                Membercode = "REBKOL00" + Convert.ToInt32(maxvalue + 1);
            }
            else if (maxvalue.ToString().Length == 2)
            {
                Membercode = "REBKOL0" + Convert.ToInt32(maxvalue + 1);
            }
            else
            {
                Membercode = "REBKOL" + Convert.ToInt32(maxvalue + 1);
            }

            return Membercode;
        }
    }
}

