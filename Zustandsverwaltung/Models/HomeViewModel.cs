namespace Zustandsverwaltung.Models
{
    public class HomeViewModel
    {
        public List<StadtMitBewertungViewModel> TopStaedte { get; set; } = new List<StadtMitBewertungViewModel>();
        public List<BundeslandMitStaedtenViewModel> Bundeslaender { get; set; } = new List<BundeslandMitStaedtenViewModel>();
        public List<string> LetzteSuchbegriffe { get; set; } = new List<string>();
    }

    public class StadtMitBewertungViewModel
    {
        public int StadtId { get; set; }
        public string StadtName { get; set; } = string.Empty;
        public string BundeslandName { get; set; } = string.Empty;
        public double DurchschnittsBewertung { get; set; }
        public int AnzahlAttraktionen { get; set; }
    }
}
