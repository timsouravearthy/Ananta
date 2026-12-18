using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using Ananta.Models;
using Anantaa.Utils;
using Anantaa.Utils.Classes;

namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class RoleAccessController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        public ActionResult Index(int? id)
        {
            int clientid = CurrentUser.ClientID;
            RoleAccess obj = new RoleAccess();
            var pagelist = db.GetAccessFor(clientid).ToList();
            var pglist = new List<CheckBoxModel>();
            var ra = db.RoleAcesses.Where(m => m.RoleID == id).Select(x => x.PageID).ToList();
            foreach (var getlist in pagelist)
            {
                if (ra.Count() > 0)
                {
                    pglist.Add(new CheckBoxModel { ID = getlist.ID, ToValidate = Convert.ToBoolean(getlist.ToValidate), PageID = getlist.ID, AccessName = getlist.AccessName, GroupName = getlist.GroupName, PageAccess_URL = getlist.PageAccess_URL, Checked = ra.Contains(getlist.ID), });
                }
                else
                {
                    pglist.Add(new CheckBoxModel { ID = getlist.ID, PageID = getlist.ID, ToValidate = Convert.ToBoolean(getlist.ToValidate), AccessName = getlist.AccessName, GroupName = getlist.GroupName, PageAccess_URL = getlist.PageAccess_URL, /*Checked = true,*/ });
                }
            }
            obj.PageList = pglist;
            obj.groupaccess = db.GetGroupName(clientid).ToList();
            obj.roleid = id;
            return View("/Views/Masters/Roles/RoleAccess/Index.cshtml", obj);
        }

        public JsonResult Save(string PageIDList, int? RoleID)
        {
                string[] PageID = PageIDList.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var pageid in PageID)
                {
                    if (pageid != "")
                    {
                        int CPageId = Convert.ToInt32(pageid);
                        PageMaster pageNamedb = db.PageMasters.Where(m => m.ID == CPageId).FirstOrDefault();
                        if (pageNamedb != null)
                        {
                            var data = db.RoleAcesses.Where(M => M.PageID == pageNamedb.ID && M.RoleID == RoleID).FirstOrDefault();
                            if (data == null)
                            {
                                RoleAcess roll = new RoleAcess();
                                roll.PageID = pageNamedb.ID;
                                roll.RoleID = RoleID;
                                roll.Checked = true;
                                db.RoleAcesses.Add(roll);
                                //db.SaveChanges();
                            }
                        }
                    }
                }
                var roleAccess = db.RoleAcesses.Where(m => m.RoleID == RoleID).ToList();
                foreach (var radata in roleAccess)
                {
                    if (radata != null)
                    {
                        PageMaster pageNamedb = db.PageMasters.Where(m => m.ID == radata.PageID).FirstOrDefault();

                        if (!PageIDList.Contains(Convert.ToString(pageNamedb.ID)))
                        {
                            int accessID = db.RoleAcesses.Where(M => M.PageID == pageNamedb.ID).Select(M => M.ID).FirstOrDefault();
                            db.RoleAcesses.Remove(radata);
                        }
                        var pagedbid = db.PageMasters.Where(m => m.ID == radata.PageID).Select(m => m.ID).FirstOrDefault();
                        if (!PageIDList.Contains(Convert.ToString(pagedbid)))
                        {
                            int accessID = db.RoleAcesses.Where(M => M.PageID == pageNamedb.ID).Select(M => M.ID).FirstOrDefault();
                            db.RoleAcesses.Remove(radata);
                        }
                    }
                }
                //Logger.LogAudit(Messages.Assignpageaccess);
                db.SaveChanges();

                return Json(new { msg = "Updated successfully!" }, JsonRequestBehavior.AllowGet);
        }
    }
}
