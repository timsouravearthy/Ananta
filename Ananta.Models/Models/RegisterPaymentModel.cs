using System;
using System.Collections.Generic;

namespace Ananta.Models
{
    public class RegisterPaymentModel
    {
        public List<RegisterPaymentList_WebApp_Result> Details { get; set; }
        public List<RegisterPaymentList_WebApp_Result> SummaryView { get; set; }
    }
}