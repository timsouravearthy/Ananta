using Ananta.Models;
using System.Collections.Generic;

namespace CRM.API.Models
{
    public class ReportRegisterPaymentModel
    {
        public List<RegisterPaymentList_WebApp_Result> DetailsView { get; set; }
        public List<SummaryRegisterPaymentList_WebApp_Result> SummaryView { get; set; }
    }
}