
using Account_Data.Entities;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IStockItemService
    {
        Task<ICommonResponse<object>> Create(StockItemRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<object>> Update(int id, StockItemRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<StockItemDto>> Get(int id, int companyId);
        Task<ICommonResponse<IEnumerable<StockItemDto>>> GetList(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
