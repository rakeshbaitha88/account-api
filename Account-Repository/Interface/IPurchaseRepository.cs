using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IPurchaseRepository
    {
        Task<int> CreateAsync(Purchase purchase);
        Task<int> UpdateAsync(Purchase purchase);
        Task<Purchase> GetByIdAsync(int companyId, int id);
        Task<List<Purchase>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
