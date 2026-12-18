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
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class MachineController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: Department
        public ActionResult Index()
        {
            int clientID = CurrentUser.ClientID;
            var data = db.GetMachine(null).OrderByDescending(x => x.CreatedOn).ToList();
            return View(data);
        }

        // GET: Department/Details/5
        public ActionResult AddEdit(int? id)
        {
            MachineModel data= new MachineModel();
            var Mdata = db.Machines.Find(id);
            if (Mdata == null)
            {
                data.Active =(Boolean) true;
                data.ID = 0;
                data.MachineNo = MachineCode();
            }
            else
            {
                data.ID = Mdata.ID;
                data.MachineNo = Mdata.MachineNo;
                data.Name = Mdata.Name;
                data.Make = Mdata.Make.Value.ToString("dd/MM/yyyy");
                data.Model = Mdata.Model;
                data.Description = Mdata.Description;
                data.HospitalID = Mdata.HospitalID;
                data.Address = Mdata.Address;
                data.Active = Mdata.Active;
               
            }
            return View(data);
        }
        public string MachineCode()
        {
            int sl = 1;
            var Machine = db.Machines.ToList();
            var data = "";
            if (Machine.Count > 0)
            {
                data = Machine.LastOrDefault().MachineNo;
            }
            if (Machine.Count == 0)
            {
                data = "0000";
            }
            data = data.Substring(1);
            sl = sl + Convert.ToInt32(data);
            return "0000"+sl.ToString();
        }
        [HttpPost]
        public ActionResult AddEdit(MachineModel data)
        {           
            int clientID = CurrentUser.ClientID;
            if (data.ID > 0)
            {
                Machine modal = db.Machines.Find(data.ID);
                modal.Active = (Boolean)data.Active;
                modal.Name = data.Name;
                string res = data.Name.Substring(0, 1);
                modal.MachineNo = res + modal.MachineNo.Substring(1); 
                modal.Make = Anantaa.Utils.Utility.ParseDate(data.Make);
                modal.Description = data.Description;
                modal.Model = data.Model;
                modal.HospitalID = data.HospitalID;
                modal.Address = data.Address;                
                db.SaveChanges();
                Logger.LogAudit("Updated Machine", new string[] { data.Name });
                TempData["Update"] = 1;

            }
            else
            {
                if (Anantaa.Utils.Utility.CheckDuplicate("Machine", "MachineNo", data.MachineNo, 0))
                {
                    ModelState.AddModelError("MachineNo", "Machine Code already exists.");
                    return View(data);
                }
                Machine modal = new Machine();
                modal.Active = (Boolean)data.Active;
                modal.Name = data.Name;
                string res = data.Name.Substring(0, 1);
                modal.MachineNo = res+ MachineCode(); 
                modal.Make = Anantaa.Utils.Utility.ParseDate(data.Make);
                modal.Description = data.Description;
                modal.Model = data.Model;
                modal.HospitalID = data.HospitalID;
                modal.Address = data.Address;
                modal.CreatedBy= clientID;
                modal.CreatedOn = System.DateTime.Now;
                db.Machines.Add(modal);
                db.SaveChanges();
                Logger.LogAudit("Added Machine", new string[] { modal.Name });
                TempData["Create"] = 1;
            }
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
