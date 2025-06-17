namespace Zustandsverwaltung.Models
{
    public interface ISuchHistorieService
    {
        List<string> GetLetzteStadtSuchen(HttpContext httpContext);
        void AddSuchbegriff(HttpContext httpContext, string suchbegriff);
    }
}

