namespace Zustandsverwaltung.Models
{
    public interface IAttraktionService
    {
        Task<Attraktion> GetAttraktionAsync(int attraktionId);
        Task<List<Attraktion>> GetAttraktionenByStadtIdAsync(int stadtId);
    }
}
