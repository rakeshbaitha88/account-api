using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IChatService
    {
        Task<ICommonResponse<int>> Create(ChatRequestDto req, TokenInfo token);
        Task<ICommonResponse<IEnumerable<ChatDto>>> GetList(int userId, TokenInfo token, Filter filter);
    }
}
