using System;
using System.Collections.Generic;

namespace Ananta.Models
{
    public class QuotationMasterModal
    {
        public int ID { get; set; }
        public Nullable<int> ProjectID { get; set; }
        public string EnquiryRef { get; set; }
        public string EnquiryDate { get; set; }
        public string OfferNo { get; set; }
        public string OfferDate { get; set; }
        public string Type { get; set; }
        public string Customername { get; set; }
        public string Projectname { get; set; }
        public string Customeraddress { get; set; }
        public string Contactperson { get; set; }
        public string Phone { get; set; }
        public string Emailid { get; set; }
		public string TechnoCommercial { get; set; }

		public string IncoTerm { get; set; }
        public string Freight { get; set; }
        public string Insurance { get; set; }
        public Nullable<double> Packing_and_Forwarding { get; set; }
        public Nullable<int> Offer_Validity { get; set; }
        public Nullable<double> Minimum_Order_Value { get; set; }
        public string Payment_Term { get; set; }
        public Nullable<double> GST_EXTRA { get; set; }
        public string INSPECTION { get; set; }
        public string Documentation { get; set; }
        public string Liquidated_Damage { get; set; }
        public string Bank_Guarantee { get; set; }
        public string Warranty { get; set; }
        public Nullable<int> ClientID { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> QuotationID { get; set; }
        public List<GetQuotationTechnical_Result> QuotationTechnical { get; set; }
        public List<GetQuotationPrice_Result> QuotationPrice { get; set; }
    }
}