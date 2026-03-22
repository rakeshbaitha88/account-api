using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;

namespace Account_Service.Implementation
{
    public class UserInviteService : IUserInviteService
    {
        private readonly IUserInviteRepository _repository;

        public UserInviteService(IUserInviteRepository repository)
        {
            _repository = repository;
        }

        
    }
}
