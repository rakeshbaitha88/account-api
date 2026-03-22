using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface ICompanyService
    {
        Task<(ICommonResponse<object>, int)> Create(CreateCompanyDto companyDto, int? userId, bool isTrial = false);
        Task<ICommonResponse<object>> Update(CreateCompanyDto companyDto, int companyId, TokenInfo token);
        Task<ICommonResponse<CompanyDto>> GetCompany(int companyId);
        Task<ICommonResponse<IEnumerable<CompanyDto>>> GetCompanyList(Filter filter);
    }
}
