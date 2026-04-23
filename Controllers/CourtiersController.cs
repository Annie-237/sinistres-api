using appli_de_sinistre.Data;
using appli_de_sinistre.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace appli_de_sinistre.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourtiersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CourtiersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/courtiers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Courtier>>> GetCourtiers()
        {
            return await _context.Courtiers
                .Include(c => c.Sinistres)
                .ToListAsync();
        }

        // GET: api/courtiers/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Courtier>> GetCourtier(int id)
        {
            var courtier = await _context.Courtiers
                .Include(c => c.Sinistres)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (courtier == null)
                return NotFound();
            return courtier;
        }

        // POST: api/courtiers
        [HttpPost]
        public async Task<ActionResult<Courtier>> PostCourtier(Courtier courtier)
        {
            _context.Courtiers.Add(courtier);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCourtier),
                new { id = courtier.Id }, courtier);
        }

        // PUT: api/courtiers/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCourtier(int id, Courtier courtier)
        {
            if (id != courtier.Id)
                return BadRequest();
            _context.Entry(courtier).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/courtiers/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourtier(int id)
        {
            var courtier = await _context.Courtiers.FindAsync(id);
            if (courtier == null)
                return NotFound();
            _context.Courtiers.Remove(courtier);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}