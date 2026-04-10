using FitStyle.Models;
using FitStyle.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace FitStyle.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AuthDbContext _context;

        public CategoryService(AuthDbContext context)
        {
            _context = context;
        }

        public async Task<Category> CreateAsync(string name)
        {
            var exists = await _context.Categories.AnyAsync(c => c.Name == name);
            if (exists)
                throw new Exception("Категория уже существует");
            var category = new Category
            {
                Name = name
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }
    }
}
