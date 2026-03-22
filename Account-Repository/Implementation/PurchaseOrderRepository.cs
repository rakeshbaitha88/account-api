using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly AccountDbContext _context;

        public PurchaseOrderRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(PurchaseOrder purchase)
        {
            _context.PurchaseOrders.Add(purchase);
            await _context.SaveChangesAsync();
            return purchase.Id;
        }

        public async Task<int> UpdateAsync(PurchaseOrder purchase)
        {
            var existing = await _context.PurchaseOrders
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.Id == purchase.Id &&
                    x.CompanyId == purchase.CompanyId &&
                    x.BranchId == purchase.BranchId);

            if (existing == null)
                return 0;

            purchase.CreatedOn = existing.CreatedOn;
            purchase.CreatedBy = existing.CreatedBy;
            purchase.IsActive = existing.IsActive;

            _context.Entry(existing).CurrentValues.SetValues(purchase);

            // UPDATE / INSERT ITEMS
            foreach (var item in purchase.Items)
            {
                if (item.Id == 0)
                {
                    item.PurchaseOrderId = purchase.Id;
                    await _context.PurchaseOrderItems.AddAsync(item);
                }
                else
                {
                    var oldItem = existing.Items.FirstOrDefault(i => i.Id == item.Id);
                    if (oldItem != null)
                    {
                        item.CreatedOn = oldItem.CreatedOn;
                        item.CreatedBy = oldItem.CreatedBy;
                        item.IsActive = oldItem.IsActive;

                        _context.Entry(oldItem).CurrentValues.SetValues(item);
                    }
                }
            }

            // DELETE ITEMS
            var incomingIds = purchase.Items.Where(x => x.Id > 0).Select(x => x.Id).ToList();
            var deleteList = existing.Items.Where(x => !incomingIds.Contains(x.Id)).ToList();

            _context.PurchaseOrderItems.RemoveRange(deleteList);

            return await _context.SaveChangesAsync();
        }

        public async Task<PurchaseOrder?> GetByIdAsync(int companyId, int id)
        {
            return await _context.PurchaseOrders
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        public async Task<List<PurchaseOrder>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.PurchaseOrders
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
                var entityData = await _context.PurchaseOrders
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.PurchaseOrders.Update(entityData);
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
