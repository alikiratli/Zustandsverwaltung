namespace Zustandsverwaltung.Models
{
    public class BundeslandViewModel
    {
        public List<BundeslandMitStaedtenViewModel> Bundeslaender { get; set; } = new List<BundeslandMitStaedtenViewModel>();
    }

    public class BundeslandMitStaedtenViewModel
    {
        public int BundeslandId { get; set; }
        public string Name { get; set; }
        public List<StadtListeViewModel> Staedte { get; set; } = new List<StadtListeViewModel>();
    }

    public class StadtListeViewModel
    {
        public int StadtId { get; set; }
        public string Name { get; set; }
        public int AnzahlAttraktionen { get; set; }
    }
}
