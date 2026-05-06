using e__commerce.Models;

namespace e__commerce.repository
{
    public interface IProduct
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task<Product> AddAsync(Product pro);
        Task<Product> UpdateAsync(Product pro);
        Task<Product> DeleteAsync(int id);
    }
}
