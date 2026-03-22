using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IQuotationRepository
    {
        Task<int> CreateAsync(Quotation quotation);

        Task<int> UpdateAsync(Quotation quotation);

        Task<Quotation?> GetQuotationAsync(int companyId, int quotationId);
        Task<List<Quotation>> GetQuotationListAsync(int companyId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
