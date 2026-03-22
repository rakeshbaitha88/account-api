using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IContraRepository
    {
        Task<int> CreateAsync(Contra entity);
        Task<int> UpdateAsync(Contra entity);
        Task<Contra> GetByIdAsync(int companyId, int id);
        Task<List<Contra>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task Deleted(int? id, int companyId, int deletedBy);
    }
}
