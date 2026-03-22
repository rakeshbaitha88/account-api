using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;

namespace Account_Service.Implementation
{
    public class MessagesService : IMessagesService
    {
        private readonly IMessagesRepository _repository;

        public MessagesService(IMessagesRepository repository)
        {
            _repository = repository;
        }

        
    }

}
