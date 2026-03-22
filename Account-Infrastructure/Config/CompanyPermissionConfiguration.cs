using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class CompanyPermissionConfiguration : IEntityTypeConfiguration<CompanyPermission>
    {
        public void Configure(EntityTypeBuilder<CompanyPermission> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
