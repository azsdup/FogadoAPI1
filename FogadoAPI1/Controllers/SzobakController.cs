using FogadoAPI1.Data;
using FogadoAPI1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;

namespace FogadoAPI1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SzobakController : ControllerBase
    {
        private readonly FogadoContext _ctx;
        public SzobakController(FogadoContext ctx) => _ctx = ctx;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _ctx.Szobak.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var s = await _ctx.Szobak.AsNoTracking().FirstOrDefaultAsync(x => x.Szazon == id);
            if (s == null) return NotFound();
            return Ok(s);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Szoba model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _ctx.Szobak.Add(model);
            await _ctx.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.Szazon }, model);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Szoba model)
        {
            if (id != model.Szazon) return BadRequest("Id mismatch.");
            var exists = await _ctx.Szobak.AnyAsync(x => x.Szazon == id);
            if (!exists) return NotFound();
            _ctx.Entry(model).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _ctx.Szobak.FindAsync(id);
            if (s == null) return NotFound();
            var hasBookings = await _ctx.Foglalasok.AnyAsync(f => f.Szoba == id);
            if (hasBookings) return BadRequest("A szobához tartoznak foglalások, törlés nem engedélyezett.");
            _ctx.Szobak.Remove(s);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
