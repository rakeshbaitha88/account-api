
using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;

namespace Account_Repository.Implementation
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AccountDbContext _context;

        public RoleRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Role role)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return role.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> UpdateAsync(Role role)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.Roles
                    .FirstOrDefaultAsync(r => r.Id == role.Id && r.CompanyId == role.CompanyId);

                if (existing == null)
                    return 0;

                existing.Name = role.Name;
                existing.CanView = role.CanView;
                existing.CanEdit = role.CanEdit;
                existing.CanAdd = role.CanAdd;
                existing.CanDelete = role.CanDelete;
                existing.ModifiedBy = role.ModifiedBy;
                existing.ModifiedOn = role.ModifiedOn;

                _context.Roles.Update(existing);
                var affected = await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return affected;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Role?> GetRoleAsync(int companyId, int roleId)
        {
            return await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == roleId && r.CompanyId == companyId);
        }

        public async Task<IEnumerable<Role>> GetRoleListAsync(int companyId, Filter filter)
        {
            return await _context.Roles
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<Module>> GetModuleListAsync(int companyId, Filter filter)
        {
            return await _context.Modules
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId)
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

        public async Task<int> CreateRolePermissionAsync(RoleModulePermission req)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.RoleModulePermissions.AddAsync(req);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return req.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> DeleteRolePermissionAsync(int id, int updatedBy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.RoleModulePermissions
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (existing == null)
                    return 0;

                existing.IsActive = false;
                existing.ModifiedBy = updatedBy;
                existing.ModifiedOn = DateTime.UtcNow;

                _context.RoleModulePermissions.Update(existing);
                var affected = await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return affected;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<RoleModulePermission>> GetRoleModulePermissionAsync(int companyId, Filter filter)
        {
            return await _context.RoleModulePermissions
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId)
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
                var entityData = await _context.RoleModulePermissions
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId);

                if (entityData == null)
                    throw new KeyNotFoundException($"Data with Id {id} and CompanyId {companyId} not found.");

                // Update fields
                entityData.IsActive = false;
                entityData.ModifiedOn = DateTime.UtcNow;
                entityData.ModifiedBy = deletedBy;

                // Save changes
                _context.RoleModulePermissions.Update(entityData);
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
