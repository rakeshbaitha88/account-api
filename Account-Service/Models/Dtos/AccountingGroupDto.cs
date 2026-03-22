namespace Account_Service.Models.Dtos
{
    public class AccountingGroupRequest
    {
        public string Name { get; set; }
        public string Account { get; set; }
    }

    public class AccountingGroupDto: AccountingGroupRequest
    {
        public int Id { get; set; }
    }
}
