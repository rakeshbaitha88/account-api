using Account_Data.Entities;
using Account_Repository.Interface;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Account_Infrastructure;
using Account_Data.Model;

namespace Account_Repository.Implementation
{
    public class NotificationRepository: INotificationRepository
    {
        private readonly AccountDbContext _context;

        public NotificationRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Notification request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Notifications.AddAsync(request);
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

        public async Task<int> UpdateAsync(Notification request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.Notifications
                    .FirstOrDefaultAsync(n => n.Id == request.Id);

                if (existing == null)
                    return 0;

                existing.CompanyId = request.CompanyId;
                existing.BranchId = request.BranchId;
                existing.NotificationType = request.NotificationType;
                existing.MessageId = request.MessageId;
                existing.NotificationDate = request.NotificationDate;
                existing.NotificationMode = request.NotificationMode;
                existing.ModifiedOn = request.ModifiedOn ?? DateTime.UtcNow;
                existing.ModifiedBy = request.ModifiedBy;
                existing.IsActive = request.IsActive;
                existing.IsCompleted = request.IsCompleted;
                existing.WhatsAppNumber = request.WhatsAppNumber;
                existing.PhoneNumber = request.PhoneNumber;
                existing.Email = request.Email;

                _context.Notifications.Update(existing);
                var affected = await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return affected;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Notification>> GetAsync(int? id, int companyId, int? branchId, Filter filter)
        {
            var query = _context.Notifications
                .AsNoTracking()
                .Where(n => n.CompanyId == companyId);

            if (id.HasValue)
                query = query.Where(n => n.Id == id.Value);

            if (branchId.HasValue)
                query = query.Where(n => n.BranchId == branchId.Value);

            return await query
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<NotificationsType>> GetNotificationTypesAsync(int companyId, int? branchId, Filter filter)
        {
            var query = _context.NotificationsTypes
                .AsNoTracking()
                .Where(nt => nt.CompanyId == companyId);

            if (branchId.HasValue)
                query = query.Where(nt => nt.BranchId == branchId.Value);

            return await query
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

        public async Task Delete(int? id, int companyId, int deletedBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing data
                var entityData = await _context.NotificationsTypes
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.NotificationsTypes.Update(entityData);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
