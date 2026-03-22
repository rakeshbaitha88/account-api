
using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;

namespace Account_Service.Implementation
{
    public class NotificationsTypeService : INotificationsTypeService
    {
        private readonly INotificationsTypeRepository _repository;

        public NotificationsTypeService(INotificationsTypeRepository repository)
        {
            _repository = repository;
        }

        
    }

}
