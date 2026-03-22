namespace Account_Service.Models.Dtos
{
    public class StockItemRequestDto
    {
        public string StockType { get; set; }
        public string Name { get; set; }
        public string Under { get; set; }
        public string Unit { get; set; }
        public string SecondaryUnit { get; set; }
        public decimal? ConversionRates { get; set; }
        public string HSNCode { get; set; }
        public string Barcode { get; set; }
        public string SKUGoodsCode { get; set; }
        public decimal? OpeningStockQty { get; set; }
        public decimal? OpeningStockValue { get; set; }
        public decimal? MRP { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? SalesPrice { get; set; }
        public decimal? GSTRate { get; set; }
        public string Type { get; set; }
        public decimal? Cess { get; set; }
    }

    public class StockItemDto: StockItemRequestDto
    {
        public int? Id { get; set; }
    }
}
