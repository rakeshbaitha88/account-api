using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class CreditNoteRepository : ICreditNoteRepository
    {
        private readonly AccountDbContext _context;

        public CreditNoteRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(CreditNote note)
        {
            _context.CreditNotes.Add(note);
            await _context.SaveChangesAsync();
            return note.Id;
        }

        public async Task<int> CreateItemsAsync(List<CreditNoteItem> items)
        {
            await _context.CreditNoteItems.AddRangeAsync(items);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync(CreditNote note)
        {
            var existing = await _context.CreditNotes
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.Id == note.Id &&
                    x.CompanyId == note.CompanyId &&
                    x.BranchId == note.BranchId);

            if (existing == null) return 0;

            note.CreatedOn = existing.CreatedOn;
            note.CreatedBy = existing.CreatedBy;
            note.IsActive = existing.IsActive;

            _context.Entry(existing).CurrentValues.SetValues(note);

            // Update / Insert Items
            foreach (var item in note.Items)
            {
                if (item.Id == 0)
                {
                    item.CreditNoteId = note.Id;
                    await _context.CreditNoteItems.AddAsync(item);
                }
                else
                {
                    var existingItem = existing.Items.FirstOrDefault(i => i.Id == item.Id);
                    if (existingItem != null)
                    {
                        item.CreatedOn = existingItem.CreatedOn;
                        item.CreatedBy = existingItem.CreatedBy;
                        item.IsActive = existingItem.IsActive;

                        _context.Entry(existingItem).CurrentValues.SetValues(item);
                    }
                }
            }

            // Delete Removed Items
            var incomingIds = note.Items.Where(x => x.Id > 0).Select(x => x.Id).ToList();

            var deleteList = existing.Items
                .Where(x => !incomingIds.Contains(x.Id))
                .ToList();

            _context.CreditNoteItems.RemoveRange(deleteList);

            return await _context.SaveChangesAsync();
        }

        public async Task<CreditNote?> GetAsync(int companyId, int id)
        {
            return await _context.CreditNotes
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        public async Task<List<CreditNote>> GetListAsync(int companyId, Filter filter)
        {
            return await _context.CreditNotes
                .Where(x => x.CompanyId == companyId && x.IsActive)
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
                var entityData = await _context.CreditNotes
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.CreditNotes.Update(entityData);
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
