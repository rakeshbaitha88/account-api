using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class QuotationRepository : IQuotationRepository
    {
        private readonly AccountDbContext _context;

        public QuotationRepository(AccountDbContext context)
        {
            _context = context;
        }

        // ============================
        // CREATE
        // ============================
        public async Task<int> CreateAsync(Quotation quotation)
        {
            _context.Quotations.Add(quotation);
            await _context.SaveChangesAsync();
            return quotation.Id;
        }

        public async Task<int> CreateQuotationItemsAsync(List<QuotationItem> items)
        {
            _context.QuotationItems.AddRange(items);
            return await _context.SaveChangesAsync();
        }

        // ============================
        // UPDATE
        // ============================
        public async Task<int> UpdateAsync(Quotation quotation)
        {
            // Load quotation including its items
            var existing = await _context.Quotations
                .Include(q => q.Items)
                .FirstOrDefaultAsync(x =>
                    x.Id == quotation.Id &&
                    x.CompanyId == quotation.CompanyId &&
                    x.BranchId == quotation.BranchId);

            if (existing == null)
                return 0;

            quotation.CreatedOn = existing.CreatedOn;
            quotation.CreatedBy = existing.CreatedBy;
            quotation.IsActive = existing.IsActive;
            // Update quotation fields
            _context.Entry(existing).CurrentValues.SetValues(quotation);

            // =============================
            // UPDATE / INSERT / DELETE ITEMS
            // =============================

            // Update and Insert
            foreach (var item in quotation.Items)
            {
                if (item.Id == 0)
                {
                    // NEW ITEM
                    item.QuotationId = quotation.Id;
                    await _context.QuotationItems.AddAsync(item);
                }
                else
                {
                    // UPDATE EXISTING ITEM
                    var existingItem = existing.Items.FirstOrDefault(x => x.Id == item.Id);

                    if (existingItem != null)
                    {
                        item.CreatedOn = existingItem.CreatedOn;
                        item.CreatedBy = existingItem.CreatedBy;
                        item.IsActive = existingItem.IsActive;
                        _context.Entry(existingItem).CurrentValues.SetValues(item);
                    }
                }
            }

            // Delete removed items
            var incomingItemIds = quotation.Items.Where(x => x.Id > 0).Select(x => x.Id).ToList();

            var itemsToDelete = existing.Items
                .Where(x => !incomingItemIds.Contains(x.Id))
                .ToList();

            _context.QuotationItems.RemoveRange(itemsToDelete);

            // Save changes
            return await _context.SaveChangesAsync();
        }

        // ============================
        // GET SINGLE
        // ============================
        public async Task<Quotation?> GetQuotationAsync(int companyId, int quotationId)
        {
            return await _context.Quotations
                .Include(q => q.Items)
                .FirstOrDefaultAsync(q =>
                    q.CompanyId == companyId &&
                    q.Id == quotationId &&
                    q.IsActive);
        }

        // ============================
        // GET LIST
        // ============================
        public async Task<List<Quotation>> GetQuotationListAsync(int companyId, Filter filter)
        {
            return await _context.Quotations
                .Where(q => q.CompanyId == companyId && q.IsActive)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .OrderByDescending(q => q.Id)
                .ToListAsync();
        }

        public async Task Delete(int? id, int companyId, int deletedBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing data
                var entityData = await _context.Quotations
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.Quotations.Update(entityData);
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
