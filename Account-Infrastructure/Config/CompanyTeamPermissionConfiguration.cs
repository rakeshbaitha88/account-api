using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class CompanyTeamPermissionConfiguration : IEntityTypeConfiguration<CompanyTeamPermission>
    {
        public void Configure(EntityTypeBuilder<CompanyTeamPermission> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
