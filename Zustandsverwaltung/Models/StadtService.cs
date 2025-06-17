using Microsoft.EntityFrameworkCore;

namespace Zustandsverwaltung.Models
{
    public class StadtService : IStadtService
    {
        private readonly StaedtereisenContext _context;

        public StadtService(StaedtereisenContext context)
        {
            _context = context;
        }

        public async Task<List<StadtMitBewertungViewModel>> GetTopStaedteByBewertungAsync(int anzahl = 10)
        {
            // Städte mit Attraktionen und Bundesländern laden
            var staedte = await _context.Staedte
                .Include(s => s.Bundesland)
                .Include(s => s.Attraktionen)
                .ToListAsync();

            // Durchschnittsbewertung berechnen und sortieren
            return staedte
                .Select(s => new StadtMitBewertungViewModel
                {
                    StadtId = s.StadtId,
                    StadtName = s.Name,
                    BundeslandName = s.Bundesland.Name,
                    DurchschnittsBewertung = s.DurchschnittsBewertung,
                    AnzahlAttraktionen = s.Attraktionen.Count
                })
                .Where(s => s.AnzahlAttraktionen > 0) // Nur Städte mit Attraktionen
                .OrderByDescending(s => s.DurchschnittsBewertung)
                .Take(anzahl)
                .ToList();
        }

        public async Task<List<StadtMitBewertungViewModel>> SucheStaedteAsync(string suchbegriff)
        {
            if (string.IsNullOrWhiteSpace(suchbegriff))
            {
                return new List<StadtMitBewertungViewModel>();
            }

            var sucheNormalisiert = suchbegriff.ToLower();

            var staedte = await _context.Staedte
                .Include(s => s.Bundesland)
                .Include(s => s.Attraktionen)
                .Where(s => s.Name.ToLower().Contains(sucheNormalisiert))
                .ToListAsync();

            return staedte.Select(s => new StadtMitBewertungViewModel
            {
                StadtId = s.StadtId,
                StadtName = s.Name,
                BundeslandName = s.Bundesland.Name,
                AnzahlAttraktionen = s.Attraktionen.Count,
                DurchschnittsBewertung = s.DurchschnittsBewertung
            }).ToList();
        }

        public async Task<StadtDetailViewModel> GetStadtDetailAsync(int stadtId)
        {
            var stadt = await _context.Staedte
                .Include(s => s.Bundesland)
                .Include(s => s.Attraktionen)
                .FirstOrDefaultAsync(s => s.StadtId == stadtId);

            if (stadt == null)
            {
                return null;
            }

            return new StadtDetailViewModel
            {
                StadtId = stadt.StadtId,
                StadtName = stadt.Name,
                BundeslandName = stadt.Bundesland.Name,
                DurchschnittsBewertung = stadt.DurchschnittsBewertung,
                Attraktionen = stadt.Attraktionen.Select(a => new AttraktionViewModel
                {
                    AttraktionId = a.AttraktionId,
                    Name = a.Name,
                    Anschrift = a.Anschrift,
                    Bewertung = a.Bewertung,
                    Url = a.Url
                }).ToList()
            };
        }

        public async Task<bool> StadtExistiertAsync(int stadtId)
        {
            return await _context.Staedte.AnyAsync(s => s.StadtId == stadtId);
        }
    }
}
