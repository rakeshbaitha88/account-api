
using Account_Data.Entities;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface ISaleInvoiceService
    {
        Task<ICommonResponse<object>> Create(SaleInvoiceRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<object>> Update(int id, SaleInvoiceRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<SaleInvoiceDto>> Get(int id, int companyId);
        Task<ICommonResponse<IEnumerable<SaleInvoiceDto>>> GetList(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }

}
