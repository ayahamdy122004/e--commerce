using e__commerce.Models;

namespace e__commerce.repository
{
    public interface ICategory
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(int id);
        Task<Category> AddAsync(Category cat);
        Task<Category> UpdateAsync(Category cat); 
        Task<Category> DeleteAsync(int id);

    }
}
