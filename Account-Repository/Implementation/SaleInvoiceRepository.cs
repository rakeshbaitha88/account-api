using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Account_Repository.Implementation
{
    public class SaleInvoiceRepository : ISaleInvoiceRepository
    {
        private readonly AccountDbContext _context;

        public SaleInvoiceRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(SaleInvoice request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.SaleInvoices.AddAsync(request);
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

        public async Task<int> CreateSaleInvoiceDetailsAsync(SaleInvoiceItemsDetail request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.SaleInvoiceItemsDetails.AddAsync(request);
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

        public async Task<int> UpdateAsync(SaleInvoice request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.SaleInvoices
                    .FirstOrDefaultAsync(s => s.Id == request.Id);

                if (existing == null)
                    return 0;

                existing.CustomerId = request.CustomerId;
                existing.MobileNo = request.MobileNo;
                existing.Email = request.Email;
                existing.BillingAddress = request.BillingAddress;
                existing.PlaceOfSupply = request.PlaceOfSupply;
                existing.ShippingAddress = request.ShippingAddress;
                existing.InvoiceNo = request.InvoiceNo;
                existing.InvoiceDate = request.InvoiceDate;
                existing.DueDate = request.DueDate;
                existing.Remarks = request.Remarks;
                existing.Subtotal = request.Subtotal;
                existing.VATTax15Percentage = request.VATTax15Percentage;
                existing.Discount = request.Discount;
                existing.NetAmount = request.NetAmount;
                existing.TotalDue = request.TotalDue;
                existing.CompanyId = request.CompanyId;
                existing.BranchId = request.BranchId;
                existing.ModifiedOn = request.ModifiedOn ?? DateTime.UtcNow;
                existing.ModifiedBy = request.ModifiedBy;
                existing.IsActive = request.IsActive;

                _context.SaleInvoices.Update(existing);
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

        public async Task<SaleInvoice?> GetByIdAsync(int id)
        {
            return await _context.SaleInvoices
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<SaleInvoice>> GetAllAsync(int companyId, int? branchId, Filter filter)
        {
            var query = _context.SaleInvoices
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
                var entityData = await _context.SaleInvoices
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.SaleInvoices.Update(entityData);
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
