using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models;
using Account_Service.Models.Dtos;

namespace Account_Service.Implementation
{
    public class CompanyUserService : ICompanyUserService
    {
        private readonly ICompanyUserRepository _repository;

        public CompanyUserService(ICompanyUserRepository repository)
        {
            _repository = repository;
        }

        //public Task<ICommonResponse<IEnumerable<CompanyUserDto>>> GetCompanyUserByTeam(int teamId)
        //{
        //    return _repository.GetCompanyUserByTeam(teamId);
        //}
        //public Task<ICommonResponse<object>> InviteUser(int companyId, UserInviteDto request, TokenInfo token)
        //{
        //    return _repository.InviteUser(companyId, request, token);
        //}
        //public Task<ICommonResponse<object>> Accept(int companyId, TokenInfo token)
        //{
        //    return _repository.Accept(companyId, token);
        //}
        //public Task<ICommonResponse<IEnumerable<CompanyUserDto>>> GetCompanyUser(int companyId, int pageNumber, int pageSize, string searchText)
        //{
        //    return _repository.GetCompanyUser(companyId, pageNumber, pageSize, searchText);
        //}
        //public Task<ICommonResponse<object>> ChangeTeam(int userId, int teamId, int companyId, string designation, int createdBy)
        //{
        //    return _repository.ChangeTeam(userId, teamId, companyId, designation, createdBy);
        //}
        //public Task<ICommonResponse<object>> ChangeTeamNew(int userId, int companyId, int createdBy, UpdateUserRequestNewDto request)
        //{
        //    return _repository.ChangeTeamNew(userId, companyId, createdBy, request);
        //}
        //public Task<ICommonResponse<IEnumerable<CompanyUserDto>>> GetCompanyActiveUser(int companyId)
        //{
        //    return _repository.GetCompanyActiveUser(companyId);
        //}
    }
}
