using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IPurchaseService
    {
        Task<ICommonResponse<object>> CreateAsync(PurchaseRequestDto request, TokenInfo token);
        Task<ICommonResponse<object>?> UpdateAsync(PurchaseRequestDto request, int id, TokenInfo token);
        Task<ICommonResponse<PurchaseDto>?> GetByIdAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<PurchaseDto>>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
