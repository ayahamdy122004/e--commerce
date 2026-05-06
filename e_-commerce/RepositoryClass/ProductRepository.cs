using e__commerce.Models;
using e__commerce.repository;
using Microsoft.EntityFrameworkCore;

namespace e__commerce.RepositoryClass
{
    public class ProductRepository:IProduct
    {
        private readonly AppDbContext context;
        public ProductRepository(AppDbContext context) => this.context = context;

        public async Task<Product> AddAsync(Product cat)
        {
            await context.Products.AddAsync(cat);
            await context.SaveChangesAsync();
            return cat;
        }



        public async Task<Product> DeleteAsync(int id)
        {
            var c = await context.Products.FindAsync(id);
            if (c != null)
            {
                context.Products.Remove(c);
                await context.SaveChangesAsync();
            }
            return c;
        }



        public async Task<IEnumerable<Product>> GetAllAsync() => await context.Products.ToListAsync();


        public async Task<Product> GetByIdAsync(int id) =>
       await context.Products.FindAsync(id);


        public async Task<Product> UpdateAsync(Product cat)
        {
            context.Products.Update(cat);
            await context.SaveChangesAsync();
            return cat;
        }

    }
}
