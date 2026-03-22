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
    public class StockItemRepository: IStockItemRepository
    {
        private readonly AccountDbContext _context;

        public StockItemRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(StockItem request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.StockItems.AddAsync(request);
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

        public async Task<int> UpdateAsync(StockItem request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.StockItems
                    .FirstOrDefaultAsync(s => s.Id == request.Id);

                if (existing == null)
                    return 0;

                // ---- Correct Mapping ----
                existing.StockType = request.StockType;
                existing.Name = request.Name;
                existing.Under = request.Under;
                existing.Unit = request.Unit;
                existing.SecondaryUnit = request.SecondaryUnit;
                existing.ConversionRates = request.ConversionRates;
                existing.HSNCode = request.HSNCode;
                existing.Barcode = request.Barcode;
                existing.SKUGoodsCode = request.SKUGoodsCode;
                existing.OpeningStockQty = request.OpeningStockQty;
                existing.OpeningStockValue = request.OpeningStockValue;
                existing.MRP = request.MRP;
                existing.PurchasePrice = request.PurchasePrice;
                existing.SalesPrice = request.SalesPrice;
                existing.GSTRate = request.GSTRate;
                existing.Type = request.Type;
                existing.Cess = request.Cess;

                // ---- BaseEntity Fields ----
                existing.CompanyId = request.CompanyId;
                existing.BranchId = request.BranchId;
                existing.ModifiedOn = request.ModifiedOn ?? DateTime.UtcNow;
                existing.ModifiedBy = request.ModifiedBy;
                existing.IsActive = request.IsActive;

                _context.StockItems.Update(existing);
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

        public async Task<StockItem?> GetByIdAsync(int id)
        {
            return await _context.StockItems
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<StockItem>> GetAllAsync(int companyId, int? branchId, Filter filter)
        {
            var query = _context.StockItems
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
                var entityData = await _context.StockItems
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.StockItems.Update(entityData);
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
