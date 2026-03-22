using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface ILookupService
    {
        Task<ICommonResponse<object>> CreateStockTypeAsync(StockTypeDto request, TokenInfo token);
        Task<ICommonResponse<object>?> UpdateStockTypeAsync(StockTypeDto request, int id, TokenInfo token);
        Task<ICommonResponse<StockTypeDto>?> GetByIdStockTypeAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<StockTypeDto>>> GetListStockTypeAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> DeleteStockType(int id, TokenInfo token);


        Task<ICommonResponse<object>> CreatePurchaseTypeAsync(PurchaseTypeDto request, TokenInfo token);
        Task<ICommonResponse<object>?> UpdatePurchaseTypeAsync(PurchaseTypeDto request, int id, TokenInfo token);
        Task<ICommonResponse<PurchaseTypeDto>?> GetByIdPurchaseTypeAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<PurchaseTypeDto>>> GetListPurchaseTypeAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> DeletePurchaseType(int id, TokenInfo token);

        Task<ICommonResponse<IEnumerable<ProductTypeDto>>> GetListProductTypeAsync();
        Task<ICommonResponse<IEnumerable<CategoryTypeDto>>> GetListCategoryTypeAsync();


        Task<ICommonResponse<object>> CreateCategoryAsync(CategoryDto request, TokenInfo token);
        Task<ICommonResponse<object>?> UpdateCategoryAsync(CategoryDto request, int id, TokenInfo token);
        Task<ICommonResponse<CategoryDto>?> GetByIdCategoryAsync(int companyId, int id);
        Task<ICommonResponse<IEnumerable<CategoryDto>>> GetListCategoryAsync(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> DeleteCategory(int id, TokenInfo token);
    }
}
