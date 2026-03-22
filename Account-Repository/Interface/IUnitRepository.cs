
using Account_Data.Entities;
using Account_Data.Model;
using System.Data;

namespace Account_Repository.Interface
{
    public interface IUnitRepository
    {
        Task<int> CreateAsync(Unit reqest);

        Task<int> UpdateAsync(Unit reqest);

        Task<IEnumerable<Unit>> GetAsync(int? id, int companyId, int? branchId, Filter filter);
    }
}
