using EventBookingSystem.Web.Models;
using EventBookingSystem.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EventBookingSystem.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;

        public HomeController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var events = await _apiService.GetAllEventsAsync();
            var eventTypes = await _apiService.GetAllEventTypesAsync();
            
            ViewBag.EventTypes = eventTypes;
            return View(events);
        }

        public async Task<IActionResult> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return RedirectToAction("Index");
            }

            var events = await _apiService.SearchEventsAsync(searchTerm);
            ViewBag.SearchTerm = searchTerm;
            return View("Index", events);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}