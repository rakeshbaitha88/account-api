using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Account_Repository.Implementation
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AccountDbContext _context;

        public CustomerRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Customer request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Customers.AddAsync(request);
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

        public async Task<int> UpdateAsync(Customer request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.Customers
                    .FirstOrDefaultAsync(s => s.Id == request.Id);

                if (existing == null)
                    return 0;
                existing.Type = request.Type;
                existing.Email = request.Email;
                existing.CompanyId = request.CompanyId;
                existing.BranchId = request.BranchId;
                existing.FirstName = request.FirstName;
                existing.LastName = request.LastName;
                existing.Email = request.Email;
                existing.PhoneNo = request.PhoneNo;
                existing.Address = request.Address;
                existing.Country = request.Country;
                existing.District = request.District;
                existing.Pincode = request.Pincode;
                existing.State = request.State;
                existing.Gstin = request.Gstin;
                existing.OpenBalance = request.OpenBalance;
                existing.DueBalance = request.DueBalance;
                existing.GstTwoDigit = request.GstTwoDigit;
                existing.PanNumber = request.PanNumber;
                existing.DateOfBirth = request.DateOfBirth;
                existing.Anniversary = request.Anniversary;

                existing.ModifiedOn = request.ModifiedOn ?? DateTime.UtcNow;
                existing.ModifiedBy = request.ModifiedBy;
                existing.IsActive = request.IsActive;

                _context.Customers.Update(existing);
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

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Customer>> GetAllAsync(Filter filter, int companyId, int? branchId = null)
        {
            var query = _context.Customers
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId);

            if (branchId.HasValue)
                query = query.Where(s => s.BranchId == branchId.Value);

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
                var entityData = await _context.Customers
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.Customers.Update(entityData);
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
