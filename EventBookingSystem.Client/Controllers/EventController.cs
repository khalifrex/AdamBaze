using EventBookingSystem.Web.Models;
using EventBookingSystem.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventBookingSystem.Web.Controllers
{
    public class EventController : Controller
    {
        private readonly ApiService _apiService;

        public EventController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var events = await _apiService.GetAllEventsAsync();
            return View(events);
        }

        public async Task<IActionResult> Details(int id)
        {
            var eventItem = await _apiService.GetEventByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }
            return View(eventItem);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateEventTypesDropDown();
            return View(new EventViewModel { EventDate = DateTime.Now.AddDays(1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _apiService.CreateEventAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Event created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to create event. Please try again.");
            }

            await PopulateEventTypesDropDown(model.EventTypeId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var eventItem = await _apiService.GetEventByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            await PopulateEventTypesDropDown(eventItem.EventTypeId);
            return View(eventItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EventViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _apiService.UpdateEventAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Event updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to update event. Please try again.");
            }

            await PopulateEventTypesDropDown(model.EventTypeId);
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var eventItem = await _apiService.GetEventByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }
            return View(eventItem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _apiService.DeleteEventAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Event deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete event.";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> UpdateCapacity(int id)
        {
            var eventItem = await _apiService.GetEventByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }
            return View(eventItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCapacity(int id, int capacity)
        {
            if (capacity < 0)
            {
                ModelState.AddModelError("Capacity", "Capacity cannot be negative");
                var eventItem = await _apiService.GetEventByIdAsync(id);
                return View(eventItem);
            }

            var success = await _apiService.UpdateEventCapacityAsync(id, capacity);
            if (success)
            {
                TempData["SuccessMessage"] = "Event capacity updated successfully!";
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["ErrorMessage"] = "Failed to update capacity.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateEventTypesDropDown(object? selectedEventType = null)
        {
            var eventTypes = await _apiService.GetAllEventTypesAsync();
            ViewBag.EventTypeId = new SelectList(eventTypes, "Id", "TypeName", selectedEventType);
        }
    }
}