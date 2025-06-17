using Microsoft.EntityFrameworkCore;

namespace Zustandsverwaltung.Models
{
    public class AttraktionService : IAttraktionService
    {
        private readonly StaedtereisenContext _context;

        public AttraktionService(StaedtereisenContext context)
        {
            _context = context;
        }

        public async Task<Attraktion> GetAttraktionAsync(int attraktionId)
        {
            return await _context.Attraktionen
                .Include(a => a.Stadt)
                .FirstOrDefaultAsync(a => a.AttraktionId == attraktionId);
        }

        public async Task<List<Attraktion>> GetAttraktionenByStadtIdAsync(int stadtId)
        {
            return await _context.Attraktionen
                .Where(a => a.StadtId == stadtId)
                .ToListAsync();
        }
    }
}
