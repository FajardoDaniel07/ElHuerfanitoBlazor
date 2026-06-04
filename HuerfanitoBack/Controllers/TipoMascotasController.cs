using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HuerfanitoBack.Data;
using HuerfanitoControlador.Entidades;

namespace HuerfanitoBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoMascotasController : ControllerBase
    {
        private readonly DataContext _context;

        public TipoMascotasController(DataContext context)
        {
            _context = context;
        }

        // GET: api/TipoMascotas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoMascota>>> GetTiposMascota()
        {
            return await _context.TiposMascota.ToListAsync();
        }

        // GET: api/TipoMascotas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoMascota>> GetTipoMascota(int id)
        {
            var tipoMascota = await _context.TiposMascota.FindAsync(id);

            if (tipoMascota == null)
            {
                return NotFound();
            }

            return tipoMascota;
        }

        // PUT: api/TipoMascotas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoMascota(int id, TipoMascota tipoMascota)
        {
            if (id != tipoMascota.Id)
            {
                return BadRequest();
            }

            _context.Entry(tipoMascota).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoMascotaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/TipoMascotas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TipoMascota>> PostTipoMascota(TipoMascota tipoMascota)
        {
            _context.TiposMascota.Add(tipoMascota);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTipoMascota", new { id = tipoMascota.Id }, tipoMascota);
        }

        // DELETE: api/TipoMascotas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoMascota(int id)
        {
            var tipoMascota = await _context.TiposMascota.FindAsync(id);
            if (tipoMascota == null)
            {
                return NotFound();
            }

            _context.TiposMascota.Remove(tipoMascota);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoMascotaExists(int id)
        {
            return _context.TiposMascota.Any(e => e.Id == id);
        }
    }
}
