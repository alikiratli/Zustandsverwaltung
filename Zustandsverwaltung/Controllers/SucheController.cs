using Microsoft.AspNetCore.Mvc;
using Zustandsverwaltung.Models;

namespace Zustandsverwaltung.Controllers
{
    public class SucheController : Controller
    {
        private readonly IStadtService _stadtService;
        private readonly ISuchHistorieService _suchHistorieService;

        public SucheController(IStadtService stadtService, ISuchHistorieService suchHistorieService)
        {
            _stadtService = stadtService;
            _suchHistorieService = suchHistorieService;
        }

        public IActionResult Index()
        {
            var letzteSuchbegriffe = _suchHistorieService.GetLetzteStadtSuchen(HttpContext);

            var viewModel = new SucheViewModel
            {
                LetzteSuchbegriffe = letzteSuchbegriffe
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Index(SucheViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.Suchbegriff))
            {
                _suchHistorieService.AddSuchbegriff(HttpContext, model.Suchbegriff);
                model.Ergebnisse = await _stadtService.SucheStaedteAsync(model.Suchbegriff);
            }
            else
            {
                model.Ergebnisse = new List<StadtMitBewertungViewModel>();
            }

            model.LetzteSuchbegriffe = _suchHistorieService.GetLetzteStadtSuchen(HttpContext);

            return View(model);
        }
    }
}
