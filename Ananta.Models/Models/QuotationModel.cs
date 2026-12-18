using System;
using System.Collections.Generic;


namespace Ananta.Models
{
    public class QuotationModel
    {
        public int ID { get; set; }
        public Nullable<int> ProjectID { get; set; }
        public string EnquiryRef { get; set; }
        public Nullable<System.DateTime> EnquiryDate { get; set; }
        public string OfferNo { get; set; }
        public Nullable<System.DateTime> OfferDate { get; set; }
        public string Type { get; set; }
    }
}