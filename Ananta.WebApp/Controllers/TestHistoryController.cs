using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Ananta.Models;
using  Anantaa.Utils.Classes;
using Anantaa.Utils;
using RBSCore.Extensions;
using System.Collections.Generic;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using CRM.API.Models;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class TestHistoryController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: Department
        public ActionResult Index()
        {
            int clientID = CurrentUser.ClientID;
            DateTime Start=System.DateTime.Now.Date.AddMonths(-1);
            DateTime End=System.DateTime.Now.Date;
            ViewBag.StartDate = Start.ToString("dd/MM/yyyy").Replace("-", "/");
            ViewBag.EndDate = End.ToString("dd/MM/yyyy").Replace("-", "/");
            ViewBag.IsStatus = true;
            var DetailsView = db.TestReportList_WebApp(null, null, Start, End).OrderByDescending(x => x.CreatedOn).ToList();
            return View(DetailsView);
        }

        public ActionResult search(int? HospitalID,int? MachineID, string Startdate, string Enddate )
        {
            if (HospitalID <= 0)
                HospitalID = null;
            if (MachineID <= 0)
                MachineID = null;
            DateTime fdate = System.DateTime.Now.Date.AddMonths(-1);
            DateTime ldate = System.DateTime.Now.Date;
            if (Startdate != null && Enddate != null)
            {
                fdate = Anantaa.Utils.Utility.ParseDate(Startdate);
                ldate = Anantaa.Utils.Utility.ParseDate(Enddate);
            }
            var DetailsView = db.TestReportList_WebApp(HospitalID, MachineID, fdate, ldate).OrderByDescending(x => x.CreatedOn).ToList();
            return PartialView("PartialViewTestHistory", DetailsView);           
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
