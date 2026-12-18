using System;
using System.IO;
using System.Web.Mvc;
using Ananta.Models;
using Anantaa.Utils;
using Anantaa.Utils.Classes;


namespace Ananta.WebApp.Controllers
{
    [SessionAuthorize]
    public class DocumentUploadController : RebinBaseController
    {
        private AnantaEntities db = new AnantaEntities();

        public JsonResult DeleteDocument()
        {
            try
            {
                /*int DocumentId = Convert.ToInt32(Request.Form["DocumentID"]);
                string Tablename = Request.Form["Tablename"].ToString();

                if (DocumentId != 0)
                {
                    var data = db.Documents.Find(DocumentId);
                    var res = db.DeleteDocument(DocumentId, Tablename);
                    string filename = data.OriginalFileName;
                    if (res != null)
                    {
                        if (data.LargeThumbnail != "")
                        {
                            FileInfo OriginalFile = new FileInfo(Server.MapPath("~" + data.Name));
                            FileInfo LargeThum = new FileInfo(Server.MapPath("~" + data.LargeThumbnail));
                            FileInfo MediumThum = new FileInfo(Server.MapPath("~" + data.MediumThumbnail));
                            FileInfo SmallThum = new FileInfo(Server.MapPath("~" + data.SmallThumbnail));
                            if (OriginalFile.Exists) { OriginalFile.Delete(); }
                            if (LargeThum.Exists) { LargeThum.Delete(); }
                            if (MediumThum.Exists) { MediumThum.Delete(); }
                            if (SmallThum.Exists) { SmallThum.Delete(); }
                        }
                        else
                        {
                            FileInfo OriginalFile = new FileInfo(Server.MapPath("~" + data.Name));
                            if (OriginalFile.Exists) { OriginalFile.Delete(); }
                        }
                        Logger.LogAudit(AuditLogMessage.DeleteDocument, new string[] { filename });
                        return Json("1");
                    }

                    else
                    {
                        return Json("0");
                    }

                }
                else
                {
                    return Json("0");
                }*/
                return Json("0");
            }
            catch (Exception)
            {
                return Json("0");
            }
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
