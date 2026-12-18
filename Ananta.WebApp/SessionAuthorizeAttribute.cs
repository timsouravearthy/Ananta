using Anantaa.Utils.Classes;
using System.Web;
using System.Web.Mvc;
using Anantaa.Utils;

namespace Ananta
{
    public class SessionAuthorizeAttribute: AuthorizeAttribute
    {
         protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            string url = Utility.CurrentURL;
            var user = CurrentUser.Profile;
            if (user == null)
            {
                return false;
            }
            int roleID = (int)(user.RoleID ?? 0);
            return PageAccess.CheckAndAddPageURL(roleID, url);
         }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            string referredURL = HttpContext.Current.Request.Url.AbsoluteUri;
            HttpContext.Current.Session["refURL"] = referredURL;//Current URL
            filterContext.Result = new RedirectResult("/Account/Index");
        }
    }

    public class StringTrimmingBinder : DefaultModelBinder
    {
        public override object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            return base.BindModel(controllerContext, bindingContext);
        }
    }
}

  