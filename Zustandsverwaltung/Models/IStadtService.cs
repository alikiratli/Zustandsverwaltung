using System.Collections.Generic;
using System.Threading.Tasks;

namespace Zustandsverwaltung.Models
{
    public interface IStadtService
    {
        Task<List<StadtMitBewertungViewModel>> GetTopStaedteByBewertungAsync(int anzahl = 10);
        Task<List<StadtMitBewertungViewModel>> SucheStaedteAsync(string suchbegriff);
        Task<StadtDetailViewModel> GetStadtDetailAsync(int stadtId);
        Task<bool> StadtExistiertAsync(int stadtId);
    }
}
