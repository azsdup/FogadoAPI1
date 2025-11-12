using FogadoAPI1.Data;
using FogadoAPI1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;

namespace FogadoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendegekController : ControllerBase
    {
        private readonly FogadoContext _ctx;
        public VendegekController(FogadoContext ctx) => _ctx = ctx;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _ctx.Vendegek.AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var v = await _ctx.Vendegek.AsNoTracking().FirstOrDefaultAsync(x => x.Vsorsz == id);
            if (v == null) return NotFound();
            return Ok(v);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Vendeg model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _ctx.Vendegek.Add(model);
            await _ctx.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.Vsorsz }, model);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Vendeg model)
        {
            if (id != model.Vsorsz) return BadRequest("Id mismatch.");
            var exists = await _ctx.Vendegek.AnyAsync(x => x.Vsorsz == id);
            if (!exists) return NotFound();
            _ctx.Entry(model).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var v = await _ctx.Vendegek.FindAsync(id);
            if (v == null) return NotFound();
            var hasBookings = await _ctx.Foglalasok.AnyAsync(f => f.Vendeg == id);
            if (hasBookings) return BadRequest("A vendéghez tartoznak foglalások, törlés nem engedélyezett.");
            _ctx.Vendegek.Remove(v);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
