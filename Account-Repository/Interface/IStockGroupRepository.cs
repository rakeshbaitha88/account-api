
using Account_Data.Entities;
using Account_Data.Model;
using System.Data;

namespace Account_Repository.Interface
{
    public interface IStockGroupRepository
    {
        Task<int> CreateAsync(StockGroup reqest);

        Task<int> UpdateAsync(StockGroup reqest);

        Task<IEnumerable<StockGroup>> GetAsync(int? id, int companyId, int? branchId, Filter filter);

        Task Delete(int? id, int companyId, int deletedBy);
    }
}
