using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface INotificationService
    {
        Task<ICommonResponse<int>> Create(NotificationRequest request, TokenInfo user);
        Task<ICommonResponse<int>> Update(int id, NotificationRequest request, TokenInfo user);
        Task<ICommonResponse<NotificationDto>> Get(int id, int companyId);
        Task<ICommonResponse<IEnumerable<NotificationDto>>> GetList(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<IEnumerable<NotificationTypeDto>>> GetNotificationTypeList(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<int>> Delete(int id, TokenInfo token);
    }
}
