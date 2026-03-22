using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface ICreditNoteRepository
    {
        Task<int> CreateAsync(CreditNote note);
        Task<int> CreateItemsAsync(List<CreditNoteItem> items);
        Task<int> UpdateAsync(CreditNote note);
        Task<CreditNote?> GetAsync(int companyId, int id);
        Task<List<CreditNote>> GetListAsync(int companyId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
