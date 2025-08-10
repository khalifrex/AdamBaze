using EventBookingSystem.API.Models;

namespace EventBookingSystem.API.Services
{
    public class EventService
    {
        private readonly List<Event> _events = new();
        private readonly EventTypeService _eventTypeService;

        public EventService(EventTypeService eventTypeService)
        {
            _eventTypeService = eventTypeService;
            
            // Seed some default events with event types
            _events.AddRange(new[]
            {
                new Event { Id = 1, EventName = "Tech Conference 2025", Price = 299.99m, Capacity = 500, EventDate = DateTime.Now.AddDays(30), Location = "Convention Center", Description = "Annual technology conference", EventTypeId = 1 },
                new Event { Id = 2, EventName = "Rock Concert", Price = 89.99m, Capacity = 2000, EventDate = DateTime.Now.AddDays(15), Location = "Music Hall", Description = "Live rock music performance", EventTypeId = 2 },
                new Event { Id = 3, EventName = "Programming Workshop", Price = 149.99m, Capacity = 50, EventDate = DateTime.Now.AddDays(7), Location = "Training Center", Description = "Hands-on programming workshop", EventTypeId = 3 },
                new Event { Id = 4, EventName = "Basketball Championship", Price = 45.99m, Capacity = 10000, EventDate = DateTime.Now.AddDays(21), Location = "Sports Arena", Description = "Professional basketball game", EventTypeId = 4 }
            });
        }

        public IEnumerable<Event> GetAll()
        {
            return _events.Select(e => new Event
            {
                Id = e.Id,
                EventName = e.EventName,
                Price = e.Price,
                Capacity = e.Capacity,
                EventDate = e.EventDate,
                Location = e.Location,
                Description = e.Description,
                EventTypeId = e.EventTypeId,
                CreatedAt = e.CreatedAt,
                EventType = _eventTypeService.GetById(e.EventTypeId)
            });
        }

        public Event? GetById(int id)
        {
            var eventItem = _events.FirstOrDefault(e => e.Id == id);
            if (eventItem == null) return null;

            return new Event
            {
                Id = eventItem.Id,
                EventName = eventItem.EventName,
                Price = eventItem.Price,
                Capacity = eventItem.Capacity,
                EventDate = eventItem.EventDate,
                Location = eventItem.Location,
                Description = eventItem.Description,
                EventTypeId = eventItem.EventTypeId,
                CreatedAt = eventItem.CreatedAt,
                EventType = _eventTypeService.GetById(eventItem.EventTypeId)
            };
        }

        public IEnumerable<Event> GetByEventType(int eventTypeId)
        {
            return _events
                .Where(e => e.EventTypeId == eventTypeId)
                .Select(e => new Event
                {
                    Id = e.Id,
                    EventName = e.EventName,
                    Price = e.Price,
                    Capacity = e.Capacity,
                    EventDate = e.EventDate,
                    Location = e.Location,
                    Description = e.Description,
                    EventTypeId = e.EventTypeId,
                    CreatedAt = e.CreatedAt,
                    EventType = _eventTypeService.GetById(e.EventTypeId)
                });
        }

        public IEnumerable<Event> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            return _events
                .Where(e => e.EventName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           (e.Location != null && e.Location.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                           (e.Description != null && e.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
                .Select(e => new Event
                {
                    Id = e.Id,
                    EventName = e.EventName,
                    Price = e.Price,
                    Capacity = e.Capacity,
                    EventDate = e.EventDate,
                    Location = e.Location,
                    Description = e.Description,
                    EventTypeId = e.EventTypeId,
                    CreatedAt = e.CreatedAt,
                    EventType = _eventTypeService.GetById(e.EventTypeId)
                });
        }

        public bool Add(Event eventItem)
        {
            // Validate event type exists
            if (!_eventTypeService.EventTypeExists(eventItem.EventTypeId))
                return false;

            eventItem.Id = _events.Count > 0 ? _events.Max(e => e.Id) + 1 : 1;
            eventItem.CreatedAt = DateTime.Now;
            _events.Add(eventItem);
            return true;
        }

        public bool Update(int id, Event updatedEvent)
        {
            var eventItem = _events.FirstOrDefault(e => e.Id == id);
            if (eventItem == null) return false;

            // Validate event type exists
            if (!_eventTypeService.EventTypeExists(updatedEvent.EventTypeId))
                return false;

            eventItem.EventName = updatedEvent.EventName;
            eventItem.Price = updatedEvent.Price;
            eventItem.Capacity = updatedEvent.Capacity;
            eventItem.EventDate = updatedEvent.EventDate;
            eventItem.Location = updatedEvent.Location;
            eventItem.Description = updatedEvent.Description;
            eventItem.EventTypeId = updatedEvent.EventTypeId;

            return true;
        }

        public bool Delete(int id)
        {
            var eventItem = _events.FirstOrDefault(e => e.Id == id);
            if (eventItem == null) return false;

            _events.Remove(eventItem);
            return true;
        }

        public bool UpdateCapacity(int id, int newCapacity)
        {
            var eventItem = _events.FirstOrDefault(e => e.Id == id);
            if (eventItem == null) return false;

            eventItem.Capacity = newCapacity;
            return true;
        }

        // Helper method for event type service to check if event type has events
        public bool HasEventsInEventType(int eventTypeId)
        {
            return _events.Any(e => e.EventTypeId == eventTypeId);
        }
    }
}