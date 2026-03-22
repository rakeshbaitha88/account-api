using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;

namespace Account_Repository.Implementation
{
    public class UnitRepository : IUnitRepository
    {
        private readonly AccountDbContext _context;

        public UnitRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Unit request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Units.AddAsync(request);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return request.Id; // Assuming Id is auto-generated PK
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> UpdateAsync(Unit request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.Units
                    .FirstOrDefaultAsync(u => u.Id == request.Id);

                if (existing == null)
                    return 0;

                existing.Name = request.Name;
                existing.ModifiedOn = request.ModifiedOn ?? DateTime.UtcNow;
                existing.ModifiedBy = request.ModifiedBy;

                _context.Units.Update(existing);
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

        public async Task<IEnumerable<Unit>> GetAsync(int? id, int companyId, int? branchId, Filter filter)
        {
            var query = _context.Units
                .AsNoTracking()
                .Where(u => u.CompanyId == companyId);

            if (id.HasValue)
                query = query.Where(u => u.Id == id.Value);

            if (branchId.HasValue)
                query = query.Where(u => u.BranchId == branchId.Value);

            return await query
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }
    }
}
