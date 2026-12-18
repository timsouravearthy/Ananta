using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Ananta.Models;
using Anantaa.Utils;
using Anantaa.Utils.Classes;
using RBSCore.Extensions;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class PageMastersController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: PageMasters
        public ActionResult Index()
        {
            int clientid = CurrentUser.ClientID;
            RoleAccess obj = new RoleAccess();
            obj.access = db.GetAccessFor(clientid).ToList();
            return View("/Views/Masters/Roles/PageMasters/Index.cshtml", obj);
        }

        // GET: PageMasters/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PageMaster pageMaster = db.PageMasters.Find(id);
            if (pageMaster == null)
            {
                return HttpNotFound();
            }
            return View(pageMaster);
        }

        // GET: PageMasters/Create
        public ActionResult Create()
        {
            PageMaster pageMaster=new PageMaster();
            ViewBag.PageGroup = db.PageGroupMasters.ToList();
            return View("/Views/Masters/Roles/PageMasters/Create.cshtml", pageMaster);
        }

        // POST: PageMasters/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PageMaster pageMaster)
        {
            if (ModelState.IsValid)
            {
                PageMaster pg = new PageMaster();
                pg.GroupID = pageMaster.GroupID;
                pg.AccessName = pageMaster.AccessName;
                pg.PageAccess_URL = pageMaster.PageAccess_URL;
                pg.ToValidate = pageMaster.ToValidate;
                pg.CreatedOn = DateTime.Now.ToIndianDateTime();
                db.PageMasters.Add(pg);
                db.SaveChanges();
                Logger.LogAudit(AuditLogMessage.PageMasterCreate, new string[] { pg.PageAccess_URL });
                return RedirectToAction("Index");
            }
            ViewBag.PageGroup = db.PageGroupMasters.ToList();
            return View("/Views/Masters/Roles/PageMasters/Create.cshtml", pageMaster);
        }

        // GET: PageMasters/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //PageMasterGroupName pg = int.TryParse( db.PageMaster.Find(id));
            PageMaster pageMaster = db.PageMasters.Find(id);
            if (pageMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.PageGroup = db.PageGroupMasters.ToList();
            return View("/Views/Masters/Roles/PageMasters/Edit.cshtml", pageMaster);
        }

        // POST: PageMasters/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PageMaster pageMaster)
        {
            if (ModelState.IsValid)
            {
                PageMaster pg = new PageMaster();
                pg = db.PageMasters.Find(pageMaster.ID);
                pg.GroupID = pageMaster.GroupID;
                pg.AccessName = pageMaster.AccessName;
                pg.PageAccess_URL = pageMaster.PageAccess_URL;
                pg.ToValidate = pageMaster.ToValidate;
                //db.Entry(pageMaster).State = EntityState.Modified;
                db.SaveChanges();
                Logger.LogAudit(AuditLogMessage.PageMasteredit, new string[] { pg.PageAccess_URL });
                return RedirectToAction("Index");
            }
            return View("/Views/Masters/Roles/PageMasters/Edit.cshtml", pageMaster);
        }


        // GET: PageMasters/Delete/5
        public ActionResult Delete(int id)
        {
            var rol = db.RoleAcesses.Where(m => m.PageID == id).ToList();
            PageMaster pageMaster = db.PageMasters.Find(id);
            foreach (var item in rol)
            {
                db.RoleAcesses.Remove(item);
                db.SaveChanges();
                // return RedirectToAction("Index");
            }
            db.PageMasters.Remove(pageMaster);
            db.SaveChanges();
            TempData["Delete"] = 1;
            Logger.LogAudit(AuditLogMessage.PageMasterdelete, new string[] { pageMaster.PageAccess_URL });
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
