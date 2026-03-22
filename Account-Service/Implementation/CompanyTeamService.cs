using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;

namespace Account_Service.Implementation
{
    public class CompanyTeamService : ICompanyTeamService
    {
        private readonly ICompanyTeamRepository _repository;

        public CompanyTeamService(ICompanyTeamRepository repository)
        {
            _repository = repository;
        }

        //public Task<ICommonResponse<IEnumerable<CompanyTeamDto>>> GetCompanyTeamByCompany(int companyId)
        //{
        //    return _repository.GetCompanyTeamByCompany(companyId);
        //}
        //public Task<ICommonResponse<object>> Create(int companyId, CompanyTeamRequestDto request)
        //{
        //    return _repository.Create(companyId, request);
        //}
        //public Task<ICommonResponse<object>> Update(int companyId, int teamId, CompanyTeamRequestDto request)
        //{
        //    return _repository.Update(companyId, teamId, request);
        //}
        //public Task<ICommonResponse<object>> Delete(int companyId, int teamId)
        //{
        //    return _repository.Delete(companyId, teamId);
        //}
        //public Task<ICommonResponse<IEnumerable<CompanyTeamDto>>> GetMappedTeams(int companyId, int teamId)
        //{
        //    return _repository.GetMappedTeams(companyId, teamId);
        //}
        //public Task<ICommonResponse<object>> MapTeams(int companyId, int teamId, int userId, int[] mappedTeamIds)
        //{
        //    return _repository.MapTeams(companyId, teamId, userId, mappedTeamIds);
        //}
        //public Task<ICommonResponse<object>> UnMapTeams(int companyId, int teamId, int[] mappedTeamIds)
        //{
        //    return _repository.UnMapTeams(companyId, teamId, mappedTeamIds);
        //}
    }
}
