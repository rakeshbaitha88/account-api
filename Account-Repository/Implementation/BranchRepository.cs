using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace Account_Repository.Implementation
{
    public class BranchRepository : IBranchRepository
    {
        private readonly AccountDbContext _context;

        public BranchRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Branch request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Branches.AddAsync(request);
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

        public async Task<int> UpdateAsync(Branch request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var branch = await _context.Branches
                    .FirstOrDefaultAsync(b => b.Id == request.Id && b.CompanyId == request.CompanyId);

                if (branch == null)
                    throw new KeyNotFoundException($"Branch with Id {request.Id} and CompanyId {request.CompanyId} not found.");

                branch.BranchName = request.BranchName;
                branch.Address = request.Address;
                branch.Country = request.Country;
                branch.State = request.State;
                branch.District = request.District;
                branch.Pincode = request.Pincode;
                branch.ContactNumber = request.ContactNumber;
                branch.Email = request.Email;
                branch.ModifiedOn = DateTime.UtcNow;
                branch.ModifiedBy = request.ModifiedBy;

                _context.Branches.Update(branch);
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

        public async Task<Branch?> GetAsync(int id)
        {
            return await _context.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Branch>> GetListAsync(int companyId, Filter filter)
        {
            return await _context.Branches
                .AsNoTracking()
                .Where(b => b.CompanyId == companyId)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

    }
}
