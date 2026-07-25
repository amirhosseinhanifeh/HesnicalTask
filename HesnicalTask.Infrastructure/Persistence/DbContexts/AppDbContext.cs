using HesnicalTask.Domain.Entities.Payments;
using HesnicalTask.Domain.Entities.Products;
using HesnicalTask.Domain.Entities.Reservation;
using HesnicalTask.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace HesnicalTask.Infrastructure.Persistence.DbContexts;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Subscription> Subscriptions=> Set<Subscription>();
    public DbSet<Wallet> Wallets => Set<Wallet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);


    }
}
