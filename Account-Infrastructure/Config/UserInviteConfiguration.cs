using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class UserInviteConfiguration : IEntityTypeConfiguration<UserInvite>
    {
        public void Configure(EntityTypeBuilder<UserInvite> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
