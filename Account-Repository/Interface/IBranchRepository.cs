
using Account_Data.Entities;
using Account_Data.Model;
using System.Data;

namespace Account_Repository.Interface
{
    public interface IBranchRepository
    {
        Task<int> CreateAsync(Branch reqest);

        Task<int> UpdateAsync(Branch reqest);

        Task<Branch?> GetAsync(int id);

        Task<IEnumerable<Branch>> GetListAsync(int companyId, Filter filter);
    }
}
