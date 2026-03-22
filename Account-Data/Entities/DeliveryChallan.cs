using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Account_Data.Entities
{
    public class DeliveryChallan : BaseEntity
    {
        public int? CustomerId { get; set; }
        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }

        public string? ChallanNo { get; set; }
        public DateTime? ChallanDate { get; set; }

        public string? PONo { get; set; }
        public DateTime? PODate { get; set; }

        public string? SpecialNotes { get; set; }

        public decimal Subtotal { get; set; }

        public List<DeliveryChallanItem> Items { get; set; }
    }

}
