using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Dto.Categories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Ecommerce.Domain.Exceptions;

namespace Ecommerce.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IApplicationDbContext _context;

        public CategoryService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken ct = default)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    IsActive = c.IsActive,
                    ProductCount = c.Products.Count
                })
                .ToListAsync(ct);
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    IsActive = c.IsActive,
                    ProductCount = c.Products.Count
                })
                .FirstOrDefaultAsync(ct);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default)
        {
            var slug = request.Slug.Trim().ToLower();

            var slugExists = await _context.Categories.AnyAsync(c => c.Slug == slug, ct);
            if (slugExists)
            {
                throw new BadRequestException($"Category with slug '{slug}' already exists.");
            }

            var category = new Category
            {
                Name = request.Name.Trim(),
                Slug = slug,
                IsActive = true
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync(ct);

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                IsActive = category.IsActive,
                ProductCount = 0
            };
        }
    }
}
