
using Account_Data.Entities;
using System.Data;

namespace Account_Repository.Interface
{
    public interface IAddressRepository
    {
        Task<int> CreateAsync(Address request, int userId);
        Task<int> UpdateAsync(Address request, int userId);
        Task<List<Address?>> GetAddressAsync(int? id, int companyId);
    }
}
