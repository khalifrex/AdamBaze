using EventBookingSystem.API.Models;

namespace EventBookingSystem.API.Services
{
    public class EventTypeService
    {
        private readonly List<EventType> _eventTypes = new();

        public EventTypeService()
        {
            // Seed some default event types
            _eventTypes.AddRange(new[]
            {
                new EventType { Id = 1, TypeName = "Conference", Description = "Professional conferences and seminars" },
                new EventType { Id = 2, TypeName = "Concert", Description = "Music concerts and performances" },
                new EventType { Id = 3, TypeName = "Workshop", Description = "Educational workshops and training" },
                new EventType { Id = 4, TypeName = "Sports", Description = "Sports events and competitions" }
            });
        }

        public IEnumerable<EventType> GetAll() => _eventTypes;

        public EventType? GetById(int id) => _eventTypes.FirstOrDefault(et => et.Id == id);

        public EventType? GetByName(string name) => _eventTypes.FirstOrDefault(et => 
            et.TypeName.Equals(name, StringComparison.OrdinalIgnoreCase));

        public bool EventTypeExists(int id) => _eventTypes.Any(et => et.Id == id);

        public void Add(EventType eventType)
        {
            eventType.Id = _eventTypes.Count > 0 ? _eventTypes.Max(et => et.Id) + 1 : 1;
            eventType.CreatedAt = DateTime.Now;
            _eventTypes.Add(eventType);
        }

        public bool Update(int id, EventType updatedEventType)
        {
            var eventType = GetById(id);
            if (eventType == null) return false;

            eventType.TypeName = updatedEventType.TypeName;
            eventType.Description = updatedEventType.Description;

            return true;
        }

        public bool Delete(int id)
        {
            var eventType = GetById(id);
            if (eventType == null) return false;

            _eventTypes.Remove(eventType);
            return true;
        }

        public int GetEventCount(int eventTypeId, IEnumerable<Event> events)
        {
            return events.Count(e => e.EventTypeId == eventTypeId);
        }
    }
}
