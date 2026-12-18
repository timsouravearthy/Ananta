using System;
using System.Web;

namespace XMen.ckeditor
{
    /// <summary>
    /// Summary description for UploadImage
    /// </summary>
    public class UploadImage : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            try
            {

                HttpPostedFile uploads = context.Request.Files["upload"];

                string CKEditorFuncNum = context.Request["CKEditorFuncNum"];

                string file = System.IO.Path.GetFileName(uploads.FileName);

                uploads.SaveAs(HttpContext.Current.Server.MapPath("~/Images/Files/") + file);

                string url = "http://" + HttpContext.Current.Request.Url.Authority + "/Images/Files/" + file;
                //string url = "http://" + HttpContext.Current.Request.Url.Authority + "/ImagWriter.ashx?fn=/Images/Homepage/" + file;

                context.Response.Write("<script>window.parent.CKEDITOR.tools.callFunction(" + CKEditorFuncNum + ", \"" + url + "\");</script>");

                context.Response.End();

            }
            catch (Exception ex)
            {
                context.Response.Write(ex.Message);
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}