using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Ananta.Models;

using Anantaa.Utils.Classes;
using Anantaa.Utils;


namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class RoleMastersController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: RoleMasters
        public ActionResult Index()
        {
            int clientID = CurrentUser.ClientID;
            return View("/Views/Masters/Roles/RoleMasters/Index.cshtml", db.GetRoleMasters(clientID).ToList());
        }



        // GET: RoleMasters/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            int clientID = CurrentUser.ClientID;
            RoleMaster roleMaster = db.RoleMasters.Where(m => m.ID == id && m.ClientID == clientID).FirstOrDefault();
            Logger.LogAudit(AuditLogMessage.RoleMasterview, new string[] { roleMaster.RoleName });
            if (roleMaster == null)
            {
                return HttpNotFound();
            }
            return View(roleMaster);
        }

        // GET: RoleMasters/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: RoleMasters/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Create(string Name)
        {
            if (ModelState.IsValid)
            {
                int clientID = CurrentUser.ClientID;
                db.RoleMasters.Add(new RoleMaster { ID = 0, RoleName = Name, ClientID = clientID });
                db.SaveChanges();
                Logger.LogAudit(AuditLogMessage.RoleMastercreate, new string[] { Name });
                return RedirectToAction("Index");
            }
            return View();
        }

        // GET: RoleMasters/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            int clientID = CurrentUser.ClientID;
            RoleMaster roleMaster = db.RoleMasters.Where(m => m.ID == id && m.ClientID == clientID).FirstOrDefault();
            if (roleMaster == null)
            {
                return HttpNotFound();
            }
            return View("/Views/Masters/Roles/RoleMasters/Edit.cshtml", roleMaster);
        }

        // POST: RoleMasters/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RoleMaster roleMaster)
        {
            if (ModelState.IsValid)
            {
                int clientID = CurrentUser.ClientID;
                roleMaster.ClientID = clientID;
                db.Entry(roleMaster).State = EntityState.Modified;
                db.SaveChanges();
                Logger.LogAudit(AuditLogMessage.RoleMasteredit, new string[] { roleMaster.RoleName });
                return RedirectToAction("Index");
            }
            return View("/Views/Masters/Roles/RoleMasters/Edit.cshtml", roleMaster);
        }

        // GET: RoleMasters/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            int clientID = CurrentUser.ClientID;
            RoleMaster roleMaster = db.RoleMasters.Where(m => m.ID == id && m.ClientID == clientID).FirstOrDefault();
            if (roleMaster == null)
            {
                return HttpNotFound();
            }
            return View(roleMaster);
        }

        // POST: RoleMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int clientID = CurrentUser.ClientID;
            RoleMaster roleMaster = db.RoleMasters.Where(m => m.ID == id && m.ClientID == clientID).FirstOrDefault();
            db.RoleMasters.Remove(roleMaster);
            db.SaveChanges();
            Logger.LogAudit(AuditLogMessage.RoleMasterdelete, new string[] { roleMaster.RoleName });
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
    }
}
