using EventBookingSystem.Web.Models;
using EventBookingSystem.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventBookingSystem.Web.Controllers
{
    public class EventTypeController : Controller
    {
        private readonly ApiService _apiService;

        public EventTypeController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var eventTypes = await _apiService.GetAllEventTypesAsync();
            return View(eventTypes);
        }

        public async Task<IActionResult> Details(int id)
        {
            var eventType = await _apiService.GetEventTypeByIdAsync(id);
            if (eventType == null)
            {
                return NotFound();
            }

            var events = await _apiService.GetEventsByTypeAsync(id);
            ViewBag.Events = events;
            return View(eventType);
        }

        public IActionResult Create()
        {
            return View(new EventTypeViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventTypeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _apiService.CreateEventTypeAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Event type created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to create event type. Please try again.");
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var eventType = await _apiService.GetEventTypeByIdAsync(id);
            if (eventType == null)
            {
                return NotFound();
            }
            return View(eventType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EventTypeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _apiService.UpdateEventTypeAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Event type updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to update event type. Please try again.");
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var eventType = await _apiService.GetEventTypeByIdAsync(id);
            if (eventType == null)
            {
                return NotFound();
            }
            return View(eventType);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _apiService.DeleteEventTypeAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Event type deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete event type. It may have associated events.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}