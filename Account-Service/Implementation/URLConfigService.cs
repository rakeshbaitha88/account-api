using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;

namespace Account_Service.Implementation
{
    public class URLConfigService : IURLConfigService
    {
        private readonly IURLConfigRepository _repository;

        public URLConfigService(IURLConfigRepository repository)
        {
            _repository = repository;
        }

        
    }
}
