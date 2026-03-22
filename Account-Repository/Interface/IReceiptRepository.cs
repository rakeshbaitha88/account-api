using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IReceiptRepository
    {
        Task<int> CreateSingleEntryAsync(ReceiptSingleEntry entity);
        Task<int> UpdateSingleEntryAsync(ReceiptSingleEntry entity);
        Task<ReceiptSingleEntry> GetByIdSingleEntryAsync(int companyId, int id);
        Task<List<ReceiptSingleEntry>> GetListSingleEntryAsync(int companyId, int? branchId, Filter filter);

        Task<int> CreateDoubleEntryAsync(ReceiptDoubleEntry entity);
        Task<int> UpdateDoubleEntryAsync(ReceiptDoubleEntry entity);
        Task<ReceiptDoubleEntry> GetByIdDoubleEntryAsync(int companyId, int id);
        Task<List<ReceiptDoubleEntry>> GetListDoubleEntryAsync(int companyId, int? branchId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
