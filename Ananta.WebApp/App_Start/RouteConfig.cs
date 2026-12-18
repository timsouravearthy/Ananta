using System.Web.Mvc;
using System.Web.Routing;

namespace Ananta.WebApp
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{blog}/{*pathInfo}", new { blog = @"blog*.*" });
            routes.IgnoreRoute("{Blog}/{*pathInfo}", new { Blog = @"Blog*.*" });
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapMvcAttributeRoutes();
            AreaRegistration.RegisterAllAreas();
            routes.MapRoute(
            name: "SystemUsers/Edit",
            url: "SystemUsers/Edit/{id}",
            defaults: new { controller = "SystemUsers", action = "Edit" }
            );
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Dashboard", action = "Index", id = UrlParameter.Optional }
            );
            routes.MapRoute(
            name: "profile",
            url: "profile",
            defaults: new { controller = "SystemUsers", action = "Edit" }
            );

            routes.MapRoute(
                name: "login",
                url: "login",
                defaults: new { controller = "Account", action = "Index", id = UrlParameter.Optional }
            );

            
        }
    }
}


