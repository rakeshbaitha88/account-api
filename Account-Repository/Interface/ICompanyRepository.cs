
using Account_Data.Entities;
using Account_Data.Model;
using System.Data;

namespace Account_Repository.Interface
{
    public interface ICompanyRepository
    {
        Task<int> CreateAsync(Company company, int userId);
        Task<int> UpdateAsync(Company company, int companyId, int userId);
        Task<Company?> GetCompanyAsync(int companyId);
        Task<IEnumerable<Company>> GetCompanyListAsync(Filter filter);
    }
}
