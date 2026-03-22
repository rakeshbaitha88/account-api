using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class AccountingGroupConfiguration : IEntityTypeConfiguration<AccountingGroup>
    {
        public void Configure(EntityTypeBuilder<AccountingGroup> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
