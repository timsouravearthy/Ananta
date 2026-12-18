using Ananta.Models;
using System.Text;
using System.Web.Mvc;
using System.Threading;
using Anantaa.Utils;
using System.Net.Http;
using Newtonsoft.Json;
using Anantaa.Utils.Classes;
using System;

namespace Ananta.WebApp.Controllers
{

    [RoutePrefix("Home")]
    public class HomeController : RebinBaseController
    {
        private readonly AnantaEntities db = new AnantaEntities();
        public async System.Threading.Tasks.Task<JsonResult> GetIFSCData(string ifsc)
        {
            if (String.IsNullOrEmpty(ifsc))
                return null;
            using (var client = new HttpClient())
            {
                var API_URL = "https://ifsc.razorpay.com/" + ifsc;
                var APIResponse = await client.GetStringAsync(API_URL);
                IfscModel ifscFromAPI = JsonConvert.DeserializeObject<IfscModel>(APIResponse);
                return Json(ifscFromAPI, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult NotFound()
        {

            return View();
        }
        public ActionResult MultiAdd()
        {

            return View();
        }
        public ActionResult NotFound302()
        {
            Response.Redirect("/");
            return View();
        }
        public ActionResult Error(int? ID)
        {
            if (ID == 404)
                return View("Error404");
            else
            {
                if(Request.UrlReferrer!=null)
                {
                    Session["prev_url"] = Request.UrlReferrer.AbsoluteUri;
                }
                return View("Error500");
            }
        }

        public ActionResult report_error()
        {
            string url = ""; string userName = "";
            if (CurrentUser.Profile != null && CurrentUser.Profile.Email.Length > 0)
                userName = Convert.ToString(CurrentUser.Profile.Email);

            if (Session["prev_url"] != null)
                url = Session["prev_url"].ToString();

            StringBuilder mailbody = new StringBuilder();
            mailbody.Append("<!DOCTYPE html><html lang='en' xmlns='http://www.w3.org/1999/xhtml'><head><title></title><style>td {padding: 10px;}</style></head><body><table border='0' width='600' style='font-family:Arial; border:5px solid #04a3b6;padding:0px;'><tr><td align='center' style='background:#fff;border-bottom: 1px solid #04a3b6;'><img src='https://democrm.rebininfotech.com/theme/images/logo.png' alt='Help Sales logo' height='60' /></td></tr><tr><td align='left'><h3>Hello Admin,</h3>User Name : " + userName + " <br> Get Error at " + url + ".</td></tr></table></body></html>");
            new Thread(() => EmailUtility.SendEmail("mail.rebininfotech.com", 587, "test@rebininfotech.com", "qdYV7h0zH%q#", "nitesh@rebininfotech.com", "HelpSales Client Error Email", mailbody.ToString(), null, null)).Start();
            return RedirectToAction("Index", "Account");
        }

    }
    public class IfscModel
    {
        public string BANK { get; set; }
        public string BRANCH { get; set; }
        public string ADDRESS { get; set; }
        public string CITY { get; set; }
    }
}