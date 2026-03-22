using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class DeliveryChallanRepository : IDeliveryChallanRepository
    {
        private readonly AccountDbContext _context;

        public DeliveryChallanRepository(AccountDbContext context)
        {
            _context = context;
        }

        // ============================================
        // CREATE
        // ============================================
        public async Task<int> CreateAsync(DeliveryChallan challan)
        {
            _context.DeliveryChallans.Add(challan);
            await _context.SaveChangesAsync();
            return challan.Id;
        }

        // ============================================
        // CREATE ITEMS
        // ============================================
        public async Task<int> CreateItemsAsync(List<DeliveryChallanItem> items)
        {
            await _context.DeliveryChallanItems.AddRangeAsync(items);
            return await _context.SaveChangesAsync();
        }

        // ============================================
        // UPDATE
        // ============================================
        public async Task<int> UpdateAsync(DeliveryChallan challan)
        {
            var existing = await _context.DeliveryChallans
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.Id == challan.Id &&
                    x.CompanyId == challan.CompanyId &&
                    x.BranchId == challan.BranchId);

            if (existing == null)
                return 0;

            // Retain old fields
            challan.CreatedOn = existing.CreatedOn;
            challan.CreatedBy = existing.CreatedBy;
            challan.IsActive = existing.IsActive;

            _context.Entry(existing).CurrentValues.SetValues(challan);

            // =====================================
            // UPDATE / INSERT ITEMS
            // =====================================
            foreach (var item in challan.Items)
            {
                if (item.Id == 0)
                {
                    item.DeliveryChallanId = challan.Id;
                    await _context.DeliveryChallanItems.AddAsync(item);
                }
                else
                {
                    var existingItem = existing.Items.FirstOrDefault(i => i.Id == item.Id);
                    if (existingItem != null)
                    {
                        // retain old metadata
                        item.CreatedOn = existingItem.CreatedOn;
                        item.CreatedBy = existingItem.CreatedBy;
                        item.IsActive = existingItem.IsActive;

                        _context.Entry(existingItem).CurrentValues.SetValues(item);
                    }
                }
            }

            // =====================================
            // DELETE REMOVED ITEMS
            // =====================================
            var incomingIds = challan.Items
                .Where(x => x.Id > 0)
                .Select(x => x.Id)
                .ToList();

            var deleteList = existing.Items
                .Where(x => !incomingIds.Contains(x.Id))
                .ToList();

            _context.DeliveryChallanItems.RemoveRange(deleteList);

            return await _context.SaveChangesAsync();
        }

        // ============================================
        // GET BY ID
        // ============================================
        public async Task<DeliveryChallan?> GetAsync(int companyId, int id)
        {
            return await _context.DeliveryChallans
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        // ============================================
        // GET LIST
        // ============================================
        public async Task<List<DeliveryChallan>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.DeliveryChallans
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
                var entityData = await _context.DeliveryChallans
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.DeliveryChallans.Update(entityData);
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
