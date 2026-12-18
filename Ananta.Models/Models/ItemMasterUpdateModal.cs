using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace Ananta.Models
{
    public class ItemMasterUpdateModal
    {
        public int ID { get; set; }
        [Required]
        public string Item { get; set; }
        [Required]
        public Nullable<int> ItemGroupID { get; set; }        
        public Nullable<decimal> Price { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public string PriceDateStr { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? PriceDate { get; set; }
        public virtual ICollection<GetItemPropertyByID_Result> GetItemProperty { get; set; }
		public List<itemMasterModel> itemMasterModel { get; set; }

	}
    public class itemMasterModel
    {
		public int ID { get; set; }
		public string Item { get; set; }
        public int? ItemGroupID { get; set; }
        public decimal? Price { get; set; }
        public string PriceDate { get; set;}

		public virtual ICollection<GetItemPropertyByID_Result> GetItemProperty { get; set; }
		
	}
}