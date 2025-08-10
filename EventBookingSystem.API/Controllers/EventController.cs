using EventBookingSystem.API.Models;
using EventBookingSystem.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventBookingSystem.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly EventService _eventService;
        private readonly EventTypeService _eventTypeService;

        public EventController(EventService eventService, EventTypeService eventTypeService)
        {
            _eventService = eventService;
            _eventTypeService = eventTypeService;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_eventService.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var eventItem = _eventService.GetById(id);
            return eventItem is null ? NotFound($"Event not found with id {id}") : Ok(eventItem);
        }

        [HttpGet("{eventTypeId}")]
        public IActionResult GetByEventType(int eventTypeId)
        {
            var eventType = _eventTypeService.GetById(eventTypeId);
            if (eventType == null)
                return NotFound($"Event type not found with id {eventTypeId}");

            var events = _eventService.GetByEventType(eventTypeId);
            return Ok(events);
        }

        [HttpGet]
        public IActionResult Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term cannot be empty");

            var events = _eventService.Search(searchTerm);
            return Ok(events);
        }

        [HttpPost]
        public IActionResult Post(Event model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid event data");

            // Validate event type exists
            if (!_eventTypeService.EventTypeExists(model.EventTypeId))
                return BadRequest($"Event type with id {model.EventTypeId} does not exist");

            var added = _eventService.Add(model);
            if (!added)
                return BadRequest("Failed to create event");

            return Ok("Event created successfully");
        }

        [HttpPut]
        public IActionResult Put(Event model)
        {
            if (model == null || model.Id == 0)
            {
                if (model == null)
                    return BadRequest("Model data invalid");
                else if (model.Id == 0)
                    return BadRequest($"Event Id {model.Id} is invalid");
            }

            if (!ModelState.IsValid)
                return BadRequest("Invalid event data");

            var eventItem = _eventService.GetById(model.Id);
            if (eventItem == null)
                return NotFound($"Event not found with id {model.Id}");

            // Validate event type exists
            if (!_eventTypeService.EventTypeExists(model.EventTypeId))
                return BadRequest($"Event type with id {model.EventTypeId} does not exist");

            var updated = _eventService.Update(model.Id, model);
            if (!updated)
                return NotFound($"Event not found with id {model.Id}");

            return Ok("Event updated successfully");
        }

        [HttpPut("{id}/{capacity}")]
        public IActionResult UpdateCapacity(int id, int capacity)
        {
            if (capacity < 0)
                return BadRequest("Capacity cannot be negative");

            var eventItem = _eventService.GetById(id);
            if (eventItem == null)
                return NotFound($"Event not found with id {id}");

            var updated = _eventService.UpdateCapacity(id, capacity);
            if (!updated)
                return NotFound($"Event not found with id {id}");

            return Ok("Event capacity updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var eventItem = _eventService.GetById(id);
            if (eventItem == null)
                return NotFound($"Event not found with id {id}");

            var deleted = _eventService.Delete(id);
            if (!deleted)
                return NotFound($"Event not found with id {id}");

            return Ok("Event deleted successfully");
        }
    }
}