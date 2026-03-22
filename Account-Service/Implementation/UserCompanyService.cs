using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;

namespace Account_Service.Implementation
{
    public class UserCompanyService : IUserCompanyService
    {
        private readonly IUserRepository _repository;

        public UserCompanyService(IUserRepository repository)
        {
            _repository = repository;
        }

        
    }
}
