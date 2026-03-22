using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class URLConfigConfiguration : IEntityTypeConfiguration<URLConfig>
    {
        public void Configure(EntityTypeBuilder<URLConfig> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
