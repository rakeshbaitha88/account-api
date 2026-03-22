using Account_Data.Entities;

namespace Account_Repository.Interface
{
    public interface IUserReferralCodeRepository
    {
        Task<UserReferralCode?> ValidateReferralCodeAsync(string? referralCode, int companyId);
        Task<bool> MarkReferralCodeAsUsedAsync(int referralId, int usedByUserId);
        Task<int> CreateAsync(UserReferralCode request);
    }
}
