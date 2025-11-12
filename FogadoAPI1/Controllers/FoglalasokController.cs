using FogadoAPI1.Data;
using FogadoAPI1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;

namespace FogadoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FoglalasokController : ControllerBase
    {
        private readonly FogadoContext _ctx;
        public FoglalasokController(FogadoContext ctx) => _ctx = ctx;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _ctx.Foglalasok
                                 .Include(f => f.VendegRef)
                                 .Include(f => f.SzobaRef)
                                 .AsNoTracking()
                                 .ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var f = await _ctx.Foglalasok
                              .Include(x => x.VendegRef)
                              .Include(x => x.SzobaRef)
                              .AsNoTracking()
                              .FirstOrDefaultAsync(x => x.Fsorsz == id);
            if (f == null) return NotFound();
            return Ok(f);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Foglalas model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var vendegExists = await _ctx.Vendegek.AnyAsync(v => v.Vsorsz == model.Vendeg);
            var szobaExists = await _ctx.Szobak.AnyAsync(s => s.Szazon == model.Szoba);
            if (!vendegExists || !szobaExists) return BadRequest("A megadott vendég vagy szoba nem található.");

  
            var overlaps = await _ctx.Foglalasok.AnyAsync(f =>
                f.Szoba == model.Szoba &&
                f.Erk < model.Tav && 
                model.Erk < f.Tav      
            );
            if (overlaps) return BadRequest("A szobára az adott időszakban már van foglalás.");

            _ctx.Foglalasok.Add(model);
            await _ctx.SaveChangesAsync();

            await _ctx.Entry(model).Reference(m => m.VendegRef).LoadAsync();
            await _ctx.Entry(model).Reference(m => m.SzobaRef).LoadAsync();
            return CreatedAtAction(nameof(Get), new { id = model.Fsorsz }, model);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Foglalas model)
        {
            if (id != model.Fsorsz) return BadRequest("Id mismatch.");
            var exists = await _ctx.Foglalasok.AnyAsync(x => x.Fsorsz == id);
            if (!exists) return NotFound();


            var vendegExists = await _ctx.Vendegek.AnyAsync(v => v.Vsorsz == model.Vendeg);
            var szobaExists = await _ctx.Szobak.AnyAsync(s => s.Szazon == model.Szoba);
            if (!vendegExists || !szobaExists) return BadRequest("A megadott vendég vagy szoba nem található.");


            var overlaps = await _ctx.Foglalasok.AnyAsync(f =>
                f.Fsorsz != id &&
                f.Szoba == model.Szoba &&
                f.Erk < model.Tav &&
                model.Erk < f.Tav
            );
            if (overlaps) return BadRequest("A szobára az adott időszakban már van foglalás.");

            _ctx.Entry(model).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var f = await _ctx.Foglalasok.FindAsync(id);
            if (f == null) return NotFound();
            _ctx.Foglalasok.Remove(f);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
