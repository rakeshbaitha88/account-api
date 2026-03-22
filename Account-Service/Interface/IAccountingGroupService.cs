using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IAccountingGroupService
    {
        Task<ICommonResponse<int>> Create(AccountingGroupRequest requestDto, TokenInfo token);
        Task<ICommonResponse<int>> Update(int id, AccountingGroupRequest requestDto, TokenInfo token);
        Task<ICommonResponse<AccountingGroupDto>> Get(int id, TokenInfo token);
        Task<ICommonResponse<IEnumerable<AccountingGroupDto>>> GetList(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
