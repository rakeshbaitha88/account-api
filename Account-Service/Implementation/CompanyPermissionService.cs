using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;

namespace Account_Service.Implementation
{
    public class CompanyPermissionService : ICompanyPermissionService
    {
        private readonly ICompanyPermissionRepository _repository;

        public CompanyPermissionService(ICompanyPermissionRepository repository)
        {
            _repository = repository;
        }

        //public Task<ICommonResponse<IEnumerable<CompanyPermissionDto>>> GetAll(int companyId, string Name, string Module, int UserId)
        //{
        //    return _repository.Create(companyId, Name, Module, UserId);
        //}        
    }
}
