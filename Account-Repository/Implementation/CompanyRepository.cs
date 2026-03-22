using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Account_Repository.Implementation
{
    public class CompanyRepository: ICompanyRepository
    {
        private readonly AccountDbContext _context;

        public CompanyRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Company company, int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Companies.AddAsync(company);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return company.Id;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> UpdateAsync(Company company, int companyId, int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
                if (existing == null)
                    throw new KeyNotFoundException($"Company with Id {companyId} not found.");

                existing.CompanyName = company.CompanyName;
                existing.Address = company.Address;
                existing.Country = company.Country;
                existing.State = company.State;
                existing.District = company.District;
                existing.Pincode = company.Pincode;
                existing.ContactNumber = company.ContactNumber;
                existing.Email = company.Email;
                existing.Website = company.Website;
                existing.MSMENumber = company.MSMENumber;
                existing.CompanyCIN = company.CompanyCIN;
                existing.RegistrationType = company.RegistrationType;
                existing.CurrencySymbol = company.CurrencySymbol;
                existing.GSTNumber = company.GSTNumber;
                existing.PanNumber = company.PanNumber;
                existing.CompanyLogo = company.CompanyLogo;
                existing.AuthorizedSign = company.AuthorizedSign;

                _context.Companies.Update(existing);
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

        public async Task<Company?> GetCompanyAsync(int companyId)
        {
            return await _context.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == companyId);
        }

        public async Task<IEnumerable<Company>> GetCompanyListAsync(Filter filter)
        {
            return await _context.Companies
                .AsNoTracking()
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }
    }
}
