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
using System.Net.NetworkInformation;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class RegisterPaymentController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: Department
        public ActionResult Index()
        {
            //RegisterPaymentModel data= new RegisterPaymentModel();
            int clientID = CurrentUser.ClientID;
            DateTime Start=System.DateTime.Now.Date.AddMonths(-1);
            DateTime End=System.DateTime.Now.Date;
            ViewBag.StartDate = Start.ToString("dd/MM/yyyy").Replace("-", "/");
            ViewBag.EndDate = End.ToString("dd/MM/yyyy").Replace("-", "/");
            ViewBag.IsStatus = true;
            ReportRegisterPaymentModel data = new ReportRegisterPaymentModel();
            data.DetailsView = db.RegisterPaymentList_WebApp(null, null, Start, End, true).OrderByDescending(x => x.CreatedOn).ToList();
            data.SummaryView = db.SummaryRegisterPaymentList_WebApp(null, null, Start, End, true).OrderByDescending(x => x.Hospital).ToList();
            return View(data);
        }

        public ActionResult search(int? HospitalID,int? MachineID, string Startdate, string Enddate,Boolean? IsStatus )
        {
            if(IsStatus==null)
                IsStatus = true;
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
            ReportRegisterPaymentModel data = new ReportRegisterPaymentModel();
            data.DetailsView =  db.RegisterPaymentList_WebApp(HospitalID, MachineID, fdate, ldate, IsStatus).OrderByDescending(x => x.CreatedOn).ToList();
            return PartialView("PartialDetailsView", data);           
        }
        public ActionResult searchSummaryView(int? HospitalID, int? MachineID, string Startdate, string Enddate, Boolean? IsStatus)
        {
            if (IsStatus == null)
                IsStatus = true;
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
            ReportRegisterPaymentModel data = new ReportRegisterPaymentModel();
            data.SummaryView = db.SummaryRegisterPaymentList_WebApp(HospitalID, MachineID, fdate, ldate, IsStatus).OrderByDescending(x => x.Hospital).ToList();
            return PartialView("PartialSummaryView", data);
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
