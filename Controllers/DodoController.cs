using Microsoft.AspNetCore.Mvc;
using WebApiDemo2.Data;
using WebApiDemo2.Models;

namespace WebApiDemo2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DodoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DodoController(AppDbContext context) 
        { 
            _context = context;
        }

      
        [HttpPost(Name = "AddDodo")]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(DodoModel))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DodoModel>> AddDodo(DodoModel dodo)
        {
            
            _context.Dodos.Add(dodo);

           
            await _context.SaveChangesAsync();

            
            return CreatedAtAction(
                nameof(GetDodoById),             
                new { id = dodo.Id },           
                dodo                             
            );
        }

        
        [HttpGet("{id}", Name = "GetDodoById")]
        public ActionResult<DodoModel> GetDodoById(int id)
        {
            var dodo = _context.Dodos.Find(id);

            if (dodo == null)
            {
                return NotFound();
            }

            return dodo;
        }

    }
}
