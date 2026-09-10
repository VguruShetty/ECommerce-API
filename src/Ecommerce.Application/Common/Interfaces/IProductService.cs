using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Dto.Products;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface IProductService
    {
        Task<PagedResult<ProductDto>> GetProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default);
        Task<ProductDto?> GetProductByIdAsync(Guid id, CancellationToken ct = default);
        Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default);
    }
    public record CreateProductRequest(
    string Name,
    string? Description, // Nullable allows null or omitting it in JSON
    string Sku,
    decimal Price,
    int StockQuantity,
    int CategoryId,
    string? ImageUrl
);
}
