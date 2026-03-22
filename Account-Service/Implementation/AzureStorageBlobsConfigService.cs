
using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;

namespace Account_Service.Implementation
{
    public class AzureStorageBlobsConfigService : IAzureStorageBlobsConfigService
    {
        private readonly IAzureStorageBlobsConfigRepository _repository;

        public AzureStorageBlobsConfigService(IAzureStorageBlobsConfigRepository repository)
        {
            _repository = repository;
        }

        
    }
}
