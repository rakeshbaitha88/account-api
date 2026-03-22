namespace Account_Data.Entities
{
    public class Country
    {
        public int CountryId { get; set; }
        public string Currency { get; set; }
        public string CountryCode { get; set; }
        public string Name { get; set; }
        public string Timezone { get; set; }
        public int TimeOffset { get; set; }
        public string ISDCode { get; set; }
    }
}