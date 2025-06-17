namespace Zustandsverwaltung.Models
{
    public interface IBundeslandService
    {
        Task<BundeslandViewModel> GetBundeslaenderMitStaedtenAsync();
    }
}

