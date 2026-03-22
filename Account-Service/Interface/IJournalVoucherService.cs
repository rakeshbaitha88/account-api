using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IJournalVoucherService
    {
        Task<ICommonResponse<object>> CreateAsync(JournalVoucherRequestDto request, TokenInfo token);
        Task<ICommonResponse<object>?> UpdateAsync(JournalVoucherRequestDto request, int id, TokenInfo token);
        Task<ICommonResponse<JournalVoucherDto>?> GetByIdAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<JournalVoucherDto>>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
