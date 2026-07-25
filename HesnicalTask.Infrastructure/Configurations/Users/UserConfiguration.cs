using HesnicalTask.Domain.Entities.Payments;
using HesnicalTask.Domain.Entities.Products;
using HesnicalTask.Domain.Entities.Reservation;
using HesnicalTask.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace HesnicalTask.Infrastructure.Configurations.Products
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Subscription)
                .WithMany(x => x.Buyers)
                .HasForeignKey(x => x.SubscriptionId);

            builder.HasMany(x => x.Subscriptions)
                .WithMany(x => x.Users)
                .UsingEntity("UserSubscriptions");

            builder.HasData(new User
            {
                Id = 1,
                Name ="امیرحسین حنیفه",
            });
        }
    }

    public class SubScriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.ToTable("Subscriptions");

            builder.HasKey(x => x.Id);


            builder.HasData(new Subscription
            {
                Id = 1,
                Name="اشتراک طلایی",
            });
        }
    }
}
