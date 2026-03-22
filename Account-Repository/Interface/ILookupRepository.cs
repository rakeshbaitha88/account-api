using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface ILookupRepository
    {
        Task<int> CreateStockTypeAsync(StockType request);
        Task<int> UpdateStockTypeAsync(StockType request);
        Task<StockType> GetByIdStockTypeAsync(int companyId, int id);
        Task<List<StockType>> GetListStockTypeAsync(int companyId, int? branchId, Filter filter);
        Task DeleteStockType(int? id, int companyId, int deletedBy);


        Task<int> CreatePurchaseTypeAsync(PurchaseType request);
        Task<int> UpdatePurchaseTypeAsync(PurchaseType request);
        Task<PurchaseType> GetByIdPurchaseTypeAsync(int companyId, int id);
        Task<List<PurchaseType>> GetListPurchaseTypeAsync(int companyId, int? branchId, Filter filter);
        Task DeletePurchaseType(int? id, int companyId, int deletedBy);


        Task<int> CreateCategoryAsync(Category request);
        Task<int> UpdateCategoryAsync(Category request);
        Task<Category> GetByIdCategoryAsync(int companyId, int id);
        Task<List<Category>> GetListCategoryAsync(int companyId, int? branchId, Filter filter);
        Task DeleteCategory(int? id, int companyId, int deletedBy);
    }
}
