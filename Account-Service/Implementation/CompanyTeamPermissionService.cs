using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;

namespace Account_Service.Implementation
{
    public class CompanyTeamPermissionService : ICompanyTeamPermissionService
    {
        private readonly ICompanyTeamPermissionRepository _repository;

        public CompanyTeamPermissionService(ICompanyTeamPermissionRepository repository)
        {
            _repository = repository;
        }

        //public Task<ICommonResponse<IEnumerable<CompanyTeamPermissionDto>>> GetAll(int companyId, int teamId, int userId)
        //{
        //    return _repository.GetAll(companyId, teamId, userId);
        //}
        //public Task<ICommonResponse<object>> Add(int companyId, int teamId, string code, int userId)
        //{
        //    return _repository.Add(companyId, teamId, code, userId);
        //}
        //public Task<ICommonResponse<object>> Delete(int companyId, int teamId, string code, int userId)
        //{
        //    return _repository.Delete(companyId, teamId, code, userId);
        //}
    }
}
