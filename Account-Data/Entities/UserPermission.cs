using System.Text.Json.Serialization;

namespace Account_Data.Entities
{
    public class UserPermission : BaseEntity
    {
        public int TeamId { get; set; }

        [JsonIgnore]
        public string TeamName { get; set; }

        public string Code { get; set; }

        [JsonIgnore]
        public string Name { get; set; }
        [JsonIgnore]
        public string Description { get; set; }
        [JsonIgnore]
        public string Module { get; set; }

        public string Scope { get; set; }

    }
}