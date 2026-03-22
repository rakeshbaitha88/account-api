using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Account_Data.Entities
{
    public class SaleInvoiceItemsDetail : BaseEntity
    {
        public string InvoiceNo { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public int ProductServiceId { get; set; }
        public string? HSNCode { get; set; }
        public decimal Qty { get; set; }
        public int UnitId { get; set; }
        public decimal Rate { get; set; } = 0;
        public decimal GSTPercentage { get; set; } = 0;
        public decimal DisPercentage { get; set; } = 0;
        public decimal Amount { get; set; } = 0;

    }
}
