using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Account_Repository.Implementation
{
    public class JournalVoucherRepository: IJournalVoucherRepository
    {
        private readonly AccountDbContext _context;

        public JournalVoucherRepository(AccountDbContext context)
        {
            _context = context;
        }

        // ============================================
        // CREATE
        // ============================================
        public async Task<int> CreateAsync(JournalVoucher entity)
        {
            _context.JournalVouchers.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        // ============================================
        // UPDATE
        // ============================================
        public async Task<int> UpdateAsync(JournalVoucher entity)
        {
            var existing = await _context.JournalVouchers
                .Include(x => x.Entries)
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
            foreach (var item in entity.Entries)
            {
                if (item.Id == 0)
                {
                    // New item
                    item.JournalVoucherId = entity.Id;
                    await _context.JournalVoucherEntries.AddAsync(item);
                }
                else
                {
                    // Existing item → update it
                    var existingItem = existing.Entries.FirstOrDefault(i => i.Id == item.Id);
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
            var incomingIds = entity.Entries
                .Where(x => x.Id > 0)
                .Select(x => x.Id)
                .ToList();

            var deleteList = existing.Entries
                .Where(x => !incomingIds.Contains(x.Id))
                .ToList();

            _context.JournalVoucherEntries.RemoveRange(deleteList);

            return await _context.SaveChangesAsync();
        }

        // ============================================
        // GET BY ID
        // ============================================
        public async Task<JournalVoucher?> GetByIdAsync(int companyId, int id)
        {
            return await _context.JournalVouchers
                .Include(x => x.Entries)
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        // ============================================
        // GET LIST
        // ============================================
        public async Task<List<JournalVoucher>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.JournalVouchers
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
                var entityData = await _context.JournalVouchers
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.JournalVouchers.Update(entityData);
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
