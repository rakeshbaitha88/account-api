namespace Account_Data.Entities
{
    public class AzureStorageBlobsConfig : BaseEntity
    {
        public string AzureBlobStorage { get; set; }
        public string ContainerName { get; set; }
        public string env_prefix { get; set; }
    }
}
