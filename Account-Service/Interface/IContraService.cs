using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IContraService
    {
        Task<ICommonResponse<object>> CreateAsync(ContraRequestDto request, TokenInfo token);
        Task<ICommonResponse<object>?> UpdateAsync(ContraRequestDto request, int id, TokenInfo token);
        Task<ICommonResponse<ContraDto>?> GetByIdAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<ContraDto>>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
