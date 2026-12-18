using System.Web.Mvc;

namespace Ananta.WebApp.Controllers
{
    public class RebinBaseController : Controller
    {
        public void reconnect()
        {
            Session["noth"] = true;
        }
        protected override void OnException(ExceptionContext filterContext)
        {
            filterContext.ExceptionHandled = true;
            Anantaa.Utils.ExceptionUtility.HandleException(filterContext.Exception, this.GetType().ToString());

            //if (filterContext.ExceptionHandled)
            //    return;

            filterContext.HttpContext.Response.StatusCode = (int)System.Net.HttpStatusCode.InternalServerError;
            filterContext.Result = RedirectToAction("Error", "Home", new { ID = filterContext.HttpContext.Response.StatusCode });

            filterContext.ExceptionHandled = true;
        }
    }
}