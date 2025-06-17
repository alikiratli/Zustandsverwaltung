namespace Zustandsverwaltung.Models
{
    public class StadtDetailViewModel
    {
        public int StadtId { get; set; }
        public string StadtName { get; set; }
        public string BundeslandName { get; set; }
        public double DurchschnittsBewertung { get; set; }
        public List<AttraktionViewModel> Attraktionen { get; set; } = new List<AttraktionViewModel>();
    }

    public class AttraktionViewModel
    {
        public int AttraktionId { get; set; }
        public string Name { get; set; }
        public string Anschrift { get; set; }
        public int Bewertung { get; set; }
        public string Url { get; set; }
    }
}
