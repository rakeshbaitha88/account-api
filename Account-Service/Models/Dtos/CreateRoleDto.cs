
namespace Account_Service.Models.Dtos
{
    public class CreateRoleDto
    {
        public string Name { get; set; }
        public bool CanView { get; set; }
        public bool CanEdit { get; set; }
        public bool CanAdd { get; set; }
        public bool CanDelete { get; set; }
    }
}
