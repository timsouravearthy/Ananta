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

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class GetdataController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: Getdata
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult City(string prefix)
        {
            var citys = db.SearchCity(prefix).ToList().Select(b => new { CityName = b.CityName, CityID = b.CityID });
            return Json(citys, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Items(string Prefix, int? id)
        {
            int clientID = CurrentUser.ClientID;
            var data2 = db.GetAllItemBySearch(Prefix, id).Distinct().ToList();
            return Json(data2, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Person(string prefix)
        {
            int clientID = CurrentUser.ClientID;
            var people = db.SearchPeople(prefix).Where(b => b.ClientID == clientID).Select(b => new { Name = b.Title + " " + b.FirstName + " " + b.LastName + " / " + b.CompanyName, ID = b.ID });
            return Json(people, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Organisation(string prefix)
        {
            int clientID = CurrentUser.ClientID;
            var ORG = db.SearchOrganization(prefix, clientID).ToList();
            return Json(ORG, JsonRequestBehavior.AllowGet);
        }

        

        public JsonResult Search(string prefix)
        {
            int clientID = CurrentUser.ClientID;
            var org = db.SearchOrganization_API(prefix, clientID).Select(m => new { ID = m.ID, CompanyName = m.CompanyName, Email = m.PrimaryEmail }).ToList();

            var people = db.SearchPeople_API(prefix, clientID).Select(m => new { ID = m.ID, PersonName = m.Name, Email = m.Email }).ToList();

            var project = db.SearchProject_API(prefix, clientID).Select(m => new { ID = m.ID, ProjectName = m.ProjectName }).ToList();
            return Json(new { org = org, people = people, project = project }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DupCheck(string val)
        {
            int clientID = CurrentUser.ClientID;
            int? count = db.Email_Phone_Dupcheck(val, clientID).FirstOrDefault();
            return Json(count, JsonRequestBehavior.AllowGet);
        }

        // GET: Getdata/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Getdata/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            // TODO: Add insert logic here

            return RedirectToAction("Index");
        }

        // GET: Getdata/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Getdata/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            return RedirectToAction("Index");
        }

        // GET: Getdata/Delete/5
        public ActionResult Delete(int id)
        {

            return View();
        }

        // POST: Getdata/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            // TODO: Add delete logic here
            return RedirectToAction("Index");
        }
        public JsonResult GetIndustry(string prefix)
        {
            var industry = db.SearchIndustry(prefix).ToList();
            return Json(industry, JsonRequestBehavior.AllowGet);
        }
    }
}
