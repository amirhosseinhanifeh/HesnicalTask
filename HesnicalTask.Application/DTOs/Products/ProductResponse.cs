using System;
using System.Collections.Generic;
using System.Text;

namespace HesnicalTask.Application.DTOs.Products
{
    public sealed record ProductResponse
    {
        public long Id { get; init; }

        public string Title { get; init; } = string.Empty;

        public decimal Price { get; init; }

        public int Stock { get; init; }
    }
}
