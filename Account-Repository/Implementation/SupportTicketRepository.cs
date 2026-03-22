using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class SupportTicketRepository: ISupportTicketRepository
    {
        private readonly AccountDbContext _context;

        public SupportTicketRepository(AccountDbContext context)
        {
            _context = context;
        }

        // ============================================
        // CREATE
        // ============================================
        public async Task<int> CreateAsync(SupportTicket entity)
        {
            _context.SupportTickets.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        // ============================================
        // UPDATE
        // ============================================
        public async Task<int> UpdateAsync(SupportTicket entity)
        {
            var existing = await _context.SupportTickets
                .FirstOrDefaultAsync(x =>
                    x.Id == entity.Id &&
                    x.CompanyId == entity.CompanyId &&
                    x.BranchId == entity.BranchId);

            if (existing == null)
                return 0;

            // ------------------------------------------
            // Retain metadata
            // ------------------------------------------
            entity.CreatedOn = existing.CreatedOn;
            entity.CreatedBy = existing.CreatedBy;
            entity.IsActive = existing.IsActive;

            // Update main entity
            _context.Entry(existing).CurrentValues.SetValues(entity);

            return await _context.SaveChangesAsync();
        }

        // ============================================
        // GET BY ID
        // ============================================
        public async Task<SupportTicket?> GetByIdAsync(int companyId, int id)
        {
            return await _context.SupportTickets
                .Include(x => x.Comments)
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        // ============================================
        // GET LIST
        // ============================================
        public async Task<List<SupportTicket>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.SupportTickets
                .Where(x =>
                    x.CompanyId == companyId &&
                    x.BranchId == branchId &&
                    x.IsActive)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<int> CreateCommentAsync(SupportTicketComment entity)
        {
            _context.SupportTicketComments.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }
        public async Task<int> CreateAttachmentAsync(SupportTicketAttachment entity)
        {
            _context.SupportTicketAttachments.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<int> DeleteCommentAsync(int id, int modifiedBy)
        {
            var existing = await _context.SupportTicketComments
                    .FirstOrDefaultAsync(s => s.Id == id);

            if (existing == null)
                return 0;

            existing.IsActive = false;
            existing.ModifiedBy = modifiedBy;
            existing.ModifiedOn = DateTime.UtcNow;
            _context.SupportTicketComments.Update(existing);
            await _context.SaveChangesAsync();
            return 1;
        }
        public async Task<int> DeleteAttachmentAsync(int id, int modifiedBy)
        {
            var existing = await _context.SupportTicketAttachments
                    .FirstOrDefaultAsync(s => s.Id == id);

            if (existing == null)
                return 0;

            existing.IsActive = false;
            existing.ModifiedBy = modifiedBy;
            existing.ModifiedOn = DateTime.UtcNow;
            _context.SupportTicketAttachments.Update(existing);
            await _context.SaveChangesAsync();
            return 1;
        }
    }
}
