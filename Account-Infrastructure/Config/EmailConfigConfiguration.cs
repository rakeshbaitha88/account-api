using Account_Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Account_Infrastructure.Config
{
    public class EmailConfigConfiguration : IEntityTypeConfiguration<EmailConfig>
    {
        public void Configure(EntityTypeBuilder<EmailConfig> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
