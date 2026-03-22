
using Account_Data.Entities;
using Account_Data.Model;
using System.Data;

namespace Account_Repository.Interface
{
    public interface IUserRepository
    {
        Task<int> RegisterAsync(User request, int createdBy);
        Task<User?> VerifyAsync(string verificationCode, string phoneOrEmail);
        Task<User> UserByEmailAsync(string Email);
        Task<User> UserByPhoneAsync(string phone);
        Task<User?> UserByLoginIdAsync(string phoneOrEmail);
        Task<User> GetUserHashAsync(string email);
        Task<int> ChangePasswordAsync(int userId, string password);
        Task<User> GetUserByIdAsync(int userId);
        //Task<int> SaveRefreshToken(int userId, string token, DateTime expiredOn, IDbConnection dbConnection);
        //Task<(int, int)> ValidateRefreshToken(string token, DateTime expiryTime, IDbConnection dbConnection);
        Task<int> UserProfileUpdateAsync(int userId, string firstName, string lastName, string phoneNo);
        Task<int> UserProfilePicUpdateAsync(int userId, string url);
        Task<int> UpdateUserStatusAsync(int companyId, int userId, bool isactive);
        Task<bool> GetUserStatusAsync(int userId);
        Task<User> GetUserAsync(int userId);
        Task<int> UpdateUserAsync(User request);
        Task<List<User>> GetUserListAsync(int companyId, int? branchId, Filter filter);
    }
}
