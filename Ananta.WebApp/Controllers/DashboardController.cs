using Ananta.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using Anantaa.Utils;
using Anantaa.Utils.Classes;
using RBSCore.Extensions;
using System.Web.Http;
using System.Collections.Generic;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class DashboardController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        // GET: Dashboard
        public ActionResult Index()
        {
            ViewBag.ddlvalue = 30;
            int clientID = CurrentUser.ClientID;
            DashboardModal dm = new DashboardModal();
            dm.ProjectCount = null;// db.ProjectTypeCount(clientID).ToList();
            return View(dm);
        }
        [HttpPost]
        public JsonResult GetRegionMachineReport()
        {
            int year=System.DateTime.Now.Year;
            List<RegionModel> Regionlist = new List<RegionModel>();
            for (int i = 0; i <= 6; i++)
            {
                int currentYear = year - i;
                var region= db.GetRegionMachineList(currentYear).ToList();
                if(region.Count==0)
                {
                    region.Add(new GetRegionMachineList_Result());
                }
                RegionModel regionModel = new RegionModel
                {
                    Year = currentYear,
                    North = region.Where(n => n.Region == "North").Select(n => n.Region).FirstOrDefault() ?? "North",
                    NorthCount = region.Where(n => n.Region == "North").Select(n => n.CountMachine).FirstOrDefault() ?? 0,

                    East = region.Where(n => n.Region == "East").Select(n => n.Region).FirstOrDefault() ?? "East",
                    EastCount = region.Where(n => n.Region == "East").Select(n => n.CountMachine).FirstOrDefault() ?? 0,

                    West = region.Where(n => n.Region == "West").Select(n => n.Region).FirstOrDefault() ?? "West",
                    WestCount = region.Where(n => n.Region == "West").Select(n => n.CountMachine).FirstOrDefault() ?? 0,

                    South = region.Where(n => n.Region == "South").Select(n => n.Region).FirstOrDefault() ?? "South",
                    SouthCount = region.Where(n => n.Region == "South").Select(n => n.CountMachine).FirstOrDefault() ?? 0,

                    Central = region.Where(n => n.Region == "Central").Select(n => n.Region).FirstOrDefault() ?? "Central",
                    CentralCount = region.Where(n => n.Region == "Central").Select(n => n.CountMachine).FirstOrDefault() ?? 0,

                    NorthEast = region.Where(n => n.Region == "NorthEast").Select(n => n.Region).FirstOrDefault() ?? "North East",
                    NorthEastCount = region.Where(n => n.Region == "NorthEast").Select(n => n.CountMachine).FirstOrDefault() ?? 0,

                    NorthWest = region.Where(n => n.Region == "NorthWest").Select(n => n.Region).FirstOrDefault() ?? "North West",
                    NorthWestCount = region.Where(n => n.Region == "NorthWest").Select(n => n.CountMachine).FirstOrDefault() ?? 0,
                };
                Regionlist.Add(regionModel);
            }
            

            return Json(Regionlist, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult GeTopHospitalList()
        {
            var getAllTasks = db.GeTopHospitalList().ToList();

            return Json(getAllTasks, JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult GetTopMachineUsed()
        {
            var getAllTasks = db.GetTopMachineUsed().ToList();

            return Json(getAllTasks, JsonRequestBehavior.AllowGet);

        }
        /*public JsonResult Followups(bool? showall)
        {
            int clientID = CurrentUser.ClientID, roleID = CurrentUser.RoleID, userID = CurrentUser.ID;
            //Call DB to Get FollowUp Dashboard
            var followUpDetails = db.GetFollowUpDashboard(clientID, roleID, userID, showall, DateTime.Now.ToIndianDateTime().Date.AddDays(-15), DateTime.Now.ToIndianDateTime().Date.AddDays(15)).ToList();

            var organization = followUpDetails.Select(m => m.CompanyName).ToList();
            var organizationID = followUpDetails.Select(m => m.CompanyID).ToList();
            var peopleID = followUpDetails.Select(m => m.PeopleID).ToList();
            var people = followUpDetails.Select(m => m.PeopleName).ToList();
            var project = followUpDetails.Select(m => m.ProjectName).ToList();
            var nextfollowupdate = followUpDetails.Select(m => m.FollowUpDate).ToList();
            var projecttype = followUpDetails.Select(m => m.ProjectType).ToList();
            var projectID = followUpDetails.Select(m => m.ProjectID).ToList();
            string[] followupDate = new string[followUpDetails.Count];
            int i = 0;
            foreach (var p in nextfollowupdate)
            {
                if (p != null)
                {
                    followupDate[i] = String.Format("{0:dd/MM/yyyy}", p);
                    i++;
                }
            }
            var data = new { organizationID = organizationID, organization = organization, peopleID = peopleID, people = people, project = project, followupDate = followupDate, projecttype = projecttype, projectID = projectID };
            return Json(data, JsonRequestBehavior.AllowGet);
        }*/

        /* public JsonResult Tasks(bool? showalltask)
         {
             int clientID = CurrentUser.ClientID, roleID = CurrentUser.RoleID, userid = CurrentUser.ID;
             //Call DB to Get Task Details
             var getAllTasks = db.GetTaskDetails(clientID, roleID, userid, showalltask).ToList();

             var id = getAllTasks.Select(m => m.ID).ToList();
             var title = getAllTasks.Select(m => m.Title).ToList();
             var colorcode = getAllTasks.Select(m => m.ColorCode).ToList();
             var priority = getAllTasks.Select(m => m.Priority).ToList();
             var date = getAllTasks.Select(m => m.TaskDateTime).ToList();
             string[] griddate = new string[date.Count];
             int i = 0;
             foreach (var p in date)
             {
                 if (p != null)
                 {
                     griddate[i] = String.Format("{0:dd/MM/yyyy}", p);
                     i++;
                 }
             }
             var createdby = getAllTasks.Select(m => m.Createdby).ToList();
             var username = getAllTasks.Select(m => m.UserName).ToList();
             var isclosed = getAllTasks.Select(m => m.Isclosed).ToList();
             var project = getAllTasks.Select(m => m.ProjectName).ToList();

             var data = new { ID = id, Title = title, Griddate = griddate, Createdby = createdby, Username = username, project = project, isclosed = isclosed, Priority = priority, Colorcode = colorcode };

             return Json(data, JsonRequestBehavior.AllowGet);

         }*/

        /*public JsonResult Activity(bool? showall)
        {
            int clientID = CurrentUser.ClientID, roleID = CurrentUser.RoleID, userID = CurrentUser.ID;
            //Call DB to Get Audit Trail Details
            var getAudittrailtop50 = db.GetAuditTrailTop50(clientID, roleID, userID, showall).ToList();

            var Description = getAudittrailtop50.Select(m => m.Description).ToList();
            var Name = getAudittrailtop50.Select(m => m.FirstName).ToList();
            var Date = getAudittrailtop50.Select(m => m.RecordedDate).ToList();
            string[] RecordedDate = new string[Date.Count];
            int i = 0;
            foreach (var p in Date)
            {
                if (p != null)
                {
                    RecordedDate[i] = String.Format("{0:dd/MM/yyyy hh:mm tt}", p);
                    i++;
                }
            }
            var data = new { Description = Description, RecordedDate = RecordedDate, Name = Name };
            return Json(data, JsonRequestBehavior.AllowGet);

        }*/

        public class RegionModel{
            public int Year { get; set; }
            public string North { get; set;}
            public int? NorthCount { get; set;}
            public string East { get; set; }
            public int? EastCount { get; set; }
            public string West { get; set; }
            public int? WestCount { get; set; }
            public string South { get; set; }
            public int? SouthCount { get; set; }

            public string Central { get; set; }
            public int? CentralCount { get; set; }
            public string NorthEast { get; set; }
            public int? NorthEastCount { get; set; }
            public string NorthWest { get; set; }
            public int? NorthWestCount { get; set; }
        }
    }

}