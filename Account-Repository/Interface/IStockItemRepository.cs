using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IStockItemRepository
    {
        Task<int> CreateAsync(StockItem request);
        Task<int> UpdateAsync(StockItem request);
        Task<StockItem?> GetByIdAsync(int id);
        Task<IEnumerable<StockItem>> GetAllAsync(int companyId, int? branchId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
