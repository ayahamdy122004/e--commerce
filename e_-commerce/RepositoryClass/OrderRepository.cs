using e__commerce.Models;
using e__commerce.repository;
using Microsoft.EntityFrameworkCore;

namespace e__commerce.RepositoryClass
{
    public class OrderRepository:IOrder
    {
        private readonly AppDbContext context;
        public OrderRepository(AppDbContext context) => this.context = context;

        public async Task<Order> AddAsync(Order cat)
        {
            await context.Orders.AddAsync(cat);
            await context.SaveChangesAsync();
            return cat;
        }



        public async Task<Order> DeleteAsync(int id)
        {
            var c = await context.Orders.FindAsync(id);
            if (c != null)
            {
                context.Orders.Remove(c);
                await context.SaveChangesAsync();
            }
            return c;
        }



        public async Task<IEnumerable<Order>> GetAllAsync() => await context.Orders.ToListAsync();


        public async Task<Order> GetByIdAsync(int id) =>
       await context.Orders.FindAsync(id);


        public async Task<Order> UpdateAsync(Order cat)
        {
            context.Orders.Update(cat);
            await context.SaveChangesAsync();
            return cat;
        }

    }
}
