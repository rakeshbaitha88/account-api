
using Account_Data.Entities;
using System.Data.Common;
using System.Data;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface INotificationRepository
    {
        Task<int> CreateAsync(Notification entity);
        Task<int> UpdateAsync(Notification entity);
        Task<IEnumerable<Notification>> GetAsync(int? id, int companyId, int? branchId, Filter filter);
        Task<IEnumerable<NotificationsType>> GetNotificationTypesAsync(int companyId, int? branchId, Filter filter);
        Task Delete(int? id, int companyId, int deletedBy);
    }

}
