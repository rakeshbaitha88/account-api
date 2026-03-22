using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface ISupportTicketService
    {
        Task<ICommonResponse<object>> Create(SupportTicketRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<object>> Update(int id, SupportTicketRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<SupportTicketDto>> Get(int id, int companyId);
        Task<ICommonResponse<IEnumerable<SupportTicketDto>>> GetList(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<object>> CreateCommentAsync(SupportTicketCommentRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<object>> CreateAttachmentAsync(SupportTicketAttachmentRequestDto requestDto, TokenInfo token);
        Task<ICommonResponse<object>> DeleteCommentAsync(int id, TokenInfo token);
        Task<ICommonResponse<object>> DeleteAttachmentAsync(int id, TokenInfo token);
    }
}
