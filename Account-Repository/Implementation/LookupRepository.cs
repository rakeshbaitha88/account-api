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
    public class LookupRepository : ILookupRepository
    {
        private readonly AccountDbContext _context;

        public LookupRepository(AccountDbContext context)
        {
            _context = context;
        }

        // ============================================
        // CREATE
        // ============================================
        public async Task<int> CreateStockTypeAsync(StockType request)
        {
            _context.StockTypes.Add(request);
            await _context.SaveChangesAsync();
            return request.Id;
        }

        // ============================================
        // UPDATE
        // ============================================
        public async Task<int> UpdateStockTypeAsync(StockType request)
        {
            var existing = await _context.StockTypes
                .FirstOrDefaultAsync(x =>
                    x.Id == request.Id &&
                    x.CompanyId == request.CompanyId &&
                    x.BranchId == request.BranchId);

            if (existing == null)
                return 0;

            // ------------------------------------------
            // Retain metadata
            // ------------------------------------------
            request.CreatedOn = existing.CreatedOn;
            request.CreatedBy = existing.CreatedBy;
            request.IsActive = existing.IsActive;

            // Update main entity
            _context.Entry(existing).CurrentValues.SetValues(request);           

            return await _context.SaveChangesAsync();
        }

        // ============================================
        // GET BY ID
        // ============================================
        public async Task<StockType?> GetByIdStockTypeAsync(int companyId, int id)
        {
            return await _context.StockTypes.AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        // ============================================
        // GET LIST
        // ============================================
        public async Task<List<StockType>> GetListStockTypeAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.StockTypes.AsNoTracking()
                .Where(x =>
                    x.CompanyId == companyId &&
                    x.BranchId == branchId &&
                    x.IsActive)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task DeleteStockType(int? id, int companyId, int deletedBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing data
                var entityData = await _context.StockTypes
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.StockTypes.Update(entityData);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }



        // ============================================
        // CREATE
        // ============================================
        public async Task<int> CreatePurchaseTypeAsync(PurchaseType request)
        {
            _context.PurchaseTypes.Add(request);
            await _context.SaveChangesAsync();
            return request.Id;
        }

        // ============================================
        // UPDATE
        // ============================================
        public async Task<int> UpdatePurchaseTypeAsync(PurchaseType request)
        {
            var existing = await _context.PurchaseTypes
                .FirstOrDefaultAsync(x =>
                    x.Id == request.Id &&
                    x.CompanyId == request.CompanyId &&
                    x.BranchId == request.BranchId);

            if (existing == null)
                return 0;

            // ------------------------------------------
            // Retain metadata
            // ------------------------------------------
            request.CreatedOn = existing.CreatedOn;
            request.CreatedBy = existing.CreatedBy;
            request.IsActive = existing.IsActive;

            // Update main entity
            _context.Entry(existing).CurrentValues.SetValues(request);

            return await _context.SaveChangesAsync();
        }

        // ============================================
        // GET BY ID
        // ============================================
        public async Task<PurchaseType?> GetByIdPurchaseTypeAsync(int companyId, int id)
        {
            return await _context.PurchaseTypes.AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        // ============================================
        // GET LIST
        // ============================================
        public async Task<List<PurchaseType>> GetListPurchaseTypeAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.PurchaseTypes.AsNoTracking()
                .Where(x =>
                    x.CompanyId == companyId &&
                    x.BranchId == branchId &&
                    x.IsActive)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task DeletePurchaseType(int? id, int companyId, int deletedBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing data
                var entityData = await _context.PurchaseTypes
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.PurchaseTypes.Update(entityData);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // ============================================
        // CREATE
        // ============================================
        public async Task<int> CreateCategoryAsync(Category request)
        {
            _context.Categories.Add(request);
            await _context.SaveChangesAsync();
            return request.Id;
        }

        // ============================================
        // UPDATE
        // ============================================
        public async Task<int> UpdateCategoryAsync(Category request)
        {
            var existing = await _context.Categories
                .FirstOrDefaultAsync(x =>
                    x.Id == request.Id &&
                    x.CompanyId == request.CompanyId &&
                    x.BranchId == request.BranchId);

            if (existing == null)
                return 0;

            // ------------------------------------------
            // Retain metadata
            // ------------------------------------------
            request.CreatedOn = existing.CreatedOn;
            request.CreatedBy = existing.CreatedBy;
            request.IsActive = existing.IsActive;

            // Update main entity
            _context.Entry(existing).CurrentValues.SetValues(request);

            return await _context.SaveChangesAsync();
        }

        // ============================================
        // GET BY ID
        // ============================================
        public async Task<Category?> GetByIdCategoryAsync(int companyId, int id)
        {
            return await _context.Categories.AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.Id == id &&
                    x.IsActive);
        }

        // ============================================
        // GET LIST
        // ============================================
        public async Task<List<Category>> GetListCategoryAsync(int companyId, int? branchId, Filter filter)
        {
            return await _context.Categories.AsNoTracking()
                .Where(x =>
                    x.CompanyId == companyId &&
                    x.BranchId == branchId &&
                    x.IsActive)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task DeleteCategory(int? id, int companyId, int deletedBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing data
                var entityData = await _context.Categories
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.Categories.Update(entityData);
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
