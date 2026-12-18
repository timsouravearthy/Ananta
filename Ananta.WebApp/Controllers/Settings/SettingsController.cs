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
    public class SettingsController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: Settings
        public ActionResult Index()
        {
            return View(db.Settings.ToList());
        }
        //[HttpGet]
        //public ActionResult UserPreference()
        //{
            
        //}

        //[HttpPost]
        //public ActionResult UserPreference(UserPreferenceModal upm)
        //{
            
        //}



            // GET: Settings/Details/5
            public ActionResult Details(int? id)
            {
                if (id == null)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                Setting setting = db.Settings.Find(id);
                Logger.LogAudit(AuditLogMessage.Settingview, new string[] { setting.Key });
                if (setting == null)
                {
                    return HttpNotFound();
                }
                return View(setting);
            }

            // GET: Settings/Create
            public ActionResult Create()
            {
                return View();
            }

        // POST: Settings/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Key,Val")] Setting setting)
        {
            if (ModelState.IsValid)
            {
                db.Settings.Add(setting);
                db.SaveChanges();
                Logger.LogAudit(AuditLogMessage.Settingcreate, new string[] { setting.Key });
                return RedirectToAction("Index");
            }

            return View(setting);
        }

        // GET: Settings/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Setting setting = db.Settings.Find(id);
            if (setting == null)
            {
                return HttpNotFound();
            }
            return View(setting);
        }

        // POST: Settings/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Key,Val")] Setting setting)
        {
            if (ModelState.IsValid)
            {
                db.Entry(setting).State = EntityState.Modified;
                db.SaveChanges();
                Logger.LogAudit(AuditLogMessage.Settingedit, new string[] { setting.Key });
                return RedirectToAction("Index");
            }
            return View(setting);
        }

        // GET: Settings/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Setting setting = db.Settings.Find(id);
            if (setting == null)
            {
                return HttpNotFound();
            }
            return View(setting);
        }

        // POST: Settings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Setting setting = db.Settings.Find(id);
            db.Settings.Remove(setting);
            db.SaveChanges();
            Logger.LogAudit(AuditLogMessage.Settingdelete, new string[] { setting.Key });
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
