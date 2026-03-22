
using Account_Data.Entities;
using Account_Data.Model;
using Account_Infrastructure;
using Account_Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Account_Repository.Implementation
{
    public class CompanyPermissionRepository : ICompanyPermissionRepository
    {
        private readonly AccountDbContext _context;

        public CompanyPermissionRepository(AccountDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CompanyPermission>> GetAllAsync(int companyId, string name, string module, int userId, Filter filter)
        {
            var query = _context.CompanyPermissions
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.Name.Contains(name));

            if (!string.IsNullOrWhiteSpace(module))
                query = query.Where(p => p.Module == module);

            var permissions = await query
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
            return permissions;
        }

    }

}
