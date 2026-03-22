using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IExpenseRepository
    {
        Task<int> CreateAsync(Expense request);
        Task<int> UpdateAsync(Expense request);
        Task<Expense> GetByIdAsync(int companyId, int id);
        Task<List<Expense>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }
}
