using e__commerce.Models;
using e__commerce.repository;
using e__commerce.unitofwork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace e__commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork unitofwork;
        public ProductsController(IUnitOfWork unitofwork) => this.unitofwork = unitofwork;
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var cats = await unitofwork.Products.GetAllAsync();
            return Ok(cats);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var cats = await unitofwork.Products.GetByIdAsync(id);
            if (cats == null)
            {
                return NotFound($"Product Id {id} not exists ");
            }
            return Ok(cats);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product pro)
        {
            Product c = new() { Name = pro.Name ,
            Price= pro.Price
            };
            await unitofwork.Products.AddAsync(c);
            unitofwork.CompleteAsync();
            return Ok(c);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(Product pro)
        {
            var c = await unitofwork.Products.UpdateAsync(pro);
            if (c == null)
            {
                return NotFound($"prodct Id {pro.Id} not exists ");
            }
            c.Name =pro.Name;
            unitofwork.CompleteAsync();
            return Ok(c);
        }

        //[HttpPatch("{id}")]
        //public async Task<IActionResult>
        //    UpdateCategoryPatch([FromBody] JsonPatchDocument<Category> category, [FromRoute] int id)
        //{
        //    var c = await _db.Categories.SingleOrDefaultAsync(x => x.Id == id);
        //    if (c == null)
        //    {
        //        return NotFound($"Category Id {id} not exists ");
        //    }
        //    category.ApplyTo(c);
        //    await _db.SaveChangesAsync();
        //    return Ok(c);
        //}

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveProduct(int id)
        {
            var c = await unitofwork.Products.GetByIdAsync(id);
            if (c == null)
            {
                return NotFound($"Product Id {id} not exists ");
            }
            unitofwork.Products.DeleteAsync(id);
            unitofwork.CompleteAsync();
            return Ok(c);
        }
    }
}
