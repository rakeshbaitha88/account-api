
namespace Account_Service.Models.Dtos
{
    public class RoleDto
    {
        public int? Id { get; set; }        
        public string Name { get; set; }
        public bool CanView { get; set; }
        public bool CanEdit { get; set; }
        public bool CanAdd { get; set; }
        public bool CanDelete { get; set; }
    }

    public class RoleModulePermissionDto
    {
        public int? Id { get; set; }
        public int RoleId { get; set; }

        public int ModuleId { get; set; }
    }
}
