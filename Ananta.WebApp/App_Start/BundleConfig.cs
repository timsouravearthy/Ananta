using System.Web.Optimization;

namespace Ananta.WebApp
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            //bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
            //            "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            //bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
            //            "~/Scripts/modernizr-*"));

            //bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
            //          "~/Scripts/bootstrap.js"));

            //bundles.Add(new StyleBundle("~/Content/css").Include(
            //          "~/Content/style.css",
            //          "~/Content/page_style.css",
            //          "~/Content/responsive.css"));

            bundles.Add(new ScriptBundle("~/bundles/scriptTop").Include(
                     //"~/Scripts/Autocomplete/jquery-1.10.2.js",
                     "~/Scripts/Autocomplete/jquery-ui-1.10.4.custom.min.js",
                     "~/Theme/Content/admin/assets/libs/toastr/build/toastr.min.js",
                     "~/Scripts/dialog-custom.js"
                     ));
            bundles.Add(new ScriptBundle("~/bundles/scriptBottom").Include(
                     "~/Scripts/Custom/Add_Task_from_anywhere.js",
                     "~/Theme/js/vendor.bundle.js",
                     "~/Theme/js/app.bundle.js",
                     "~/Scripts/jquery.datetimepicker.full.min.js",
                     "~/Theme/Content/admin/assets/libs/popper.js/dist/umd/popper.min.js",
                     "~/Theme/Content/admin/assets/libs/bootstrap/dist/js/bootstrap.min.js",
                     "~/Theme/Content/admin/assets/libs/perfect-scrollbar/dist/perfect-scrollbar.jquery.min.js",
                     "~/Theme/Content/admin/dist/js/waves.js",
                     "~/Theme/Content/admin/dist/js/sidebarmenu.js",
                     "~/Theme/Content/admin/dist/js/Date.js",
                     "~/Theme/Content/admin/dist/js/custom.min.js",
                     "~/Theme/js/site.js",
                     "~/Theme/plugins/Select2/select2.min.js"
                     ));
            bundles.Add(new StyleBundle("~/Theme/Content/cssTop").Include(
                      "~/Theme/css/vendor.bundle.css",
                      "~/Theme/css/app.bundle.css",
                      "~/Theme/Content/admin/dist/css/jquery-ui.css",
                      "~/Scripts/Autocomplete/jquery-ui-1.10.4.custom.min.css",
                      "~/Theme/Content/admin/assets/libs/toastr/build/toastr.min.css",
                      "~/Theme/css/theme-a.css",
                      "~/Scripts/jquery.datetimepicker.min.css",
                      "~/Scripts/Custom/addtaskstyle.css"
                      ));

            bundles.Add(new ScriptBundle("~/bundles/scriptBottom2").Include(
                     "~/Scripts/Custom/Add_Task_from_anywhere.js",
                     "~/Scripts/jquery.datetimepicker.full.min.js",
                     "~/Theme/Content/admin/assets/libs/popper.js/dist/umd/popper.min.js",
                     //"~/Theme/Content/admin/assets/libs/bootstrap/dist/js/bootstrap.min.js",
                     //"~/Theme/Content/admin/assets/libs/perfect-scrollbar/dist/perfect-scrollbar.jquery.min.js",
                    // "~/Theme/Content/admin/dist/js/waves.js",
                     //"~/Theme/Content/admin/dist/js/sidebarmenu.js",
                     "~/Theme/Content/admin/dist/js/Date.js",
                     //"~/Theme/Content/admin/dist/js/custom.min.js",
                     "~/Scripts/Custom/custom.js",
                     "~/Theme/plugins/Select2/select2.min.js"
                     ));
            bundles.Add(new StyleBundle("~/Theme/Content/cssTop2").Include(
                      //"~/Content/admin/dist/css/jquery-ui.css",
                      //"~/Scripts/Autocomplete/jquery-ui-1.10.4.custom.min.css",
                      "~/Theme/Content/admin/assets/libs/toastr/build/toastr.min.css",
                      "~/Theme/css/theme-a.css",
                      "~/Scripts/jquery.datetimepicker.min.css",
                      "~/Scripts/Custom/addtaskstyle.css"
                      ));
            bundles.Add(new ScriptBundle("~/bundles/scriptTop2").Include(
                     "~/Theme/Content/admin/assets/libs/toastr/build/toastr.min.js",
                     "~/Scripts/dialog-custom.js", "~/Scripts/RBI.js"
                     ));

        }
    }
}
