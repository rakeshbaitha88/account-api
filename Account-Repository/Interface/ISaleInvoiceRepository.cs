
using Account_Data.Entities;
using Account_Data.Model;
using System.Data;

namespace Account_Repository.Interface
{
    public interface ISaleInvoiceRepository
    {
        Task<int> CreateAsync(SaleInvoice request);
        Task<int> UpdateAsync(SaleInvoice request);
        Task<SaleInvoice?> GetByIdAsync(int id);
        Task<IEnumerable<SaleInvoice>> GetAllAsync(int companyId, int? branchId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }

}
