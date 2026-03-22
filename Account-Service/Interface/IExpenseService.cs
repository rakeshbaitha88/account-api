
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IExpenseService
    {
        Task<ICommonResponse<object>> CreateAsync(ExpenseRequestDto request, TokenInfo token);
        Task<ICommonResponse<object>?> UpdateAsync(ExpenseRequestDto request, int id, TokenInfo token);
        Task<ICommonResponse<ExpenseDto>?> GetByIdAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<ExpenseDto>>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
