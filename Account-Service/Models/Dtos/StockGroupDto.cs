namespace Account_Service.Models.Dtos
{
    public class StockGroupRequest
    {
        public string Name { get; set; }
        public string Under { get; set; }
    }

    public class StockGroupDto: StockGroupRequest
    {
        public int Id { get; set; }
    }
}
