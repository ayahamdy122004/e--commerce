
using Microsoft.EntityFrameworkCore;
namespace e__commerce.Models
{
    public class Customer:Model
    {
        public string? Email { get; set; }
        public string Phone { get; set; }
        public List<Order> ?Orders { get; set; }

        public string? Address { get; set; } = null;

    }
}
