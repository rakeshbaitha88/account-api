using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IPurchaseOrderRepository
    {
        Task<int> CreateAsync(PurchaseOrder purchase);
        Task<int> UpdateAsync(PurchaseOrder purchase);
        Task<PurchaseOrder> GetByIdAsync(int companyId, int id);
        Task<List<PurchaseOrder>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
