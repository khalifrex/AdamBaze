using EventBookingSystem.API.Models;
using EventBookingSystem.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventBookingSystem.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EventTypeController : ControllerBase
    {
        private readonly EventTypeService _eventTypeService;
        private readonly EventService _eventService;

        public EventTypeController(EventTypeService eventTypeService, EventService eventService)
        {
            _eventTypeService = eventTypeService;
            _eventService = eventService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var eventTypes = _eventTypeService.GetAll().Select(et => new
            {
                et.Id,
                et.TypeName,
                et.Description,
                et.CreatedAt,
                EventCount = _eventTypeService.GetEventCount(et.Id, _eventService.GetAll())
            });
            return Ok(eventTypes);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var eventType = _eventTypeService.GetById(id);
            if (eventType == null)
                return NotFound($"Event type not found with id {id}");

            var result = new
            {
                eventType.Id,
                eventType.TypeName,
                eventType.Description,
                eventType.CreatedAt,
                EventCount = _eventTypeService.GetEventCount(eventType.Id, _eventService.GetAll())
            };

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetEvents(int id)
        {
            var eventType = _eventTypeService.GetById(id);
            if (eventType == null)
                return NotFound($"Event type not found with id {id}");

            var events = _eventService.GetByEventType(id);
            return Ok(events);
        }

        [HttpPost]
        public IActionResult Post(EventType model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid event type data");

            // Check if event type name already exists
            if (_eventTypeService.GetByName(model.TypeName) != null)
                return BadRequest($"Event type with name '{model.TypeName}' already exists");

            _eventTypeService.Add(model);
            return Ok("Event type created successfully");
        }

        [HttpPut]
        public IActionResult Put(EventType model)
        {
            if (model == null || model.Id == 0)
            {
                if (model == null)
                    return BadRequest("Model data invalid");
                else if (model.Id == 0)
                    return BadRequest($"Event type Id {model.Id} is invalid");
            }

            if (!ModelState.IsValid)
                return BadRequest("Invalid event type data");

            var existingEventType = _eventTypeService.GetById(model.Id);
            if (existingEventType == null)
                return NotFound($"Event type not found with id {model.Id}");

            // Check if new name conflicts with existing event type (excluding current)
            var eventTypeWithSameName = _eventTypeService.GetByName(model.TypeName);
            if (eventTypeWithSameName != null && eventTypeWithSameName.Id != model.Id)
                return BadRequest($"Event type with name '{model.TypeName}' already exists");

            var updated = _eventTypeService.Update(model.Id, model);
            if (!updated)
                return NotFound($"Event type not found with id {model.Id}");

            return Ok("Event type updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var eventType = _eventTypeService.GetById(id);
            if (eventType == null)
                return NotFound($"Event type not found with id {id}");

            // Check if event type has events
            if (_eventService.HasEventsInEventType(id))
                return BadRequest("Cannot delete event type with existing events. Please reassign or delete events first.");

            var deleted = _eventTypeService.Delete(id);
            if (!deleted)
                return NotFound($"Event type not found with id {id}");

            return Ok("Event type deleted successfully");
        }
    }
}