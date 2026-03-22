
using Account_Data.Entities;
using Account_Data.Model;
using System.Data;

namespace Account_Repository.Interface
{
    public interface ICompanyPermissionRepository
    {
        Task<IEnumerable<CompanyPermission>> GetAllAsync(int companyId, string Name, string Module, int UserId, Filter filter);
    }

}
