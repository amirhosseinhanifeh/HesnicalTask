namespace HesnicalTask.Application.DTOs.Products
{
    public sealed record CreateProductRequest(string Title, int Stock, int Price);
    public sealed record UpdateProductRequest(string Title, int Stock, int Price);
}
