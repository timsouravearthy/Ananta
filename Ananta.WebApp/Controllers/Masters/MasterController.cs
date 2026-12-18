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

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class MasterController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: Department
        public ActionResult Country()
        {
            int clientID = CurrentUser.ClientID;
            return View("/Views/Masters/Master/Country.cshtml", db.GetCountry().OrderByDescending(x => x.CreatedOn).ToList());
        }

        // GET: Department/Details/5
        public ActionResult CountryAddEdit(int? id)
        {            
            CountryMaster Country = db.CountryMasters.Find(id);         
            if(Country == null)
            {
                Country = new CountryMaster();
                Country.IsActive =(Boolean) true;
                Country.ID = 0;
            }
            return View("/Views/Masters/Master/CountryAddEdit.cshtml", Country);
        }
     
        [HttpPost]
        public ActionResult CountryAddEdit(CountryMaster res)
        {           
                int clientID = CurrentUser.ClientID;
            if (res.ID > 0)
            {
                CountryMaster data = db.CountryMasters.Find(res.ID);
                data.Name = res.Name;
                data.IsActive = res.IsActive;
                db.SaveChanges();
                Logger.LogAudit("Updated Country", new string[] { res.Name });
                TempData["Update"] = 1;

            }
            else
            {


                CountryMaster data =new CountryMaster();
                data.Name = res.Name;
                data.IsActive = res.IsActive;
                data.CreatedBy = clientID;
                data.CreatedOn = DateTime.Now;
                db.CountryMasters.Add(data);
                db.SaveChanges();
                Logger.LogAudit("Added Country", new string[] { res.Name });
                TempData["Create"] = 1;
            }
                return RedirectToAction("Country");           
        }

        public ActionResult State()
        {
            int clientID = CurrentUser.ClientID;
            return View("/Views/Masters/Master/State.cshtml", db.GetState(null).OrderByDescending(x => x.CreatedOn).ToList());
        }

        public ActionResult StateAddEdit(int? id)
        {
            StateMaster State = db.StateMasters.Find(id);
            if (State == null)
            {
                State = new StateMaster();
                State.IsActive = (Boolean)true;
                State.ID = 0;
            }
            return View("/Views/Masters/Master/StateAddEdit.cshtml", State);
        }

        [HttpPost]
        public ActionResult StateAddEdit(StateMaster res)
        {
            int clientID = CurrentUser.ClientID;
            if (res.ID > 0)
            {
                StateMaster data = db.StateMasters.Find(res.ID);
                data.Name = res.Name;
                data.CountryID = res.CountryID;
                data.IsActive = res.IsActive;
                db.SaveChanges();
                Logger.LogAudit("Updated State", new string[] { res.Name });
                TempData["Update"] = 1;

            }
            else
            {


                StateMaster data = new StateMaster();
                data.Name = res.Name;
                data.CountryID = res.CountryID;
                data.IsActive = res.IsActive;
                data.CreatedBy = clientID;
                data.CreatedOn = DateTime.Now;
                db.StateMasters.Add(data);
                db.SaveChanges();
                Logger.LogAudit("Added State", new string[] { res.Name });
                TempData["Create"] = 1;
            }
            return RedirectToAction("State");
        }
        public ActionResult District()
        {
            int clientID = CurrentUser.ClientID;
            return View("/Views/Masters/Master/District.cshtml", db.GetDistrict(null).OrderByDescending(x => x.CreatedOn).ToList());
        }

        public ActionResult DistrictAddEdit(int? id)
        {
            var State = db.DistrictMasters.Find(id);
            DistrictModel data=new DistrictModel();
            if (State == null)
            {
                data.IsActive = (Boolean)true;
                data.ID = 0;
            }
            else
            {
                data.Name=(String)State.Name;
                data.StateID=(int)State.StateID;
                data.Code=State.Code;
                data.IsActive = State.IsActive;
                data.CountryID=(int)State.StateMaster.CountryID;
                data.ID = State.ID;
            }
            return View("/Views/Masters/Master/DistrictAddEdit.cshtml", data);
        }

        [HttpPost]
        public ActionResult DistrictAddEdit(DistrictModel res)
        {
            if(ModelState.IsValid)
            {
                int clientID = CurrentUser.ClientID;
                if (res.ID > 0)
                {
                    DistrictMaster data = db.DistrictMasters.Find(res.ID);
                    data.Name = res.Name;
                    data.Code = res.Code;
                    data.StateID = res.StateID;
                    data.IsActive = res.IsActive;
                    db.SaveChanges();
                    Logger.LogAudit("Updated District", new string[] { res.Name });
                    TempData["Update"] = 1;

                }
                else
                {


                    DistrictMaster data = new DistrictMaster();
                    data.Name = res.Name;
                    data.Code = res.Code;
                    data.StateID = res.StateID;
                    data.IsActive = res.IsActive;
                    data.CreatedBy = clientID;
                    data.CreatedOn = DateTime.Now;
                    db.DistrictMasters.Add(data);
                    db.SaveChanges();
                    Logger.LogAudit("Added District", new string[] { res.Name });
                    TempData["Create"] = 1;
                }
                return RedirectToAction("District");
            }
            return RedirectToAction("DistrictAddEdit");
        }
        [HttpPost]
        public ActionResult GetState(int? ID)
        {
            List<GetState_Result> list = Anantaa.Utils.DropDownList.GetStatebyCountryID(ID);
           return Json(list, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetDistrict(int? ID)
        {
            List<GetDistrict_Result> list = Anantaa.Utils.DropDownList.GetDistrictbyStateID(ID);
            return Json(list, JsonRequestBehavior.AllowGet);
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
