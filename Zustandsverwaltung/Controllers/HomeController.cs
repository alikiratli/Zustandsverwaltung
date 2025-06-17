using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Zustandsverwaltung.Models;

namespace Zustandsverwaltung.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IStadtService _stadtService;
    private readonly IBundeslandService _bundeslandService;

    public HomeController(ILogger<HomeController> logger, IStadtService stadtService, IBundeslandService bundeslandService)
    {
        _logger = logger;
        _stadtService = stadtService;
        _bundeslandService = bundeslandService;
    }

    public async Task<IActionResult> Index()
    {
        var topStaedte = await _stadtService.GetTopStaedteByBewertungAsync(10);
        var viewModel = new HomeViewModel
        {
            TopStaedte = topStaedte
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Bundeslaender()
    {
        var viewModel = await _bundeslandService.GetBundeslaenderMitStaedtenAsync();
        return View(viewModel);
    }

    public async Task<IActionResult> StadtDetails(int id)
    {
        if (!await _stadtService.StadtExistiertAsync(id))
        {
            return NotFound();
        }

        var stadtDetail = await _stadtService.GetStadtDetailAsync(id);
        return View(stadtDetail);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
