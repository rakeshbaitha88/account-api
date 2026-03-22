using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface IChatRepository
    {
        Task<int> CreateAsync(Chat req);
        Task<IEnumerable<Chat>> GetChatListAsync(int userId, int companyId, int? branchId, int currentUserId, Filter filter);
    }
}
