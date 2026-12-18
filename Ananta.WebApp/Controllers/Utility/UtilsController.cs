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

namespace Ananta.WebApp.Controllers.Utility
{
    [SessionAuthorize]
    public class UtilsController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: Utils
        public ActionResult Index()
        {
            return View();
        }

        // GET: Reorder DocumentType / StatusMaster / ProjectType
        public ActionResult Reordersortno(int id, string name)
        {
            int clientID = CurrentUser.ClientID;
            int count = 0;
           /* if (name == "DocumentType")
            {
                var data = db.DocumentTypes.Where(m => m.ClientID == clientID).OrderBy(m => m.ID).ToList();
                foreach (var p in data)
                {
                    count = count + 10;
                    p.Sortno = count;
                }
                db.SaveChanges();
                return RedirectToAction("Index", "DocumentTypes");
            }

            if (name == "StatusMaster")
            {
                var data = db.StatusMasters.Where(m => m.ClientID == clientID).OrderBy(m => m.ID).ToList();
                foreach (var p in data)
                {
                    count = count + 10;
                    p.SortNum = count;
                }
                db.SaveChanges();
                return RedirectToAction("Index", "StatusMasters");
            }

            if (name == "ProjectType")
            {
                var data = db.ProjectTypes.Where(m => m.ClientID == clientID).OrderBy(m => m.ID).ToList();
                foreach (var p in data)
                {
                    count = count + 10;
                    p.Sortnum = count;
                }
                db.SaveChanges();
                return RedirectToAction("Index", "ProjectType");
            }*/
            return View();
        }
    }
}
