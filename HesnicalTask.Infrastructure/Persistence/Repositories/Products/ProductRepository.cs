using HesnicalTask.Domain.Entities.Products;
using HesnicalTask.Infrastructure.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HesnicalTask.Infrastructure.Persistence.Repositories.Products
{
    public interface IProductRepository
    {
        Task AddAsync(Product product, CancellationToken cancellationToken = default);

        IQueryable<Product> GetAllAsync();

        Task<Product?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

        void Update(Product product);

        void Delete(Product product);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
    public class ProductRepository(AppDbContext appDbContext) : IProductRepository
    {
        public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
        {
            await appDbContext.AddAsync(product, cancellationToken);
        }

        public void Delete(Product product)
        {
            appDbContext.Products.Remove(product);
        }

        public IQueryable<Product> GetAllAsync()
        {
            return appDbContext.Products.AsNoTracking().AsQueryable();
        }

        public Task<Product?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return appDbContext.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await appDbContext.SaveChangesAsync(cancellationToken);
        }

        public void Update(Product product)
        {
           appDbContext.Update(product);
        }
    }
}
