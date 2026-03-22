
using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IJournalVoucherRepository
    {
        Task<int> CreateAsync(JournalVoucher entity);
        Task<int> UpdateAsync(JournalVoucher entity);
        Task<JournalVoucher> GetByIdAsync(int companyId, int id);
        Task<List<JournalVoucher>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
