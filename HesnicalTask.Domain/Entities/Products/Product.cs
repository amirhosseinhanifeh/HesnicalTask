using System;
using System.Collections.Generic;
using System.Text;

namespace HesnicalTask.Domain.Entities.Products
{
    public class Product : BaseEntity<long>
    {
        public string Title { get; private set; } = default!;

        public decimal Price { get; private set; }

        public int Stock { get; private set; }

        public DateTime CreatedAt { get; private set; }

        private Product()
        {
        }

        public Product(string title, decimal price, int stock)
        {
            Title = title;
            Price = price;
            Stock = stock;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string title, decimal price, int stock)
        {
            Title = title;
            Price = price;
            Stock = stock;
        }

    }

}
