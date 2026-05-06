using e__commerce.Models;

namespace e__commerce.repository
{
    public interface IOrder
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order> GetByIdAsync(int id);
        Task<Order> AddAsync(Order or);
        Task<Order> UpdateAsync(Order or);
        Task<Order> DeleteAsync(int id);
    }
}
