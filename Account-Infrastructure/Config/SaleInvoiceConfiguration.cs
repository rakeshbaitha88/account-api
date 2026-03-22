using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class SaleInvoiceConfiguration : IEntityTypeConfiguration<SaleInvoice>
    {
        public void Configure(EntityTypeBuilder<SaleInvoice> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
