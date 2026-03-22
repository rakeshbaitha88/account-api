using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IAccountingGroupRepository
    {
        Task<int> Create(AccountingGroup reqest);

        Task<int> Update(AccountingGroup reqest);

        Task<IEnumerable<AccountingGroup>> Get(int? id, int companyId, int? branchId, Filter filter);

        Task Deleted(int? id, int companyId, int deletedBy);
    }
}
