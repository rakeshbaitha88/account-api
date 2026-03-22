using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class ChatRepository : IChatRepository
    {
        private readonly AccountDbContext _context;

        public ChatRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Chat req)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Chats.AddAsync(req);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return req.Id;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Chat>> GetChatListAsync(int userId, int companyId, int? branchId, int currentUserId, Filter filter)
        {
            return await _context.Chats
                .AsNoTracking()
                .Where(x => x.UserId == userId && (x.BranchId == null || x.BranchId == branchId)
                    && x.CompanyId == companyId && x.CreatedBy == currentUserId)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .OrderByDescending(x => x.CreatedOn)
                .ToListAsync();
        }
    }
}
