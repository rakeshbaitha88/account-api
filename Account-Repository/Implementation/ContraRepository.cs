using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class ContraRepository : IContraRepository
    {
        private readonly AccountDbContext _context;

        public ContraRepository(AccountDbContext context)
        {
            _context = context;
        }

        // ============================================
        // CREATE
        // ============================================
        public async Task<int> CreateAsync(Contra entity)
        {
            _context.Contras.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        // ============================================
        // UPDATE
        // ============================================
        public async Task<int> UpdateAsync(Contra entity)
        {
            var existing = await _context.Contras
                .Include(x => x.Items)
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

            // ======================================
            // UPDATE / INSERT ITEMS
            // ======================================
            foreach (var item in entity.Items)
            {
                if (item.Id == 0)
                {
                    // New item
                    item.ContraId = entity.Id;
                    await _context.ContraItems.AddAsync(item);
                }
                else
                {
                    // Existing item → update it
                    var existingItem = existing.Items.FirstOrDefault(i => i.Id == item.Id);
                    if (existingItem != null)
                    {
                        // retain metadata
                        item.CreatedOn = existingItem.CreatedOn;
                        item.CreatedBy = existingItem.CreatedBy;
                        item.IsActive = existingItem.IsActive;

                        _context.Entry(existingItem).CurrentValues.SetValues(item);
                    }
                }
            }

            // ======================================
            // DELETE REMOVED ITEMS
            // ======================================
            var incomingIds = entity.Items
                .Where(x => x.Id > 0)
                .Select(x => x.Id)
                .ToList();

            var deleteList = existing.Items
                .Where(x => !incomingIds.Contains(x.Id))
                .ToList();

            _context.ContraItems.RemoveRange(deleteList);

            return await _context.SaveChangesAsync();
        }

        // ============================================
        // GET BY ID
        // ============================================
        public async Task<Contra?> GetByIdAsync(int companyId, int id)
        {
            return await _context.Contras
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        // ============================================
        // GET LIST
        // ============================================
        public async Task<List<Contra>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.Contras
                .Where(x =>
                    x.CompanyId == companyId &&
                    x.BranchId == branchId &&
                    x.IsActive)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task Deleted(int? id, int companyId, int deletedBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing data
                var entityData = await _context.Contras
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Accounting Group with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                entityData.Items.ForEach(x => x.IsActive = false);

                // Save changes
                _context.Contras.Update(entityData);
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
