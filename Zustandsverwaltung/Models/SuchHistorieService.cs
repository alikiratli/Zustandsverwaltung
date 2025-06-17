using System.Text.Json;

namespace Zustandsverwaltung.Models
{
    public class SuchHistorieService : ISuchHistorieService
    {
        private const string SessionKey = "LetzteStadtSuchen";
        private const int MaxSuchen = 5;

        public List<string> GetLetzteStadtSuchen(HttpContext httpContext)
        {
            var session = httpContext.Session;
            var suchHistorieJson = session.GetString(SessionKey);

            if (string.IsNullOrEmpty(suchHistorieJson))
            {
                return new List<string>();
            }

            return JsonSerializer.Deserialize<List<string>>(suchHistorieJson);
        }

        public void AddSuchbegriff(HttpContext httpContext, string suchbegriff)
        {
            if (string.IsNullOrWhiteSpace(suchbegriff))
            {
                return;
            }

            var session = httpContext.Session;
            var suchHistorie = GetLetzteStadtSuchen(httpContext);

            // Entferne den Suchbegriff, wenn er bereits existiert
            suchHistorie.Remove(suchbegriff);

            // Füge neuen Suchbegriff am Anfang ein
            suchHistorie.Insert(0, suchbegriff);

            // Begrenze die Anzahl der gespeicherten Suchbegriffe
            if (suchHistorie.Count > MaxSuchen)
            {
                suchHistorie = suchHistorie.Take(MaxSuchen).ToList();
            }

            session.SetString(SessionKey, JsonSerializer.Serialize(suchHistorie));
        }
    }
}
