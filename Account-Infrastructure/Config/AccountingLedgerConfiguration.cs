using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class AccountingLedgerConfiguration : IEntityTypeConfiguration<AccountingLedger>
    {
        public void Configure(EntityTypeBuilder<AccountingLedger> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
