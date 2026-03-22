using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface ICustomerRepository
    {
        Task<int> CreateAsync(Customer request);
        Task<int> UpdateAsync(Customer request);
        Task<Customer?> GetByIdAsync(int id);
        Task<IEnumerable<Customer>> GetAllAsync(Filter filter, int companyId, int? branchId);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
