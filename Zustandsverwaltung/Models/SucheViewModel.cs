namespace Zustandsverwaltung.Models
{
    public class SucheViewModel
    {
        public string Suchbegriff { get; set; } = string.Empty;
        public List<StadtMitBewertungViewModel> Ergebnisse { get; set; } = new List<StadtMitBewertungViewModel>();
        public List<string> LetzteSuchbegriffe { get; set; } = new List<string>();
    }
}
