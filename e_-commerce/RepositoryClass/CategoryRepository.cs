using e__commerce.Models;
using e__commerce.repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace e__commerce.RepositoryClass
{
    public class CategoryRepository : ICategory
    {
        private readonly AppDbContext context;
        public CategoryRepository(AppDbContext context )  => this.context = context;

      public async Task<Category> AddAsync(Category cat)
        {
            await context.Categories.AddAsync(cat);
           // await context.SaveChangesAsync();
            return cat;
        }


 
        public async Task<Category> DeleteAsync(int id)
        {
            var c = await context.Categories.FindAsync(id);
            if (c != null)
            {
                context.Categories.Remove(c);
              //  await context.SaveChangesAsync();
            }
            return c;
        }



        public async Task<IEnumerable<Category>> GetAllAsync()=>await context.Categories.ToListAsync();
      

        public async Task<Category> GetByIdAsync(int id)=>
     await context.Categories.FindAsync(id);


        public async Task<Category> UpdateAsync(Category cat)
        {
            context.Categories.Update(cat);
           // await context.SaveChangesAsync();
            return cat;
        }

    }
}
