namespace Account_Service.Models.Dtos
{
    public class LookupDto
    {
    }

    public class StockTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class PurchaseTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ProductTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class CategoryTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string CategoryType { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
