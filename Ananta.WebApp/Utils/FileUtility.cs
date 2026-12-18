using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Helpers;

namespace Ananta.Utils
{
    public class FileUtility
    {
        #region File Upload

        public class ResizeImage
        {
            private HttpPostedFileBase _file;
            private WebImage _LargeThumbnail;
            private WebImage _MediumThumbnail;
            private WebImage _SmallThumbnail;
            Stream fileStream = new MemoryStream();

           
            public ResizeImage(HttpPostedFileBase file)
            {
                _file = file;
                file.InputStream.CopyTo(fileStream);               
                _LargeThumbnail = new WebImage(fileStream);
                _LargeThumbnail.Resize(1024, 1024);
                _LargeThumbnail.FileName = _file.FileName;

                WebImage photo = WebImage.GetImageFromRequest(_file.FileName);
                if (photo != null)
                {
                    _MediumThumbnail = photo.Clone().Resize(width: 300, height: 300, preserveAspectRatio: true, preventEnlarge: true);
                    _SmallThumbnail = photo.Clone().Resize(width: 150, height: 150, preserveAspectRatio: true, preventEnlarge: true);
                }
            }
            
            public WebImage LargeThumbnail()
            {
                return _LargeThumbnail;
            }
            public WebImage MediumThumbnail()
            {
                return _MediumThumbnail;
            }
            public WebImage SmallThumbnail()
            {
                return _SmallThumbnail;
            }
        }
        public static bool IsZipFile(HttpPostedFileBase postedFile)
        {
            string fileName = postedFile.FileName.ToLower();
            if (postedFile.ContentLength > 0)
            {
                if (fileName.Contains(".zip"))
                    return true;
            }
            return false;
        }

        public static bool IsImageFile(HttpPostedFileBase postedFile)
        {
            if (postedFile != null)
            {
                string fileName = postedFile.FileName.ToLower();
                if (postedFile.ContentLength > 0)
                {

                    if (fileName.Contains(".jpg") || fileName.Contains(".jpeg") || fileName.Contains(".png") || fileName.Contains(".gif") || fileName.Contains(".bmp"))
                        return true;
                }
            }
            return false;
        }
       
        public static bool IsImageFileForFont(HttpPostedFileBase postedFile)
        {
            if (postedFile != null)
            {
                string fileName = postedFile.FileName.ToLower();
                if (postedFile.ContentLength > 0)
                {

                    if (fileName.Contains(".jpg"))
                        return true;
                }
            }
            return false;
        }

        public static bool IsImageFiles(HttpPostedFileBase[] postedFile)
        {
            if (postedFile[0] != null)
            {
                foreach (var imagefiles in postedFile)
                {

                    if (imagefiles.ContentLength > 0)
                    {
                        string fileName = imagefiles.FileName.ToLower();
                        if (fileName.Contains(".jpg") || fileName.Contains(".jpeg") || fileName.Contains(".png") || fileName.Contains(".gif") || fileName.Contains(".bmp"))
                            return true;
                    }
                }
            }


            return false;
        }

        public static bool IsVideoFile(HttpPostedFileBase postedFile)
        {
            string fileName = postedFile.FileName.ToLower();

            ////long MaxContentLength = long.MaxValue;
            ////if (postedFile.ContentLength > MaxContentLength)
            ////{
            ////    return false;
            ////}
            if (postedFile.ContentLength > 0)
            {
                if (fileName.Contains(".mp4") || fileName.Contains(".avi") || fileName.Contains(".wmv") || fileName.Contains(".aac") || fileName.Contains(".3gp"))
                    return true;
            }
            return false;
        }

        public static bool IsAudioFile(HttpPostedFileBase postedFile)
        {
            string fileName = postedFile.FileName.ToLower();
            if (postedFile.ContentLength > 0)
            {
                if (fileName.Contains(".mp3") || fileName.Contains(".wav"))
                    return true;
            }
            return false;
        }

        public static bool IsPdfFile(HttpPostedFileBase postedFile)
        {
            string fileName = postedFile.FileName.ToLower();
            if (postedFile.ContentLength > 0)
            {
                if (fileName.Contains(".pdf"))
                    return true;
            }
            return false;
        }

        public static string UploadZipFile(HttpPostedFileBase file, string filePath = "/UserDocuments/")
        {
            if (file.FileName.Length > 0)
            {
                if (IsZipFile(file))
                {
                    return SaveUploadedFile(file, filePath);
                }
            }
            return String.Empty;
        }

        public static string UploadImageFile(HttpPostedFileBase file, string filePath = "/UserDocuments/")
        {
            if (file != null)
            {
                if (file.FileName.Length > 0)
                {
                    if (IsImageFile(file))
                    {
                        return SaveUploadedFile(file, filePath);
                    }
                }
            }
            return String.Empty;
        }

        public static string UploadImageFiles(HttpPostedFileBase[] file, string filePath = "/UserDocuments/")
        {
            foreach (var imagefiles in file)
            {
                if (imagefiles.FileName.Length > 0)
                {
                    if (IsImageFiles(file))
                    {
                        return SaveUploadedFile(imagefiles, filePath);
                    }
                }
            }
            return String.Empty;
        }

        public static string UploadImageFileForFont(HttpPostedFileBase file, int fontID, string filePath = "/UserDocuments/")
        {
            if (file != null)
            {
                if (file.FileName.Length > 0)
                {
                    if (IsImageFileForFont(file))
                    {
                        return SaveUploadedFileForFont(file, fontID, filePath);
                    }
                }
            }
            return String.Empty;
        }

        public static string UploadVideoFile(HttpPostedFileBase file, string filePath = "/UserDocuments/")
        {


            if (file.FileName.Length > 0)
            {
                if (IsVideoFile(file))
                {
                    return SaveUploadedFile(file, filePath);
                }
            }
            return String.Empty;
        }

        public static string UploadWhatsAppVideoFile(HttpPostedFileBase file, string filePath = "/UserDocuments/")
        {


            if (file.FileName.Length > 0)
            {
                if (IsVideoFile(file))
                {
                    return SaveUploadedFile(file, filePath);
                }
            }
            return String.Empty;
        }

        public static string UploadAudioFile(HttpPostedFileBase file, string filePath = "/UserDocuments/")
        {
            if (file.FileName.Length > 0)
            {
                if (IsAudioFile(file))
                {
                    return SaveUploadedFile(file, filePath);
                }
            }
            return String.Empty;
        }

        public static string UploadPdfFile(HttpPostedFileBase file, string filePath = "/UserDocuments/")
        {
            if (file.FileName.Length > 0)
            {
                if (IsPdfFile(file))
                {
                    return SaveUploadedFile(file, filePath);
                }
            }
            return String.Empty;
        }

        public static string SaveUploadedFile(HttpPostedFileBase file, string filePath = "/UserDocuments/")
        {
            if (file != null)
            {
                string fileName = file.FileName.ToLower();
                string extension = Path.GetExtension(fileName);
                string renamedFile = String.Format("{0}_{1}{2}", Guid.NewGuid(), Path.GetFileNameWithoutExtension(fileName), extension);
                file.SaveAs(HttpContext.Current.Server.MapPath("~" + filePath) + renamedFile);
                return filePath + renamedFile;
            }
            return "No Image";
        }
        public static string SaveResizeImage(WebImage file,string addName, string filePath = "/UserDocuments/")
        {
            if (file != null)
            {
                string fileName = file.FileName.ToLower();
                string extension = Path.GetExtension(fileName);
                string renamedFile = String.Format("{0}_{1}{2}", Guid.NewGuid(),addName, extension);
                file.Save(HttpContext.Current.Server.MapPath("~" + filePath) + renamedFile);
                file.FileName = fileName;
                return filePath + renamedFile;
            }
            return "No Image";
        }

        public static string SaveUploadedFileForFont(HttpPostedFileBase file, int fontID, string filePath = "/UserDocuments/")
        {
            if (file != null)
            {
                string fileName = Convert.ToString(fontID);
                //string extension = Path.GetExtension(fileName);
                fileName = fileName + ".jpg";
                //string renamedFile = String.Format("{0}_{1}{2}", Guid.NewGuid(), Path.GetFileNameWithoutExtension(fileName), extension);
                file.SaveAs(HttpContext.Current.Server.MapPath("~" + filePath) + fileName);
                return filePath + fileName;
            }
            return "No Image";
        }

        public static string SaveUploadedFiles(HttpPostedFileBase[] file, string filePath = "/UserDocuments/")
        {
            foreach (var imagefiles in file)
            {
                string fileName = imagefiles.FileName.ToLower();
                string extension = Path.GetExtension(fileName);
                string renamedFile = String.Format("{0}_{1}{2}", Guid.NewGuid(), Path.GetFileNameWithoutExtension(fileName), extension);


                imagefiles.SaveAs(HttpContext.Current.Server.MapPath("~" + filePath) + renamedFile);
                return filePath + renamedFile;
            }
            return "Imagea";
        }

        #endregion
    }
}