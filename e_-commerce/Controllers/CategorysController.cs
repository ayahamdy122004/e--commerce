using e__commerce.Models;
using e__commerce.unitofwork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace e__commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorysController : ControllerBase
    {
        private readonly IUnitOfWork unitofwork;
        public CategorysController(IUnitOfWork unitofwork)=>this.unitofwork = unitofwork;
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var cats = await unitofwork.Categories.GetAllAsync();
            return Ok(cats);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategories(int id)
        {
            var cats = await unitofwork.Categories.GetByIdAsync(id);
            if (cats == null)
            {
                return NotFound($"Category Id {id} not exists ");
            }
            return Ok(cats);
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory(Category category)
        {
            Category c = new() { Name = category.Name };
            await unitofwork.Categories.AddAsync(c);
            unitofwork.CompleteAsync();
            return Ok(c);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCategory(Category category)
        {
            var c = await unitofwork.Categories.UpdateAsync(category);
            if (c == null)
            {
                return NotFound($"Category Id {category.Id} not exists ");
            }
            c.Name = category.Name;
            unitofwork.CompleteAsync();
            return Ok(c);
        }

        //[HttpPatch("{id}")]
        //public async Task<IActionResult>
        //    UpdateCategoryPatch([FromBody] JsonPatchDocument<Category> category, [FromRoute] int id)
        //{
        //    var c = await contes.Categories.SingleOrDefaultAsync(x => x.Id == id);
        //    if (c == null)
        //    {
        //        return NotFound($"Category Id {id} not exists ");
        //    }
        //    category.ApplyTo(c);
        //    await _db.SaveChangesAsync();
        //    return Ok(c);
        //}
        [HttpGet]
        public async Task<IActionResult> UpdateCategoryPatch()
        {
            
            return Ok("test");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveCategory(int id)
        {
            var c = await unitofwork.Categories.GetByIdAsync(id);
            if (c == null)
            {
                return NotFound($"Category Id {id} not exists ");
            }
          unitofwork.Categories.DeleteAsync(id);
            unitofwork.CompleteAsync();
            return Ok(c);
        }
    }
}
