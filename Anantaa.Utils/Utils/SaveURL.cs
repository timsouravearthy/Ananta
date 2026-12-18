using System;
using Ananta.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anantaa.Utils.Utils
{
    public class SaveURL
    {
        public static void AddUrl(string url,string type)
        {
            AnantaEntities db = new AnantaEntities();
            try
            {
                if (!string.IsNullOrEmpty(url)&& !string.IsNullOrEmpty(type))
                {
                    /*Analytics_URL au = new Analytics_URL();
                    au.URL = url;
                    au.Type = type;
                    db.Analytics_URL.Add(au);
                    db.SaveChanges();*/
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
