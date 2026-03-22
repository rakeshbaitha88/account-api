using Account_Data.Model;
using Account_Service.Models;
using Account_Service.Models.Dtos;

namespace Account_Service.Interface
{
    public interface IDeliveryChallanService
    {
        Task<ICommonResponse<object>> CreateAsync(DeliveryChallanRequestDto req, TokenInfo token);
        Task<ICommonResponse<object>> UpdateAsync(DeliveryChallanRequestDto req, int id, TokenInfo token);

        Task<ICommonResponse<DeliveryChallanDto>> GetByIdAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<DeliveryChallanDto>>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }

}
