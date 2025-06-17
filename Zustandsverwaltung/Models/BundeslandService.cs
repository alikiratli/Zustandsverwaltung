using Microsoft.EntityFrameworkCore;

namespace Zustandsverwaltung.Models
{
    public class BundeslandService : IBundeslandService
    {
        private readonly StaedtereisenContext _context;

        public BundeslandService(StaedtereisenContext context)
        {
            _context = context;
        }

        public async Task<BundeslandViewModel> GetBundeslaenderMitStaedtenAsync()
        {
            var bundeslaender = await _context.Bundeslaender
                .Include(b => b.Staedte)
                .ThenInclude(s => s.Attraktionen)
                .OrderBy(b => b.Name)
                .ToListAsync();

            var viewModel = new BundeslandViewModel
            {
                Bundeslaender = bundeslaender.Select(b => new BundeslandMitStaedtenViewModel
                {
                    BundeslandId = b.BundeslandId,
                    Name = b.Name,
                    Staedte = b.Staedte.Select(s => new StadtListeViewModel
                    {
                        StadtId = s.StadtId,
                        Name = s.Name,
                        AnzahlAttraktionen = s.Attraktionen.Count
                    })
                    .OrderBy(s => s.Name)
                    .ToList()
                }).ToList()
            };

            return viewModel;
        }
    }
}
