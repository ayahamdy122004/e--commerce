using Microsoft.EntityFrameworkCore;
using e__commerce;
using System.ComponentModel.DataAnnotations.Schema;
namespace e__commerce.Models
{
    public class Category:Model
    {
        public string? Description {  get; set; }
      public List<Product> ?Products {  get; set; }
    }
}
