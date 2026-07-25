
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HesnicalTask.Infrastructure.Persistence.Repositories.Products;
using HesnicalTask.Infrastructure.Persistence.DbContexts;

namespace HesnicalTask.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddTransient<IProductRepository, ProductRepository>();

        return services;
    }
}
