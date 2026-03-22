using Account_Data.Model;
using Account_Service.Models;
using Account_Service.Models.Dtos;

namespace Account_Service.Interface
{
    public interface IPurchaseOrderService
    {
        Task<ICommonResponse<object>> CreateAsync(PurchaseOrderRequestDto req, TokenInfo token);
        Task<ICommonResponse<object>> UpdateAsync(PurchaseOrderRequestDto req, int id, TokenInfo token);
        Task<ICommonResponse<PurchaseOrderDto>> GetByIdAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<PurchaseOrderDto>>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
