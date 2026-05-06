using e__commerce.repository;

namespace e__commerce.unitofwork
{
    public interface IUnitOfWork
    {IProduct Products { get; }
        ICategory Categories { get; }
        IOrder Orders { get; }
        ICustomer Customers { get; }
        Task<int> CompleteAsync();
    }
}
