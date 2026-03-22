using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class CompanyTeamConfiguration : IEntityTypeConfiguration<CompanyTeam>
    {
        public void Configure(EntityTypeBuilder<CompanyTeam> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
