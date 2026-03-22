
using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;

namespace Account_Repository.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly AccountDbContext _context;

        public UserRepository(AccountDbContext context)
        {
            _context = context;
        }

        // Register a new user
        public async Task<int> RegisterAsync(User request, int createdBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Users.AddAsync(request);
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

        // Verify user by code
        public async Task<User?> VerifyAsync(string verificationCode, string phoneOrEmail)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.LoginId == phoneOrEmail && u.VerificationCode == verificationCode);
        }

        // Get user by email
        public async Task<User?> UserByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> UserByPhoneAsync(string phone)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.PhoneNo == phone);
        }

        public async Task<User?> UserByLoginIdAsync(string phoneOrEmail)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.LoginId == phoneOrEmail);
        }

        // Get user hash/password info
        public async Task<User?> GetUserHashAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        // Change password
        public async Task<int> ChangePasswordAsync(int userId, string password)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return 0;

            user.Password = password;
            user.ModifiedOn = DateTime.UtcNow;

            _context.Users.Update(user);
            return await _context.SaveChangesAsync();
        }

        // Get user by Id
        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        // Save refresh token
        //public async Task<int> SaveRefreshTokenAsync(int userId, string token, DateTime expiredOn)
        //{
        //    var userToken = new UserRefreshToken
        //    {
        //        UserId = userId,
        //        Token = token,
        //        ExpiredOn = expiredOn
        //    };

        //    await _context.UserRefreshTokens.AddAsync(userToken);
        //    await _context.SaveChangesAsync();
        //    return 1;
        //}

        // Validate refresh token
        //public async Task<(int, int)> ValidateRefreshTokenAsync(string token, DateTime expiryTime)
        //{
        //    var userToken = await _context.UserRefreshTokens
        //        .AsNoTracking()
        //        .FirstOrDefaultAsync(rt => rt.Token == token && rt.ExpiredOn >= expiryTime);

        //    if (userToken == null)
        //        return (0, 0);

        //    return (1, userToken.UserId);
        //}

        // Update profile
        public async Task<int> UserProfileUpdateAsync(int userId, string firstName, string lastName, string phoneNo)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return 0;

            user.FirstName = firstName;
            user.LastName = lastName;
            user.PhoneNo = phoneNo;
            user.ModifiedOn = DateTime.UtcNow;

            _context.Users.Update(user);
            return await _context.SaveChangesAsync();
        }

        // Update profile picture
        public async Task<int> UserProfilePicUpdateAsync(int userId, string url)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return 0;

            user.ProfilePic = url;
            user.ModifiedOn = DateTime.UtcNow;

            _context.Users.Update(user);
            return await _context.SaveChangesAsync();
        }

        // Update user status
        public async Task<int> UpdateUserStatusAsync(int companyId, int userId, bool isActive)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.CompanyId == companyId);
            if (user == null) return 0;

            user.IsActive = isActive;
            user.ModifiedOn = DateTime.UtcNow;

            _context.Users.Update(user);
            return await _context.SaveChangesAsync();
        }

        // Get user status
        public async Task<bool> GetUserStatusAsync(int userId)
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);

            return user?.IsActive ?? false;
        }

        // Get full user details
        public async Task<User?> GetUserAsync(int userId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
        }

        public async Task<List<User>> GetUserListAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.CompanyId == companyId && u.IsActive &&
                            (!branchId.HasValue || u.BranchId == branchId))
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

        public async Task<int> UpdateUserAsync(User request)
        {
            _context.Users.Update(request);
            return await _context.SaveChangesAsync();
        }
    }
}
