
using Account_Data.Entities;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IUnitService
    {
        Task<ICommonResponse<object>> Create(UnitRequest requestDto, TokenInfo token);
        Task<ICommonResponse<object>> Update(int id, UnitRequest requestDto, TokenInfo token);
        Task<ICommonResponse<UnitDto>> Get(int id, int companyId);
        Task<ICommonResponse<IEnumerable<UnitDto>>> GetList(int companyId, int? branchId, Filter filter);
    }
}
