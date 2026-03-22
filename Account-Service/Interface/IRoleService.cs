
using Account_Data.Entities;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IRoleService
    {
        Task<ICommonResponse<object>> Create(CreateRoleDto roleDto, TokenInfo token);
        Task<ICommonResponse<object>> Update(CreateRoleDto roleDto, int roleId, TokenInfo token);
        Task<ICommonResponse<RoleDto>> GetRole(int companyId, int roleId);
        Task<ICommonResponse<IEnumerable<RoleDto>>> GetRoleList(int companyId, Filter filter);
        Task<ICommonResponse<IEnumerable<ModuleDto>>> GetModuleList(int companyId, Filter filter);
        Task<ICommonResponse<object>> RolePermission(RoleModulePermissionDto request, TokenInfo token);
        Task<ICommonResponse<object>> DeleteRolePermission(int id, TokenInfo token);
        Task<ICommonResponse<IEnumerable<RoleModulePermissionDto>>> GetRolePermissionList(int companyId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }

}
