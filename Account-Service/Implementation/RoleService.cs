using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<ICommonResponse<object>> Create(CreateRoleDto roleDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();
            try
            {
                var role = new Role
                {
                    Name = roleDto.Name,
                    CanView = roleDto.CanView,
                    CanEdit = roleDto.CanEdit,
                    CanAdd = roleDto.CanAdd,
                    CanDelete = roleDto.CanDelete,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId
                };

                int id = await _roleRepository.CreateAsync(role);

                if (id > 0)
                {
                    response.Message = "Role created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create role";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> Update(CreateRoleDto roleDto, int roleId, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var role = new Role
                {
                    Id = roleId,
                    Name = roleDto.Name,
                    CanView = roleDto.CanView,
                    CanEdit = roleDto.CanEdit,
                    CanAdd = roleDto.CanAdd,
                    CanDelete = roleDto.CanDelete,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                };

                int affected = await _roleRepository.UpdateAsync(role);

                if (affected > 0)
                {
                    response.Message = "Role updated successfully";
                    response.Status = "Success";
                    response.Model = new { Id = roleId };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update role";
                    response.Status = "Failure";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<RoleDto>> GetRole(int companyId, int roleId)
        {
            using ICommonResponse<RoleDto> response = new CommonResponse<RoleDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _roleRepository.GetRoleAsync(companyId, roleId);

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = new RoleDto
                    {
                        Id = entity.Id,
                        Name = entity.Name,
                        CanView = entity.CanView,
                        CanEdit = entity.CanEdit,
                        CanAdd = entity.CanAdd,
                        CanDelete = entity.CanDelete
                    };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Record not found";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<IEnumerable<RoleDto>>> GetRoleList(int companyId, Filter filter)
        {
            using ICommonResponse<IEnumerable<RoleDto>> response = new CommonResponse<IEnumerable<RoleDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _roleRepository.GetRoleListAsync(companyId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new RoleDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        CanView = x.CanView,
                        CanEdit = x.CanEdit,
                        CanAdd = x.CanAdd,
                        CanDelete = x.CanDelete
                    });

                    response.TotalCount = entities.Count();
                }
                else
                {
                    response.Message = "No records found";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<IEnumerable<ModuleDto>>> GetModuleList(int companyId, Filter filter)
        {
            using ICommonResponse<IEnumerable<ModuleDto>> response = new CommonResponse<IEnumerable<ModuleDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _roleRepository.GetModuleListAsync(companyId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new ModuleDto
                    {
                        Id = x.Id,
                        ModuleName = x.ModuleName
                    });

                    response.TotalCount = entities.Count();
                }
                else
                {
                    response.Message = "No records found";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> RolePermission(RoleModulePermissionDto request, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();
            try
            {
                var reqModel = new RoleModulePermission
                {
                    RoleId = request.RoleId,
                    ModuleId = request.ModuleId,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId
                };

                int id = await _roleRepository.CreateRolePermissionAsync(reqModel);

                if (id > 0)
                {
                    response.Message = "Role Permission created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create Role Permission";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> DeleteRolePermission(int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                int affected = await _roleRepository.DeleteRolePermissionAsync(id, token.UserId);

                if (affected > 0)
                {
                    response.Message = "Role Permission deleted successfully";
                    response.Status = "Success";
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to delete role permission";
                    response.Status = "Failure";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<IEnumerable<RoleModulePermissionDto>>> GetRolePermissionList(int companyId, Filter filter)
        {
            using ICommonResponse<IEnumerable<RoleModulePermissionDto>> response = new CommonResponse<IEnumerable<RoleModulePermissionDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _roleRepository.GetRoleModulePermissionAsync(companyId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new RoleModulePermissionDto
                    {
                        Id = x.Id,
                        ModuleId = x.ModuleId,
                        RoleId = x.RoleId
                    });

                    response.TotalCount = entities.Count();
                }
                else
                {
                    response.Message = "No records found";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<int>> Delete(int id, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                await _roleRepository.Delete(id, token.CompanyId, token.UserId);

                response.Message = "Successfully deleted";
                response.Status = "Success";
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }
    }
}
