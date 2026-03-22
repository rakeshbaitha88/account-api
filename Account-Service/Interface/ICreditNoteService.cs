using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface ICreditNoteService
    {
        Task<ICommonResponse<object>> CreateAsync(CreditNoteRequestDto req, TokenInfo token);
        Task<ICommonResponse<object>> UpdateAsync(CreditNoteRequestDto req, int id, TokenInfo token);
        Task<ICommonResponse<CreditNoteDto>> GetByIdAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<CreditNoteDto>>> GetAllAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
