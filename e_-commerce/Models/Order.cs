using System.ComponentModel.DataAnnotations.Schema;

namespace e__commerce.Models
{
    public class Order:Model
    {
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        public string ?Status { get; set; }
        public Customer ?Customer { get; set; }

    }
}
