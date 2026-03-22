using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Repository.Interface
{
    public interface ISupportTicketRepository
    {
        Task<int> CreateAsync(SupportTicket entity);
        Task<int> UpdateAsync(SupportTicket entity);
        Task<SupportTicket?> GetByIdAsync(int companyId, int id);
        Task<List<SupportTicket>> GetListAsync(int companyId, int? branchId, Filter filter);
        Task<int> CreateCommentAsync(SupportTicketComment entity);
        Task<int> CreateAttachmentAsync(SupportTicketAttachment entity);
        Task<int> DeleteCommentAsync(int id, int modifiedBy);
        Task<int> DeleteAttachmentAsync(int id, int modifiedBy);
    }
}
