using System;
using Ananta.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Anantaa.Utils.Classes;

namespace Anantaa.Utils
{
    public class DropDownList : System.Web.UI.Page
    {
        public static List<GetCountry_Result> GetCountry()
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                var data = db.GetCountry().OrderBy(x => x.Name).ToList();
                return data;
            }
        }
        public static List<RoleMaster> GetRoleMasters()
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                var data = db.RoleMasters.ToList();
                return data;
            }
        }
        public static List<GetState_Result> GetState()
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                var data = db.GetState(null).OrderBy(x => x.Name).ToList();
                return data;
            }
        }
        public static List<GetDistrict_Result> GetDistrict()
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                var data = db.GetDistrict(null).OrderBy(x => x.Name).ToList();
                return data;
            }
        }
        public static List<GetState_Result> GetStatebyCountryID(int? ID)
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                var data = db.GetState(ID).OrderBy(x => x.Name).ToList();
                return data;
            }
        }
        public static List<GetDistrict_Result> GetDistrictbyStateID(int? ID)
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                var data = db.GetDistrict(ID).OrderBy(x => x.Name).ToList();
                return data;
            }
        }
        public static List<Machine> GetMachine()
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                var data = db.Machines.OrderBy(x => x.Name).ToList();
                return data;
            }
        }
        public static List<Hospital> GetHospital()
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                var data = db.Hospitals.OrderBy(x => x.Name).ToList();
                return data;
            }
        }
        public static string GetURL()
        {
            using (AnantaEntities db = new AnantaEntities())
            {
                var data = db.Settings.Where(n=>n.Key== "API_URL").FirstOrDefault();
                return data.Val;
            }
        }
    }
}