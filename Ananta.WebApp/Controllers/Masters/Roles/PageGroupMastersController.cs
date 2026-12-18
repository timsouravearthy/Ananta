using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Ananta.Models;
using Anantaa.Utils;
using Anantaa.Utils.Classes;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class PageGroupMastersController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: PageGroupMasters
        public ActionResult Index()
        {
            return View("/Views/Masters/Roles/PageGroupMasters/Index.cshtml", db.PageGroupMasters.OrderBy(m => m.GroupName).ToList());
        }

        // GET: PageGroupMasters/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PageGroupMaster pageGroupMaster = db.PageGroupMasters.Find(id);
            if (pageGroupMaster == null)
            {
                return HttpNotFound();
            }
            return View(pageGroupMaster);
        }

        // GET: PageGroupMasters/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PageGroupMasters/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Create(string GroupName)
        {
            PageGroupMaster pgm = new PageGroupMaster();
            pgm.GroupName = GroupName;
            db.PageGroupMasters.Add(pgm);
            db.SaveChanges();
            Logger.LogAudit(AuditLogMessage.PageGroupCreate, new string[] { pgm.GroupName });
            return RedirectToAction("Index");
        }

        // GET: PageGroupMasters/Edit/5
        public ActionResult Edit(int? id)
        {
            PageGroupMaster pageGroupMaster = db.PageGroupMasters.Find(id);
            if (pageGroupMaster == null)
            {
                return HttpNotFound();
            }
            return View("/Views/Masters/Roles/PageGroupMasters/Edit.cshtml", pageGroupMaster);
        }

        // POST: PageGroupMasters/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PageGroupMaster pageGroupMaster)
        {
            if (ModelState.IsValid)
            {
                db.Entry(pageGroupMaster).State = EntityState.Modified;
                db.SaveChanges();
                Logger.LogAudit(AuditLogMessage.PageGroupedit, new string[] { pageGroupMaster.GroupName });
                return RedirectToAction("Index");
            }
            return View("/Views/Masters/Roles/PageGroupMasters/Edit.cshtml", pageGroupMaster);
        }

        // GET: PageGroupMasters/Delete/5
        public ActionResult Delete(int? id)
        {
            var grpid = db.PageMasters.Where(m => m.GroupID == id).ToList();
            PageGroupMaster pageGroupMaster = db.PageGroupMasters.Find(id);
            if (grpid.Count() > 0)
            {
                return RedirectToAction("Index");
            }
            db.PageGroupMasters.Remove(pageGroupMaster);
            db.SaveChanges();
            TempData["Delete"] = 1;
            Logger.LogAudit(AuditLogMessage.PageGroupdelete, new string[] { pageGroupMaster.GroupName });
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
