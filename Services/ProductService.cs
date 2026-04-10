using Microsoft.EntityFrameworkCore;
using FitStyle.DTOs.Product;
using FitStyle.Exceptions;
using FitStyle.Models;
using FitStyle.Services.Interface;

namespace FitStyle.Services
{
    public class ProductService : IProductService
    {
        private readonly AuthDbContext _context;

        public ProductService(AuthDbContext context)
        {
            _context = context;
        }

        public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId,
                Gender = dto.Gender,
                Variants = dto.Variants.Select(v => new ProductVariant
                {
                    Size = v.Size,
                    Color = v.Color,
                    Price = v.Price,
                    Stock = v.Stock,
                    IsActive = true
                }).ToList()
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return await GetByIdAsync(product.Id);
        }

        public async Task<ProductResponseDto> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                throw new NotFoundException("Товар не найден");
            if (dto.Name != null)
                product.Name = dto.Name;
            if (dto.Description != null)
                product.Description = dto.Description;
            if (dto.ImageUrl != null)
                product.ImageUrl = dto.ImageUrl;
            if (dto.CategoryId.HasValue)
                product.CategoryId = dto.CategoryId.Value;
            if (dto.Gender.HasValue)
                product.Gender = dto.Gender.Value;
            if (dto.Variants != null)
            {
                foreach (var v in dto.Variants)
                {
                    if (v.Id.HasValue)
                    {
                        var existing = product.Variants.FirstOrDefault(x => x.Id == v.Id.Value);
                        if (existing == null)
                            throw new NotFoundException($"Вариант с ID {v.Id} не найден");
                        if (v.Size != null)
                            existing.Size = v.Size;
                        if (v.Color != null)
                            existing.Color = v.Color;
                        if (v.Price.HasValue)
                            existing.Price = v.Price.Value;
                        if (v.Stock.HasValue)
                            existing.Stock = v.Stock.Value;
                        if (v.IsActive.HasValue)
                            existing.IsActive = v.IsActive.Value;
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(v.Size) || string.IsNullOrWhiteSpace(v.Color) || !v.Price.HasValue || !v.Stock.HasValue)
                        {
                            throw new ConflictException("Для нового варианта нужны Size, Color, Price и Stock");
                        }
                        product.Variants.Add(new ProductVariant
                        {
                            Size = v.Size,
                            Color = v.Color,
                            Price = v.Price.Value,
                            Stock = v.Stock.Value,
                            IsActive = v.IsActive ?? true
                        });
                    }
                }
            }
            await _context.SaveChangesAsync();
            return await GetByIdAsync(product.Id);
        }

        public async Task DeactivateAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                throw new NotFoundException("Товар не найден");
            foreach (var variant in product.Variants)
            {
                variant.IsActive = false;
            }
            await _context.SaveChangesAsync();
        }

        public async Task ActivateAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                throw new NotFoundException("Товар не найден");
            foreach (var variant in product.Variants)
            {
                variant.IsActive = true;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<PagedResult<ProductResponseDto>> GetActiveAsync(ProductQueryParameters parameters, bool includeInactive)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .AsQueryable();
            if (!includeInactive)
            {
                query = query.Where(p => p.Variants.Any(v => v.IsActive));
            }
            if (!string.IsNullOrWhiteSpace(parameters.Search))
                query = query.Where(p => p.Name.ToLower().Contains(parameters.Search.ToLower()));
            if (!string.IsNullOrWhiteSpace(parameters.Category))
            {
                var category = parameters.Category.ToLower();
                query = query.Where(p => p.Category.Name.ToLower() == category);
            }
            if (parameters.Gender.HasValue)
                query = query.Where(p => p.Gender == parameters.Gender.Value);
            if (!string.IsNullOrWhiteSpace(parameters.Size))
            {
                var size = parameters.Size.ToLower();
                query = query.Where(p =>
                    p.Variants.Any(v =>
                        v.Size.ToLower() == size && (includeInactive || v.IsActive)));
            }
            if (!string.IsNullOrWhiteSpace(parameters.Color))
            {
                var color = parameters.Color.ToLower();
                query = query.Where(p =>
                    p.Variants.Any(v =>
                        v.Color.ToLower() == color && (includeInactive || v.IsActive)));
            }
            if (parameters.MinPrice.HasValue)
                query = query.Where(p =>
                    p.Variants.Any(v =>
                        v.Price >= parameters.MinPrice.Value &&
                        (includeInactive || v.IsActive)));

            if (parameters.MaxPrice.HasValue)
                query = query.Where(p =>
                    p.Variants.Any(v =>
                        v.Price <= parameters.MaxPrice.Value &&
                        (includeInactive || v.IsActive)));
            var totalCount = await query.CountAsync();
            var items = await query
            .OrderByDescending(p => p.Id)
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                Category = p.Category.Name,
                Gender = p.Gender.ToString(),   
                Variants = p.Variants
                    .Where(v => includeInactive || v.IsActive)
                    .Select(v => new VariantResponseDto
                    {
                        Id = v.Id,
                        Size = v.Size,
                        Color = v.Color,
                        Price = v.Price,
                        Stock = v.Stock,
                        IsActive = v.IsActive
                    })
                    .ToList()
            })
            .ToListAsync();
            return new PagedResult<ProductResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
        }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id && p.Variants.Any(v => v.IsActive));

            if (product == null)
                throw new NotFoundException("Товар не найден");

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Category = product.Category.Name,
                Gender = product.Gender.ToString(),
                Variants = product.Variants
                    .Where(v => v.IsActive)
                    .Select(v => new VariantResponseDto
                    {
                        Id = v.Id,
                        Size = v.Size,
                        Color = v.Color,
                        Price = v.Price,
                        Stock = v.Stock
                    }).ToList()
            };
        }

        public async Task<List<AdminProductResponseDto>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .Select(p => new AdminProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    Category = p.Category.Name,
                    Gender = p.Gender.ToString(),
                    IsActive = p.Variants.Any(v => v.IsActive),
                    Variants = p.Variants.Select(v => new VariantResponseDto
                    {
                        Id = v.Id,
                        Size = v.Size,
                        Color = v.Color,
                        Price = v.Price,
                        Stock = v.Stock
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<AdminProductResponseDto> GetByIdForAdminAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                throw new NotFoundException("Товар не найден");
            return new AdminProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Category = product.Category.Name,
                Gender = product.Gender.ToString(),
                IsActive = product.Variants.Any(v => v.IsActive),
                Variants = product.Variants.Select(v => new VariantResponseDto
                {
                    Id = v.Id,
                    Size = v.Size,
                    Color = v.Color,
                    Price = v.Price,
                    Stock = v.Stock
                }).ToList()
            };
        }

        public async Task<PagedResult<AdminProductResponseDto>> GetAllPagedAsync(ProductQueryParameters parameters)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .AsQueryable();
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(p => p.Id)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .Select(p => new AdminProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    Category = p.Category.Name,
                    Gender = p.Gender.ToString(),
                    IsActive = p.Variants.Any(v => v.IsActive),
                    Variants = p.Variants.Select(v => new VariantResponseDto
                    {
                        Id = v.Id,
                        Size = v.Size,
                        Color = v.Color,
                        Price = v.Price,
                        Stock = v.Stock
                    }).ToList()
                })
                .ToListAsync();

            return new PagedResult<AdminProductResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
        }
    }
}