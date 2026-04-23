using appli_de_sinistre.Data;
using appli_de_sinistre.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace appli_de_sinistre.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SinistresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SinistresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/sinistres
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sinistre>>> GetSinistres()
        {
            return await _context.Sinistres
                .Include(s => s.Client)
                .ToListAsync();
        }

        // GET: api/sinistres/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Sinistre>> GetSinistre(int id)
        {
            var sinistre = await _context.Sinistres
                .Include(s => s.Client)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sinistre == null)
                return NotFound();
            return sinistre;
        }

        // GET: api/sinistres/client/1
        [HttpGet("client/{clientId}")]
        public async Task<ActionResult<IEnumerable<Sinistre>>> GetSinistresByClient(int clientId)
        {
            return await _context.Sinistres
                .Where(s => s.ClientId == clientId)
                .Include(s => s.Client)
                .ToListAsync();
        }

        // POST: api/sinistres
        [HttpPost]
        public async Task<ActionResult<Sinistre>> PostSinistre(Sinistre sinistre)
        {
            _context.Sinistres.Add(sinistre);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSinistre),
                new { id = sinistre.Id }, sinistre);
        }

        // PUT: api/sinistres/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSinistre(int id, Sinistre sinistre)
        {
            if (id != sinistre.Id)
                return BadRequest();
            _context.Entry(sinistre).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PUT: api/sinistres/1/statut
        [HttpPut("{id}/statut")]
        public async Task<IActionResult> UpdateStatut(int id, [FromBody] string statut)
        {
            var sinistre = await _context.Sinistres.FindAsync(id);
            if (sinistre == null)
                return NotFound();
            sinistre.Statut = statut;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/sinistres/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSinistre(int id)
        {
            var sinistre = await _context.Sinistres.FindAsync(id);
            if (sinistre == null)
                return NotFound();
            _context.Sinistres.Remove(sinistre);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}