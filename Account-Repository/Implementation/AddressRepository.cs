using Account_Data.Entities;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Net;

namespace Account_Repository.Implementation
{
    public class AddressRepository : IAddressRepository
    {
        private readonly AccountDbContext _context;

        public AddressRepository(AccountDbContext context)
        {
            _context = context;
        }
        public async Task<int> CreateAsync(Address request, int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Addresses.AddAsync(request);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            return 1;
        }

        public async Task<int> UpdateAsync(Address request, int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var address = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == request.CompanyId);

                if (address == null)
                    throw new KeyNotFoundException($"Address with Id {request.Id} and CompanyId {request.CompanyId} not found.");

                // Update fields
                address.Type = request.Type;
                address.AddressLine1 = request.AddressLine1;
                address.AddressLine2 = request.AddressLine2;
                address.Pincode = request.Pincode;
                address.City = request.City;
                address.State = request.State;
                address.Country = request.Country;
                address.VatCode = request.VatCode;
                address.ModifiedBy = userId;
                address.ModifiedOn = DateTime.UtcNow;

                _context.Addresses.Update(address);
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

        public async Task<List<Address?>> GetAddressAsync(int? id, int companyId)
        {
            IQueryable<Address> query = _context.Addresses.AsNoTracking()
                .Where(a => a.CompanyId == companyId);

            if (id.HasValue)
                query = query.Where(a => a.Id == id.Value);

            return await query.ToListAsync();
        }
    }
}
