using HesnicalTask.Domain.Entities.Products;
using HesnicalTask.Domain.Entities.Reservation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;
using System.Timers;


namespace HesnicalTask.Infrastructure.Configurations.Products
{
    public class SeatConfiguration : IEntityTypeConfiguration<Seat>
    {
        public void Configure(EntityTypeBuilder<Seat> builder)
        {
            builder.ToTable("Seats");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasData(new Seat
            {
                Id = 1,
                IsReserved = false,
                IsVip = true,

            });
        }
    }
}
