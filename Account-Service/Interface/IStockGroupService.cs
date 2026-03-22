
using Account_Data.Entities;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IStockGroupService
    {
        Task<ICommonResponse<object>> Create(StockGroupRequest requestDto, TokenInfo token);
        Task<ICommonResponse<object>> Update(int id, StockGroupRequest requestDto, TokenInfo token);
        Task<ICommonResponse<StockGroupDto>> Get(int id, int companyId);
        Task<ICommonResponse<IEnumerable<StockGroupDto>>> GetList(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
