using e__commerce.Models;

namespace e__commerce.repository
{
    public interface ICustomer
    {
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer> GetByIdAsync(int id);
        Task<Customer> AddAsync(Customer cus);
        Task<Customer> UpdateAsync(Customer cus);
        Task<Customer> DeleteAsync(int id);
    }
}
