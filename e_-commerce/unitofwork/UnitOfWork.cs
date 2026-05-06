using e__commerce.Models;
using e__commerce.repository;
using e__commerce.RepositoryClass;
using Microsoft.EntityFrameworkCore;

namespace e__commerce.unitofwork
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly AppDbContext context;
        public UnitOfWork(AppDbContext context, IProduct product, ICategory category, IOrder order,ICustomer custumer)
        {
            this.context = context;
            Products = product;
            Categories = category;
            Orders = order;
            Customers = custumer;   
        }
        public IProduct Products { get; }

        public ICategory Categories { get; }


        public IOrder Orders { get; }


        public ICustomer Customers { get; }


        public async Task<int> CompleteAsync()
        {
          return await context.SaveChangesAsync();
        }
    }
}
