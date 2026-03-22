using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _repository;
        private readonly IUserRepository _userRepository;

        public ChatService(IChatRepository repository, IUserRepository userRepository)
        {
            _repository = repository;
            _userRepository = userRepository;
        }

        public async Task<ICommonResponse<int>> Create(ChatRequestDto req, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                var entity = new Chat
                {
                    Message = req.Message,
                    UserId = req.UserId,
                    BranchId = token.BranchId,
                    CompanyId = token.CompanyId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                };

                var result = await _repository.CreateAsync(entity);

                if (result > 0)
                {
                    response.Message = "Successfully Created";
                    response.Status = "Success";
                    response.Model = result;
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Unable to process";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<IEnumerable<ChatDto>>> GetList(int userId, TokenInfo token, Filter filter)
        {
            using ICommonResponse<IEnumerable<ChatDto>> response = new CommonResponse<IEnumerable<ChatDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetChatListAsync(userId, token.CompanyId, token.BranchId, token.UserId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = entities.Select(x => new ChatDto
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        UserName = GetUserName(userId).Result,
                        Message = x.Message
                    });
                    response.TotalCount = entities.Count();
                }
                else
                {
                    response.Message = "No records found";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        private async Task<string> GetUserName(int userId)
        {
            string userName = "";
            var user = await _userRepository.GetUserAsync(userId);
            if (user != null)
            {
                userName = $"{user.FirstName} {user.LastName}";
            }
            return userName;
        }
    }
}
