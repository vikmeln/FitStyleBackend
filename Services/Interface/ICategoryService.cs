using FitStyle.Models;

namespace FitStyle.Services.Interface
{
    public interface ICategoryService
    {
        Task<Category> CreateAsync(string name);
        Task<List<Category>> GetAllAsync();
    }
}
