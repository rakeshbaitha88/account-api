using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IReceiptService
    {
        Task<ICommonResponse<object>> CreateSingleEntryAsync(ReceiptSingleEntryRequestDto request, TokenInfo token);
        Task<ICommonResponse<object>?> UpdateSingleEntryAsync(ReceiptSingleEntryRequestDto request, int id, TokenInfo token);
        Task<ICommonResponse<ReceiptSingleEntryDto>?> GetByIdSingleEntryAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<ReceiptSingleEntryDto>>> GetListSingleEntryAsync(int companyId, int? branchId, Filter filter);

        Task<ICommonResponse<object>> CreateDoubleEntryAsync(ReceiptDoubleEntryRequestDto request, TokenInfo token);
        Task<ICommonResponse<object>?> UpdateDoubleEntryAsync(ReceiptDoubleEntryRequestDto request, int id, TokenInfo token);
        Task<ICommonResponse<ReceiptDoubleEntryDto>?> GetByIdDoubleEntryAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<ReceiptDoubleEntryDto>>> GetListDoubleEntryAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
