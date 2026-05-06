using e__commerce.Models;
using e__commerce.repository;
using Microsoft.EntityFrameworkCore;
namespace e__commerce.RepositoryClass
{
    public class CustomerRepository:ICustomer
    {
        private readonly AppDbContext context;
        public CustomerRepository(AppDbContext context) => this.context = context;

        public async Task<Customer> AddAsync(Customer cat)
        {
            await context.Customers.AddAsync(cat);
            await context.SaveChangesAsync();
            return cat;
        }



        public async Task<Customer> DeleteAsync(int id)
        {
            var c = await context.Customers.FindAsync(id);
            if (c != null)
            {
                context.Customers.Remove(c);
                await context.SaveChangesAsync();
            }
            return c;
        }



        public async Task<IEnumerable<Customer>> GetAllAsync() => await context.Customers.ToListAsync();


        public async Task<Customer> GetByIdAsync(int id) =>
       await context.Customers.FindAsync(id);


        public async Task<Customer> UpdateAsync(Customer cat)
        {
            context.Customers.Update(cat);
            await context.SaveChangesAsync();
            return cat;
        }

    }
}
