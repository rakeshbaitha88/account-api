using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;

namespace Account_Repository.Implementation
{
    public class StockGroupRepository : IStockGroupRepository
    {
        private readonly AccountDbContext _context;

        public StockGroupRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(StockGroup request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {

                await _context.StockGroups.AddAsync(request);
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

        public async Task<int> UpdateAsync(StockGroup request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.StockGroups
                    .FirstOrDefaultAsync(sg => sg.Id == request.Id);

                if (existing == null)
                    return 0;

                existing.Name = request.Name;
                existing.Under = request.Under;
                existing.ModifiedOn = request.ModifiedOn ?? DateTime.UtcNow;
                existing.ModifiedBy = request.ModifiedBy;

                _context.StockGroups.Update(existing);
                var affectedRows = await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return affectedRows;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<StockGroup>> GetAsync(int? id, int companyId, int? branchId, Filter filter)
        {
            var query = _context.StockGroups
                .AsNoTracking()
                .Where(sg => sg.CompanyId == companyId);

            if (id.HasValue)
                query = query.Where(sg => sg.Id == id.Value);

            if (branchId.HasValue)
                query = query.Where(sg => sg.BranchId == branchId.Value);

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
                var entityData = await _context.StockGroups
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.StockGroups.Update(entityData);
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
