using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
