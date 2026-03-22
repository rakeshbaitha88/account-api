
using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IDeliveryChallanRepository
    {
        Task<int> CreateAsync(DeliveryChallan challan);
        Task<int> UpdateAsync(DeliveryChallan challan);
        Task<DeliveryChallan?> GetAsync(int companyId, int id);
        Task<List<DeliveryChallan>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
