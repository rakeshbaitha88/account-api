using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly AccountDbContext _context;

        public PurchaseRepository(AccountDbContext context)
        {
            _context = context;
        }

        // ============================================
        // CREATE
        // ============================================
        public async Task<int> CreateAsync(Purchase purchase)
        {
            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();
            return purchase.Id;
        }

        // ============================================
        // UPDATE
        // ============================================
        public async Task<int> UpdateAsync(Purchase purchase)
        {
            var existing = await _context.Purchases
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.Id == purchase.Id &&
                    x.CompanyId == purchase.CompanyId &&
                    x.BranchId == purchase.BranchId);

            if (existing == null)
                return 0;

            // ------------------------------------------
            // Retain metadata
            // ------------------------------------------
            purchase.CreatedOn = existing.CreatedOn;
            purchase.CreatedBy = existing.CreatedBy;
            purchase.IsActive = existing.IsActive;

            // Update main entity
            _context.Entry(existing).CurrentValues.SetValues(purchase);

            // ======================================
            // UPDATE / INSERT ITEMS
            // ======================================
            foreach (var item in purchase.Items)
            {
                if (item.Id == 0)
                {
                    // New item
                    item.PurchaseId = purchase.Id;
                    await _context.PurchaseItems.AddAsync(item);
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
            var incomingIds = purchase.Items
                .Where(x => x.Id > 0)
                .Select(x => x.Id)
                .ToList();

            var deleteList = existing.Items
                .Where(x => !incomingIds.Contains(x.Id))
                .ToList();

            _context.PurchaseItems.RemoveRange(deleteList);

            return await _context.SaveChangesAsync();
        }

        // ============================================
        // GET BY ID
        // ============================================
        public async Task<Purchase?> GetByIdAsync(int companyId, int id)
        {
            return await _context.Purchases
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        // ============================================
        // GET LIST
        // ============================================
        public async Task<List<Purchase>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.Purchases
                .Where(x =>
                    x.CompanyId == companyId &&
                    x.BranchId == branchId &&
                    x.IsActive)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task Delete(int? id, int companyId, int deletedBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing data
                var entityData = await _context.Purchases
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.Purchases.Update(entityData);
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
