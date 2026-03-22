
using Account_Data.Entities;
using Account_Data.Model;
using System.Data;

namespace Account_Repository.Interface
{
    public interface IRoleRepository
    {
        Task<int> CreateAsync(Role role);
        Task<int> UpdateAsync(Role role);
        Task<Role?> GetRoleAsync(int companyId, int roleId);
        Task<IEnumerable<Role>> GetRoleListAsync(int companyId, Filter filter);
        Task<IEnumerable<Module>> GetModuleListAsync(int companyId, Filter filter);
        Task<int> CreateRolePermissionAsync(RoleModulePermission req);
        Task<int> DeleteRolePermissionAsync(int id, int updatedBy);
        Task<IEnumerable<RoleModulePermission>> GetRoleModulePermissionAsync(int companyId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
