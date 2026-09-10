using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Application.Dto.Categories;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
        Task<CategoryDto?> GetCategoryByIdAsync(int id, CancellationToken ct = default);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default);
    }
}
