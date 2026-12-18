using Ananta.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using Anantaa.Utils;

using Anantaa.Utils.Classes;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class MergeRecordsController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();
        // GET: MergeRecord
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult Fromdata(string tablename,string prefix)
        {

            int clientID = CurrentUser.ClientID;
            string[] lines = tablename.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            //var clientID = Convert.ToString(Session["ClientID"]);
            if (lines[0] == "Organization")
            {
                var data2 = db.GetOrganizationtableData(prefix, clientID).OrderBy(m => m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            if (lines[0] == "People")
            {
                var data2 = db.GetPeopleTableSearch(prefix,clientID).OrderBy(m => m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            if (lines[0] == "ProjectType")
            {
                var data2 = db.GetProjectTypeTableSearch(prefix, clientID).OrderBy(m => m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            if (lines[0] == "DepartmentMaster")
            {
                var data2 = db.GetDepartmentTableSearch(prefix, clientID).OrderBy(m=>m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            if (lines[0] == "Project")
            {
                var data2 = db.GetProjectTableSearch(prefix, clientID).OrderBy(m => m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            return Json("Success", JsonRequestBehavior.AllowGet);
        }

        public JsonResult Todata(string tablename, string from,string prefix)
        {
            int clientID = CurrentUser.ClientID;
            string[] lines = tablename.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            int fromID = Convert.ToInt32(from);
            if (lines[0] == "Organization")
            {
                var data2 = db.GetOrganizationtableData(prefix, clientID).Where(m=>m.ID!=fromID).OrderBy(m => m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            if (lines[0] == "People")
            {
                var data2 = db.GetPeopleTableSearch(prefix,clientID).Where(m => m.ID != fromID).OrderBy(m => m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            if (lines[0] == "ProjectType")
            {
                var data2 = db.GetProjectTypeTableSearch(prefix, clientID).Where(m => m.ID != fromID).OrderBy(m => m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            if (lines[0] == "DepartmentMaster")
            {
                var data2 = db.GetDepartmentTableSearch(prefix, clientID).Where(m => m.ID != fromID).OrderBy(m => m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            if (lines[0] == "Project")
            {
                var data2 = db.GetProjectTableSearch(prefix, clientID).Where(m => m.ID != fromID).OrderBy(m => m.Name).ToList();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }
            return Json("Success", JsonRequestBehavior.AllowGet);
        }

        
        
    }
}