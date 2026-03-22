using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Account_Repository.Implementation
{
    public class AccountingGroupRepository: IAccountingGroupRepository
    {
        private readonly AccountDbContext _context;

        public AccountingGroupRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> Create(AccountingGroup reqest)
        {
            await _context.AccountingGroups.AddAsync(reqest);
            await _context.SaveChangesAsync();
            return reqest.Id;
        }
        public async Task<int> Update(AccountingGroup request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing address
                var entityData = await _context.AccountingGroups
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == request.CompanyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Accounting Group with Id {request.Id} and CompanyId {request.CompanyId} not found.");

                // Update fields
                entityData.Account = request.Account;
                entityData.Name = request.Name;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = request.ModifiedBy;

                // Save changes
                _context.AccountingGroups.Update(entityData);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return 1;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<IEnumerable<AccountingGroup>> Get(int? id, int companyId, int? branchId, Filter filter)
        {
            var query = _context.AccountingGroups.Where(x => x.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(x => x.Id == id.Value);

            query = query.Where(x => x.CompanyId == companyId);

            if (branchId.HasValue)
                query = query.Where(x => x.BranchId == branchId.Value);

            return await query
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        public async Task Deleted(int? id, int companyId, int deletedBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing data
                var entityData = await _context.AccountingGroups
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Accounting Group with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.AccountingGroups.Update(entityData);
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
