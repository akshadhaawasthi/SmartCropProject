using CA_3.Models;
using CA_3.Services;
using CA___3.Models;

using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CA___3.Controllers
{
    public class HomeController : Controller
    {
        private readonly CropRecommendationService _recommendationService;

        public HomeController(CropRecommendationService recommendationService)
        {
            _recommendationService = recommendationService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult Advisory()
        {
            return View();
        }
        [HttpPost]
        public IActionResult GetAdvisory(FarmDetails farm)
            {
                if (!ModelState.IsValid)
                {
                    return View("Advisory", farm);
                }

                var recommendations = _recommendationService.GetRecommendations(farm);

                return View("Results", recommendations);
            }
        
    }
}
