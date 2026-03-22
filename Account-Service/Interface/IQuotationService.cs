using Account_Data.Model;
using Account_Service.Models;
using Account_Service.Models.Dtos;

namespace Account_Service.Interface
{
    public interface IQuotationService
    {
        Task<ICommonResponse<object>> Create(CreateQuotationRequest req, TokenInfo token);
        Task<ICommonResponse<object>> Update(CreateQuotationRequest req, int id, TokenInfo token);

        Task<ICommonResponse<QuotationDto>> GetQuotation(int companyId, int id);
        Task<ICommonResponse<IEnumerable<QuotationDto>>> GetQuotationList(int companyId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
