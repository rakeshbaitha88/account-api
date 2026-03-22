using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface ICustomerService
    {
        Task<ICommonResponse<object>> Create(CustomerRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<object>> Update(int id, CustomerRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<CustomerDto>> Get(int id, int companyId);
        Task<ICommonResponse<IEnumerable<CustomerDto>>> GetList(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
