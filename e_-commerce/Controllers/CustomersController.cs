using e__commerce.Models;
using e__commerce.repository;
using e__commerce.unitofwork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace e__commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {


            private readonly IUnitOfWork unitofwork;
            public CustomersController(IUnitOfWork unitofwork) => this.unitofwork = unitofwork;
            [HttpGet]
            public async Task<IActionResult> GetCustomers()
            {
                var cats = await unitofwork.Customers.GetAllAsync();
                return Ok(cats);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetCustomers(int id)
            {
                var cats = await unitofwork.Customers.GetByIdAsync(id);
                if (cats == null)
                {
                    return NotFound($"Category Id {id} not exists ");
                }
                return Ok(cats);
            }

            [HttpPost]
            public async Task<IActionResult> AddCustomer(Customer cus)
            {
            Customer c = new() { Name = cus.Name,
            Email = cus.Email,
           Address=cus.Address,
           Phone=cus.Phone

            };
                await unitofwork.Customers.AddAsync(c);
                unitofwork.CompleteAsync();
                return Ok(c);
            }

            [HttpPut]
            public async Task<IActionResult> UpdateCategory(Customer cus)
            {
                var c = await unitofwork.Customers.UpdateAsync(cus);
                if (c == null)
                {
                    return NotFound($"Category Id {cus.Id} not exists ");
                }
                c.Name = cus.Name;
            c.Email = cus.Email;
            c.Address = cus.Address;
            c.Phone = cus.Phone;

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
                var c = await unitofwork.Customers.GetByIdAsync(id);
                if (c == null)
                {
                    return NotFound($"Category Id {id} not exists ");
                }
                unitofwork.Customers.DeleteAsync(id);
                unitofwork.CompleteAsync();
                return Ok(c);
            }
        }
    }


