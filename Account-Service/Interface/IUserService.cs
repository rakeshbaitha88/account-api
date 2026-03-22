
using Account_Data.Entities;
using Account_Data.Model;
using Account_Service.Models;
using Account_Service.Models.Dtos;
using Microsoft.AspNetCore.Http;

namespace Account_Service.Interface
{
    public interface IUserService
    {
        Task<ICommonResponse<object>> Register(RegisterDto register, int createdBy, int companyId, 
            int? branchId, bool isTrial = false, string? referralCode = null);
        Task<ICommonResponse<object>> NewRegister(NewRegisterDto register);
        Task<ICommonResponse<object>> AddUser(RegisterDto register, TokenInfo tokenInfo);
        Task<ICommonResponse<object>> Verify(string VerificationCode, string email);
        Task<ICommonResponse<object>> GetVerifyEmail(string Email);
        Task<ICommonResponse<AuthenticatedUserDto>> Authenticate(AuthenticateDto auth);
        Task<ICommonResponse<object>> ForgotPassword(string email);
        Task<ICommonResponse<object>> ChangePassword(int userId, string password);
        Task<ICommonResponse<AuthenticatedUserDto>> RefreshToken(string token);
        Task<ICommonResponse<AuthenticatedUserDto>> Logout(string token);
        Task<ICommonResponse<object>> UserProfileUpdate(int userId, UserUpdateDto request);
        Task<ICommonResponse<object>> UserProfilePicUpdate(int userId, IFormFile image);
        Task<ICommonResponse<object>> UpdateUserStatus(int companyId, int userId, int currentUserId);
        Task<ICommonResponse<object>> GetUserStatus(int userId);
        Task<ICommonResponse<UserDto>> GetUser(int companyId, int userId);
        Task<ICommonResponse<List<UserDto>>> GetUserList(int companyId, int? branchId, Filter filter);
        Task<ICommonResponse<object>> GenerateReferralCode(int companyId, int userId, string email);
        Task<ICommonResponse<object>> ResendVerifyCode(string phoneOrEmail);
    }
}
