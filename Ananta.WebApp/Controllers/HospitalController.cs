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
using System.ComponentModel.DataAnnotations;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class HospitalController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: Department
        public ActionResult Index()
        {
            int clientID = CurrentUser.ClientID;
            return View(db.GetHospital(null).OrderByDescending(x => x.CreatedOn).ToList());
        }
        public string HospitalCode()
        {
            int sl = 1;
            var data = "";
            var Hospital = db.Hospitals.ToList();
            if (Hospital.Count> 0)
            {
                data = Hospital.LastOrDefault().Code;
            }
            
            if (Hospital.Count == 0)
            {
                data = "000000";
            }
            data = data.Substring(4);
            sl=sl+Convert.ToInt32(data);
            return "00000" + sl.ToString();
        }
        // GET: Department/Details/5
        public ActionResult AddEdit(int? id)
        {
            Hospital data = db.Hospitals.Find(id);
            HospitalModal modal= new HospitalModal();
            if (data == null)
            {
                modal.Active =(Boolean) true;
                modal.ID = 0;
                modal.Code= HospitalCode();
            }
            else
            {
                modal.ID= data.ID;
                modal.Active =(Boolean) data.Active;
                modal.Name = data.Name;
                modal.Email = data.Email;
                modal.Address = data.Address;
                modal.DistrictID = data.District;
                if(data.District>0)
                {
                    modal.StateID= (int)db.DistrictMasters.Where(x => x.ID == data.District).Select(x => x.StateID).FirstOrDefault();
                    modal.CountryID = (int)db.StateMasters.Where(x => x.ID == modal.StateID).Select(x => x.CountryID).FirstOrDefault();
                }
                modal.Code= data.Code;
                modal.PhoneNo = data.PhoneNo;
                modal.MobileNo = data.MobileNo;
                modal.PinCode = data.PinCode;
                modal.APGAmount = data.APGAmount;
                modal.HRVAmount = data.HRVAmount;
                modal.Website= data.Website;
                if(data.RegitrationDate != null)
                     modal.RegitrationDate=data.RegitrationDate.Value.ToString("dd/MM/yyyy").Replace("-", "/");
            }
            return View(modal);
        }
     
        [HttpPost]
        public ActionResult AddEdit(HospitalModal data)
        {
            if (ModelState.IsValid)
            {
               
                int clientID = CurrentUser.ClientID;
                if (data.ID > 0)
                {
                    string Dist = db.DistrictMasters.Find(data.DistrictID).Name;
                    string State = db.StateMasters.Find(data.StateID).Name;
                    Hospital modal = db.Hospitals.Find(data.ID);
                    modal.Active = (Boolean)data.Active;
                    modal.Name = data.Name;
                    modal.Email = data.Email;
                    modal.Address = data.Address;
                    modal.District = data.DistrictID;

                    Dist = Dist.Substring(0, 2);
                    State = State.Substring(0, 2);

                    modal.Code = State.ToUpper() + Dist.ToUpper() + modal.Code.Substring(4);
                    modal.PhoneNo = data.PhoneNo;
                    modal.MobileNo = data.MobileNo;
                    modal.PinCode = data.PinCode;
                    modal.Website = data.Website;
                    modal.APGAmount = data.APGAmount;
                    modal.HRVAmount = data.HRVAmount;
                    if (data.RegitrationDate != null)
                        modal.RegitrationDate = Anantaa.Utils.Utility.ParseDate(data.RegitrationDate);
                    db.SaveChanges();
                    Logger.LogAudit("Updated Hospital", new string[] { data.Name });
                    TempData["Update"] = 1;

                }
                else
                {
                    if (!data.CountryID.HasValue || data.CountryID == 0)
                    {
                        ModelState.AddModelError("CountryID", "Country is required.");
                    }
                    if (!data.StateID.HasValue || data.StateID == 0)
                    {
                        ModelState.AddModelError("StateID", "State is required.");
                    }
                    if (!data.DistrictID.HasValue || data.DistrictID == 0)
                    {
                        ModelState.AddModelError("DistrictID", "District is required.");
                    }

                    if (!ModelState.IsValid)
                    {
                        return View(data);
                    }
                    if (Anantaa.Utils.Utility.CheckDuplicate("Hospital", "Code", data.Code, 0))
                    {
                        ModelState.AddModelError("Code", "Hospital Code already exists.");
                        return View(data);
                    }
                    if (Anantaa.Utils.Utility.CheckDuplicate("Hospital", "Email", data.Email, 0))
                    {
                        ModelState.AddModelError("Email", "Email already exists.");
                        return View(data);
                    }
                    if (Anantaa.Utils.Utility.CheckDuplicate("Hospital", "MobileNo", data.MobileNo, 0))
                    {
                        ModelState.AddModelError("MobileNo", "Mobile already exists.");
                        return View(data);
                    }
                    string Dist = db.DistrictMasters.Find(data.DistrictID).Name;
                    string State = db.StateMasters.Find(data.StateID).Name;
                    Hospital modal = new Hospital();
                    modal.Active = (Boolean)data.Active;
                    modal.Name = data.Name;
                    modal.Email = data.Email;
                    modal.Address = data.Address;
                    modal.District = data.DistrictID;
                    Dist = Dist.Substring(0, 2);
                    State = State.Substring(0, 2);

                    modal.Code = State.ToUpper() + Dist.ToUpper() + HospitalCode();
                    //modal.Code = data.Code;
                    modal.PhoneNo = data.PhoneNo;
                    modal.MobileNo = data.MobileNo;
                    modal.PinCode = data.PinCode;
                    modal.Website = data.Website;
                    modal.APGAmount = data.APGAmount;
                    modal.HRVAmount = data.HRVAmount;
                    if (data.RegitrationDate != null)
                        modal.RegitrationDate = Anantaa.Utils.Utility.ParseDate(data.RegitrationDate);
                    db.Hospitals.Add(modal);
                    db.SaveChanges();
                    Logger.LogAudit("Added Hospital", new string[] { modal.Name });
                    TempData["Create"] = 1;
                }
                return RedirectToAction("Index");
            }
            return View(data);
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
