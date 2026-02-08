using Microsoft.AspNetCore.Mvc;
using ModernCRUDAPI1.DTO.Request;
using ModernCRUDAPI1.Services;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ModernCRUDAPI1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IUserServices _services;
        public HomeController(IUserServices services)
        {
            _services = services;
        }

        // GET: api/<HomeController>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _services.GetAllAsync();
            return Ok(users);
        }

        // GET api/<HomeController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _services.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // POST api/<HomeController>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateUserDto dto)
        {
            var user = await _services.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        // PUT api/<HomeController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            
            var updated = await _services.UpdateAsync(id, dto);
            if(!updated) return NotFound();
            return Ok(updated);
        }

        // DELETE api/<HomeController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {

            var deleted = await _services.DeleteAsync(id);
            if (!deleted) return NotFound();
            return Ok(deleted);
        }
    }
}
