
namespace Account_Service.Models.Dtos
{
    public class UnitRequest
    {
        public string Name { get; set; }
    }

    public class UnitDto: UnitRequest
    {
        public int Id { get; set; }
    }
}
