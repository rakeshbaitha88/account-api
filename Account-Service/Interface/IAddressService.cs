
using Account_Data.Entities;
using Account_Service.Models.Dtos;
using Account_Service.Models;

namespace Account_Service.Interface
{
    public interface IAddressService
    {
        Task<ICommonResponse<int>> Create(CreateAddressDto request, TokenInfo token);
        Task<ICommonResponse<int>> Update(CreateAddressDto request, int id, TokenInfo token);
        Task<ICommonResponse<AddressDto>> GetAddress(int id, int companyId);
        Task<ICommonResponse<IEnumerable<AddressDto>>> GetAddressList(int companyId);
    }
}
