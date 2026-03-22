using Account_Data.Entities;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class UserReferralCodeRepository: IUserReferralCodeRepository
    {
        private readonly AccountDbContext _context;

        public UserReferralCodeRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<UserReferralCode?> ValidateReferralCodeAsync(string? referralCode, int companyId)
        {
            if (string.IsNullOrWhiteSpace(referralCode))
                return null;

            var code = await _context.UserReferralCodes
                .FirstOrDefaultAsync(x => x.ReferralCode == referralCode
                                       && x.CompanyId == companyId
                                       && x.IsActive);

            if (code == null || code.IsUsed)
                return null;

            return code;
        }
        public async Task<bool> MarkReferralCodeAsUsedAsync(int referralId, int usedByUserId)
        {
            var referral = await _context.UserReferralCodes
                                         .FirstOrDefaultAsync(x => x.Id == referralId);

            if (referral == null)
                return false;

            referral.IsUsed = true;
            referral.UsedByUserId = usedByUserId;
            referral.ModifiedBy = usedByUserId;
            referral.ModifiedOn = DateTime.Now;

            _context.UserReferralCodes.Update(referral);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<int> CreateAsync(UserReferralCode request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.UserReferralCodes.AddAsync(request);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return request.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
