using e__commerce.Models;
using e__commerce.repository;
using e__commerce.unitofwork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace e__commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IUnitOfWork unitofwork;
        public OrdersController(IUnitOfWork unitofwork) => this.unitofwork = unitofwork;
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var cats = await unitofwork.Orders.GetAllAsync();
            return Ok(cats);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var cats = await unitofwork.Orders.GetByIdAsync(id);
            if (cats == null)
            {
                return NotFound($"Category Id {id} not exists ");
            }
            return Ok(cats);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrder(Order or)
        {
           Order o=new Order()
           {Status=or.Status,
           Name=or.Name,

           }; 
            await unitofwork.Orders.AddAsync(o);
            unitofwork.CompleteAsync();
            return Ok(o);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOrder(Order cus)
        {
            var c = await unitofwork.Orders.UpdateAsync(cus);
            if (c == null)
            {
                return NotFound($"Category Id {cus.Id} not exists ");
            }
            c.Name = cus.Name;
            c.Status = cus.Status;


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
        public async Task<IActionResult> RemoveCustomer(int id)
        {
            var c = await unitofwork.Orders.GetByIdAsync(id);
            if (c == null)
            {
                return NotFound($"Category Id {id} not exists ");
            }
            unitofwork.Orders.DeleteAsync(id);
            unitofwork.CompleteAsync();
            return Ok(c);
        }
    }
}
