using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Account_Data.Entities;

namespace Account_Infrastructure.Config
{
    public class NotificationTypeConfiguration : IEntityTypeConfiguration<NotificationsType>
    {
        public void Configure(EntityTypeBuilder<NotificationsType> builder)
        {
            builder
             .Property(x => x.Id)
             .UseIdentityColumn();
        }
    }
}
