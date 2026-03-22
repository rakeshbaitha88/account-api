
namespace Account_Service.Models.Dtos
{
    public class CreateAddressDto
    {
        public string Type { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string Pincode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string VatCode { get; set; }
    }
}
